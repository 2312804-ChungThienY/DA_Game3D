using System.Collections;
using UnityEngine;

// Trùm Rết Đá (spec C3 mục 3 + hồ sơ hoạt ảnh trùm). Lớp điều khiển có quyền cao nhất: máu, pha, hồi chiêu, sát thương,
// hitbox, kẹt đầu. Bộ chọn chiêu (PPO hoặc FSM dự phòng) chỉ được hỏi ở điểm mở: dưới lòng đất và khi đứng trên sân.
// Nhịp: lặn → một hang rung → ô trước hang đã nâng thì kẹt 4 giây, chưa nâng thì lao sang hang đối diện rồi bò lên sân
// → tối đa 2 đòn hoặc 8 giây (đâm đất / quét đuôi / đổi chỗ) → lặn lại. Chỉ đầu nhận sát thương, và chỉ khi đang kẹt.
public class BossRetDa : BossBase, IBossRules
{
    public enum RetState { Waiting, Burrowed, Rumble, ChargeTelegraph, Charge, Stuck, Dead, Recovery, Emerging, Field, Moving, Slam, Sweep, Diving }
    public const int ActMove = 0, ActSlam = 1, ActSweep = 2, ActDive = 3;
    private const float Fps = 30f;

    [Header("Đấu trường (các mảng cùng thứ tự)")]
    [Tooltip("Điểm giữa miệng hang, trục Z hướng vào sân.")]
    [SerializeField] private Transform[] holes;
    [SerializeField] private int[] oppositeHole;
    [SerializeField] private EarthTile[] holeTiles;
    [SerializeField] private Light[] holeLights;
    [SerializeField] private ParticleSystem[] holeDust;
    [Tooltip("Hai vạch nứt mảnh dọc làn lao của từng hang.")]
    [SerializeField] private GameObject[] laneMarks;
    [SerializeField] private float floorY = -4f;
    [Tooltip("Vùng trùm được đứng trên sân, tính từ tâm bốn hang (X, Z).")]
    [SerializeField] private Vector2 fieldMin = new Vector2(-4.2f, -5f);
    [SerializeField] private Vector2 fieldMax = new Vector2(4.2f, 0.6f);

    [Header("Bộ não")]
    [SerializeField] private BossHybridBrain brain;

    [Header("Thân")]
    [SerializeField] private Animator animator;
    [SerializeField] private BossAnimEvents animEvents;
    [SerializeField] private BossSpine spine;
    [SerializeField] private BossVfx vfx;
    [SerializeField] private float holeDepth = 2.6f;
    [SerializeField] private float bodyLength = 9f;
    [SerializeField] private Collider[] headColliders;
    [SerializeField] private RetDaFocusReceiver focus;

    [Header("Nhịp hang")]
    [SerializeField] private float burrowMin = 2f;
    [SerializeField] private float burrowMax = 3f;
    [SerializeField] private float rumbleTime = 1.2f;
    [SerializeField] private float enragedRumbleTime = 0.9f;
    [SerializeField] private float enrageHealth = 110f;
    [SerializeField] private float chargeTelegraphTime = 0.6f;
    [SerializeField] private float chargeSpeed = 14f;
    [SerializeField] private float stuckTime = 4f;
    [SerializeField] private float recoveryTime = 1f;
    [SerializeField] private float stuckDamageCap = 70f;

    [Header("Đòn lao")]
    [SerializeField] private float chargeDamage = 25f;
    [SerializeField] private float chargeRadius = 1.2f;
    [SerializeField] private LayerMask playerMask = 1 << 6;

