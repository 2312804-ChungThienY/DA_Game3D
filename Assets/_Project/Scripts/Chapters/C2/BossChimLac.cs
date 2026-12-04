using System.Collections;
using UnityEngine;

// Trùm Chim Lạc nhiễm Hắc Sương (C2 mục 3). Đậu luân phiên trên 3 cột; chiếu đèn 1,5 s khi đang đậu thì choáng
// rơi xuống sàn; quạt gió đẩy An ra mép; lấy đà lao 1 giây. ≤ 100 máu: đậu ngắn hơn và lao 2 lần.
public class BossChimLac : BossBase
{
    public enum ChimState { Waiting, Perched, Gust, DiveTelegraph, Dive, Landed, Stunned, FlyToPerch, Dead }

    [SerializeField] private Transform[] perchTops = new Transform[3];
    [SerializeField] private Transform arenaCenter;
    [SerializeField] private float floorY = 18f;
    [SerializeField] private ChimLacFocusReceiver focus;
    [SerializeField] private Transform diveTelegraph;
    [SerializeField] private GameObject gustTelegraph;
    [SerializeField] private Transform diveLandingMarker;
    [SerializeField] private LayerMask playerMask = 1 << 6;

    [Header("Nhịp đòn")]
    [SerializeField] private float perchTime = 3.5f;
    [SerializeField] private float perchTimeEnraged = 2.5f;
    [SerializeField] private float enrageHealth = 100f;
    [SerializeField] private float gustTelegraphTime = 0.8f;
    [SerializeField] private float gustTime = 2f;
    [SerializeField] private float gustPush = 4f;
    [SerializeField] private float diveTelegraphTime = 1f;
    [SerializeField] private float diveTime = 0.4f;
    [SerializeField] private float diveDamage = 20f;
    [SerializeField] private float diveRadius = 1f;
    [SerializeField] private float landedTime = 1.5f;
    [SerializeField] private float stunTime = 4f;
    [SerializeField] private float stunDamageCap = 60f;
    [SerializeField] private float flyTime = 1f;

    private readonly Collider[] hits = new Collider[4];
    private int perchIndex;
    private int diveCount;

    public ChimState State { get; private set; } = ChimState.Waiting;
    public int PerchIndex => perchIndex;
    public bool Enraged => health.Current <= enrageHealth;
    public bool GustIsActive { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (perchTops == null || perchTops.Length < 2 || System.Array.Exists(perchTops, p => p == null) || arenaCenter == null || focus == null || diveTelegraph == null)
        {
            Debug.LogError($"{name}: BossChimLac thiếu cột đậu, tâm đấu trường, Focus hoặc telegraph.", this);
            enabled = false;
            return;
        }
        diveTelegraph.gameObject.SetActive(false);
        if (gustTelegraph != null) gustTelegraph.SetActive(false);
        StunDamageMultiplier = 1.5f; // Choáng được tính như đang bị làm yếu.
    }

    protected override IEnumerator RunAI()
    {
        perchIndex = 0;
        yield return FlyTo(PerchPoint(perchIndex), flyTime);

        while (true)
        {
            // Đậu: nhận Focus; đủ 1,5 s thì choáng.
            State = ChimState.Perched;
            focus.ResetProgress();
            float t = 0f;
            bool stunned = false;
            while (t < (Enraged ? perchTimeEnraged : perchTime))
            {
                if(!CanAct){yield return null;continue;}
                FaceTowards(PlayerPosition-transform.position);
                if (focus.StunTriggered) { stunned = true; break; }
                if (CanAct) t += Time.deltaTime;
                yield return null;
            }

            while(!CanAct)yield return null;
            if (stunned)
            {
                yield return Stun();
                continue;
            }

            if (Random.value < 0.5f) yield return Gust();
            yield return DiveAt();
            if (Enraged)
            {
                // Take height again so the second attack is a real, readable dive.
                yield return FlyTo(PerchPoint(perchIndex),flyTime);
                yield return DiveAt();
            }

            State = ChimState.Landed;
            yield return Wait(landedTime);

            perchIndex = NextPerch();
            yield return FlyTo(PerchPoint(perchIndex), flyTime);
        }
    }

