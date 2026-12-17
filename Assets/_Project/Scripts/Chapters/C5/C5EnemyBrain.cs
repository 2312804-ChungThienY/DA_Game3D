using UnityEngine;
using UnityEngine.AI;

// Phần chung của ba quái chương 5 (hồ sơ mục 3, 4.2): FSM thuần, NavMeshAgent là nguồn dịch chuyển duy nhất, không dùng ML.
// Lớp con chọn đòn; cửa sổ sát thương do Animation Event của clip 30 FPS mở.
[RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
public abstract class C5EnemyBrain : MonoBehaviour
{
    protected const float Fps = 30f;

    [SerializeField] protected EnemyDefinition definition;
    [SerializeField] protected Animator animator;
    [SerializeField] protected BossAnimEvents events;
    [SerializeField] protected BossVfx vfx;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Renderer[] maskRenderers;
    [SerializeField] private FolkDebris maskDebris;
    [SerializeField] private Transform maskPoint;
    [SerializeField] private float eyeHeight = 1.5f;
    [SerializeField] private float deathFrames = 45f;
    [SerializeField] private LayerMask sightBlockers = 1 << 3;

    protected NavMeshAgent agent;
    protected EnemyHealth health;
    protected PlayerVitals player;
    protected Vector3 home;
    protected float lastSeen = float.NegativeInfinity;
    protected bool dead, stunned;
    private EnemyLanternReceiver lantern;
    private string clip;
    private int patrolIndex, attackSerial;
    private float lastHealth, patrolWait;

    public EnemyDefinition Definition => definition;
    public bool IsStunned => stunned;
    public bool IsDead => dead;
    public string Clip => clip;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();
        lantern = GetComponent<EnemyLanternReceiver>();
        home = transform.position;
        if (definition != null && animator != null && events != null && vfx != null) return;
        Debug.LogError($"{name}: {GetType().Name} thiếu Definition, Animator, Events hoặc Vfx.", this);
        enabled = false;
    }

    protected virtual void Start()
    {
        player = FindAnyObjectByType<PlayerVitals>();
        lastHealth = health.Current;
        Play("Idle", 0f);
    }

    protected virtual void OnEnable()
    {
        health.Died += OnDied;
        health.Changed += OnHealth;
        if (events != null) events.Fired += OnCue;
    }

    protected virtual void OnDisable()
    {
        health.Died -= OnDied;
        health.Changed -= OnHealth;
        if (events != null) events.Fired -= OnCue;
    }

    protected bool Active
    {
        get
        {
            GameSession session = AppRoot.Instance != null ? AppRoot.Instance.Session : null;
            return player != null && !player.IsDead && (session == null || session.State == GameSession.SessionState.Playing);
        }
    }

    private void Update()
    {
        if (dead || Time.deltaTime <= 0f || !agent.isOnNavMesh) return;
        bool flinch = lantern != null && lantern.IsStunned;
        if (flinch != stunned)
        {
            stunned = flinch;
            if (stunned)
            {
                Stop();
                events.CloseHitbox();
                Interrupted();
                bool full = lantern.StunRemaining > 1f;
                Play(full && HasStunClip ? "Stun" : HurtClip, 0.1f);
                if (full) { vfx.SetLoop("Stars", true); SoundscapeRuntime.Play(SoundCue.Stunned, transform.position, 0.7f); }
            }
            else { vfx.SetLoop("Stars", false); Play("Idle", 0.2f); }
        }
        if (stunned)
        {
            // Đang khựng ngắn mà rọi đủ lâu thì chuyển sang choáng hẳn.
            if (HasStunClip && clip != "Stun" && lantern.StunRemaining > 1f) { Play("Stun", 0.12f); vfx.SetLoop("Stars", true); }
            return;
        }
        if (!Active) { Stop(); return; }
        if (Sees()) lastSeen = Time.time;
        Think();
    }

    protected abstract void Think();
    protected abstract void Interrupted();
    protected virtual bool HasStunClip => true;
    protected virtual string HurtClip => "Hurt";
    protected virtual void Struck() { }

    // ------------------------------------------------------------ di chuyển
    protected Vector3 ToPlayer { get { Vector3 d = player.transform.position - transform.position; d.y = 0f; return d; } }
    protected float Distance => ToPlayer.magnitude;

    protected void Face(float degreesPerSecond)
    {
        Vector3 d = ToPlayer;
        if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), degreesPerSecond * Time.deltaTime);
    }

    protected void Go(Vector3 to, float speed)
    {
        agent.isStopped = false;
        agent.speed = speed;
        agent.SetDestination(to);
    }

    protected void Stop()
    {
        if (!agent.isOnNavMesh) return;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
    }

    protected void Push(Vector3 velocity) => agent.Move(velocity * Time.deltaTime);

    // Chưa thấy An: đi vòng tuần tra hoặc về chỗ cũ.
    protected void Roam(string moveClip)
    {
        if (patrolPoints != null && patrolPoints.Length >= 2)
        {
            if (!agent.pathPending && (!agent.hasPath || agent.remainingDistance < 0.5f))
            {
                if (patrolWait <= 0f) patrolWait = Time.time + 1.6f;
                else if (Time.time > patrolWait) { patrolWait = 0f; patrolIndex = (patrolIndex + 1) % patrolPoints.Length; Go(patrolPoints[patrolIndex].position, definition.walkSpeed); }
            }
        }
        else if (Vector3.Distance(transform.position, home) > 1.2f) Go(home, definition.walkSpeed);
        Play(agent.velocity.sqrMagnitude > 0.2f ? moveClip : "Idle", 0.2f, true);
    }

    // ------------------------------------------------------------ giác quan
    protected bool Alert => Time.time - lastSeen < definition.loseSightTime && Vector3.Distance(transform.position, home) < definition.leashDistance;

    protected bool Sees()
    {
        Vector3 d = player.transform.position - transform.position;
        if (d.magnitude > definition.detectionRadius || Mathf.Abs(d.y) > 6f) return false;
        d.y = 0f;
        if (Time.time - lastSeen > definition.loseSightTime && Vector3.Angle(transform.forward, d) > definition.viewAngle * 0.5f) return false;
        return ClearTo(transform.position + Vector3.up * eyeHeight);
    }

    protected bool ClearTo(Vector3 from) => !Physics.Linecast(from, player.transform.position + Vector3.up * 1.1f, sightBlockers, QueryTriggerInteraction.Ignore);

    // ------------------------------------------------------------ đòn
    protected string NewAttack() => $"{name}_{++attackSerial}";

    protected bool Strike(float radius, float halfAngle, float damage, string id)
    {
        Vector3 d = ToPlayer;
        if (d.magnitude > radius + 0.3f || d.magnitude > 0.5f && Vector3.Angle(transform.forward, d) > halfAngle) return false;
        if (Mathf.Abs(player.transform.position.y - transform.position.y) > 1.8f || !ClearTo(transform.position + Vector3.up * eyeHeight)) return false;
        return player.TryTakeDamage(new DamageInfo(gameObject, damage, DamageTeam.Enemy) { AttackId = id });
    }

    protected void Play(string state, float fade, bool keep = false)
    {
        if (keep && clip == state) return;
        clip = state;
        animator.CrossFadeInFixedTime(state, fade, 0, 0f);
    }

    private void OnHealth()
    {
        if (health.Current < lastHealth && !health.IsDead)
        {
            lastSeen = Time.time;
            vfx.SetGlow(Color.white * 2.4f, true);
            vfx.SetGlow(Color.white);
            if (!stunned) Struck();
        }
        lastHealth = health.Current;
    }

    protected virtual void OnCue(string id)
    {
        if (id == "Shatter" && dead)
        {
            foreach (Renderer r in maskRenderers) if (r != null) r.enabled = false;
            Transform at = maskPoint != null ? maskPoint : transform;
            if (maskDebris != null) Instantiate(maskDebris, at.position, transform.rotation).Launch(transform.forward * 0.8f, transform);
            vfx.Play("Vanish", at.position, transform.rotation);
        }
        else vfx.Play(id, transform.position, transform.rotation);
    }

    private void OnDied(EnemyHealth _)
    {
        dead = true;
        Interrupted();
        events.CloseHitbox();
        vfx.StopLoops();
        Stop();
        agent.enabled = false;
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
        Play("Death", 0.06f);
        SoundscapeRuntime.Play(SoundCue.Ghost, transform.position, 0.8f, 0.7f);
        Destroy(gameObject, deathFrames / Fps + 0.1f);
    }
}
