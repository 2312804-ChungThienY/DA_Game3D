using System;
using System.Collections;
using UnityEngine;

// Hộ vệ Đá Kim Quy (spec phần 16, C1-R05; hồ sơ ML-Agents Boss Màn 1): quét tay ở gần, nện đất ở tầm trung,
// bước ngang, lùi và vòng qua trụ đá. Mạng PPO hoặc FSM dự phòng chỉ chọn cách đi và chọn chiêu;
// thời gian đòn, hitbox, choáng, miễn choáng và cái chết do lớp này quyết.
// Trùm di chuyển bằng transform của chính nó (đấu trường phẳng), không dùng NavMeshAgent.
public class StoneGuardian : BossBase, IBossRules
{
    public enum GuardianState { Dormant, Chase, Sweep, Slam, Dead, Stunned, Awaken, Roar }

    public const int Move = 0, SweepAction = 1, SlamAction = 2;

    [SerializeField] private BossHybridBrain brain;
    [SerializeField] private Vector3 arenaMin = new Vector3(-8f, 0f, 91f);
    [SerializeField] private Vector3 arenaMax = new Vector3(8f, 0f, 107f);

    [Header("Báo trước (để trống được: Hộ vệ báo đòn bằng dáng người)")]
    [SerializeField] private GameObject sweepTelegraph;
    [SerializeField] private GameObject slamTelegraph;

    [Header("Nhịp trận")]
    [SerializeField] private float awakenTime = 45f / 30f;
    [SerializeField] private float roarTime = 24f / 30f;
    [Tooltip("Khoảng nghỉ tối thiểu giữa hai đòn.")]
    [SerializeField] private float attackGap = 0.45f;
    [SerializeField] private float stunDamageCap = 60f;

    [Header("Di chuyển")]
    [SerializeField] private float moveSpeed = 2.4f;
    [SerializeField] private float strafeSpeed = 2f;
    [SerializeField] private float backSpeed = 1.7f;
    [SerializeField] private float turnSpeed = 240f;
    [Tooltip("Trong góc này thân luôn hướng về An và trục xoay thành bước ngang.")]
    [SerializeField] private float trackAngle = 35f;

    [Header("Quét tay")]
    [SerializeField] private float sweepRange = 2.6f;
    [SerializeField] private float sweepTelegraphTime = 18f / 30f;
    [SerializeField] private float sweepActiveTime = 6f / 30f;
    [SerializeField] private float sweepRecovery = 24f / 30f;
    [SerializeField] private float sweepDamage = 16f;
    [SerializeField] private float sweepReach = 3f;
    [SerializeField] private float sweepArc = 120f;

    [Header("Nện đất")]
    [SerializeField] private float slamMaxRange = 4.4f;
    [SerializeField] private float slamTelegraphTime = 24f / 30f;
    [SerializeField] private float slamActiveTime = 8f / 30f;
    [SerializeField] private float slamRecovery = 30f / 30f;
    [SerializeField] private float slamDamage = 20f;
    [SerializeField] private float slamRadius = 3.5f;
    [SerializeField] private float slamCooldown = 3f;
    [Tooltip("Bật: tâm chấn nằm ở hai nắm tay trước mặt Hộ vệ (H15). Tắt: rơi ở vị trí An lúc bắt đầu đòn.")]
    [SerializeField] private bool slamAtFists = true;
    [SerializeField] private float fistReach = 1.2f;

    [SerializeField] private LayerMask playerMask = 1 << 6;
    [SerializeField] private LayerMask sightBlockers = 1 << 3;

    private EnemyLanternReceiver lanternReceiver;
    private Vector3 slamCenter;
    // An đứng ngoài tầm đòn quá lâu: luật trùm buộc tiến lại, vì mạng học với đối thủ luôn áp sát.
    private const float MaxStandoff = 2.5f;
    private float standoff;
    private float stateTime, nextSlamTime, nextAttackTime, thinkTimer, nextBump;
    private bool struck, landed, sounded, waitingAnswer;
    private int attackCount, currentAction;
    private BossChoice drive;
    private readonly Collider[] hits = new Collider[4];

