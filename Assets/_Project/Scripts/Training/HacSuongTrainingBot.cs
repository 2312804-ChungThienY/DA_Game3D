using UnityEngine;

// Bot đóng vai An trong sân huấn luyện Hắc Sương Vương: lên cột gió tránh sóng, nâng khối chắn tia, chạy khỏi vũng tà khí,
// rọi Đèn Sen 1,5 giây làm choáng rồi chém. Có độ trễ và sai sót, tay nghề đổi theo từng lượt.
[RequireComponent(typeof(PlayerVitals))]
public class HacSuongTrainingBot : MonoBehaviour, IBossFoe
{
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private HacSuongFocusReceiver focus;
    [SerializeField] private Transform center;
    [SerializeField] private Transform[] columns;
    [SerializeField] private Collider block;

    private const float Limit = 12f, DodgeTime = 0.45f, DodgeLength = 3.6f;
    private PlayerVitals vitals;
    private EnemyHealth bossHealth;
    private Vector3 wander, dodgeDirection;
    private float skill, react, seenAt, dodgeStart = -9f, dodgeAt, nextSlash, slashShown = -9f, wanderUntil, nextFocus, focusUntil, energy, rise, blockUntil;
    private bool answer, useColumn, useBlock, dodged;

    public PlayerVitals Vitals => vitals;
    public Vector3 LookDirection => transform.forward;
    public bool Slashing => Time.time - slashShown < 0.45f;
    public bool Focusing { get; private set; }
    public bool Healing => false;
    public bool Dodging => Time.time - dodgeStart < DodgeTime;
    public bool OnWindColumn { get; private set; }
    public bool Hovering => rise > 2f;
    public void Push(Vector3 horizontalVelocity) => Step(horizontalVelocity * 0.1f, 1f);

    private void Awake()
    {
        vitals = GetComponent<PlayerVitals>();
        bossHealth = boss.GetComponent<EnemyHealth>();
        boss.StateChanged += OnState;
    }

    public void ResetBot()
    {
        skill = Random.Range(0.4f, 0.95f);
        vitals.RestoreFull();
        energy = 100f;
        rise = 0f;
        blockUntil = 0f;
        dodgeStart = -9f;
        nextFocus = Time.time + Random.Range(3f, 7f);
        focusUntil = 0f;
        wanderUntil = 0f;
        Vector3 p = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(5f, 10f);
        transform.position = center.position + p;
    }

    private void OnState(BossHacSuongVuong.VuongState s)
    {
        seenAt = Time.time;
        react = Random.Range(0.18f, 0.5f) / Mathf.Lerp(0.8f, 1.2f, skill);
        answer = Random.value < 0.3f + skill * 0.6f;
        dodged = false;
        useColumn = s == BossHacSuongVuong.VuongState.Quake && Random.value < 0.7f;
        useBlock = s == BossHacSuongVuong.VuongState.Beam && Random.value < 0.5f;
        float hit = s == BossHacSuongVuong.VuongState.Quake ? 23f / 30f + 0.4f * Mathf.Clamp01(boss.TargetDistance / BossHacSuongVuong.QuakeRadius) : s == BossHacSuongVuong.VuongState.Beam ? 24f / 30f : 22f / 30f;
        dodgeAt = Time.time + hit - 0.14f + Random.Range(-0.25f, 0.25f) * (1.2f - skill);
    }

    private void Update()
    {
        if (vitals.IsDead || Time.timeScale <= 0f) return;
        float dt = Time.deltaTime, since = Time.time - dodgeStart;
        vitals.IsInvulnerable = since >= 0.10f && since <= 0.30f;
        block.enabled = Time.time < blockUntil;
        Focusing = false;
        OnWindColumn = false;
        foreach (Transform c in columns) if (Flat(c.position - transform.position).magnitude < 1.1f) OnWindColumn = true;
        Vector3 go = Dodging ? dodgeDirection * (DodgeLength / DodgeTime) : Decide() * (Focusing ? 2f : 5f);
        bool up = OnWindColumn && answer && useColumn && boss.State == BossHacSuongVuong.VuongState.Quake;
        rise = Mathf.MoveTowards(rise, up ? 4f : 0f, (up ? 8f : 6f) * dt);
        Step(go, dt);
        energy = Mathf.Clamp(energy + (Focusing ? -14f : 9f) * dt, 0f, 100f);
        if (Focusing) focus.ReceiveFocus(dt);
    }