    [Header("Trên sân")]
    [SerializeField] private float slamDamage = 20f;
    [SerializeField] private float slamRadius = 4.5f;
    [Tooltip("Điểm đầu đâm xuống đất, tính từ gốc về trước.")]
    [SerializeField] private float slamForward = 2.75f;
    [SerializeField] private float sweepDamage = 18f;
    [SerializeField] private float sweepRadius = 4f;
    [SerializeField] private float attackRange = 5.5f;
    [SerializeField] private int maxFieldAttacks = 2;
    [SerializeField] private float maxFieldTime = 8f;
    [SerializeField] private float slamCooldown = 4f;
    [SerializeField] private float sweepCooldown = 3f;
    [SerializeField] private float diveCooldown = 2f;
    [SerializeField] private float settleTime = 0.45f;
    [Tooltip("Pha 2: khoảng nghỉ và hồi chiêu còn bao nhiêu phần (0.8 = ra đòn nhanh hơn 20%). Khung đánh của clip giữ nguyên.")]
    [SerializeField, Range(0.5f, 1f)] private float enragedPace = 0.8f;
    [SerializeField] private float moveSpeed = 4.8f;
    [SerializeField] private float turnSpeed = 230f;

    private readonly Collider[] hits = new Collider[4];
    private readonly RaycastHit[] groundHits = new RaycastHit[8];
    [Tooltip("Sau chừng này đòn khác, chiêu bị bỏ quên phải được dùng khi đủ điều kiện.")]
    [SerializeField, Min(2)] private int rotateAfter = 4;
    private int current = -1, attackCount, movesInRow, fieldAttacks, sinceSlam, sinceSweep;
    private float stuckSince, fieldSince, slamReady, sweepReady, diveReady, lastHealth;
    private bool underground = true, choosing;
    private float[] lightBase;
    private bool ready;
    private Vector3 center;

    public RetState State { get; private set; } = RetState.Waiting;
    public bool Enraged => health != null && health.Current <= enrageHealth;
    private float Pace => Enraged ? enragedPace : 1f;
    public int ActiveHole => current;
    public float Health => health != null ? health.Current : 0f;
    public float MaxHealth => health != null ? health.Max : 1f;
    public bool IsWeakened { get; private set; }
    public float StuckRemaining => State == RetState.Stuck ? Mathf.Max(0f, stuckTime - (Time.time - stuckSince)) : 0f;
    public bool IsUnderground => underground;
    public Vector3 HeadPosition => spine != null ? spine.HeadPoint(0.6f) : transform.position + transform.forward * 0.6f + Vector3.up * 0.6f;
    public Vector3 SlamPoint => transform.position + transform.forward * slamForward;
    public BossHybridBrain Brain => brain;
    public PlayerVitals Target => player;
    public float CooldownRatio(int action) =>
        action == ActSlam ? Ratio(slamReady, slamCooldown) : action == ActSweep ? Ratio(sweepReady, sweepCooldown) : Ratio(diveReady, diveCooldown);
    public int TileLevel(int hole) => holeTiles[hole].Level;
    public EarthTile Tile(int hole) => holeTiles[hole];
    public Vector3 HolePosition(int hole) => holes[hole].position;
    public Vector3 HoleForward(int hole) => holes[hole].forward;
    public Vector3 ArenaCenter => center;

    public event System.Action<RetState> StateChanged;
    public event System.Action HitPlayer;
    // Cho huấn luyện và đo lường: chiêu vừa xong (0..3) và có trúng không; hang vừa chọn.
    public event System.Action<int, bool> AttackEnded;
    public event System.Action<int> HoleChosen;

    private static float Ratio(float readyAt, float total) => Mathf.Clamp01((readyAt - Time.time) / Mathf.Max(0.01f, total));

    protected override void Awake()
    {
        base.Awake();
        int n = holes != null ? holes.Length : 0;
        ready = n >= 2 && oppositeHole?.Length == n && holeTiles?.Length == n && holeLights?.Length == n &&
                holeDust?.Length == n && laneMarks?.Length == n && brain != null &&
                (brain.Headless || animator != null && animEvents != null && spine != null && vfx != null && focus != null && headColliders?.Length > 0);
        if (!ready)
        {
            Debug.LogError($"{name}: BossRetDa thiếu tham chiếu đấu trường, thân rết hoặc bộ não.", this);
            enabled = false;
            return;
        }
        center = Vector3.zero;
        foreach (Transform h in holes) center += h.position / n;
        center.y = floorY;
        lightBase = System.Array.ConvertAll(holeLights, l => l != null ? l.intensity : 0f);
        for (int i = 0; i < n; i++) MarkLane(i, false);
        brain.Bind(this);
        Bury();
    }

