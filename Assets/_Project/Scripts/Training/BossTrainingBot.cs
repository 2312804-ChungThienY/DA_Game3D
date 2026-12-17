using UnityEngine;

// Bot đóng vai An trong cảnh huấn luyện 92/93: né, gọi khối đất hoặc rút nước, chém đầu trùm khi nó hở.
// Cố ý có độ trễ phản xạ và sai sót như người chơi; tay nghề đổi theo từng lượt để mạng không học mẹo của một kiểu chơi.
[RequireComponent(typeof(PlayerVitals))]
public class BossTrainingBot : MonoBehaviour
{
    private enum Threat { None, Circle, Lane, Beam }
    private enum Answer { Flee, Dodge, Miss }

    [SerializeField] private BossRetDa retDa;
    [SerializeField] private BossThuongLuong thuongLuong;
    [SerializeField] private TrainingTide tide;
    [SerializeField] private Transform center;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float slashDamage = 20f;
    [SerializeField] private float slashInterval = 0.6f;

    private const float DodgeTime = 0.45f, DodgeLength = 3.6f;
    private PlayerVitals vitals;
    private EnemyHealth bossHealth;
    private Threat threat;
    private Answer answer;
    private Vector3 threatAt, threatDirection, wander, dodgeDirection;
    private float threatRadius, threatStart, threatEnd, hitAt, react, dodgeStart = -9f, nextSlash, wanderUntil, skill, blockAt, tideAt, ringTurn = 1f;
    private int blockHole = -1;
    private bool onRing = true;

    public PlayerVitals Vitals => vitals;
    private bool Dodging => Time.time - dodgeStart < DodgeTime;
    private Vector3 Middle => center.position;

    private void Awake()
    {
        vitals = GetComponent<PlayerVitals>();
        bossHealth = retDa != null ? retDa.GetComponent<EnemyHealth>() : thuongLuong.GetComponent<EnemyHealth>();
        if (retDa != null) retDa.StateChanged += OnRetDa; else thuongLuong.StateChanged += OnThuongLuong;
    }

    public void ResetBot()
    {
        skill = Random.Range(0.45f, 0.95f);
        vitals.RestoreFull();
        threat = Threat.None;
        dodgeStart = -9f;
        blockHole = -1;
        onRing = true;
        wanderUntil = 0f;
        tideAt = Time.time + Random.Range(2f, 9f);
        float a = Random.Range(0f, Mathf.PI * 2f);
        Vector3 p = retDa != null ? new Vector3(Random.Range(-6f, 6f), 0f, Random.Range(-6f, 6f)) : new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 8.4f;
        transform.position = Middle + p;
    }

    // ------------------------------------------------------------ nhận biết đòn
    private void OnRetDa(BossRetDa.RetState state)
    {
        switch (state)
        {
            case BossRetDa.RetState.Rumble:
                // Nghe đất: phần lớn lượt chặn đúng hang, đôi khi nhầm hoặc chậm.
                if (Random.value < skill * 0.8f)
                {
                    blockHole = Random.value < 0.9f ? retDa.ActiveHole : Random.Range(0, 4);
                    blockAt = Time.time + Random.Range(0.35f, 1f);
                }
                Lane(retDa.HolePosition(retDa.ActiveHole), retDa.HoleForward(retDa.ActiveHole), 1.75f, (retDa.Enraged ? 0.9f : 1.2f) + 0.6f, 1.5f);
                break;
            case BossRetDa.RetState.Slam: Circle(4.9f, 28f / 30f, 8f / 30f); break;
            case BossRetDa.RetState.Sweep: Circle(4.4f, 18f / 30f, 10f / 30f); break;
            case BossRetDa.RetState.Stuck: threat = Threat.None; break;
        }
    }

    private void OnThuongLuong(BossThuongLuong.LuongState state)
    {
        switch (state)
        {
            case BossThuongLuong.LuongState.SurfaceTelegraph: Lane(thuongLuong.LaneOrigin, thuongLuong.LaneDirection, 1.25f, thuongLuong.Enraged ? 0.8f : 1f, 0.4f); break;
            case BossThuongLuong.LuongState.Bite: Circle(3.4f, 20f / 30f, 10f / 30f); break;
            case BossThuongLuong.LuongState.Cannon: Begin(Threat.Beam, 24f / 30f, 18f / 30f); break;
            case BossThuongLuong.LuongState.Stranded: threat = Threat.None; break;
        }
    }

