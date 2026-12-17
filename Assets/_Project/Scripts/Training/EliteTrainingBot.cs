using UnityEngine;

// Bot đóng vai An trong cảnh huấn luyện 94/95 (Hộ Vệ Đá, Chim Lạc): chạy, lộn né, chém dao, soi đèn, uống thuốc, lên Cột Gió.
// Tốc độ, tầm dao, nón đèn và khung bất tử lấy theo An thật; phản xạ, tay nghề và lối đánh đổi ngẫu nhiên mỗi lượt.
[RequireComponent(typeof(PlayerVitals))]
public class EliteTrainingBot : MonoBehaviour, IBossFoe
{
    [SerializeField] private StoneGuardian guardian;
    [SerializeField] private BossChimLac chim;
    [SerializeField] private Transform center;
    [SerializeField] private Vector2 halfSize = new Vector2(16f, 11f);
    [SerializeField] private float ringRadius = 8.6f;
    [SerializeField] private float columnRadius = 2.5f;
    [SerializeField] private float hoverHeight = 5f;

    private const float Walk = 5f, Sprint = 7.5f, FocusWalk = 2f, DodgeTime = 0.45f, DodgeLength = 3.6f, Slash = 20f, Heal = 35f;
    private PlayerVitals vitals;
    private EnemyHealth bossHealth;
    private Vector3 look = Vector3.forward, dodgeDirection, goal, push;
    private float skill, aggression, lightLove, turnRate, react, hitAt, threatEnd, threatStart, dodgeStart = -9f, nextSlash, slashShown = -9f,
        healShown = -9f, energy, focusUntil = -9f, nextFocus, goalUntil, aimError, aimErrorUntil, fall, circle = 1f, crescentAt = -9f, notice, openSince, pauseUntil, pauseGap;
    private int potions;
    private bool threat, willDodge, willMiss, inColumn;

    // 0: bia tập chạy ngẫu nhiên 5 m/s, không đèn không dao. 1: đủ bài.
    public int Stage { get; set; } = 1;
    public PlayerVitals Vitals => vitals;

    public Vector3 LookDirection => look;
    public bool Slashing => Time.time - slashShown < 0.45f;
    public bool Focusing { get; private set; }
    public bool Healing => Time.time - healShown < 0.8f;
    public bool Dodging => Time.time - dodgeStart < DodgeTime;
    public bool OnWindColumn => inColumn && transform.position.y > center.position.y + 0.5f;
    public bool Hovering => inColumn && transform.position.y >= center.position.y + hoverHeight - 0.35f;
    public void Push(Vector3 horizontalVelocity) => push += horizontalVelocity;

    private Vector3 BossAt => guardian != null ? guardian.transform.position : chim.transform.position;
    private Transform Light => guardian != null ? guardian.Lantern.AimPoint : chim.Focus.AimPoint;

    private void Awake()
    {
        vitals = GetComponent<PlayerVitals>();
        bossHealth = guardian != null ? guardian.GetComponent<EnemyHealth>() : chim.GetComponent<EnemyHealth>();
        if (guardian != null) guardian.AttackBegan += a => Threat(guardian.AttackWindup, a == StoneGuardian.SweepAction ? 0.2f : 0.27f);
        else
        {
            chim.StateChanged += s => { if (s == BossChimLac.ChimState.DiveTelegraph) Threat(20f / 30f + 0.2f, 0.2f); };
            chim.CrescentLaunched += () => { crescentAt = Time.time; Threat(Mathf.Max(0.15f, Flat(BossAt - transform.position).magnitude / 13f), 0.25f); };
        }
    }

