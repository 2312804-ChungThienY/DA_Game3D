using System;
using System.Collections;
using UnityEngine;

// Trùm Chim Lạc nhiễm Hắc Sương (C2 mục 3; hồ sơ ML-Agents Boss Màn 2). Đậu luân phiên trên 3 cột; An lên Cột Gió
// chiếu đèn 1,5 s thì chim rơi và choáng 4 s; quạt gió cắt nhịp soi đèn, lao bổ nhào rồi phục 1,5 s trên sàn.
// ≤ 100 máu: nổi giận một lần, đậu ngắn hơn và lao 2 lần.
// Mạng PPO hoặc FSM dự phòng chỉ được hỏi lúc đang đậu hoặc vừa phục xong: bay cột 0/1/2, quạt gió, lao.
public class BossChimLac : BossBase, IBossRules
{
    public enum ChimState { Waiting, Perched, Gust, DiveTelegraph, Dive, Landed, Stunned, FlyToPerch, Dead, WingSlash, Takeoff, FocusCrash, StunRecovery, Enrage }

    public const int GustAction = 3, DiveAction = 4;

    [SerializeField] private BossHybridBrain brain;
    [SerializeField] private Transform[] perchTops = new Transform[3];
    [SerializeField] private Transform arenaCenter;
    [SerializeField] private float floorY = 18f;
    [SerializeField] private ChimLacFocusReceiver focus;
    [SerializeField] private Transform diveTelegraph;
    [SerializeField] private GameObject gustTelegraph;
    [SerializeField] private Transform diveLandingMarker;
    [SerializeField] private LayerMask playerMask = 1 << 6;

    [Header("Nhịp trận")]
    [Tooltip("Thời gian đậu tối thiểu trước khi được chọn chiêu: cửa sổ để An soi đèn.")]
    [SerializeField] private float perchTime = 2.2f;
    [SerializeField] private float perchTimeEnraged = 1.7f;
    [SerializeField] private float stayTime = 0.8f;
    [SerializeField] private float enrageHealth = 100f;
    [SerializeField] private float flySpeed = 8f;
    [SerializeField] private float takeoffTime = 19f / 30f;
    [SerializeField] private float enrageTime = 36f / 30f;

    [Header("Quạt gió (36 khung: lấy đà 14, quạt 14, thu cánh 8)")]
    [SerializeField] private float gustTelegraphTime = 14f / 30f;
    [SerializeField] private float gustTime = 14f / 30f;
    [SerializeField] private float gustRecovery = 8f / 30f;
    [SerializeField] private float gustPush = 4f;
    [SerializeField] private float gustCooldown = 7f;

    [Header("Lao bổ nhào")]
    [SerializeField] private float diveTelegraphTime = 20f / 30f;
    [SerializeField] private float diveTime = 10f / 30f;
    [SerializeField] private float diveDamage = 22f;
    [SerializeField] private float diveRadius = 1.3f;
    [Tooltip("Phần đầu thế lấy đà còn chỉnh hướng theo An; sau đó khóa điểm rơi để né được.")]
    [SerializeField, Range(0f, 1f)] private float diveTrack = 0.7f;
    [SerializeField] private float diveCooldown = 3f;
    [SerializeField] private float landedTime = 45f / 30f;

    [Header("Choáng vì đèn")]
    [SerializeField] private float crashTime = 18f / 30f;
    [SerializeField] private float stunTime = 4f;
    [SerializeField] private float stunDamageCap = 60f;
    [SerializeField] private float stunRecoveryTime = 36f / 30f;

    [Header("Chém cánh (H30; để trống Wind Crescent thì không dùng)")]
    [SerializeField] private EnemyProjectile windCrescent;
    [SerializeField] private float slashWindup = 19f / 30f;
    [SerializeField] private float slashRecovery = 29f / 30f;
    [SerializeField] private float slashSpeed = 13f;
    [SerializeField] private float slashDamage = 18f;
    [Tooltip("An dưới đất ở xa hơn khoảng này thì quạt gió thành chém cánh phóng lưỡi gió.")]
    [SerializeField] private float slashDistance = 5.5f;