    public GuardianState State { get; private set; } = GuardianState.Dormant;
    public float StateElapsed => stateTime;
    public Vector3 SlamPoint => slamCenter;
    public float AttackWindup => State == GuardianState.Sweep ? sweepTelegraphTime : slamTelegraphTime;
    public BossHybridBrain Brain => brain;
    public EnemyLanternReceiver Lantern => lanternReceiver;
    public PlayerVitals Target => player;
    public float HealthRatio => health != null ? health.Current / health.Max : 1f;
    // Vận tốc theo hệ trục của thân (x phải, z trước) để lớp hình chọn bước ngang, lùi hay đi.
    public Vector3 LocalVelocity { get; private set; }
    // Đang hồi thế sau một đòn trượt.
    public bool WhiffRecovery => (State == GuardianState.Sweep || State == GuardianState.Slam) && !landed && stateTime > AttackWindup + (State == GuardianState.Sweep ? sweepActiveTime : slamActiveTime);

    // Nghe bởi sân huấn luyện và phép thử.
    public event Action<int, bool, bool> AttackResolved;   // chiêu, trúng, An đang soi đèn hoặc uống thuốc
    public event Action<int> AttackBegan;
    public event Action Stunned, Bumped;

    protected override bool WakesWhenHit => true;
    protected override string DefeatText => "Hộ vệ Đá đã bị đánh bại";

    protected override void Awake()
    {
        if (string.IsNullOrEmpty(bossId)) bossId = WorldIds.GuardianBoss;
        base.Awake();
        lanternReceiver = GetComponent<EnemyLanternReceiver>();
        if (brain == null) brain = GetComponentInChildren<BossHybridBrain>(true);
        if (brain == null || lanternReceiver == null)
        {
            Debug.LogError($"{name}: StoneGuardian thiếu BossHybridBrain hoặc EnemyLanternReceiver.", this);
            enabled = false;
            return;
        }
        brain.Bind(this);
        HideTelegraphs();
    }

    // ------------------------------------------------------------ luật chọn chiêu
    public int ActionCount => 3;
    public int PointCount => 1;
    public bool CanPoint(int point) => point == 0;

    public bool CanAction(int action)
    {
        if (action == Move) return true;
        if (State != GuardianState.Chase || player == null || Time.time < nextAttackTime) return false;
        float distance = FlatDistanceToPlayer(), bearing = Mathf.Abs(Bearing());
        if (action == SweepAction) return distance <= sweepRange + 0.5f && bearing <= 65f;
        return action == SlamAction && distance <= slamMaxRange + 0.6f && bearing <= 75f && Time.time >= nextSlamTime;
    }

    public float SweepRange => sweepRange;
    public float SlamRange => slamMaxRange;

    // ------------------------------------------------------------ vòng đời
    protected override IEnumerator RunAI()
    {
        brain.ResetBrain();
        nextAttackTime = nextSlamTime = 0f;
        waitingAnswer = false;
        thinkTimer = 0f;
        drive = new BossChoice(Move);
        Enter(TrainingScene ? GuardianState.Chase : GuardianState.Awaken);
        while (true)
        {
            Step(Time.deltaTime);
            yield return null;
        }
    }

    private void Step(float dt)
    {
        if (dt <= 0f) return;
        LocalVelocity = Vector3.zero;

        // Choáng thắng mọi trạng thái khác: hủy đòn đang báo.
        if (lanternReceiver.IsStunned)
        {
            if (State != GuardianState.Stunned)
            {
                Enter(GuardianState.Stunned);
                BeginStunWindow(lanternReceiver.StunRemaining, stunDamageCap);
                Stunned?.Invoke();
            }
            stateTime += dt;
            brain.Tick(dt, true);
            return;
        }
        if (State == GuardianState.Stunned)
        {
            nextSlamTime = Mathf.Max(nextSlamTime, Time.time + 0.5f);
            Enter(GuardianState.Roar);
        }

        // An chết hoặc phiên không ở trạng thái chơi: đứng yên, hủy đòn đang báo.
        if (!CanAct)
        {
            if (State == GuardianState.Sweep || State == GuardianState.Slam) Enter(GuardianState.Chase);
            brain.Tick(dt, true);
            return;
        }

        float previous = stateTime;
        stateTime += dt;
        switch (State)
        {
            case GuardianState.Awaken: FacePlayer(60f * dt); if (stateTime >= awakenTime) Enter(GuardianState.Chase); break;
            case GuardianState.Roar: FacePlayer(turnSpeed * 0.5f * dt); if (stateTime >= roarTime) Enter(GuardianState.Chase); break;
            case GuardianState.Chase: TickChase(dt); break;
            case GuardianState.Sweep: TickAttack(previous, dt, sweepTelegraphTime, sweepActiveTime, sweepRecovery); break;
            case GuardianState.Slam: TickAttack(previous, dt, slamTelegraphTime, slamActiveTime, slamRecovery); break;
        }
        // Đồng hồ canh chỉ chạy khi An ở trong tầm ra đòn: đuổi theo An từ xa không phải là lỗi của mạng.
        brain.Tick(dt, State != GuardianState.Chase || FlatDistanceToPlayer() > slamMaxRange);
    }