    private IEnumerator Gust()
    {
        State = ChimState.Gust;
        FaceTowards(PlayerPosition-transform.position);
        GustIsActive=false;
        if (gustTelegraph != null) gustTelegraph.SetActive(true);
        yield return Wait(gustTelegraphTime);
        GustIsActive=true;
        GetComponent<AttackVisualEffects>()?.PlayPrimary(transform.position + transform.forward * 2f, transform.rotation);
        SoundscapeRuntime.Play(SoundCue.Gust, transform.position + transform.forward * 2f);
        float t = 0f;
        bool secondPulse = false;
        while (t < gustTime || !CanAct)
        {
            if (CanAct)
            {
                t += Time.deltaTime;
                if (!secondPulse && t >= gustTime * 0.5f)
                {
                    secondPulse = true;
                    GetComponent<AttackVisualEffects>()?.PlayPrimary(transform.position + transform.forward * 2f, transform.rotation);
                }
                // An trong cột gió đang bật thì không bị đẩy.
                if (!WindColumn.PlayerInActiveColumn && playerMotor != null)
                {
                    Vector3 away = PlayerPosition - transform.position;
                    away.y = 0f;
                    if (away.sqrMagnitude > 0.01f) playerMotor.AddExternalVelocity(away.normalized * gustPush);
                }
            }
            yield return null;
        }
        if (gustTelegraph != null) gustTelegraph.SetActive(false);
        GustIsActive=false;
    }

    private IEnumerator DiveAt()
    {
        State = ChimState.DiveTelegraph;
        Vector3 start = transform.position;
        Vector3 target = PlayerPosition;
        target.y = floorY;
        ShowDiveLine(start, target);
        if(diveLandingMarker){diveLandingMarker.position=target+Vector3.up*.04f;diveLandingMarker.gameObject.SetActive(true);}
        yield return Wait(diveTelegraphTime);
        diveTelegraph.gameObject.SetActive(false);

        State = ChimState.Dive;
        SoundscapeRuntime.Play(SoundCue.Dive, transform.position);
        GetComponent<AttackVisualEffects>()?.PlaySecondary(transform.position + transform.forward, transform.rotation);
        diveCount++;
        string attackId = $"chimlac_dive_{diveCount}";
        bool hit = false;
        float t = 0f;
        Vector3 previous = start;
        while (t < diveTime || !CanAct)
        {
            if (CanAct)
            {
                t += Time.deltaTime;
                Vector3 next = Vector3.Lerp(start, target, Mathf.Clamp01(t / diveTime));
                Vector3 step=next-previous;
                if(step.sqrMagnitude>.000001f&&Physics.SphereCast(previous+Vector3.up*1.4f,.9f,step.normalized,out _,step.magnitude,1<<3,QueryTriggerInteraction.Ignore))
                {
                    Vector3 safe=previous;
                    if(Physics.Raycast(previous+Vector3.up*.2f,Vector3.down,out var floor,20,1<<3,QueryTriggerInteraction.Ignore))safe.y=floor.point.y;
                    transform.position=safe;
                    break;
                }
                FaceTowards(next - previous);
                transform.position = next;
                if (!hit) hit = TryHit(previous, next, attackId);
                previous = next;
            }
            yield return null;
        }
        GetComponent<AttackVisualEffects>()?.PlaySecondary(transform.position + Vector3.up * 0.1f, Quaternion.identity);
        SoundscapeRuntime.Play(SoundCue.Slam, transform.position, .70f);
        if(diveLandingMarker)diveLandingMarker.gameObject.SetActive(false);
    }