    private readonly Collider[] hits = new Collider[4];
    private int slashCount, perchIndex, diveCount, flights, stays;
    private float gustReady, diveReady, flyEnds;
    private bool enragedOnce, grounded;
    private BossChoice choice;

    public ChimState State { get; private set; } = ChimState.Waiting;
    public int PerchIndex => perchIndex;
    public bool Enraged => health.Current <= enrageHealth;
    public bool GustIsActive { get; private set; }
    public BossHybridBrain Brain => brain;
    public PlayerVitals Target => player;
    public float HealthRatio => health != null ? health.Current / health.Max : 1f;
    public float FocusRatio => focus != null ? focus.Ratio : 0f;
    public float FlyRemaining => State == ChimState.FlyToPerch ? Mathf.Max(0f, flyEnds - Time.time) : 0f;
    public bool Grounded => grounded;
    // Hai thời gian hồi gói trong một số: 0 cả hai sẵn, 1/3 chờ quạt, 2/3 chờ lao, 1 chờ cả hai.
    public float CooldownCode => ((Time.time < gustReady ? 1f : 0f) + (Time.time < diveReady || DiveTired ? 2f : 0f)) / 3f;
    public ChimLacFocusReceiver Focus => focus;
    public Vector3 PerchPosition(int i) => perchTops[i] != null ? perchTops[i].position : transform.position;
    public float FloorY => floorY;

    // Nghe bởi sân huấn luyện và phép thử.
    public event Action<int, bool> Chosen;                 // hành động, có phải đứng yên tại cột
    public event Action<bool> DiveResolved;
    public event Action<float> GustHit;                    // số giây An đã soi khi bị gió cắt (0 nếu không soi)
    public event Action CrescentLaunched, FocusStunned;
    public event Action<ChimState> StateChanged;

    protected override void Awake()
    {
        base.Awake();
        if (brain == null) brain = GetComponentInChildren<BossHybridBrain>(true);
        if (brain == null || perchTops == null || perchTops.Length != 3 || Array.Exists(perchTops, p => p == null) || arenaCenter == null || focus == null)
        {
            Debug.LogError($"{name}: BossChimLac thiếu bộ não, 3 cột đậu, tâm đấu trường hoặc Focus.", this);
            enabled = false;
            return;
        }
        brain.Bind(this);
        HideMarks();
        StunDamageMultiplier = 1.5f; // Choáng được tính như đang bị làm yếu.
    }

    private void Set(ChimState next)
    {
        State = next;
        StateChanged?.Invoke(next);
    }

    // ------------------------------------------------------------ luật chọn chiêu
    public int ActionCount => 5;
    public int PointCount => 1;
    public bool CanPoint(int point) => point == 0;

    public bool CanAction(int action)
    {
        if (action < 0 || action >= ActionCount) return false;
        if (action >= GustAction) return CanAttack(action);
        // Trên sàn: chỉ được bay lên, cột nào cũng được nên luôn có lựa chọn hợp lệ.
        if (grounded) return true;
        bool canStrike = CanAttack(GustAction) || CanAttack(DiveAction);
        if (action == perchIndex) return !canStrike || stays < 2 && !brain.MustStrikeSoon;
        return !canStrike || flights < 2 && !brain.MustStrikeSoon;
    }

    private bool CanAttack(int action) => !grounded && (action == GustAction ? Time.time >= gustReady : Time.time >= diveReady && !DiveTired);

    // Luật nhịp trận: không lao quá hai lần liền khi đòn gió đã sẵn, để trùm không chỉ lặp một chiêu.
    private const int MaxDivesInRow = 2;
    private int divesInRow;
    private bool DiveTired => divesInRow >= MaxDivesInRow && Time.time >= gustReady;

