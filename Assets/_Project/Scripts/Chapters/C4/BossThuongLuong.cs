using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Trùm Thuồng Luồng (spec C4 mục 3 + hồ sơ hoạt ảnh trùm). Lớp điều khiển giữ máu, pha, hồi chiêu, sát thương, hitbox và mắc cạn;
// bộ chọn chiêu (PPO hoặc FSM dự phòng) chỉ được hỏi ở điểm mở, khi thuồng luồng đã ngoi lên ở một trong ba điểm.
// Chiêu: 0 lặn đổi điểm · 1 lặn rồi quất đuôi theo làn 10 m · 2 thủy pháo quét · 3 vồ mồi.
// Đền giữa vực rút nước thì mắc cạn ngay trên đáy 6 giây: chỉ khi đó đầu mới nhận sát thương.
public class BossThuongLuong : BossBase, IBossRules
{
    public enum LuongState { Waiting, Submerged, SurfaceTelegraph, TailSlam, Stranded, Dead, Recovery, Emerging, Surface, Diving, Cannon, Bite }
    public const int ActDive = 0, ActTail = 1, ActCannon = 2, ActBite = 3;
    private const float Fps = 30f;

    [Header("Đấu trường")]
    [SerializeField] private WaterShrine shrine;
    [Tooltip("Chỉ dùng trong cảnh huấn luyện, thay cho đền thật.")]
    [SerializeField] private TrainingTide trainingTide;
    [SerializeField] private Transform arenaCenter;
    [Tooltip("Vòng sóng báo điểm trồi, cùng thứ tự với các góc.")]
    [SerializeField] private ParticleSystem[] ripples;
    [SerializeField] private float[] headAngles = { 55f, 215f, -42f };
    [SerializeField] private float[] arcRadii = { 4.5f, 4.95f, 4.5f };
    [Tooltip("+1: thân kéo dài theo chiều góc tăng; -1: góc giảm.")]
    [SerializeField] private float[] arcDirections = { -1f, -1f, 1f };
    [SerializeField] private float waterY = -0.45f;
    [SerializeField] private float bedY = -3f;
    [SerializeField] private float wallRadius = 10.1f;

    [Header("Bộ não")]
    [SerializeField] private BossHybridBrain brain;

    [Header("Thân")]
    [SerializeField] private Animator animator;
    [SerializeField] private BossAnimEvents animEvents;
    [SerializeField] private BossSpine spine;
    [SerializeField] private BossVfx vfx;
    [SerializeField] private BossBeam beam;
    [SerializeField] private Collider[] headColliders;
    [SerializeField] private ThuongLuongFocusReceiver focus;
    [Tooltip("Hai vạch gãy khúc dọc làn quất, dài 10 m theo trục Z.")]
    [SerializeField] private Transform laneMarks;

    [Header("Nhịp")]
    [SerializeField] private float submergedTime = 1.5f;
    [SerializeField] private float telegraphTime = 1f;
    [SerializeField] private float enragedTelegraphTime = 0.8f;
    [SerializeField] private float secondTelegraphTime = 0.65f;
    [SerializeField] private float lockTime = 0.35f;
    [SerializeField] private float settleTime = 0.6f;
    [SerializeField] private float turnSpeed = 170f;
    [SerializeField] private float strandedRecoveryTime = 1.2f;
    [SerializeField] private float enrageHealth = 120f;
    [SerializeField] private float strandedDamageCap = 80f;
    [SerializeField] private float healDelay = 8f;
    [SerializeField] private float healPerSecond = 2f;
    [SerializeField] private float tailCooldown = 3f;
    [SerializeField] private float cannonCooldown = 5f;
    [SerializeField] private float biteCooldown = 8f;

    [Header("Quất đuôi")]
    [SerializeField] private float slamDamage = 22f;
    [SerializeField] private float slamLength = 10f;
    [SerializeField] private float slamWidth = 1.5f;

    [Header("Thủy pháo")]
    [SerializeField] private float cannonDamage = 20f;
    [SerializeField] private float cannonRange = 10f;
    [Tooltip("Tia quét từ -góc tới +góc quanh hướng đã chốt.")]
    [SerializeField] private float cannonSweep = 30f;
    [SerializeField] private float beamRadius = 0.55f;