    private IEnumerator Stun()
    {
        State = ChimState.Stunned;
        SoundscapeRuntime.Play(SoundCue.Stunned, transform.position);
        Vector3 perch = PerchPoint(perchIndex);
        Vector3 toCenter = arenaCenter.position - perch;
        toCenter.y = 0f;
        Vector3 ground = perch + toCenter.normalized * 1.5f;
        ground.y = floorY;
        BeginStunWindow(stunTime, stunDamageCap);
        yield return FlyTo(ground, 0.5f, false);
        yield return Wait(stunTime - 0.5f);
        perchIndex = NextPerch();
        yield return FlyTo(PerchPoint(perchIndex), flyTime);
    }

    // Bay bất tử tới điểm (FlyToPerch theo spec).
    private IEnumerator FlyTo(Vector3 destination, float duration, bool invulnerable = true)
    {
        if (invulnerable)
        {
            State = ChimState.FlyToPerch;
            SoundscapeRuntime.Play(SoundCue.Wingbeat, transform.position, .85f);
        }
        Invulnerable = invulnerable;
        Vector3 from = transform.position;
        float t = 0f;
        while (t < duration || !CanAct)
        {
            if (CanAct) t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            Vector3 p = Vector3.Lerp(from, destination, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 2f;
            FaceTowards(p - transform.position);
            transform.position = p;
            yield return null;
        }
        transform.position = destination;
        Invulnerable = false;
    }

    private bool TryHit(Vector3 from, Vector3 to, string attackId)
    {
        from+=Vector3.up;to+=Vector3.up;
        int count = Physics.OverlapCapsuleNonAlloc(from, to, diveRadius, hits, playerMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            PlayerVitals target = hits[i].GetComponentInParent<PlayerVitals>();
            if (target == null || target != player) continue;
            if(Physics.Linecast(from,target.transform.position+Vector3.up,1<<3,QueryTriggerInteraction.Ignore))continue;
            target.TryTakeDamage(new DamageInfo(gameObject, diveDamage, DamageTeam.Enemy) { AttackId = attackId });
            return true;
        }
        return false;
    }

    private void ShowDiveLine(Vector3 from, Vector3 to)
    {
        Vector3 d = to - from;
        if(d.sqrMagnitude<.0001f){diveTelegraph.gameObject.SetActive(false);return;}
        diveTelegraph.position = from + d * 0.5f;
        diveTelegraph.rotation = Quaternion.LookRotation(d);
        diveTelegraph.localScale = new Vector3(2f, 0.05f, d.magnitude);
        diveTelegraph.gameObject.SetActive(true);
    }

    private Vector3 PerchPoint(int index) => perchTops[index].position + Vector3.up * 0.6f;

    private int NextPerch()
    {
        int next = Random.Range(0, perchTops.Length - 1);
        return next >= perchIndex ? next + 1 : next;
    }

    private void FaceTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(direction);
    }

    protected override void OnDefeated()
    {
        State = ChimState.Dead;
        diveTelegraph.gameObject.SetActive(false);
        if (gustTelegraph != null) gustTelegraph.SetActive(false);
        GustIsActive=false;
        if(diveLandingMarker)diveLandingMarker.gameObject.SetActive(false);
    }

    protected override void OnReset()
    {
        State = ChimState.Waiting;
        perchIndex = 0;
        diveCount = 0;
        if (focus != null) focus.ResetProgress();
        if (diveTelegraph != null) diveTelegraph.gameObject.SetActive(false);
        if (gustTelegraph != null) gustTelegraph.SetActive(false);
        GustIsActive=false;
        if(diveLandingMarker)diveLandingMarker.gameObject.SetActive(false);
    }

    protected override void OnDisable()
    {
        if(diveTelegraph)diveTelegraph.gameObject.SetActive(false);
        if(gustTelegraph)gustTelegraph.SetActive(false);
        if(diveLandingMarker)diveLandingMarker.gameObject.SetActive(false);
        GustIsActive=false;
        if(focus)focus.ResetProgress();
        base.OnDisable();
    }
}