    public void ResetBot()
    {
        skill = Random.Range(0.1f, 0.95f);
        notice = Random.Range(0.25f, 0.7f) * Mathf.Lerp(1.2f, 0.7f, skill);
        openSince = float.PositiveInfinity;
        aggression = Random.Range(0.2f, 1f);
        lightLove = Random.Range(0.25f, 1f);
        turnRate = Random.Range(80f, 220f);
        potions = Random.Range(0, 4);
        energy = Random.Range(40f, 100f);
        vitals.RestoreFull();
        vitals.IsInvulnerable = false;
        threat = inColumn = Focusing = false;
        dodgeStart = slashShown = healShown = focusUntil = -9f;
        nextFocus = Time.time + Random.Range(0.5f, 3f);
        goalUntil = fall = 0f;
        push = Vector3.zero;
        Vector3 p = center.position;
        if (guardian != null) p += new Vector3(Random.Range(-halfSize.x, halfSize.x) * 0.7f, 0f, Random.Range(-halfSize.y, halfSize.y) * 0.9f);
        else p += Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(1f, ringRadius - 1f);
        if (Flat(p - BossAt).magnitude < 4f) p = center.position + Vector3.ClampMagnitude(Flat(p - BossAt).normalized * 6f + Flat(BossAt - center.position), ringRadius);
        transform.position = p;
        look = Flat(BossAt - p).normalized;
    }

    private void Threat(float delay, float active)
    {
        threat = true;
        threatStart = Time.time;
        react = Random.Range(0.22f, 0.55f) / Mathf.Lerp(0.8f, 1.2f, skill);
        hitAt = Time.time + delay + Random.Range(-0.2f, 0.2f) * (1.2f - skill);
        threatEnd = Time.time + delay + active + 0.1f;
        float roll = Random.value;
        willMiss = roll > 0.3f + skill * 0.5f;
        willDodge = roll < 0.3f;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (vitals.IsDead || dt <= 0f) return;
        if (threat && Time.time > threatEnd) threat = false;
        float since = Time.time - dodgeStart;
        vitals.IsInvulnerable = since >= 0.10f && since <= 0.30f;
        Focusing = false;
        energy = Mathf.Min(100f, energy + 4f * dt);

        Vector3 go = Vector3.zero;
        float pace = Walk;
        if (Dodging) { go = dodgeDirection; pace = DodgeLength / DodgeTime; }
        else if (Stage == 0) go = Roam(0.5f, 1.5f);
        else if (threat && !willMiss && Time.time - threatStart >= react && !OnWindColumn) go = Avoid(ref pace);
        else go = guardian != null ? FightGuardian(ref pace) : FightChim(ref pace);

        Vector3 to = Flat(BossAt - transform.position);
        if (Time.time > aimErrorUntil) { aimErrorUntil = Time.time + Random.Range(0.4f, 1.2f); aimError = Random.Range(-28f, 28f) * (1.15f - skill); }
        Vector3 want = Stage == 0 ? go : Quaternion.Euler(0f, aimError, 0f) * to;
        if (want.sqrMagnitude > 0.01f) look = Vector3.RotateTowards(look, want.normalized, turnRate * Mathf.Deg2Rad * dt, 0f);
        Step(go, pace, dt);
        if (Focusing) Shine(dt);
    }

    // ------------------------------------------------------------ né
    private Vector3 Avoid(ref float pace)
    {
        Vector3 away = Flat(transform.position - BossAt);
        float distance = away.magnitude;
        bool near = chim != null || distance < 5.3f;
        if (!near) return Vector3.zero;
        Vector3 side = Vector3.Cross(Vector3.up, away.normalized) * circle;
        Vector3 escape = chim != null ? side : (away.normalized * 1.4f + side * 0.6f).normalized;
        if (!Free(escape)) escape = Free(-side) ? -side : -away.normalized;
        if (Time.time >= hitAt - 0.16f && Time.time < hitAt + 0.15f && since(dodgeStart) > 0.7f) { dodgeStart = Time.time; dodgeDirection = escape; return escape; }
        if (willDodge) return side * 0.4f;
        pace = Sprint;
        return escape;
    }

    private static float since(float t) => Time.time - t;