    // ------------------------------------------------------------ vòng đời
    protected override IEnumerator RunAI()
    {
        brain.ResetBrain();
        perchIndex = NearestPerch();
        gustReady = diveReady = 0f;
        flights = stays = divesInRow = 0;
        enragedOnce = grounded = false;
        Set(ChimState.Takeoff);
        FaceTowards(PlayerPosition - transform.position);
        yield return Wait(takeoffTime);
        if ((transform.position - PerchPoint(perchIndex)).sqrMagnitude > 0.25f) yield return Fly(perchIndex);

        while (true)
        {
            if (Enraged && !enragedOnce)
            {
                enragedOnce = true;
                Set(ChimState.Enrage);
                SoundscapeRuntime.Play(SoundCue.Bird, transform.position, 1f, 0.7f);
                yield return Hold(enrageTime);
            }

            // Đậu: cửa sổ để An soi đèn từ Cột Gió.
            Set(ChimState.Perched);
            if (stays == 0) focus.ResetProgress();
            yield return Perch(stays > 0 ? stayTime : Enraged ? perchTimeEnraged : perchTime);
            if (focus.StunTriggered) { yield return Stun(); continue; }

            yield return Think();
            if (focus.StunTriggered) { yield return Stun(); continue; }
            int action = choice.Action;
            if (action == DiveAction)
            {
                flights = stays = 0;
                divesInRow++;
                yield return Dive();
                continue;
            }
            if (action == GustAction)
            {
                flights = stays = divesInRow = 0;
                gustReady = Time.time + gustCooldown;
                brain.NotifyAttack();
                if (!Foe.OnWindColumn && windCrescent != null && FlatDistance() > slashDistance) yield return WingSlash();
                else yield return Gust();
                if (focus.StunTriggered) yield return Stun();
                continue;
            }
            if (action == perchIndex) { stays++; continue; }
            flights++;
            stays = 0;
            yield return Fly(action);
        }
    }

    // Hỏi bộ não; trong game câu trả lời có ngay trong frame.
    private IEnumerator Think()
    {
        while (!CanAct) yield return null;
        brain.Ask();
        while (!brain.Ready) { brain.Tick(Time.deltaTime, false); yield return null; }
        choice = brain.Take();
        if (!CanAction(choice.Action)) choice = new BossChoice(grounded ? NextPerch() : CanAttack(DiveAction) ? DiveAction : NextPerch());
        Chosen?.Invoke(choice.Action, !grounded && choice.Action == perchIndex);
    }

    private IEnumerator Perch(float seconds)
    {
        float t = 0f;
        while ((t < seconds || !CanAct) && !focus.StunTriggered)
        {
            if (CanAct)
            {
                FaceTowards(PlayerPosition - transform.position);
                t += Time.deltaTime;
                brain.Tick(Time.deltaTime, false);
            }
            yield return null;
        }
    }

    private IEnumerator Hold(float seconds)
    {
        float t = 0f;
        while (t < seconds || !CanAct)
        {
            if (CanAct) { t += Time.deltaTime; brain.Tick(Time.deltaTime, true); }
            yield return null;
        }
    }

    // Một nhịp quạt: cắt tia đèn của An trong Cột Gió; An dưới đất thì bị đẩy ra xa.
    private IEnumerator Gust()
    {
        Set(ChimState.Gust);
        GustIsActive = false;
        if (gustTelegraph != null) gustTelegraph.SetActive(true);
        float t = 0f;
        while ((t < gustTelegraphTime || !CanAct) && !focus.StunTriggered)
        {
            if (CanAct) { t += Time.deltaTime; FaceTowards(PlayerPosition - transform.position); }
            yield return null;
        }
        if (gustTelegraph != null) gustTelegraph.SetActive(false);
        // An soi xong ngay trong lúc chim lấy đà: An thắng nhịp này.
        if (focus.StunTriggered) yield break;

        GustIsActive = true;
        GustHit?.Invoke(Foe.OnWindColumn ? focus.Seconds : 0f);
        focus.ResetProgress();
        GetComponent<AttackVisualEffects>()?.PlayPrimary(transform.position + transform.forward * 2f, transform.rotation);
        SoundscapeRuntime.Play(SoundCue.Gust, transform.position + transform.forward * 2f);
        t = 0f;
        while (t < gustTime || !CanAct)
        {
            if (CanAct)
            {
                t += Time.deltaTime;
                Vector3 away = PlayerPosition - transform.position;
                away.y = 0f;
                if (away.sqrMagnitude > 0.01f) Foe.Push(away.normalized * (Foe.OnWindColumn ? gustPush * 0.25f : gustPush));
            }
            yield return null;
        }
        GustIsActive = false;
        yield return Wait(gustRecovery);
    }