    [Header("Vồ mồi")]
    [SerializeField] private float biteDamage = 24f;
    [SerializeField] private float biteRadius = 3f;
    [SerializeField] private float biteRange = 6.2f;
    [Tooltip("Tầm vươn của đầu trong clip, tính từ gốc.")]
    [SerializeField] private float biteReach = 4.95f;

    private readonly List<Vector3> arc = new List<Vector3>();
    private readonly float[] readyAt = new float[4];
    [Tooltip("Sau chừng này đòn khác, chiêu bị bỏ quên phải được dùng khi đủ điều kiện.")]
    [SerializeField, Min(2)] private int rotateAfter = 4;
    private readonly int[] since = new int[4];
    private int point = -1, slamCount, attackCount, lastAction = -1, sameInRow;
    private bool drained, ready, healing, submerged = true, choosing;
    private float laneLength, lastHitTime, lastHealth, strandedSince;
    private Vector3 laneOrigin, laneDirection = Vector3.forward;

    public LuongState State { get; private set; } = LuongState.Waiting;
    public bool Enraged => health != null && health.Current <= enrageHealth;
    public float Health => health != null ? health.Current : 0f;
    public float MaxHealth => health != null ? health.Max : 1f;
    public bool IsWeakened { get; private set; }
    public bool IsVulnerable => State == LuongState.Stranded && !Invulnerable;
    public Vector3 HeadPosition => spine != null && spine.Visible ? spine.HeadPoint(0.55f) : transform.position;
    public Vector3 LaneOrigin => laneOrigin;
    public Vector3 LaneDirection => laneDirection;
    public Vector3 BiteCenter => transform.position + transform.forward * (biteReach * Reach);
    public bool IsHealing => healing;
    public int SlamCount => slamCount;
    public int Point => point;
    public bool IsSubmerged => submerged;
    public BossHybridBrain Brain => brain;
    public PlayerVitals Target => player;
    public Vector3 ArenaCenter => arenaCenter.position;
    public float CooldownRatio(int action) =>
        Mathf.Clamp01((readyAt[action] - Time.time) / (action == ActTail ? tailCooldown : action == ActCannon ? cannonCooldown : biteCooldown));
    public float UnhitRatio => Mathf.Clamp01((Time.time - lastHitTime) / healDelay);
    public bool WaterLow => drained;
    public float ShrineCooldown => trainingTide != null ? trainingTide.CooldownRemaining : shrine.CooldownRemaining;
    private float Reach { get; set; } = 1f;

    public event Action<LuongState> StateChanged;
    public event Action HealingStarted;
    public event Action HitPlayer;
    // Cho huấn luyện và đo lường: chiêu vừa xong (1..3) và có trúng không.
    public event Action<int, bool> AttackEnded;
    public event Action<int> PointChosen;
    public Vector3 PointPosition(int index) => Around(headAngles[index], arcRadii[index], 0f);

    protected override void Awake()
    {
        base.Awake();
        int n = headAngles.Length;
        ready = brain != null && arenaCenter != null && n >= 2 && arcRadii.Length == n && arcDirections.Length == n && ripples?.Length == n &&
                (brain.Headless && trainingTide != null ||
                 shrine != null && animator != null && animEvents != null && spine != null && vfx != null && beam != null && headColliders?.Length > 0 && focus != null && laneMarks != null);
        if (!ready)
        {
            Debug.LogError($"{name}: BossThuongLuong thiếu tham chiếu đấu trường, thân hoặc bộ não.", this);
            enabled = false;
            return;
        }
        brain.Bind(this);
        Sink();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (!ready) return;
        if (shrine != null) { shrine.Drained += OnDrained; shrine.Refilling += OnRefilling; }
        if (trainingTide != null) { trainingTide.Drained += OnDrained; trainingTide.Refilling += OnRefilling; }
        if (animEvents != null) animEvents.Fired += OnCue;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (!ready) return;
        if (shrine != null) { shrine.Drained -= OnDrained; shrine.Refilling -= OnRefilling; }
        if (trainingTide != null) { trainingTide.Drained -= OnDrained; trainingTide.Refilling -= OnRefilling; }
        if (animEvents != null) animEvents.Fired -= OnCue;
        MarkLane(false);
    }

