using UnityEngine;

// Lớp hình của Nghê Đá, Hổ Đá và Ma Trảo. Đọc FSM sẵn có để lái Animator; Animation Event chỉ mở/đóng vùng đánh, âm và hiệu ứng.
// Không di chuyển địch và không gây sát thương.
[RequireComponent(typeof(Animator))]
public sealed class FolkEnemyVisual : MonoBehaviour
{
    public enum Kind { Nghe, Ho, MaTrao }

    [SerializeField] private Kind kind;
    [SerializeField] private EnemyAttackHitbox hitbox;
    [SerializeField] private Renderer[] glow;
    [SerializeField] private Renderer[] body;
    [SerializeField] private Color flare = new Color(1f, 0.62f, 0.2f);

    [Header("Khớp nhịp (30 FPS)")]
    [SerializeField] private float impactFrame = 23f;
    [SerializeField] private float attackFrames = 42f;
    [Tooltip("Tốc độ thật (m/s) ứng với clip Move chạy 1×; 0 = không đồng bộ bước chân.")]
    [SerializeField] private float strideSpeed = 1.6f;

    [Header("Hiệu ứng")]
    [SerializeField] private GameObject impactFx;
    [SerializeField] private GameObject stepFx;
    [SerializeField] private GameObject deathFx;
    [SerializeField] private GameObject breakFx;
    [SerializeField] private FolkDebris debris;
    [SerializeField] private FolkDebris maskDebris;
    [SerializeField] private Transform mask;
    [SerializeField] private Transform impactPoint;
    [SerializeField] private TrailRenderer[] claws;
    [SerializeField] private ParticleSystem stunFx;

    private static readonly int SpeedId = Animator.StringToHash("Speed"), AttackId = Animator.StringToHash("Attack"), StunId = Animator.StringToHash("IsStunned"),
        DieId = Animator.StringToHash("Die"), HurtId = Animator.StringToHash("Hurt"), BreakId = Animator.StringToHash("ArmorBreak"), MoveRateId = Animator.StringToHash("MoveRate"),
        AttackRateId = Animator.StringToHash("AttackRate"), EmergeState = Animator.StringToHash("Emerge"), EmissionId = Shader.PropertyToID("_EmissionColor");

    private Animator animator;
    private EnemyHealth health;
    private EnemyBrain brain;
    private ILanternStunned lantern;
    private ArmorShellReceiver shell;
    private MaterialPropertyBlock block;
    private Vector3 previous;
    private float speed, lastHp, emission = 1f, flash;
    private bool attacking, shellIntact, dead, gone;