    // Vung hai cánh, phóng một lưỡi gió lưỡi liềm ở F19. An né bằng bước ngang hoặc lăn.
    private IEnumerator WingSlash()
    {
        Set(ChimState.WingSlash);
        FaceTowards(PlayerPosition - transform.position);
        yield return Wait(slashWindup);
        Vector3 from = transform.position + Vector3.up * 1.5f + transform.forward * 1.2f;
        Vector3 to = PlayerPosition + Vector3.up;
        EnemyProjectile wind = Instantiate(windCrescent, from, Quaternion.LookRotation(to - from));
        wind.gameObject.SetActive(true);
        wind.Launch(to - from, slashSpeed, slashDamage, gameObject, $"chimlac_slash_{++slashCount}");
        CrescentLaunched?.Invoke();
        SoundscapeRuntime.Play(SoundCue.Gust, from, .9f, 1.2f);
        yield return Wait(slashRecovery);
    }

    private IEnumerator Dive()
    {
        brain.NotifyAttack();
        bool hit = false;
        yield return DiveAt(h => hit |= h);
        if (Enraged)
        {
            // Lấy lại độ cao để cú lao thứ hai vẫn có thế báo rõ ràng.
            yield return Fly(perchIndex);
            yield return DiveAt(h => hit |= h);
        }
        DiveResolved?.Invoke(hit);
        grounded = true;
        Set(ChimState.Landed);
        yield return Recoil();
        yield return Wait(landedTime - RecoilTime);
        diveReady = Time.time + diveCooldown;
        yield return Think();
        grounded = false;
        yield return Fly(choice.Action);
    }

    // Cú lao kết thúc đúng chỗ An đứng: bật lùi ra để thân chim không đè lên An, vẫn trong tầm dao.
    private const float RecoilTime = 0.2f, RecoilGap = 2.3f;

    private IEnumerator Recoil()
    {
        Vector3 from = transform.position, away = from - PlayerPosition;
        away.y = 0f;
        float push = Mathf.Max(0f, RecoilGap - away.magnitude);
        Vector3 direction = away.sqrMagnitude > 0.01f ? away.normalized : -transform.forward;
        if (push > 0f && Physics.SphereCast(from + Vector3.up * 1.4f, .9f, direction, out RaycastHit wall, push, 1 << 3, QueryTriggerInteraction.Ignore)) push = Mathf.Max(0f, wall.distance - 0.05f);
        float t = 0f;
        while (t < RecoilTime || !CanAct)
        {
            if (CanAct)
            {
                t += Time.deltaTime;
                transform.position = from + direction * (push * Mathf.SmoothStep(0f, 1f, t / RecoilTime));
                FaceTowards(-direction);
            }
            yield return null;
        }
    }

    private IEnumerator DiveAt(Action<bool> report)
    {
        Set(ChimState.DiveTelegraph);
        Vector3 start = transform.position, target = PlayerPosition;
        target.y = floorY;
        if (diveLandingMarker) diveLandingMarker.gameObject.SetActive(true);
        float aim = 0f;
        while (aim < diveTelegraphTime || !CanAct)
        {
            if (CanAct)
            {
                aim += Time.deltaTime;
                if (aim <= diveTelegraphTime * diveTrack) { target = PlayerPosition; target.y = floorY; }
                FaceTowards(target - start);
                ShowDiveLine(start, target);
                if (diveLandingMarker) diveLandingMarker.position = target + Vector3.up * .04f;
            }
            yield return null;
        }
        if (diveTelegraph) diveTelegraph.gameObject.SetActive(false);

        Set(ChimState.Dive);
        SoundscapeRuntime.Play(SoundCue.Dive, transform.position);
        GetComponent<AttackVisualEffects>()?.PlaySecondary(transform.position + transform.forward, transform.rotation);
        diveCount++;
        string attackId = $"chimlac_dive_{diveCount}";
        bool touched = false, hit = false;
        float t = 0f;
        Vector3 previous = start;
        while (t < diveTime || !CanAct)
        {
            if (CanAct)
            {
                t += Time.deltaTime;
                Vector3 next = Vector3.Lerp(start, target, Mathf.Clamp01(t / diveTime)), step = next - previous;
                if (step.sqrMagnitude > .000001f && DiveBlocked(previous, step))
                {
                    Vector3 safe = previous;
                    if (Physics.Raycast(previous + Vector3.up * .2f, Vector3.down, out RaycastHit floor, 20f, 1 << 3, QueryTriggerInteraction.Ignore)) safe.y = floor.point.y;
                    transform.position = safe;
                    break;
                }
                FaceTowards(step);
                transform.position = next;
                if (!touched) touched = TryHit(previous, next, attackId, out hit);
                previous = next;
            }
            yield return null;
        }
        report(hit);
        GetComponent<AttackVisualEffects>()?.PlaySecondary(transform.position + Vector3.up * 0.1f, Quaternion.identity);
        SoundscapeRuntime.Play(SoundCue.Slam, transform.position, .70f);
        if (diveLandingMarker) diveLandingMarker.gameObject.SetActive(false);
    }