    private Vector3 Decide()
    {
        BossHacSuongVuong.VuongState s = boss.State;
        Vector3 to = Flat(boss.transform.position - transform.position);
        bool seen = Time.time - seenAt >= react;
        if (s == BossHacSuongVuong.VuongState.Stun)
        {
            if (to.magnitude > 1.9f) return to.normalized;
            Slash();
            return Vector3.zero;
        }
        if (seen && answer)
        {
            if (s == BossHacSuongVuong.VuongState.Quake && useColumn) return Towards(Nearest());
            if (s == BossHacSuongVuong.VuongState.Beam && useBlock && blockUntil < Time.time && Time.time < dodgeAt)
            {
                block.transform.SetPositionAndRotation(transform.position + to.normalized * 1.5f + Vector3.up * 1.1f, Quaternion.LookRotation(to));
                blockUntil = seenAt + 46f / 30f;
            }
            if (Time.time < blockUntil) return Vector3.zero;
            bool strike = s == BossHacSuongVuong.VuongState.Quake || s == BossHacSuongVuong.VuongState.Beam || s == BossHacSuongVuong.VuongState.Storm;
            if (strike && !dodged && Time.time >= dodgeAt)
            {
                dodged = true;
                dodgeStart = Time.time;
                dodgeDirection = Vector3.Cross(Vector3.up, to.normalized) * (Random.value < 0.5f ? -1f : 1f);
                return Vector3.zero;
            }
            if (s == BossHacSuongVuong.VuongState.Storm && to.magnitude < 10.5f) return -to.normalized;
        }
        if (Random.value < 0.97f && CorrosivePool.Covers(transform.position, 0.4f)) return Towards(Escape());
        // Rọi đèn khi có khoảng nghỉ; trúng đòn hay phải né thì bỏ dở.
        if (Time.time < focusUntil) return Shine(to);
        if (Time.time > nextFocus && energy > 25f && to.magnitude < 9.5f && boss.CanBeStunned)
        {
            focusUntil = Time.time + 1.8f;
            nextFocus = Time.time + Random.Range(4f, 9f) / Mathf.Lerp(0.7f, 1.2f, skill);
            return Shine(to);
        }
        if (to.magnitude < 2.2f && Random.value < 0.4f) Slash();
        return Wander(to);
    }

    private Vector3 Shine(Vector3 to)
    {
        Focusing = energy > 0f && to.magnitude < 10f;
        return Vector3.Cross(Vector3.up, to.normalized);
    }

    private void Slash()
    {
        if (Time.time < nextSlash) return;
        nextSlash = Time.time + 0.6f * Random.Range(1f, 1.7f);
        slashShown = Time.time;
        bossHealth.TryTakeDamage(new DamageInfo(gameObject, 20f, DamageTeam.Player));
    }

    private Vector3 Nearest()
    {
        Vector3 best = columns[0].position;
        foreach (Transform c in columns) if (Flat(c.position - transform.position).sqrMagnitude < Flat(best - transform.position).sqrMagnitude) best = c.position;
        return best;
    }

    private Vector3 Escape()
    {
        for (int i = 0; i < 12; i++)
        {
            Vector3 p = Clamp(transform.position + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * 3.4f);
            if (!CorrosivePool.Covers(p, 0.4f)) return p;
        }
        return center.position;
    }

    private Vector3 Wander(Vector3 to)
    {
        if (Time.time > wanderUntil)
        {
            wanderUntil = Time.time + Random.Range(0.8f, 2.4f);
            wander = Clamp(boss.transform.position + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(3f, 9f));
        }
        return Towards(wander);
    }

    private Vector3 Towards(Vector3 p)
    {
        Vector3 d = Flat(p - transform.position);
        return d.magnitude > 0.3f ? d.normalized : Vector3.zero;
    }

    private void Step(Vector3 velocity, float dt)
    {
        Vector3 p = Clamp(transform.position + velocity * dt);
        p.y = center.position.y + rise;
        transform.position = p;
        Vector3 look = Focusing ? Flat(boss.transform.position - p) : velocity;
        if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(Flat(look));
    }

    private Vector3 Clamp(Vector3 p) => center.position + Vector3.ClampMagnitude(Flat(p - center.position), Limit);
    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
}