    private void OnDrained() { if (IsActive) drained = true; }
    private void OnRefilling() => drained = false;

    // ------------------------------------------------------------ luật chọn chiêu
    public int ActionCount => 4;
    public int PointCount => headAngles.Length;

    public bool CanAction(int action)
    {
        if (submerged || !choosing) return action == ActDive;
        bool tail = Time.time >= readyAt[ActTail] && Fresh(ActTail);
        bool cannon = Time.time >= readyAt[ActCannon] && Fresh(ActCannon) && TargetDistance <= cannonRange + 0.5f;
        bool bite = Time.time >= readyAt[ActBite] && Fresh(ActBite) && TargetDistance <= biteRange;
        // Chiêu bị bỏ quá lâu mà đang dùng được: chỉ còn chiêu đó hợp lệ, để trận nào cũng đủ ba chiêu.
        if (tail && since[ActTail] >= rotateAfter) return action == ActTail;
        if (cannon && since[ActCannon] >= rotateAfter) return action == ActCannon;
        if (bite && since[ActBite] >= rotateAfter) return action == ActBite;
        switch (action)
        {
            case ActDive: return Fresh(ActDive) && !brain.MustStrikeSoon || !tail && !cannon && !bite;
            case ActTail: return tail;
            case ActCannon: return cannon;
            case ActBite: return bite;
            default: return false;
        }
    }

    // Không chiêu nào được dùng quá hai lần liền.
    private bool Fresh(int action) => action != lastAction || sameInRow < 2;
    public bool CanPoint(int index) => index >= 0 && index < headAngles.Length && index != point;

    public float TargetDistance => Flat(PlayerPosition - transform.position).magnitude;
    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

    private IEnumerator Choose()
    {
        choosing = true;
        brain.Ask();
        while (!brain.Ready) yield return null;
        choosing = false;
    }

    private void Remember(int action)
    {
        sameInRow = action == lastAction ? sameInRow + 1 : 1;
        lastAction = action;
        if (action == ActDive) return;
        for (int i = ActTail; i <= ActBite; i++) since[i] = i == action ? 0 : since[i] + 1;
    }

    private void Update()
    {
        if (!IsActive || !CanAct) return;
        if (health.Current < lastHealth)
        {
            lastHitTime = Time.time;
            healing = false;
            if (IsVulnerable) PlayClip("Hurt", 0.05f);
        }
        lastHealth = health.Current;
        brain.Tick(Time.deltaTime, drained || State == LuongState.Stranded || State == LuongState.Recovery);
        if (State == LuongState.Stranded || Time.time - lastHitTime < healDelay || health.Current >= health.Max) { healing = false; return; }
        if (!healing) { healing = true; HealingStarted?.Invoke(); }
        health.Heal(healPerSecond * Time.deltaTime);
        lastHealth = health.Current;
    }

    // ------------------------------------------------------------ vòng đời
    protected override IEnumerator RunAI()
    {
        Invulnerable = true;
        lastHitTime = Time.time;
        lastHealth = health.Current;
        submerged = true;
        Enter(LuongState.Submerged);
        yield return Over(submergedTime, k => { });
        yield return Choose();
        point = brain.Take().Point;
        while (true)
        {
            if (drained)
            {
                yield return Stranded();
                yield return Choose();
                yield return Swim(brain.Take().Point, submergedTime);
                continue;
            }
            yield return Emerge();
            while (!drained)
            {
                Enter(LuongState.Surface);
                yield return Over(settleTime, k => Turn(1f));
                if (drained) break;
                yield return Choose();
                BossChoice choice = brain.Take();
                Remember(choice.Action);
                if (choice.Action != ActDive) brain.NotifyAttack();   // cú quất tính từ lúc chốt: lặn và bơi vào vị trí là phần lấy đà
                if (choice.Action == ActCannon) { yield return Cannon(); continue; }
                if (choice.Action == ActBite) yield return Bite();
                yield return Dive();
                yield return Swim(choice.Point, choice.Action == ActTail ? 45f / Fps : Mathf.Max(0.2f, submergedTime - 24f / Fps));
                if (choice.Action == ActTail)
                {
                    yield return Tail(Enraged ? enragedTelegraphTime : telegraphTime);
                    if (!drained && Enraged) yield return Tail(secondTelegraphTime);
                    readyAt[ActTail] = Time.time + tailCooldown;
                }
                break;
            }
        }
    }