    private IEnumerator Stun()
    {
        FocusStunned?.Invoke();
        flights = stays = 0;
        focus.ResetProgress();
        Vector3 perch = transform.position, toCenter = arenaCenter.position - perch;
        toCenter.y = 0f;
        Vector3 ground = perch + toCenter.normalized * 1.9f;
        ground.y = floorY;

        // Rơi khỏi cột; đồng hồ choáng chỉ chạy từ lúc chạm đất.
        Set(ChimState.FocusCrash);
        Invulnerable = true;
        SoundscapeRuntime.Play(SoundCue.Stunned, transform.position);
        float t = 0f;
        while (t < crashTime || !CanAct)
        {
            if (CanAct) t += Time.deltaTime;
            float k = Mathf.Clamp01(t / crashTime);
            transform.position = new Vector3(Mathf.Lerp(perch.x, ground.x, k), Mathf.Lerp(perch.y, ground.y, k * k), Mathf.Lerp(perch.z, ground.z, k));
            yield return null;
        }
        Invulnerable = false;

        Set(ChimState.Stunned);
        grounded = true;
        SoundscapeRuntime.Play(SoundCue.Slam, transform.position, .6f, .9f);
        BeginStunWindow(stunTime, stunDamageCap);
        yield return Hold(stunTime);

        Set(ChimState.StunRecovery);
        Invulnerable = true;
        yield return Hold(stunRecoveryTime);
        yield return Think();
        grounded = false;
        yield return Fly(choice.Action);
    }

    // Bay bất tử tới cột với vận tốc cố định; đường bay vòng ra ngoài để không xuyên qua Cột Gió.
    private IEnumerator Fly(int perch)
    {
        perchIndex = perch;
        Invulnerable = true;
        Vector3 from = transform.position, to = PerchPoint(perch), middle = arenaCenter.position;
        middle.y = 0f;
        Vector3 a = from - middle, b = to - middle;
        a.y = b.y = 0f;
        Vector3 bend = (a.normalized + b.normalized) * 0.5f;
        bend = (bend.sqrMagnitude < 0.01f ? Vector3.Cross(Vector3.up, b.normalized) : bend.normalized) * 8f;
        Vector3 via = middle + bend + Vector3.up * (Mathf.Max(from.y, to.y) + 1.8f);
        if ((b - a).sqrMagnitude < 1f) via = (from + to) * 0.5f + Vector3.up * 0.8f;
        float length = 0f;
        Vector3 last = from;
        for (int i = 1; i <= 12; i++) { Vector3 p = Curve(from, via, to, i / 12f); length += (p - last).magnitude; last = p; }
        float duration = Mathf.Max(0.7f, length / flySpeed);
        flyEnds = Time.time + duration;
        Set(ChimState.FlyToPerch);
        SoundscapeRuntime.Play(SoundCue.Wingbeat, transform.position, .85f);
        float t = 0f;
        while (t < duration || !CanAct)
        {
            if (CanAct) { t += Time.deltaTime; brain.Tick(Time.deltaTime, true); } else flyEnds += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            Vector3 p = Curve(from, via, to, k * k * (3f - 2f * k));
            FaceTowards(k < 0.85f ? p - transform.position : PlayerPosition - transform.position);
            transform.position = p;
            yield return null;
        }
        transform.position = to;
        Invulnerable = false;
    }