    // ------------------------------------------------------------ luật chọn chiêu
    public int ActionCount => 4;
    public int PointCount => holes.Length;

    public bool CanAction(int action)
    {
        if (underground || !choosing || fieldAttacks >= maxFieldAttacks || Time.time - fieldSince >= maxFieldTime) return action == ActDive;
        // Chiêu bị bỏ quá lâu mà đang dùng được: chỉ còn chiêu đó hợp lệ, để trận nào cũng đủ ba chiêu.
        bool slam = Time.time >= slamReady && TargetDistance <= attackRange, sweep = Time.time >= sweepReady && TargetDistance <= attackRange;
        if (sweep && sinceSweep >= rotateAfter) return action == ActSweep;
        if (slam && sinceSlam >= rotateAfter) return action == ActSlam;
        switch (action)
        {
            case ActMove: return movesInRow < 2;
            case ActSlam: return slam;
            case ActSweep: return sweep;
            case ActDive: return Time.time >= diveReady || movesInRow >= 2 && !slam && !sweep;
            default: return false;
        }
    }

    // Không chọn lại hang vừa dùng.
    public bool CanPoint(int point) => point >= 0 && point < holes.Length && point != current;

    public float TargetDistance => Flat(PlayerPosition - transform.position).magnitude;
    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

    private IEnumerator Choose()
    {
        choosing = true;
        brain.Ask();
        while (!brain.Ready) yield return null;
        choosing = false;
    }

    private void Update()
    {
        if (!IsActive || !CanAct) return;
        if (State == RetState.Stuck && health.Current < lastHealth) PlayClip("Hurt", 0.05f);
        lastHealth = health.Current;
        bool locked = State == RetState.Stuck || State == RetState.Recovery || State == RetState.Rumble || State == RetState.ChargeTelegraph || State == RetState.Charge;
        brain.Tick(Time.deltaTime, locked);
    }

    // ------------------------------------------------------------ vòng đời
    protected override IEnumerator RunAI()
    {
        Invulnerable = true;
        lastHealth = health.Current;
        while (true)
        {
            underground = true;
            Enter(RetState.Burrowed);
            Bury();
            yield return Wait(Random.Range(burrowMin, burrowMax));
            yield return Choose();
            int hole = brain.Take().Point;

            while (true)
            {
                current = hole;
                HoleChosen?.Invoke(hole);
                yield return Rumble(hole);
                if (holeTiles[hole].Level == WorldIds.MaxTileLevel) { yield return Stuck(hole); break; }
                yield return Charge(hole);
                yield return Emerge(oppositeHole[hole]);
                yield return FieldPhase();
                hole = brain.Take().Point;
                yield return Dive();
            }
        }
    }

    private IEnumerator Rumble(int hole)
    {
        Enter(RetState.Rumble);
        sinceSlam++;
        sinceSweep++;
        brain.NotifyAttack();   // rung là lúc đã chốt cú lao, kể cả khi lao vào khối đất rồi kẹt
        float time = Enraged ? enragedRumbleTime : rumbleTime;
        if (holeDust[hole] != null) holeDust[hole].Play();
        SoundscapeRuntime.Play(SoundCue.Stone, holes[hole].position, 1f, 0.45f);
        Shake(0.7f, time);
        // Trong lòng hang: mắt và khe nóng sáng lên trước khi đầu ló ra.
        Vector3 forward = holes[hole].forward;
        PlaceOnLane(InsideHole(hole) + forward * 0.4f, forward, true);
        PlayClip("HoleRumble", 0f);
        Show(true);
        float t = 0f;
        while (t < time || !CanAct)
        {
            if (CanAct) t += Time.deltaTime;
            if (holeLights[hole] != null) holeLights[hole].intensity = lightBase[hole] + 16f * (0.6f + 0.4f * Mathf.Sin(Time.time * 22f));
            yield return null;
        }
    }