    // Chạy theo thời gian game; dừng giữa chừng nếu nước rút.
    private IEnumerator Over(float seconds, Action<float> step)
    {
        for (float t = 0f; t < seconds && !drained;)
        {
            if (CanAct) { t += Time.deltaTime; step(Mathf.Clamp01(t / seconds)); }
            yield return null;
        }
    }

    private IEnumerator Emerge()
    {
        Enter(LuongState.Emerging);
        Stand(point, waterY);
        FaceTarget();
        if (spine != null) { spine.SeedPath(Arc(point, waterY)); spine.Follow(1f, 0f, false); }
        PlayClip("Emerge", 0f);
        Show(true);
        Ripple(point, true);
        Shot("Splash", Surface(transform.position), Quaternion.identity);
        SoundscapeRuntime.Play(SoundCue.Dive, transform.position, 0.9f, 0.55f);
        yield return Over(30f / Fps, k => Turn(0.6f));
        submerged = false;
        PlayClip("Idle", 0.15f);
    }

    private IEnumerator Dive()
    {
        if (drained) yield break;
        Enter(LuongState.Diving);
        PlayClip("Dive", 0.12f);
        yield return Over(24f / Fps, k => { });
        Ripple(point, false);
    }

    // Bơi vòng sát chân đảo (qua khỏi hai dốc đá) tới điểm kế tiếp; bóng thân lộ dưới nước, vòng sóng báo điểm sắp trồi.
    private IEnumerator Swim(int next, float seconds)
    {
        if (drained) yield break;
        submerged = true;
        PointChosen?.Invoke(next);
        Enter(LuongState.Submerged);
        int from = Mathf.Max(0, point);
        point = next;
        Ripple(next, true);
        float a0 = headAngles[from], turn = Mathf.DeltaAngle(a0, headAngles[next]), depth = waterY - 1.05f;
        Vector3 start = Around(a0, arcRadii[from], depth);
        Vector3 ahead = Around(a0 + turn * 0.05f, arcRadii[from], depth) - start;
        transform.SetPositionAndRotation(start, Quaternion.LookRotation(ahead.sqrMagnitude > 1e-4f ? ahead : Vector3.forward));
        if (spine != null) { spine.SeedPath(Arc(from, depth)); spine.Follow(1f, 0.2f, true); }
        PlayClip("Swim", 0.2f);
        yield return Over(seconds, k =>
        {
            float u = Mathf.SmoothStep(0f, 1f, k);
            Vector3 p = Around(a0 + turn * u, Mathf.Lerp(arcRadii[from], arcRadii[next], u) - 1.7f * Mathf.Sin(Mathf.PI * u), depth);
            Vector3 d = Flat(p - transform.position);
            transform.SetPositionAndRotation(p, d.sqrMagnitude > 1e-5f ? Quaternion.LookRotation(d) : transform.rotation);
            if (spine != null) spine.MoveHead(p);
        });
        if (!drained) Show(false);
    }

    // ------------------------------------------------------------ chiêu 1: đuôi dựng khỏi mặt nước rồi quất dọc làn đã chốt
    private IEnumerator Tail(float telegraph)
    {
        if (drained) yield break;
        Enter(LuongState.SurfaceTelegraph);
        brain.NotifyAttack();
        Stand(point, waterY);
        AimLane();
        if (spine != null) spine.Follow(0f, 0f, false);
        PlaceOnLane();
        PlayClip("WaveTelegraph", 0f, Mathf.Max(0f, 1f - telegraph));
        Show(true);
        MarkLane(true);
        SoundscapeRuntime.Play(SoundCue.Dive, laneOrigin, 0.9f, 0.55f);
        Shake(0.4f, telegraph);
        Shot("Splash", Surface(laneOrigin), Quaternion.identity);
        yield return Over(telegraph, k =>
        {
            if (telegraph * (1f - k) > lockTime) { AimLane(); PlaceOnLane(); }
        });
        if (drained) yield break;

        Enter(LuongState.TailSlam);
        slamCount++;
        yield return Attack("Strike", 32, 1, 12, ActTail, "tl_slam_", (frame, id) =>
        {
            // Sóng chạy dọc làn: chỉ trúng khi đầu sóng tới chỗ An.
            Vector3 d = Flat(PlayerPosition - laneOrigin);
            float along = Vector3.Dot(d, laneDirection), aside = Mathf.Abs(Vector3.Dot(d, Vector3.Cross(Vector3.up, laneDirection)));
            float front = laneLength * Mathf.Clamp01(frame / 9f);
            return along >= 0f && along <= front + 0.4f && aside <= slamWidth * 0.5f + 0.35f && Hurt(slamDamage, id);
        }, null);
        MarkLane(false);
        if (!drained) Show(false);
    }