    // ------------------------------------------------------------ đấu Hộ Vệ Đá
    private Vector3 FightGuardian(ref float pace)
    {
        Vector3 to = Flat(BossAt - transform.position);
        float distance = to.magnitude;
        if (Drink(distance > 4.5f)) return -to.normalized * 0.5f;
        StoneGuardian.GuardianState s = guardian.State;
        bool open = s == StoneGuardian.GuardianState.Stunned || s == StoneGuardian.GuardianState.Roar && distance < 3f ||
                    (s == StoneGuardian.GuardianState.Sweep || s == StoneGuardian.GuardianState.Slam) && guardian.StateElapsed > guardian.AttackWindup + 0.28f;
        bool greedy = guardian.Lantern.IsWeakened ? aggression > 0.55f : aggression > 0.9f;
        // Người chơi cần một nhịp để nhận ra trùm đang hở.
        if (!open) openSince = float.PositiveInfinity; else if (float.IsPositiveInfinity(openSince)) openSince = Time.time;
        open &= Time.time - openSince >= notice;
        if (open || greedy)
        {
            focusUntil = -9f;
            if (distance > 2f) { pace = Sprint; return to.normalized; }
            TrySlash();
            return Vector3.Cross(Vector3.up, to.normalized) * 0.2f * circle;
        }
        if (Time.time < focusUntil) { pace = FocusWalk; Focusing = true; return Vector3.Cross(Vector3.up, to.normalized) * circle; }
        if (Time.time > nextFocus && energy > 25f && distance > 3.2f && distance < 9.6f && s == StoneGuardian.GuardianState.Chase)
        {
            nextFocus = Time.time + Random.Range(2f, 7f) / lightLove;
            focusUntil = Time.time + Random.Range(1.2f, 2.2f);
            return Vector3.zero;
        }
        return Roam(0.8f, 2.4f);
    }

    // ------------------------------------------------------------ đấu Chim Lạc
    private Vector3 FightChim(ref float pace)
    {
        Vector3 to = Flat(BossAt - transform.position), mid = Flat(center.position - transform.position);
        float distance = to.magnitude;
        BossChimLac.ChimState s = chim.State;
        bool open = s == BossChimLac.ChimState.Landed || s == BossChimLac.ChimState.Stunned;
        if (!open) openSince = float.PositiveInfinity; else if (float.IsPositiveInfinity(openSince)) openSince = Time.time;
        if (open && Time.time - openSince >= notice * 0.6f)
        {
            inColumn = false;
            if (distance > 2f) { pace = Sprint; return to.normalized; }
            TrySlash();
            return Vector3.zero;
        }
        if (Drink(s == BossChimLac.ChimState.FlyToPerch)) return Vector3.zero;
        // Người chơi thích đèn thì ở lại Cột Gió; người khác chạy vòng dưới đất.
        if (Time.time > goalUntil) { goalUntil = Time.time + Random.Range(5f, 11f); inColumn = Random.value < lightLove; circle = Random.value < 0.5f ? -1f : 1f; }
        // Ngoài cột gió, người chơi hay dừng lại nhìn trùm chứ không chạy vòng liên tục.
        if (Time.time > pauseUntil + pauseGap) { pauseUntil = Time.time + Random.Range(0.4f, 1.6f); pauseGap = Random.Range(0.6f, 2.5f); }
        if (!inColumn && Time.time < pauseUntil) return Vector3.zero;
        if (!inColumn) return Wander(ref pace);
        if (mid.magnitude > columnRadius * 0.5f) { if (transform.position.y < center.position.y + 0.3f) { return mid.normalized; } return mid.normalized * 0.4f; }
        if (Hovering && energy > 5f && (s == BossChimLac.ChimState.Perched || s == BossChimLac.ChimState.Gust)) Focusing = true;
        return Vector3.zero;
    }

    private Vector3 Wander(ref float pace)
    {
        Vector3 local = Flat(transform.position - center.position), outward = local.sqrMagnitude > 0.1f ? local.normalized : Vector3.forward;
        return (Vector3.Cross(Vector3.up, outward) * circle + outward * Mathf.Clamp(6f - local.magnitude, -1f, 1f)).normalized;
    }