    private IEnumerator Charge(int hole)
    {
        int exit = oppositeHole[hole];
        Vector3 start = InsideHole(hole), end = InsideHole(exit), direction = holes[hole].forward;
        float length = Vector3.Distance(start, end), peek = holeDepth - 0.4f;
        Enter(RetState.ChargeTelegraph);
        MarkLane(hole, true);
        PlayClip("ChargeWindup", 0.08f);
        Loop("Sparks", true);
        SoundscapeRuntime.Play(SoundCue.Dive, holes[hole].position, 0.7f, 0.5f);
        float t = 0f;
        while (t < chargeTelegraphTime || !CanAct)
        {
            if (CanAct) t += Time.deltaTime;
            PlaceOnLane(start + direction * Mathf.Lerp(0.4f, peek, t / chargeTelegraphTime), direction, false);
            yield return null;
        }
        Loop("Sparks", false);

        Enter(RetState.Charge);
        PlayClip("ChargeLoop", 0.06f);
        Loop("ChargeDust", true);
        SoundscapeRuntime.Play(SoundCue.Dive, transform.position, 1f, 0.75f);
        Shake(0.8f, 1f);
        string attackId = "retda_charge_" + ++attackCount;
        bool hit = false;
        float travelled = peek;
        Vector3 previous = transform.position + Vector3.up * 0.8f;
        // Chỉ đầu gây sát thương; chạy tới khi đốt đuôi chui hết vào hang đối diện.
        while (travelled < length + bodyLength)
        {
            if (CanAct)
            {
                travelled += chargeSpeed * Time.deltaTime;
                PlaceOnLane(start + direction * travelled, direction, false);
                Vector3 nose = transform.position + direction * 0.7f + Vector3.up * 0.8f;
                if (!hit && travelled <= length) hit = TryHitCapsule(previous, nose, attackId);
                previous = nose;
                // Ô ở hang ra bị húc sụt: nâng nhầm hang không chặn được cú lao.
                if (holeTiles[exit].Level > 0 && length - travelled < holeDepth + 4.5f) holeTiles[exit].Lower();
            }
            yield return null;
        }
        Loop("ChargeDust", false);
        MarkLane(hole, false);
        Settle(hole);
        diveReady = Time.time + diveCooldown * Pace;
        AttackEnded?.Invoke(ActDive, hit);
    }