    private void PlaceOnLane() =>
        transform.SetPositionAndRotation(new Vector3(laneOrigin.x, arenaCenter.position.y + waterY, laneOrigin.z), Quaternion.LookRotation(laneDirection));

    private void AimLane()
    {
        Vector3 water = Around(headAngles[point], arcRadii[point], 0f), an = PlayerPosition;
        an.y = water.y;
        // Đuôi trồi lệch về phía An và phía trong vực, để làn quất không bắt đầu từ trong vách.
        Vector3 toAn = an - water;
        Vector3 side = Vector3.Cross(Vector3.up, toAn.sqrMagnitude > 0.01f ? toAn.normalized : Vector3.forward);
        if (Vector3.Dot(side, Flat(arenaCenter.position - water)) < 0f) side = -side;
        laneOrigin = water + side * 1.6f;
        Vector3 d = an - laneOrigin;
        if (d.sqrMagnitude > 0.04f) laneDirection = d.normalized;
        laneLength = Mathf.Min(slamLength, DistanceToWall(laneOrigin, laneDirection));
        if (laneMarks == null) return;
        laneMarks.SetPositionAndRotation(laneOrigin, Quaternion.LookRotation(laneDirection));
        laneMarks.localScale = new Vector3(1f, 1f, laneLength / 10f);
    }

    private float DistanceToWall(Vector3 from, Vector3 direction)
    {
        Vector3 o = Flat(from - arenaCenter.position);
        float b = Vector3.Dot(o, direction), c = o.sqrMagnitude - wallRadius * wallRadius;
        return Mathf.Max(1f, -b + Mathf.Sqrt(Mathf.Max(0f, b * b - c)));
    }

    // ------------------------------------------------------------ chiêu 2: 66 khung, tụ 1–24, phun và quét 25–42, hồi 43–66
    private IEnumerator Cannon()
    {
        Enter(LuongState.Cannon);
        readyAt[ActCannon] = Time.time + 66f / Fps + cannonCooldown;
        float side = UnityEngine.Random.value < 0.5f ? -1f : 1f, aim = 0f;
        yield return Attack("Cannon", 66, 25, 42, ActCannon, "tl_cannon_", (frame, id) =>
        {
            Vector3 d = Flat(PlayerPosition - transform.position);
            float along = Vector3.Dot(d, transform.forward), aside = Mathf.Abs(Vector3.Dot(d, transform.right));
            return along > 0f && along <= BeamLength() && aside <= beamRadius + 0.35f && Hurt(cannonDamage, id);
        }, frame =>
        {
            if (frame < 20f) { Turn(1f); aim = transform.eulerAngles.y; return; }
            // Kéo đầu về mép bắt đầu rồi quét ngang qua hướng đã chốt.
            float offset = frame < 25f ? Mathf.Lerp(0f, -cannonSweep, (frame - 20f) / 5f) : Mathf.Lerp(-cannonSweep, cannonSweep, (frame - 25f) / 17f);
            if (frame > 42f) offset = Mathf.Lerp(cannonSweep, 0f, (frame - 42f) / 20f);
            transform.rotation = Quaternion.Euler(0f, aim + side * offset, 0f);
            if (beam == null) return;
            if (frame >= 25f && frame <= 42f) beam.Show(spine.HeadPoint(1.15f), BeamEnd()); else beam.Hide();
        });
        if (beam != null) beam.Hide();
    }