    private void Circle(float radius, float delay, float active) { threatRadius = radius; Begin(Threat.Circle, delay, active); }
    private void Lane(Vector3 at, Vector3 direction, float half, float delay, float active) { threatAt = at; threatDirection = direction; threatRadius = half; Begin(Threat.Lane, delay, active); }

    private void Begin(Threat kind, float delay, float active)
    {
        threat = kind;
        threatStart = Time.time;
        hitAt = Time.time + delay;
        threatEnd = hitAt + active;
        react = Random.Range(0.18f, 0.5f) / Mathf.Lerp(0.8f, 1.2f, skill);
        float roll = Random.value;
        answer = roll > 0.55f + skill * 0.42f ? Answer.Miss : kind == Threat.Beam || roll < 0.4f ? Answer.Dodge : Answer.Flee;
        // Lăn né canh vào lúc đòn chạm, lệch tay theo tay nghề.
        hitAt += Random.Range(-0.22f, 0.22f) * (1.25f - skill);
    }

    private void Aim()
    {
        // Làn quất và tâm đòn còn bám An tới khi chốt, nên đọc lại mỗi khung.
        if (retDa != null && threat == Threat.Circle) threatAt = retDa.State == BossRetDa.RetState.Slam ? retDa.SlamPoint : retDa.transform.position;
        if (thuongLuong == null) return;
        if (threat == Threat.Lane) { threatAt = thuongLuong.LaneOrigin; threatDirection = thuongLuong.LaneDirection; }
        else if (threat == Threat.Circle) threatAt = thuongLuong.BiteCenter;
    }

    // ------------------------------------------------------------ hành động
    private void Update()
    {
        if (vitals.IsDead || Time.timeScale <= 0f) return;
        if (threat != Threat.None && Time.time > threatEnd) threat = Threat.None;
        Aim();
        float since = Time.time - dodgeStart;
        vitals.IsInvulnerable = since >= 0.10f && since <= 0.30f;
        if (Dodging) { Step(dodgeDirection, DodgeLength / DodgeTime); return; }
        Vector3 go = threat != Threat.None && answer != Answer.Miss && Time.time - threatStart >= react ? Avoid() : Act();
        if (!Dodging) Step(go, speed);
    }

    private Vector3 Avoid()
    {
        Block();
        bool beamNear = threat == Threat.Beam && Time.time >= hitAt - 0.1f && Mathf.Abs(Vector3.SignedAngle(thuongLuong.transform.forward, Flat(transform.position - thuongLuong.transform.position), Vector3.up)) < 12f;
        bool due = threat == Threat.Beam ? beamNear : Danger(transform.position) && Time.time >= hitAt - 0.14f && Time.time < hitAt + 0.3f;
        if (due && Time.time - dodgeStart > 0.75f) { dodgeStart = Time.time; dodgeDirection = Escape(DodgeLength); return Vector3.zero; }
        if (threat == Threat.Beam || answer == Answer.Dodge && Time.time > hitAt - 0.45f) return Wander() * 0.7f;
        return Danger(transform.position) ? Escape(speed * 0.5f) : Vector3.zero;
    }

    private bool Danger(Vector3 p) => Clearance(p) < 0f;

    private float Clearance(Vector3 p)
    {
        Vector3 d = Flat(p - threatAt);
        if (threat == Threat.Circle) return d.magnitude - threatRadius;
        if (threat == Threat.Lane) return Vector3.Dot(d, threatDirection) < -0.6f ? 2f : Mathf.Abs(Vector3.Dot(d, Vector3.Cross(Vector3.up, threatDirection))) - threatRadius;
        return 1f;
    }

    // Hướng ra xa vùng nguy hiểm nhất trong tám hướng, vẫn ở trong sân.
    private Vector3 Escape(float reach)
    {
        Vector3 best = Vector3.zero;
        float top = float.NegativeInfinity;
        for (int i = 0; i < 8; i++)
        {
            Vector3 d = Quaternion.Euler(0f, i * 45f + 10f, 0f) * Vector3.forward, p = Clamp(transform.position + d * reach);
            float score = Clearance(p) + 0.15f * Flat(p - transform.position).magnitude + Random.Range(0f, 0.2f);
            if (score > top) { top = score; best = d; }
        }
        return best;
    }