    private static Vector3 Curve(Vector3 a, Vector3 via, Vector3 b, float k) => Vector3.Lerp(Vector3.Lerp(a, via, k), Vector3.Lerp(via, b, k), k);

    // Trả về true khi đã chạm An (kể cả lúc An bất tử do lộn); hit chỉ đúng khi An mất máu.
    private readonly RaycastHit[] obstacles = new RaycastHit[8];

    // Vách và tượng chặn cú lao; cột chim vừa rời thì không, vì thân chim luôn quệt đầu cột ở khung đầu.
    private bool DiveBlocked(Vector3 from, Vector3 step)
    {
        Vector3 top = perchTops[perchIndex].position;
        int count = Physics.SphereCastNonAlloc(from + Vector3.up * 1.4f, .9f, step.normalized, obstacles, step.magnitude, 1 << 3, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Bounds box = obstacles[i].collider.bounds;
            bool ownColumn = box.max.y <= top.y + .4f && Mathf.Abs(box.center.x - top.x) < .6f && Mathf.Abs(box.center.z - top.z) < .6f;
            if (!ownColumn) return true;
        }
        return false;
    }

    private bool TryHit(Vector3 from, Vector3 to, string attackId, out bool hit)
    {
        hit = false;
        from += Vector3.up;
        to += Vector3.up;
        int count = Physics.OverlapCapsuleNonAlloc(from, to, diveRadius, hits, playerMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            PlayerVitals target = hits[i].GetComponentInParent<PlayerVitals>();
            if (target == null || target != player) continue;
            if (Physics.Linecast(from, target.transform.position + Vector3.up, 1 << 3, QueryTriggerInteraction.Ignore)) continue;
            hit = target.TryTakeDamage(new DamageInfo(gameObject, diveDamage, DamageTeam.Enemy) { AttackId = attackId });
            return true;
        }
        return false;
    }

    private void ShowDiveLine(Vector3 from, Vector3 to)
    {
        if (!diveTelegraph) return;
        Vector3 d = to - from;
        if (d.sqrMagnitude < .0001f) { diveTelegraph.gameObject.SetActive(false); return; }
        diveTelegraph.position = from + d * 0.5f;
        diveTelegraph.rotation = Quaternion.LookRotation(d);
        diveTelegraph.localScale = new Vector3(2f, 0.05f, d.magnitude);
        diveTelegraph.gameObject.SetActive(true);
    }

    private Vector3 PerchPoint(int index) => perchTops[index].position + Vector3.up * 0.05f;

    private float FlatDistance()
    {
        Vector3 d = PlayerPosition - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    private int NearestPerch()
    {
        int best = 0;
        for (int i = 1; i < perchTops.Length; i++)
            if ((perchTops[i].position - transform.position).sqrMagnitude < (perchTops[best].position - transform.position).sqrMagnitude) best = i;
        return best;
    }

    private int NextPerch() => (perchIndex + UnityEngine.Random.Range(1, perchTops.Length)) % perchTops.Length;

    private void FaceTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), 540f * Time.deltaTime);
    }

    private void HideMarks()
    {
        if (diveTelegraph) diveTelegraph.gameObject.SetActive(false);
        if (gustTelegraph) gustTelegraph.SetActive(false);
        if (diveLandingMarker) diveLandingMarker.gameObject.SetActive(false);
        GustIsActive = false;
    }

    protected override void OnDefeated()
    {
        Set(ChimState.Dead);
        HideMarks();
    }

    protected override void OnReset()
    {
        State = ChimState.Waiting;
        perchIndex = diveCount = flights = stays = divesInRow = 0;
        grounded = enragedOnce = false;
        if (focus != null) focus.ResetProgress();
        if (brain != null) brain.ResetBrain();
        HideMarks();
    }

    protected override void OnDisable()
    {
        HideMarks();
        if (focus) focus.ResetProgress();
        base.OnDisable();
    }
}