    private float BeamLength()
    {
        Vector3 from = new Vector3(transform.position.x, arenaCenter.position.y + 1f, transform.position.z);
        return Physics.Raycast(from, transform.forward, out RaycastHit hit, cannonRange, 1 << 3, QueryTriggerInteraction.Ignore) ? hit.distance : cannonRange;
    }

    private Vector3 BeamEnd()
    {
        float length = BeamLength();
        Vector3 end = transform.position + transform.forward * length;
        end.y = arenaCenter.position.y + (length < cannonRange - 0.1f ? 0.9f : 0.15f);
        return end;
    }

    // ------------------------------------------------------------ chiêu 3: 30 khung, vọt 1–20, chạm 21–30
    private IEnumerator Bite()
    {
        Enter(LuongState.Bite);
        readyAt[ActBite] = Time.time + 30f / Fps + biteCooldown;
        yield return Attack("Bite", 30, 21, 30, ActBite, "tl_bite_",
            (frame, id) => Flat(PlayerPosition - BiteCenter).magnitude <= biteRadius + 0.3f && Hurt(biteDamage, id),
            frame =>
            {
                if (frame >= 12f) return;
                Turn(1.4f);
                Reach = Mathf.Clamp(TargetDistance / biteReach, 0.6f, 1.2f);
                if (spine != null) spine.Reach = Mathf.Lerp(1f, Reach, frame / 12f);
            });
    }

    // Khung của đòn đếm theo thời gian game; cửa sổ đánh do Animation Event mở, cảnh huấn luyện không có hình thì theo khung.
    private IEnumerator Attack(string clip, int frames, int from, int to, int action, string idPrefix, Func<float, string, bool> tryHit, Action<float> each)
    {
        if (drained) yield break;
        brain.NotifyAttack();
        if (animEvents != null) animEvents.CloseHitbox();
        PlayClip(clip, action == ActTail ? 0.03f : 0.1f);
        string id = idPrefix + ++attackCount;
        bool hit = false;
        yield return Over(frames / Fps, k =>
        {
            float frame = k * frames;
            each?.Invoke(frame);
            bool open = animEvents != null ? animEvents.HitboxOpen && frame <= to + 3f : frame >= from && frame <= to;
            if (open && !hit) hit = tryHit(Mathf.Clamp(frame, from, to), id);
        });
        if (animEvents != null) animEvents.CloseHitbox();
        AttackEnded?.Invoke(action, hit);
        if (drained) yield break;
        if (action == ActCannon) PlayClip("Idle", 0.2f);
    }

    private bool Hurt(float damage, string attackId)
    {
        if (Mathf.Abs(PlayerPosition.y - arenaCenter.position.y) > 2f) return false;
        if (!player.TryTakeDamage(new DamageInfo(gameObject, damage, DamageTeam.Enemy) { AttackId = attackId })) return false;
        HitPlayer?.Invoke();
        return true;
    }