    private IEnumerator Stuck(int hole)
    {
        Vector3 start = InsideHole(hole), direction = holes[hole].forward;
        EarthTile block = holeTiles[hole];
        float toBlock = Vector3.Dot(Flat(block.transform.position - start), direction);

        // Đâm vào khối đất ngay sát miệng hang; hàm vươn trước cổ khoảng 1,3 m.
        float impact = toBlock - block.Footprint.y * 0.5f - 1.25f, slump = toBlock - 0.35f;
        PlayClip("ChargeLoop", 0.05f);
        for (float t = 0f; t < 0.22f; t += Time.deltaTime)
        {
            PlaceOnLane(start + direction * Mathf.Lerp(0.4f, impact, t / 0.22f), direction, false);
            yield return null;
        }
        PlaceOnLane(start + direction * impact, direction, false);
        SoundscapeRuntime.Play(SoundCue.Slam, transform.position, 1f, 0.8f);
        SoundscapeRuntime.Play(SoundCue.Stunned, transform.position, 0.9f);
        Shake(1f, 0.5f);
        Shot("TileCrash", transform.position + direction * 1.3f + Vector3.up * 0.7f, Quaternion.LookRotation(direction));

        stuckSince = Time.time;
        IsWeakened = false;
        StunDamageMultiplier = 1f;
        if (focus != null) focus.ResetProgress();
        BeginStunWindow(stuckTime, stuckDamageCap);
        lastHealth = health.Current;
        PlayClip("StunLoop", 0.12f);
        Loop("Stars", true);
        Glow(new Color(3.2f, 1.5f, 1.1f));
        Enter(RetState.Stuck);
        Invulnerable = false;
        SetHeadColliders(true);
        // Khối đất nứt và sụt, đầu rết đổ gục ra ngoài để An chém được từ mọi phía.
        block.Lower();
        while (Time.time - stuckSince < stuckTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, (Time.time - stuckSince - 0.4f) / 0.45f);
            PlaceOnLane(start + direction * Mathf.Lerp(impact, slump, k), direction, false);
            yield return null;
        }
        EndStuck();
        Enter(RetState.Recovery);
        PlayClip("StunRecovery", 0.08f);
        for (float t = 0f; t < recoveryTime; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, (t / recoveryTime - 0.45f) / 0.55f);
            PlaceOnLane(start + direction * Mathf.Lerp(slump, -1.5f, k), direction, false);
            yield return null;
        }
        Settle(hole);
    }

    private void EndStuck()
    {
        Invulnerable = true;
        IsWeakened = false;
        StunDamageMultiplier = 1f;
        BeginStunWindow(0f, 0f);
        SetHeadColliders(false);
        Loop("Stars", false);
        Glow(Color.white);
    }

    // Chiếu Focus đủ 1 giây khi rết đang kẹt: nhận ×1,5 tới hết lượt kẹt, vẫn chịu trần sát thương.
    public void Weaken()
    {
        if (State != RetState.Stuck || IsWeakened) return;
        IsWeakened = true;
        StunDamageMultiplier = 1.5f;
        Glow(new Color(4.5f, 2.6f, 1.2f));
        SoundscapeRuntime.Play(SoundCue.Focus, transform.position);
    }

    // ------------------------------------------------------------ trên sân
    private IEnumerator Emerge(int hole)
    {
        Enter(RetState.Emerging);
        if (holeTiles[hole].Level > 0) holeTiles[hole].Lower();
        Vector3 forward = holes[hole].forward;
        PlaceOnLane(InsideHole(hole), forward, true);
        PlayClip("Move", 0f);
        Show(true);
        // Bò thẳng qua ô đất rồi mới rẽ vào chỗ đứng.
        yield return Crawl(holes[hole].position + forward * 4.4f, 1.15f, 2.4f);
        yield return Crawl(FieldSpot(), 1f, 2f);
        yield return Coil();
    }

    private IEnumerator FieldPhase()
    {
        underground = false;
        fieldSince = Time.time;
        fieldAttacks = movesInRow = 0;
        while (true)
        {
            Enter(RetState.Field);
            yield return FaceTarget(settleTime * Pace);
            yield return Choose();
            int action = brain.Take().Action;
            if (action == ActDive) yield break;
            if (action == ActMove)
            {
                movesInRow++;
                Enter(RetState.Moving);
                if (spine != null) { spine.SeedFromBody(GroundAt); spine.Follow(1f, 0.35f); }
                PlayClip("Move", 0.25f);
                yield return Crawl(FieldSpot(), 1f, 2f);
                yield return Coil();
                continue;
            }
            movesInRow = 0;
            fieldAttacks++;
            sinceSlam = action == ActSlam ? 0 : sinceSlam + 1;
            sinceSweep = action == ActSweep ? 0 : sinceSweep + 1;
            if (action == ActSlam) yield return Slam(); else yield return Sweep();
        }
    }

    // Chỗ đứng cách An khoảng 3,6 m, trong vùng sân trống giữa bốn ô đất.
    private Vector3 FieldSpot()
    {
        Vector3 away = Flat(transform.position - PlayerPosition);
        away = Quaternion.Euler(0f, Random.Range(-55f, 55f), 0f) * (away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward);
        Vector3 p = PlayerPosition + away * 3.6f;
        return new Vector3(Mathf.Clamp(p.x, center.x + fieldMin.x, center.x + fieldMax.x), floorY,
            Mathf.Clamp(p.z, center.z + fieldMin.y, center.z + fieldMax.y));
    }

    private IEnumerator Crawl(Vector3 to, float speedScale, float maxTime)
    {
        float t = 0f;
        while (t < maxTime)
        {
            Vector3 left = Flat(to - transform.position);
            if (left.magnitude < 0.35f) yield break;
            if (CanAct)
            {
                t += Time.deltaTime;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(left), turnSpeed * Time.deltaTime);
                // Rẽ gắt thì chậm lại, để thân lượn thành cung thay vì gập góc.
                float speed = moveSpeed * speedScale * Mathf.Clamp(Vector3.Dot(transform.forward, left.normalized), 0.35f, 1f);
                Vector3 p = transform.position + transform.forward * (speed * Time.deltaTime);
                p.y = GroundAt(p);
                transform.position = p;
                if (spine != null) spine.MoveHead(p);
            }
            yield return null;
        }
    }

    private IEnumerator Coil()
    {
        if (spine != null) spine.Follow(0f, 0.5f);
        PlayClip("Idle", 0.35f);
        yield return FaceTarget(0.5f);
    }

    private IEnumerator FaceTarget(float seconds)
    {
        bool turning = false;
        float t = 0f;
        while (t < seconds || !CanAct)
        {
            if (CanAct)
            {
                t += Time.deltaTime;
                bool off = Turn(1f) > 12f;
                if (off != turning) { turning = off; PlayClip(off ? "Turn" : "Idle", 0.2f); }
            }
            yield return null;
        }
        if (turning) PlayClip("Idle", 0.2f);
    }

    private float Turn(float scale)
    {
        Vector3 to = Flat(PlayerPosition - transform.position);
        if (to.sqrMagnitude < 0.01f) return 0f;
        Quaternion look = Quaternion.LookRotation(to);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * scale * Time.deltaTime);
        return Quaternion.Angle(transform.rotation, look);
    }

    // Chiêu 1, 60 khung: báo trước 1–18, bật vồ 19–28, đánh 29–36, hồi 37–60.
    private IEnumerator Slam()
    {
        Enter(RetState.Slam);
        slamReady = Time.time + 60f / Fps + slamCooldown * Pace;
        yield return Attack("Slam", 60, 29, 36, ActSlam, "retda_slam_", (frame, id) =>
            Flat(PlayerPosition - SlamPoint).magnitude <= slamRadius + 0.3f && Hurt(slamDamage, id));
    }

    // Chiêu 2, 54 khung: báo trước 1–18, quét từ trái sang phải 19–28, hồi 29–54.
    private IEnumerator Sweep()
    {
        Enter(RetState.Sweep);
        sweepReady = Time.time + 54f / Fps + sweepCooldown * Pace;
        yield return Attack("Sweep", 54, 19, 28, ActSweep, "retda_sweep_", (frame, id) =>
        {
            Vector3 d = Flat(PlayerPosition - transform.position);
            float angle = Vector3.SignedAngle(transform.forward, d, Vector3.up), reached = Mathf.Lerp(-90f, 90f, (frame - 18f) / 10f);
            return d.magnitude <= sweepRadius + 0.3f && Mathf.Abs(angle) <= 92f && angle <= reached && Hurt(sweepDamage, id);
        });
    }

    // Khung của đòn đếm theo thời gian game; cửa sổ đánh do Animation Event mở, cảnh huấn luyện không có hình thì theo khung.
    private IEnumerator Attack(string clip, int frames, int from, int to, int action, string idPrefix, System.Func<float, string, bool> tryHit)
    {
        brain.NotifyAttack();
        if (animEvents != null) animEvents.CloseHitbox();
        PlayClip(clip, 0.1f);
        string id = idPrefix + ++attackCount;
        bool hit = false;
        for (float t = 0f; t * Fps < frames;)
        {
            if (CanAct)
            {
                t += Time.deltaTime;
                float frame = t * Fps;
                if (frame < 14f) Turn(0.8f);
                bool open = animEvents != null ? animEvents.HitboxOpen && frame <= to + 3f : frame >= from && frame <= to;
                if (open && !hit) hit = tryHit(Mathf.Clamp(frame, from, to), id);
            }
            yield return null;
        }
        if (animEvents != null) animEvents.CloseHitbox();
        AttackEnded?.Invoke(action, hit);
        PlayClip("Idle", 0.15f);
    }

    // Lặn 2 giây (60 khung) rồi nằm dưới đất thêm tối đa 1 giây.
    private IEnumerator Dive()
    {
        Enter(RetState.Diving);
        PlayClip("Dive", 0.1f);
        SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 0.9f, 0.6f);
        yield return Wait(60f / Fps);
        underground = true;
        Enter(RetState.Burrowed);
        Bury();
        yield return Wait(Random.Range(0f, Mathf.Max(0f, burrowMax - 60f / Fps)));
    }

    // ------------------------------------------------------------ sát thương
    private bool Hurt(float damage, string attackId)
    {
        if (Mathf.Abs(PlayerPosition.y - transform.position.y) > 2f) return false;
        if (!player.TryTakeDamage(new DamageInfo(gameObject, damage, DamageTeam.Enemy) { AttackId = attackId })) return false;
        HitPlayer?.Invoke();
        return true;
    }

    private bool TryHitCapsule(Vector3 from, Vector3 to, string attackId)
    {
        int count = Physics.OverlapCapsuleNonAlloc(from, to, chargeRadius, hits, playerMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            PlayerVitals target = hits[i].GetComponentInParent<PlayerVitals>();
            if (target != null && target == player) return Hurt(chargeDamage, attackId);
        }
        return false;
    }

    // ------------------------------------------------------------ đặt thân
    private Vector3 InsideHole(int hole)
    {
        Vector3 p = holes[hole].position - holes[hole].forward * holeDepth;
        p.y = floorY;
        return p;
    }

    private void PlaceOnLane(Vector3 p, Vector3 forward, bool fresh)
    {
        p.y = GroundAt(p);
        transform.SetPositionAndRotation(p, Quaternion.LookRotation(forward));
        if (spine == null) return;
        if (fresh) { spine.SeedStraight(p, forward); spine.Follow(1f, 0f); }
        else spine.MoveHead(p);
    }

    // Nền đá thật (bậc điện thờ cao hơn sân); bỏ qua ô đất đang nâng.
    private float GroundAt(Vector3 p)
    {
        int count = Physics.RaycastNonAlloc(new Vector3(p.x, floorY + 1.9f, p.z), Vector3.down, groundHits, 2.2f, 1 << 3, QueryTriggerInteraction.Ignore);
        float best = floorY;
        for (int i = 0; i < count; i++)
            if (groundHits[i].point.y > best && groundHits[i].collider.GetComponentInParent<EarthTile>() == null) best = groundHits[i].point.y;
        return best;
    }

    private void Enter(RetState next)
    {
        State = next;
        StateChanged?.Invoke(next);
    }

    private void Settle(int hole)
    {
        if (holeLights[hole] != null) holeLights[hole].intensity = lightBase[hole];
        if (holeDust[hole] != null) holeDust[hole].Stop();
    }

    private void MarkLane(int hole, bool on) { if (laneMarks[hole] != null) laneMarks[hole].SetActive(on); }
    private void SetHeadColliders(bool on) { if (headColliders != null) foreach (Collider c in headColliders) c.enabled = on; }

    // Ẩn mọi phần và đưa gốc xuống dưới sàn để khóa mục tiêu không bám vào.
    private void Bury()
    {
        Show(false);
        SetHeadColliders(false);
        Vector3 p = current >= 0 ? InsideHole(current) : center;
        transform.position = new Vector3(p.x, floorY - 3f, p.z);
    }

    // ------------------------------------------------------------ hình, tiếng (cảnh huấn luyện không có)
    private void Show(bool on)
    {
        if (spine != null) spine.SetVisible(on);
        if (animEvents != null) animEvents.CloseHitbox();
        if (!on && vfx != null) vfx.StopLoops();
    }

    private void PlayClip(string state, float fade)
    {
        if (animator == null) return;
        if (fade > 0f) animator.CrossFadeInFixedTime(state, fade, 0, 0f); else animator.Play(state, 0, 0f);
    }

    private void OnCue(string id)
    {
        switch (id)
        {
            case "SlamRear": Loop("MouthGlow", true); SoundscapeRuntime.Play(SoundCue.Dive, transform.position, 0.8f, 0.5f); break;
            case "SlamImpact":
                Loop("MouthGlow", false);
                Shot("Slam", Grounded(SlamPoint), transform.rotation);
                SoundscapeRuntime.Play(SoundCue.Slam, SlamPoint, 1f, 0.7f);
                Shake(1f, 0.45f);
                break;
            case "SweepGo":
                Shot("Sweep", transform.position + Vector3.up * 0.7f, transform.rotation);
                SoundscapeRuntime.Play(SoundCue.Gust, transform.position, 1f, 0.6f);
                Shake(0.5f, 0.35f);
                break;
            case "Dig": Shot("Dig", Grounded(transform.position + transform.forward * 2.5f), transform.rotation); Shake(0.5f, 0.6f); break;
            case "DeathFall": Shot("Dig", Grounded(transform.position + transform.forward * 0.6f), transform.rotation); Shake(0.8f, 0.4f); break;
        }
    }

    private Vector3 Grounded(Vector3 p) { p.y = GroundAt(p) + 0.03f; return p; }
    private void Loop(string id, bool on) { if (vfx != null) vfx.SetLoop(id, on); }
    private void Shot(string id, Vector3 at, Quaternion rotation) { if (vfx != null) vfx.Play(id, at, rotation); }
    private void Glow(Color c) { if (vfx != null) vfx.SetGlow(c); }
    private void Shake(float strength, float time) { if (!brain.Headless) CameraRumble.Shake(strength, time); }

    protected override float DeathTime => 2.8f;

    protected override void OnDefeated()
    {
        if (current >= 0) { Settle(current); MarkLane(current, false); }
        SetHeadColliders(false);
        IsWeakened = false;
        if (vfx != null) vfx.StopLoops();
        Glow(new Color(0.06f, 0.05f, 0.05f));
        PlayClip("Death", 0.08f);
        Enter(RetState.Dead);
        Shake(1f, 0.8f);
    }

    protected override void OnReset()
    {
        EndStuck();
        for (int i = 0; i < holes.Length; i++) { Settle(i); MarkLane(i, false); }
        current = -1;
        attackCount = movesInRow = fieldAttacks = sinceSlam = sinceSweep = 0;
        slamReady = sweepReady = diveReady = 0f;
        underground = true;
        choosing = false;
        if (focus != null) focus.ResetProgress();
        brain.ResetBrain();
        Bury();
        Enter(RetState.Waiting);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (animEvents != null) animEvents.Fired += OnCue;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (animEvents != null) animEvents.Fired -= OnCue;
        if (!ready) return;
        for (int i = 0; i < holes.Length; i++)
        {
            if (holeLights[i] != null) holeLights[i].intensity = lightBase[i];
            MarkLane(i, false);
        }
    }
}