    // ------------------------------------------------------------ việc chung
    private bool Drink(bool safe)
    {
        if (Healing) return true;
        if (!safe || potions <= 0 || vitals.CurrentHealth > 40f) return false;
        potions--;
        healShown = Time.time;
        vitals.Heal(Heal);
        return true;
    }

    private void TrySlash()
    {
        if (Time.time < nextSlash) return;
        nextSlash = Time.time + 0.6f * Random.Range(1.2f, 2.2f);
        slashShown = Time.time;
        bossHealth.TryTakeDamage(new DamageInfo(gameObject, Slash, DamageTeam.Player));
    }

    private Vector3 Roam(float min, float max)
    {
        if (Time.time > goalUntil || Flat(goal - transform.position).magnitude < 0.5f)
        {
            goalUntil = Time.time + Random.Range(min, max);
            circle = Random.value < 0.5f ? -1f : 1f;
            Vector3 p = center.position + new Vector3(Random.Range(-halfSize.x, halfSize.x), 0f, Random.Range(-halfSize.y, halfSize.y));
            if (Stage > 0) p = BossAt + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Mathf.Lerp(7.5f, 3.4f, aggression * Random.value);
            goal = Clamp(p);
        }
        Vector3 d = Flat(goal - transform.position);
        return d.magnitude > 0.3f ? d.normalized : Vector3.zero;
    }

    // Đèn thật: nón 90°, 10 m, bị trụ đá che thì không soi được.
    private void Shine(float dt)
    {
        energy -= 14f * dt;
        IEnemyLanternTarget target = guardian != null ? (IEnemyLanternTarget)guardian.Lantern : chim.Focus;
        Vector3 from = transform.position + Vector3.up * 1.3f, to = Light.position - from;
        if (energy <= 0f || to.magnitude > 10f || Vector3.Angle(look, Flat(to)) > 45f || !target.CanReceiveFocus) return;
        if (Physics.Linecast(from, Light.position, 1 << 3, QueryTriggerInteraction.Ignore)) return;
        target.ReceiveFocus(dt);
    }

    private bool Free(Vector3 direction) =>
        (Clamp(transform.position + direction * 2f) - transform.position - direction * 2f).sqrMagnitude < 0.01f &&
        !Physics.Raycast(transform.position + Vector3.up, direction, 2f, 1 << 3, QueryTriggerInteraction.Ignore);

    private void Step(Vector3 direction, float pace, float dt)
    {
        Vector3 move = direction * (pace * dt) + push * dt;
        push = Vector3.zero;
        if (move.sqrMagnitude > 1e-6f && Physics.SphereCast(transform.position + Vector3.up, 0.3f, move.normalized, out RaycastHit hit, move.magnitude + 0.05f, 1 << 3, QueryTriggerInteraction.Ignore))
        {
            move = Vector3.ProjectOnPlane(move, hit.normal);
            move.y = 0f;
            if (Physics.SphereCast(transform.position + Vector3.up, 0.3f, move.normalized, out _, move.magnitude + 0.05f, 1 << 3, QueryTriggerInteraction.Ignore)) move = Vector3.zero;
        }
        Vector3 p = Clamp(transform.position + move);
        if (chim != null)
        {
            bool inside = inColumn && Flat(p - center.position).magnitude < columnRadius;
            float y = transform.position.y - center.position.y;
            if (inside) { fall = 0f; y = Mathf.Min(hoverHeight - 0.3f, y + 6f * dt); }
            else { fall += 20f * dt; y = Mathf.Max(0f, y - fall * dt); if (y <= 0f) fall = 0f; }
            p.y = center.position.y + y;
        }
        transform.position = p;
        if (direction.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(Flat(direction));
    }

    private Vector3 Clamp(Vector3 p)
    {
        Vector3 d = Flat(p - center.position);
        d = guardian != null ? new Vector3(Mathf.Clamp(d.x, -halfSize.x, halfSize.x), 0f, Mathf.Clamp(d.z, -halfSize.y, halfSize.y)) : Vector3.ClampMagnitude(d, ringRadius);
        return new Vector3(center.position.x + d.x, p.y, center.position.z + d.z);
    }

    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
}