    // ------------------------------------------------------------ mắc cạn
    private IEnumerator Stranded()
    {
        if (point < 0) point = 0;
        Enter(LuongState.Stranded);
        submerged = false;
        MarkLane(false);
        if (beam != null) beam.Hide();
        if (animEvents != null) animEvents.CloseHitbox();
        ResetReach();
        Ripple(point, false);
        Vector3 from = transform.position;
        if (!IsShown) from = Around(headAngles[point], arcRadii[point], waterY - 1f);
        Quaternion facing = transform.rotation;
        Show(true);
        PlayClip("StrandedLoop", 0.45f);
        if (spine != null) { spine.SeedPath(Arc(point, waterY)); spine.Follow(1f, 0.6f, true); }
        SoundscapeRuntime.Play(SoundCue.Stunned, from, 0.9f, 0.8f);
        Glow(new Color(2.2f, 1.2f, 3f));
        // Nước rút trong khoảng 1 giây: thân rơi nằm dài trên đáy hồ rồi đầu mới đánh được.
        Vector3 bed = Around(headAngles[point], arcRadii[point], bedY);
        Quaternion lying = Quaternion.LookRotation(Around(headAngles[point] - arcDirections[point] * 4f, arcRadii[point], bedY) - bed);
        for (float t = 0f; t < 1f && drained; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t);
            transform.SetPositionAndRotation(Vector3.Lerp(from, bed, k), Quaternion.Slerp(facing, lying, k));
            if (spine != null) spine.SeedPath(Arc(point, Mathf.Lerp(waterY, bedY, k)));
            yield return null;
        }
        transform.SetPositionAndRotation(bed, lying);
        if (spine != null) spine.SeedPath(Arc(point, bedY));
        Shot("BedCrash", bed + Vector3.up * 0.05f, Quaternion.identity);
        Loop("Gills", true);
        Loop("Drip", true);
        IsWeakened = false;
        StunDamageMultiplier = 1f;
        if (focus != null) focus.ResetProgress();
        // Cửa sổ kết thúc bằng sự kiện nước dâng (đền giữ 6 giây); 60 giây chỉ là chặn trên cho trần sát thương.
        BeginStunWindow(60f, strandedDamageCap);
        lastHealth = health.Current;
        strandedSince = Time.time;
        Invulnerable = false;
        SetHeadColliders(true);
        while (drained) yield return null;
        LastStrandedTime = Time.time - strandedSince;
        EndStranded();
        Enter(LuongState.Recovery);
        PlayClip("StrandedRecovery", 0.1f);
        yield return Over(strandedRecoveryTime, k => { });
        submerged = true;
    }

    // Thời gian mắc cạn thật của lượt gần nhất, để đo lại mốc 6 giây.
    public float LastStrandedTime { get; private set; }

    private void EndStranded()
    {
        Invulnerable = true;
        IsWeakened = false;
        StunDamageMultiplier = 1f;
        BeginStunWindow(0f, 0f);
        SetHeadColliders(false);
        Loop("Gills", false);
        Loop("Drip", false);
        Glow(Color.white);
    }

    // Chiếu Focus vào đầu đủ 1 giây khi mắc cạn: ×1,5 tới hết lượt, vẫn chịu trần sát thương.
    public void Weaken()
    {
        if (!IsVulnerable || IsWeakened) return;
        IsWeakened = true;
        StunDamageMultiplier = 1.5f;
        Glow(new Color(3.6f, 2.2f, 4.6f));
        SoundscapeRuntime.Play(SoundCue.Focus, HeadPosition);
    }

    // ------------------------------------------------------------ đặt thân
    private Vector3 Around(float degrees, float radius, float y)
    {
        float a = degrees * Mathf.Deg2Rad;
        return arenaCenter.position + new Vector3(Mathf.Cos(a) * radius, y, Mathf.Sin(a) * radius);
    }

    // Đường thân từ điểm trồi, vòng quanh đảo và lượn sóng để 13 m thân nằm gọn giữa hai dốc đá.
    private List<Vector3> Arc(int index, float y)
    {
        arc.Clear();
        float angle = headAngles[index], used = 0f;
        Vector3 last = Vector3.zero;
        for (int i = 0; i < 60 && used < 15f; i++)
        {
            float wave = Mathf.Sin(used * 0.95f) * 1.05f * Mathf.Clamp01(used / 2.5f);
            float r = Mathf.Clamp(arcRadii[index] + wave, 2.9f, 6.1f);
            Vector3 p = Around(angle, r, y);
            if (i > 0) used += Vector3.Distance(p, last);
            last = p;
            arc.Add(p);
            angle += arcDirections[index] * 0.36f / arcRadii[index] * Mathf.Rad2Deg;
        }
        return arc;
    }

    private void Stand(int index, float y) => transform.position = Around(headAngles[index], arcRadii[index], y);

    private void FaceTarget()
    {
        Vector3 to = Flat(PlayerPosition - transform.position);
        if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to);
    }

    private void Turn(float scale)
    {
        Vector3 to = Flat(PlayerPosition - transform.position);
        if (to.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), turnSpeed * scale * Time.deltaTime);
    }

    private Vector3 Surface(Vector3 p) { p.y = arenaCenter.position.y + waterY + 0.1f; return p; }

    private void Sink()
    {
        ResetReach();
        Show(false);
        SetHeadColliders(false);
        MarkLane(false);
        if (beam != null) beam.Hide();
        for (int i = 0; i < ripples.Length; i++) Ripple(i, false);
        transform.position = arenaCenter.position + Vector3.down * 7f;
    }

    private void ResetReach()
    {
        Reach = 1f;
        if (spine != null) spine.Reach = 1f;
    }

    // ------------------------------------------------------------ hình, tiếng (cảnh huấn luyện không có)
    private bool IsShown => spine != null && spine.Visible;

    private void Show(bool on)
    {
        if (spine != null) spine.SetVisible(on);
        if (animEvents != null) animEvents.CloseHitbox();
        if (!on) { ResetReach(); if (vfx != null) vfx.StopLoops(); }
    }

    private void PlayClip(string state, float fade, float offset = 0f)
    {
        if (animator == null) return;
        if (fade > 0f) animator.CrossFadeInFixedTime(state, fade, 0, offset); else animator.PlayInFixedTime(state, 0, offset);
    }

    private void OnCue(string id)
    {
        switch (id)
        {
            case "Strike":
                Shot("Wave", Surface(laneOrigin), Quaternion.LookRotation(laneDirection));
                SoundscapeRuntime.Play(SoundCue.Slam, laneOrigin + laneDirection * (laneLength * 0.5f), 1f, 0.75f);
                Shake(0.9f, 0.35f);
                break;
            case "Charge": Loop("Vortex", true); SoundscapeRuntime.Play(SoundCue.Gust, transform.position, 0.9f, 0.5f); break;
            case "Beam": Loop("Vortex", false); SoundscapeRuntime.Play(SoundCue.Gust, transform.position, 1f, 1.3f); Shake(0.5f, 0.6f); break;
            case "Exhaust": Loop("Drip", true); Loop("Steam", true); break;
            case "ExhaustEnd": Loop("Drip", false); Loop("Steam", false); break;
            case "Bite":
                Shot("BiteSplash", new Vector3(BiteCenter.x, arenaCenter.position.y + 0.05f, BiteCenter.z), transform.rotation);
                SoundscapeRuntime.Play(SoundCue.Slam, BiteCenter, 1f, 0.95f);
                Shake(0.8f, 0.35f);
                break;
            case "DiveSplash": Shot("Splash", Surface(transform.position + transform.forward * 2.4f), Quaternion.identity); SoundscapeRuntime.Play(SoundCue.Dive, transform.position, 0.8f, 0.7f); break;
        }
    }

    private void Ripple(int index, bool on)
    {
        if (ripples[index] == null) return;
        if (on) ripples[index].Play(); else ripples[index].Stop();
    }

    private void MarkLane(bool on) { if (laneMarks != null) laneMarks.gameObject.SetActive(on); }
    private void SetHeadColliders(bool on) { if (headColliders != null) foreach (Collider c in headColliders) c.enabled = on; }
    private void Loop(string id, bool on) { if (vfx != null) vfx.SetLoop(id, on); }
    private void Shot(string id, Vector3 at, Quaternion rotation) { if (vfx != null) vfx.Play(id, at, rotation); }
    private void Glow(Color c) { if (vfx != null) vfx.SetGlow(c); }
    private void Shake(float strength, float time) { if (!brain.Headless) CameraRumble.Shake(strength, time); }

    private void Enter(LuongState next)
    {
        State = next;
        StateChanged?.Invoke(next);
    }

    protected override float DeathTime => 3f;

    protected override void OnDefeated()
    {
        drained = healing = false;
        IsWeakened = false;
        MarkLane(false);
        SetHeadColliders(false);
        if (beam != null) beam.Hide();
        if (vfx != null) vfx.StopLoops();
        Glow(new Color(0.05f, 0.05f, 0.06f));
        PlayClip("Death", 0.08f);
        Enter(LuongState.Dead);
        Shake(1f, 0.8f);
    }

    protected override void OnReset()
    {
        EndStranded();
        drained = healing = choosing = false;
        submerged = true;
        point = lastAction = -1;
        slamCount = attackCount = sameInRow = 0;
        System.Array.Clear(since, 0, since.Length);
        Array.Clear(readyAt, 0, readyAt.Length);
        if (focus != null) focus.ResetProgress();
        brain.ResetBrain();
        Sink();
        Enter(LuongState.Waiting);
    }
}
