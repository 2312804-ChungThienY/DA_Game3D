using UnityEngine;

// Hắc Ảnh Ném (C2 mục 3): đứng yên trên gờ, luôn quay về An, nhắm 0,6 s rồi ném cầu sương
// chậm (7 m/s, 12 sát thương). An lại gần trong 2 m thì đánh cận chiến (10 sát thương, hồi 1,6 s).
[RequireComponent(typeof(EnemyHealth))]
public class ThrowerBrain : MonoBehaviour
{
    public enum ThrowerState { Idle, Aim, Cooldown, Melee, Dead, Stunned }

    [SerializeField] private Transform hand;
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform aimTelegraph;
    [SerializeField] private GameObject meleeTelegraph;
    [SerializeField] private float detectRange = 14f;
    [SerializeField] private float aimTime = 0.6f;
    [SerializeField] private float throwCooldown = 2.5f;
    [SerializeField] private float projectileSpeed = 7f;
    [SerializeField] private float projectileDamage = 12f;
    [SerializeField] private float meleeRange = 2f;
    [SerializeField] private float meleeTelegraphTime = 0.4f;
    [SerializeField] private float meleeDamage = 10f;
    [SerializeField] private float meleeCooldown = 1.6f;
    [SerializeField] private LayerMask sightBlockers = 1 << 3;

    private EnemyHealth health;
    private EnemyLanternReceiver lanternReceiver;
    private PlayerVitals player;
    private float stateTime;
    private float nextMelee;
    private Vector3 lockedTarget;
    private int throws;
    private int meleeAttacks;
    private bool meleeFired;

    public ThrowerState State { get; private set; } = ThrowerState.Idle;
    public float StateElapsed => stateTime;
    public float AimDuration => aimTime;

    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
        lanternReceiver = GetComponent<EnemyLanternReceiver>();
        if (hand == null || projectilePrefab == null || aimTelegraph == null)
        {
            Debug.LogError($"{name}: ThrowerBrain thiếu Hand, Projectile hoặc Aim Telegraph.", this);
            enabled = false;
            return;
        }
        aimTelegraph.gameObject.SetActive(false);
        if (meleeTelegraph != null) meleeTelegraph.SetActive(false);
    }

    private void OnEnable() { if (health != null) health.Died += OnDied; }
    private void OnDisable()
    {
        if (health != null) health.Died -= OnDied;
        if (aimTelegraph != null) aimTelegraph.gameObject.SetActive(false);
        if (meleeTelegraph != null) meleeTelegraph.SetActive(false);
        if (State != ThrowerState.Dead) State = ThrowerState.Idle;
        stateTime = 0f;
    }

    private void Start() => player = FindAnyObjectByType<PlayerVitals>();

    private void Update()
    {
        if (State == ThrowerState.Dead || Time.deltaTime <= 0f) return;

        GameSession session = AppRoot.Instance != null ? AppRoot.Instance.Session : null;
        if (player == null || player.IsDead || (session != null && session.State != GameSession.SessionState.Playing))
        {
            Enter(ThrowerState.Idle);
            return;
        }

        if (lanternReceiver != null && lanternReceiver.IsStunned)
        {
            if (State != ThrowerState.Stunned) Enter(ThrowerState.Stunned);
            return;
        }
        if (State == ThrowerState.Stunned)
        {
            nextMelee = Mathf.Max(nextMelee, Time.time + 0.35f);
            Enter(ThrowerState.Cooldown);
        }

        stateTime += Time.deltaTime;
        Vector3 toPlayer = player.transform.position - transform.position;
        Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
        if (flat.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(flat);
        bool sees = toPlayer.magnitude <= detectRange && HasLineOfSight();

        if (toPlayer.magnitude <= meleeRange && sees && State != ThrowerState.Melee)
        {
            if(Time.time >= nextMelee) Enter(ThrowerState.Melee);
            else if(State != ThrowerState.Cooldown) Enter(ThrowerState.Cooldown);
            return;
        }

        switch (State)
        {
            case ThrowerState.Idle:
                if (sees) Enter(ThrowerState.Aim);
                break;
            case ThrowerState.Aim:
                if (!sees) { Enter(ThrowerState.Idle); break; }
                lockedTarget = player.transform.position + Vector3.up * 1f;
                UpdateAimLine();
                if (stateTime >= aimTime) Throw();
                break;
            case ThrowerState.Cooldown:
                if (stateTime >= throwCooldown) Enter(sees ? ThrowerState.Aim : ThrowerState.Idle);
                break;
            case ThrowerState.Melee:
                if (stateTime >= meleeTelegraphTime && !meleeFired)
                {
                    meleeFired = true;
                    SoundscapeRuntime.Play(SoundCue.Throw, transform.position, .62f);
                    if (meleeTelegraph != null) meleeTelegraph.SetActive(false);
                    GetComponent<AttackVisualEffects>()?.PlayPrimary(transform.position + transform.forward * 0.9f + Vector3.up, transform.rotation);
                    if (toPlayer.magnitude <= meleeRange + 0.3f && HasLineOfSight())
                        player.TryTakeDamage(new DamageInfo(gameObject, meleeDamage, DamageTeam.Enemy) { AttackId = $"{name}_melee_{meleeAttacks}" });
                    nextMelee = Time.time + meleeCooldown;
                }
                if (stateTime >= meleeTelegraphTime + 0.3f) Enter(ThrowerState.Idle);
                break;
        }
    }

    private void Enter(ThrowerState next)
    {
        if (State == next && next == ThrowerState.Idle) return;
        State = next;
        stateTime = 0f;
        if (next == ThrowerState.Melee) { meleeFired = false; meleeAttacks++; }
        aimTelegraph.gameObject.SetActive(next == ThrowerState.Aim);
        if (meleeTelegraph != null) meleeTelegraph.SetActive(next == ThrowerState.Melee);
    }

    private void UpdateAimLine()
    {
        Vector3 from = hand.position;
        Vector3 d = lockedTarget - from;
        if(d.sqrMagnitude<.0001f)return;
        aimTelegraph.position = from + d * 0.5f;
        aimTelegraph.rotation = Quaternion.LookRotation(d);
        aimTelegraph.localScale = new Vector3(0.15f, 0.02f, d.magnitude);
    }

    // Hướng chốt lúc ném; đạn bay chậm nên An né được bằng bước ngang.
    private void Throw()
    {
        throws++;
        EnemyProjectile p = Instantiate(projectilePrefab, hand.position, Quaternion.identity);
        p.Launch(lockedTarget - hand.position, projectileSpeed, projectileDamage, gameObject, $"{name}_throw_{throws}");
        Vector3 throwDirection = lockedTarget - hand.position;
        Quaternion effectRotation = throwDirection.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(throwDirection) : transform.rotation;
        GetComponent<AttackVisualEffects>()?.PlayPrimary(hand.position, effectRotation);
        SoundscapeRuntime.Play(SoundCue.Throw, hand.position);
        Enter(ThrowerState.Cooldown);
    }

    private bool HasLineOfSight() =>
        !Physics.Linecast(hand.position, player.transform.position + Vector3.up * 1.2f, sightBlockers, QueryTriggerInteraction.Ignore);

    private void OnDied(EnemyHealth _)
    {
        State = ThrowerState.Dead;
        aimTelegraph.gameObject.SetActive(false);
        if (meleeTelegraph != null) meleeTelegraph.SetActive(false);
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
        Destroy(gameObject, 1f);
    }
}