    private void TickChase(float dt)
    {
        if (waitingAnswer)
        {
            if (brain.Ready) { waitingAnswer = false; Apply(brain.Take()); }
        }
        else if ((thinkTimer -= dt) <= 0f)
        {
            thinkTimer = brain.DecisionInterval;
            brain.Ask();
            if (brain.Ready) Apply(brain.Take()); else waitingAnswer = true;
        }
        if (State == GuardianState.Chase) Drive(dt);
    }

    private void Apply(BossChoice choice)
    {
        drive = choice;
        // Luật có thể đã đổi giữa lúc hỏi và lúc trả lời khi huấn luyện.
        if (choice.Action == SweepAction && CanAction(SweepAction)) Enter(GuardianState.Sweep);
        else if (choice.Action == SlamAction && CanAction(SlamAction)) Enter(GuardianState.Slam);
    }

    private void Drive(float dt)
    {
        float bearing = Bearing(), yaw = Mathf.Clamp(drive.Yaw, -1f, 1f), forward = Mathf.Clamp(drive.Forward, -1f, 1f), side = 0f;
        standoff = !TrainingScene && FlatDistanceToPlayer() > slamMaxRange ? standoff + dt : 0f;
        if (standoff > MaxStandoff) { forward = 1f; yaw *= 0.3f; }
        if (Mathf.Abs(bearing) <= trackAngle)
        {
            FacePlayer(turnSpeed * dt);
            side = yaw * strafeSpeed;
        }
        // An ở bên hông hoặc sau lưng: trục xoay quay thân, luôn có một phần tự quay về phía An.
        else transform.Rotate(0f, Mathf.Clamp(yaw * turnSpeed * 0.5f + Mathf.Sign(bearing) * 110f, -turnSpeed, turnSpeed) * dt, 0f);
        Vector3 local = new Vector3(side, 0f, forward * (forward > 0f ? moveSpeed : backSpeed));
        local = Vector3.ClampMagnitude(local, moveSpeed);
        Vector3 moved = Travel(transform.rotation * local * dt);
        LocalVelocity = Quaternion.Inverse(transform.rotation) * moved / dt;
    }

    private Vector3 Travel(Vector3 move)
    {
        if (move.sqrMagnitude < 0.000001f) return Vector3.zero;
        Vector3 from = transform.position, next = from + move;
        next.x = Mathf.Clamp(next.x, arenaMin.x, arenaMax.x);
        next.z = Mathf.Clamp(next.z, arenaMin.z, arenaMax.z);
        bool bumped = (next - from - move).sqrMagnitude > 0.0000001f;
        move = next - from;
        if (Blocked(move, out RaycastHit obstruction))
        {
            bumped = true;
            move = Vector3.ProjectOnPlane(move, obstruction.normal);
            move.y = 0f;
            if (Blocked(move, out _)) move = Vector3.zero;
        }
        transform.position += move;
        if (bumped && Time.time >= nextBump) { nextBump = Time.time + 0.5f; Bumped?.Invoke(); }
        return move;
    }

    private bool Blocked(Vector3 move, out RaycastHit hit)
    {
        hit = default;
        return move.sqrMagnitude > 0.000001f && Physics.CapsuleCast(transform.position + Vector3.up * 1.05f, transform.position + Vector3.up * 2.4f, 0.95f, move.normalized, out hit, move.magnitude + 0.05f, sightBlockers, QueryTriggerInteraction.Ignore);
    }

    // Báo trước → cửa sổ sát thương → hồi thế. Mỗi đòn chạm An nhiều nhất một lần.
    private void TickAttack(float previous, float dt, float telegraphTime, float activeTime, float recovery)
    {
        bool sweep = State == GuardianState.Sweep;
        float activeEnd = telegraphTime + activeTime;
        // Chỉ xoay theo An ở đầu thế lấy đà; nửa sau đã khóa hướng để né được.
        if (stateTime < telegraphTime * 0.55f)
        {
            FacePlayer(150f * dt);
            if (!sweep) PlaceSlam();
        }
        if (stateTime >= telegraphTime && !sounded)
        {
            sounded = true;
            HideTelegraphs();
            SoundscapeRuntime.Play(sweep ? SoundCue.Lunge : SoundCue.Slam, sweep ? transform.position + Vector3.up : slamCenter, .85f);
            AttackVisualEffects effects = GetComponent<AttackVisualEffects>();
            if (effects != null)
            {
                if (sweep) effects.PlayPrimary(transform.position + transform.forward * 1.6f + Vector3.up, transform.rotation);
                else effects.PlaySecondary(slamCenter + Vector3.up * 0.12f, Quaternion.identity);
            }
        }
        if (!struck && previous < activeEnd && stateTime >= telegraphTime) struck = sweep ? TryHitSweep() : TryHitSlam();
        if (stateTime >= activeEnd && previous < activeEnd) AttackResolved?.Invoke(currentAction, landed, foeWasBusy);
        if (stateTime >= activeEnd + recovery) Enter(GuardianState.Chase);
    }