    public EnemyAttackHitbox Hitbox => hitbox;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        health = GetComponentInParent<EnemyHealth>(true);
        if (!health) { enabled = false; return; }   // dùng làm vật trưng bày
        brain = health.GetComponent<EnemyBrain>();
        lantern = health.GetComponent<ILanternStunned>();
        shell = health.GetComponent<ArmorShellReceiver>();
        block = new MaterialPropertyBlock();
        animator.applyRootMotion = false;
        Claws(false);
    }

    private void OnEnable()
    {
        if (!health) return;
        health.Changed += OnHealth;
        health.Died += OnDied;
        if (shell) shell.Blocked += OnBlocked;
        previous = health.transform.position;
        lastHp = health.Current > 0f ? health.Current : health.Max;
        shellIntact = !shell || shell.ShellIntact;
        // Bị phục kích dưới nước: WaterShadowAmbush tắt brain rồi mới bật địch. Vòng sóng đã chạy trước nên vào thẳng nửa sau của clip.
        if (kind == Kind.MaTrao && brain && !brain.enabled) animator.Play(EmergeState, 0, 0.5f);
    }

    private void OnDisable()
    {
        if (!health) return;
        health.Changed -= OnHealth;
        health.Died -= OnDied;
        if (shell) shell.Blocked -= OnBlocked;
    }

    private void OnHealth()
    {
        if (health.Current < lastHp && !health.IsDead)
        {
            flash = 1f;
            if (brain.State != EnemyState.Attack) animator.SetTrigger(HurtId);
            if (kind != Kind.MaTrao) Sound(SoundCue.Stone, 0.5f, 1.15f);
        }
        lastHp = health.Current;
    }

    // Giáp chặn dao: tóe mảnh nhỏ và chớp sáng, không phát hoạt ảnh trúng đòn để phân biệt với lúc mất máu.
    private void OnBlocked()
    {
        flash = 0.7f;
        if (!breakFx) return;
        GameObject spark = Instantiate(breakFx, transform.position + transform.forward * 0.35f + Vector3.up * 1.15f, transform.rotation);
        spark.transform.localScale *= 0.4f;
    }

    private void OnDied(EnemyHealth _)
    {
        dead = true;
        Claws(false);
        if (stunFx) stunFx.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        animator.ResetTrigger(AttackId);
        animator.ResetTrigger(HurtId);
        animator.SetBool(StunId, false);
        animator.SetTrigger(DieId);
        Sound(kind == Kind.MaTrao ? SoundCue.Ghost : SoundCue.Stone, 0.75f, kind == Kind.Ho ? 0.8f : 0.95f);
    }

    private void LateUpdate()
    {
        if (!health) return;
        float dt = Time.deltaTime;
        if (dt > 0f)
        {
            Vector3 d = health.transform.position - previous;
            d.y = 0f;
            speed = Mathf.Lerp(speed, brain.State == EnemyState.Attack ? 0f : d.magnitude / dt, 1f - Mathf.Exp(-14f * dt));
        }
        previous = health.transform.position;
        Glow(dt);
        if (dead) return;

        bool stunned = lantern != null && lantern.IsStunned;
        if (stunned != animator.GetBool(StunId))
        {
            animator.SetBool(StunId, stunned);
            if (stunned) { Claws(false); Sound(SoundCue.Stunned, 0.65f); }
            if (stunFx) { if (stunned) stunFx.Play(true); else stunFx.Stop(true, ParticleSystemStopBehavior.StopEmitting); }
        }
        animator.SetFloat(SpeedId, speed);
        animator.SetFloat(MoveRateId, strideSpeed > 0f ? Mathf.Clamp(speed / strideSpeed, 0.65f, 2.2f) : 1f);

        if (shellIntact && shell && !shell.ShellIntact)
        {
            shellIntact = false;
            animator.SetTrigger(BreakId);
            Spawn(breakFx, transform.position + Vector3.up * 1.1f, transform.rotation);
        }

        bool attack = !stunned && brain.State == EnemyState.Attack;
        if (attack && !attacking)
        {
            animator.ResetTrigger(HurtId);
            animator.SetTrigger(AttackId);
            animator.SetFloat(AttackRateId, impactFrame / 30f / Mathf.Max(0.05f, brain.Definition.attackTelegraph));
        }
        else if (!attack && attacking)
        {
            animator.ResetTrigger(AttackId);
            Claws(false);
        }
        attacking = attack;
        if (attack) MatchImpact();
    }

    // Trước va chạm: ép khung va chạm rơi đúng cuối thời gian báo đòn. Sau đó: phần hồi vừa khít thời gian còn lại của đòn.
    private void MatchImpact()
    {
        AnimatorStateInfo info = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);
        if (!info.IsTag("Attack")) return;
        float frame = info.normalizedTime * attackFrames, left = brain.Definition.attackTelegraph - brain.StateElapsed;
        float rate = frame < impactFrame
            ? (left > 0.02f ? (impactFrame - frame) / 30f / left : 2.5f)
            : (attackFrames - impactFrame) / 30f / (brain.Definition.attackActive + 0.3f);
        animator.SetFloat(AttackRateId, Mathf.Clamp(rate, 0.35f, 2.8f));
    }

    private void Glow(float dt)
    {
        flash = Mathf.MoveTowards(flash, 0f, dt * 5f);
        float target = 1f;
        if (dead) target = 0f;
        else if (animator.GetBool(StunId)) target = 0.35f + 0.25f * Mathf.Sin(Time.time * 23f);
        else if (brain.State == EnemyState.Attack)
        {
            float windup = brain.Definition.attackTelegraph;
            target = brain.StateElapsed < windup ? Mathf.Lerp(1.4f, 5f, brain.StateElapsed / windup) : 2f;
        }
        if (shellIntact && shell && shell.BreakProgress > 0f) target = Mathf.Max(target, Mathf.Lerp(1.5f, 4f, shell.BreakProgress));
        emission = Mathf.Lerp(emission, target, 1f - Mathf.Exp(-(dead ? 7f : 16f) * dt));
        Color c = Color.Lerp(Color.white, flare * 1.6f, Mathf.InverseLerp(1.2f, 4f, emission)) * (emission + flash * 1.5f);
        c.a = 1f;
        foreach (Renderer r in glow)
        {
            if (!r) continue;
            r.GetPropertyBlock(block);
            block.SetColor(EmissionId, c);
            r.SetPropertyBlock(block);
        }
    }

    // ------------------------------------------------------------ Animation Event
    private void AE_Windup()
    {
        if (dead) return;
        if (kind == Kind.Ho) { Claws(true); Sound(SoundCue.Ghost, 0.55f, 0.62f); }
        else if (kind == Kind.MaTrao) Sound(SoundCue.Ghost, 0.45f, 1.05f);
        else Sound(SoundCue.Stone, 0.35f, 0.7f);
    }

    private void AE_HitboxOn() { if (hitbox && !dead && attacking) hitbox.Open(); }
    private void AE_HitboxOff() { if (hitbox) hitbox.Close(); }

    private void AE_Impact()
    {
        if (dead || !attacking) return;
        Vector3 at = impactPoint ? impactPoint.position : transform.position;
        if (kind == Kind.Nghe) at.y = health.transform.position.y + 0.02f;
        Spawn(impactFx, at, health.transform.rotation);
        Sound(kind == Kind.Nghe ? SoundCue.Slam : kind == Kind.Ho ? SoundCue.Slash : SoundCue.Gust, 0.65f, kind == Kind.Ho ? 0.8f : 1f);
    }

    private void AE_Recover() => Claws(false);

    private void AE_Step()
    {
        if (dead || speed < 0.4f) return;
        Spawn(stepFx, health.transform.position + health.transform.forward * 0.45f + Vector3.up * 0.03f, health.transform.rotation);
        Sound(SoundCue.Stone, kind == Kind.Nghe ? 0.26f : 0.1f, kind == Kind.Nghe ? 0.75f : 1.1f);
    }

    private void AE_Shatter()
    {
        if (gone || !dead) return;
        gone = true;
        foreach (Renderer r in body) if (r) r.enabled = false;
        Spawn(deathFx, kind == Kind.MaTrao ? health.transform.position : transform.position, transform.rotation);
        if (debris) Instantiate(debris, transform.position, transform.rotation).Launch(Vector3.zero, health.transform);
        if (mask && maskDebris)
        {
            foreach (Renderer r in mask.GetComponentsInChildren<Renderer>()) r.enabled = false;
            Instantiate(maskDebris, mask.position, mask.rotation).Launch(health.transform.forward * 0.9f, health.transform);
        }
        if (kind != Kind.MaTrao) Sound(SoundCue.Slam, 0.5f, 0.8f);
    }

    private void Claws(bool on)
    {
        if (claws == null) return;
        foreach (TrailRenderer t in claws)
        {
            if (!t) continue;
            if (on && !t.emitting) t.Clear();
            t.emitting = on;
        }
    }

    private void Sound(SoundCue cue, float gain, float pitch = 1f) => SoundscapeRuntime.Play(cue, health.transform.position, gain, pitch);

    // Prefab hiệu ứng tự hủy (Stop Action = Destroy).
    private static void Spawn(GameObject prefab, Vector3 at, Quaternion rotation) { if (prefab) Instantiate(prefab, at, rotation); }
}