    private Vector3 Act()
    {
        Block();
        bool open = retDa != null ? retDa.State == BossRetDa.RetState.Stuck : thuongLuong.IsVulnerable;
        if (!open) return thuongLuong != null ? Ring() : Wander();
        onRing = false;
        Vector3 to = Flat((retDa != null ? retDa.HeadPosition : thuongLuong.HeadPosition) - transform.position);
        if (to.magnitude > 1.7f) return to.normalized;
        if (Time.time >= nextSlash)
        {
            nextSlash = Time.time + slashInterval * Random.Range(0.95f, 1.4f);
            bossHealth.TryTakeDamage(new DamageInfo(gameObject, slashDamage, DamageTeam.Player));
        }
        return Vector3.zero;
    }

    private void Block()
    {
        if (blockHole < 0 || Time.time < blockAt) return;
        retDa.Tile(blockHole).Interact(gameObject);
        blockHole = -1;
    }

    private Vector3 Wander()
    {
        if (Time.time > wanderUntil || Flat(wander - transform.position).magnitude < 0.4f)
        {
            wanderUntil = Time.time + Random.Range(0.8f, 2.4f);
            // Người chơi lảng ra xa trùm khoảng 4–7 m, không chạy theo nó.
            Vector3 boss = retDa != null ? retDa.transform.position : thuongLuong.transform.position;
            Vector3 p = boss + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(3.6f, 7f);
            wander = Clamp(new Vector3(p.x, transform.position.y, p.z));
        }
        Vector3 d = Flat(wander - transform.position);
        return d.magnitude > 0.4f ? d.normalized : Vector3.zero;
    }

    // Hồ của Thuồng Luồng: đi trên lối vòng; đền hồi xong thì theo đường gờ phía tây vào đảo để rút nước.
    private Vector3 Ring()
    {
        Vector3 local = Flat(transform.position - Middle);
        float r = local.magnitude, angle = Mathf.Atan2(local.z, local.x) * Mathf.Rad2Deg;
        if (tide.CanUse && Time.time > tideAt)
        {
            onRing = false;
            if (r < 2.1f) { tide.Use(); tideAt = Time.time + 20f + Random.Range(1f, 7f); return Vector3.zero; }
            float off = Mathf.DeltaAngle(angle, 180f);
            if (Mathf.Abs(local.z) < 0.7f && local.x < 0f) return new Vector3(1f, 0f, -local.z).normalized;
            return Along(local, Mathf.Sign(off), 7.8f);
        }
        if (!onRing && r < 7.2f) return thuongLuong.WaterLow ? local.normalized : local.x < -1f && Mathf.Abs(local.z) < 1f ? Vector3.left : local.normalized;
        onRing = true;
        if (Time.time > wanderUntil) { wanderUntil = Time.time + Random.Range(0.8f, 3f); float roll = Random.value; ringTurn = roll < 0.3f ? 0f : roll < 0.65f ? 1f : -1f; }
        return ringTurn == 0f ? Vector3.zero : Along(local, ringTurn, 8.5f);
    }

    private static Vector3 Along(Vector3 local, float turn, float radius)
    {
        Vector3 outward = local.normalized, side = new Vector3(-outward.z, 0f, outward.x) * turn;
        return (side + outward * Mathf.Clamp(radius - local.magnitude, -1f, 1f)).normalized;
    }

    private void Step(Vector3 direction, float pace)
    {
        if (direction.sqrMagnitude < 1e-4f) return;
        transform.position = Clamp(transform.position + direction * (pace * Time.deltaTime));
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private Vector3 Clamp(Vector3 p)
    {
        Vector3 d = Flat(p - Middle);
        if (retDa != null) d = new Vector3(Mathf.Clamp(d.x, -8.6f, 8.6f), 0f, Mathf.Clamp(d.z, -8.6f, 8.6f));
        else if (onRing && d.magnitude < 7.2f) d = d.normalized * 7.2f;
        else if (d.magnitude > 9.7f) d = d.normalized * 9.7f;
        return new Vector3(Middle.x + d.x, Middle.y, Middle.z + d.z);
    }

    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
}