    private bool foeWasBusy;

    private void Enter(GuardianState next)
    {
        State = next;
        stateTime = 0f;
        HideTelegraphs();
        switch (next)
        {
            case GuardianState.Sweep:
            case GuardianState.Slam:
                attackCount++;
                struck = landed = sounded = foeWasBusy = false;
                currentAction = next == GuardianState.Sweep ? SweepAction : SlamAction;
                if (next == GuardianState.Slam) { nextSlamTime = Time.time + slamCooldown; PlaceSlam(); }
                GameObject mark = next == GuardianState.Sweep ? sweepTelegraph : slamTelegraph;
                if (mark != null) mark.SetActive(true);
                brain.NotifyAttack();
                AttackBegan?.Invoke(currentAction);
                break;
            case GuardianState.Chase:
                nextAttackTime = Time.time + attackGap;
                thinkTimer = 0f;
                break;
        }
    }

    private void PlaceSlam()
    {
        slamCenter = slamAtFists ? transform.position + transform.forward * fistReach : PlayerPosition;
        slamCenter.y = transform.position.y;
        if (slamTelegraph != null) slamTelegraph.transform.position = slamCenter + Vector3.up * 0.03f;
    }

    // Cung quét 120° trước mặt.
    private bool TryHitSweep()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up, sweepReach, hits, playerMask, QueryTriggerInteraction.Ignore);
        return Mathf.Abs(Bearing()) <= sweepArc * 0.5f && TryDamage(count, transform.position + Vector3.up * 1.2f, sweepDamage, "sweep");
    }

    private bool TryHitSlam()
    {
        int count = Physics.OverlapSphereNonAlloc(slamCenter + Vector3.up * 0.9f, slamRadius, hits, playerMask, QueryTriggerInteraction.Ignore);
        return TryDamage(count, slamCenter + Vector3.up * 0.5f, slamDamage, "slam");
    }

    // Trả về true khi đòn đã chạm An (kể cả An đang bất tử do lộn né đúng lúc). Vật cản Environment chặn đòn.
    private bool TryDamage(int count, Vector3 origin, float damage, string attackName)
    {
        for (int i = 0; i < count; i++)
        {
            PlayerVitals target = hits[i].GetComponentInParent<PlayerVitals>();
            if (target == null || target != player || target.IsDead) continue;
            if (Physics.Linecast(origin, target.transform.position + Vector3.up * 1f, sightBlockers, QueryTriggerInteraction.Ignore)) return false;
            foeWasBusy = Foe.Focusing || Foe.Healing;
            landed = target.TryTakeDamage(new DamageInfo(gameObject, damage, DamageTeam.Enemy) { AttackId = $"{bossId}_{attackName}_{attackCount}" });
            return true;
        }
        return false;
    }

    protected override void OnDefeated()
    {
        State = GuardianState.Dead;
        LocalVelocity = Vector3.zero;
        HideTelegraphs();
    }

    protected override void OnReset()
    {
        State = GuardianState.Dormant;
        stateTime = 0f;
        LocalVelocity = Vector3.zero;
        HideTelegraphs();
        if (lanternReceiver != null) lanternReceiver.ResetLight();
        if (brain != null) brain.ResetBrain();
    }

    private void HideTelegraphs()
    {
        if (sweepTelegraph != null) sweepTelegraph.SetActive(false);
        if (slamTelegraph != null) slamTelegraph.SetActive(false);
    }

    private float FlatDistanceToPlayer()
    {
        Vector3 d = PlayerPosition - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    private float Bearing()
    {
        Vector3 d = PlayerPosition - transform.position;
        d.y = 0f;
        return d.sqrMagnitude < 0.001f ? 0f : Vector3.SignedAngle(transform.forward, d, Vector3.up);
    }

    private void FacePlayer(float maxDegrees)
    {
        Vector3 d = PlayerPosition - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), maxDegrees);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sweepRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, slamMaxRange);
    }
}
