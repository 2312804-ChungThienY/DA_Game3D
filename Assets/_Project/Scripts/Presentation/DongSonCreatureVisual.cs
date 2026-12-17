using UnityEngine;

// Khung chung cho lớp hình bốn sinh vật C1–C2 (hồ sơ PDF H13–H15, H26–H31). Đọc FSM sẵn có để chọn clip 30 FPS;
// không di chuyển địch, không gây sát thương. Mỗi clip là một state riêng trong Animator.
[RequireComponent(typeof(Animator))]
public abstract class DongSonCreatureVisual : MonoBehaviour
{
    protected const float Fps = 30f;

    [SerializeField] protected Renderer[] glow;
    [SerializeField] protected Color flare = new Color(1f, 0.62f, 0.2f);
    [Tooltip("Bị đánh hạ: lớp hình tách khỏi địch để diễn hết clip rồi tự hủy.")]
    [SerializeField] private float deathLife = 2.4f;
    [SerializeField] protected GameObject deathFx;

    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    protected Animator animator;
    protected EnemyHealth health;
    protected ILanternStunned lantern;
    protected float speed, turn;
    protected bool dead;

    private MaterialPropertyBlock block;
    private Transform actor;
    private Vector3 previous;
    private float previousYaw, lastHp, emission = 1f, flash, stunTime;
    private bool stunned;
    private string clip;
    private float clipTime, clipLength, busyUntil;

    public string Clip => clip;
    public float ClipFrame => clipTime * Fps;

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        block = new MaterialPropertyBlock();
        health = GetComponentInParent<EnemyHealth>(true);
        if (!health) { enabled = false; return; }   // dùng làm vật trưng bày
        actor = health.transform;
        lantern = health.GetComponent<ILanternStunned>();
        Bind();
    }

    protected virtual void Bind() { }

    protected virtual void OnEnable()
    {
        if (!health) return;
        health.Changed += OnHealth;
        health.Died += OnDied;
        previous = actor.position;
        previousYaw = actor.eulerAngles.y;
        lastHp = health.Current > 0f ? health.Current : health.Max;
        clip = null;
    }

    protected virtual void OnDisable()
    {
        if (!health) return;
        health.Changed -= OnHealth;
        health.Died -= OnDied;
    }

    private void OnHealth()
    {
        if (health.Current < lastHp && !health.IsDead)
        {
            flash = 1f;
            Sound(HitCue, 0.55f);
            if (CanFlinch && !stunned) PlayOnce(HurtClip, HurtFrames, 0.04f);
        }
        lastHp = health.Current;
    }

    private void OnDied(EnemyHealth _)
    {
        dead = true;
        stunned = false;
        Died();
        transform.SetParent(null, true);
        Destroy(gameObject, deathLife);
    }

    protected virtual void Died() { }

    protected abstract string Prefix { get; }
    protected abstract bool Attacking { get; }
    protected virtual bool CanFlinch => !Attacking;
    protected virtual SoundCue HitCue => SoundCue.Hit;
    protected virtual string HurtClip => "Hurt";
    protected virtual float HurtFrames => 12f;
    protected virtual float StunHitFrames => 10f;
    protected virtual float StunRecoverFrames => 18f;
    protected virtual bool IsStunned => lantern != null && lantern.IsStunned;
    protected abstract void Tick(float dt);

    protected virtual void LateUpdate()
    {
        if (!health && !dead) return;
        float dt = Time.deltaTime;
        clipTime += dt * animator.speed;
        if (dead) { Glow(dt, 0f); TickDead(dt); return; }
        if (dt > 0f)
        {
            Vector3 d = actor.position - previous;
            d.y = 0f;
            float k = 1f - Mathf.Exp(-14f * dt);
            speed = Mathf.Lerp(speed, d.magnitude / dt, k);
            turn = Mathf.Lerp(turn, Mathf.DeltaAngle(previousYaw, actor.eulerAngles.y) / dt, k);
        }
        previous = actor.position;
        previousYaw = actor.eulerAngles.y;

        bool now = IsStunned;
        if (now != stunned)
        {
            stunned = now;
            if (now)
            {
                stunTime = 0f;
                StunBegan();
                Sound(SoundCue.Stunned, 0.65f);
                Play("StunHit", 0.05f);
            }
            else if (stunTime > 0.6f) PlayOnce("StunRecover", StunRecoverFrames, 0.10f);
        }
        if (stunned)
        {
            stunTime += dt;
            if (stunTime * Fps >= StunHitFrames) Loop("StunLoop", 0.08f);
            Glow(dt, 0.4f + 0.3f * Mathf.Sin(Time.time * 21f));
            return;
        }
        Tick(dt);
        Glow(dt, Charge());
    }

    protected virtual void TickDead(float dt) { }
    protected virtual void StunBegan() { }
    protected virtual float Charge() => 1f;

    // ------------------------------------------------------------ clip
    protected bool Busy => Time.time < busyUntil;

    protected void Play(string name, float fade = 0.08f, float fromFrame = 0f, float rate = 1f)
    {
        clip = name;
        clipTime = fromFrame / Fps;
        busyUntil = 0f;
        animator.speed = rate;
        // Clip của hồ sơ ML-Agents mang sẵn tên đầy đủ (SG_*, CL_*).
        animator.CrossFadeInFixedTime(name.StartsWith("SG_") || name.StartsWith("CL_") ? name : Prefix + name, fade, 0, clipTime);
    }

    protected void PlayOnce(string name, float frames, float fade = 0.08f, float fromFrame = 0f)
    {
        Play(name, fade, fromFrame);
        busyUntil = Time.time + (frames - fromFrame) / Fps - 0.04f;
    }

    protected void Loop(string name, float fade = 0.14f, float rate = 1f)
    {
        if (clip != name) Play(name, fade, 0f, rate);
        animator.speed = rate;
    }

    // ------------------------------------------------------------ tiện ích
    private void Glow(float dt, float target)
    {
        flash = Mathf.MoveTowards(flash, 0f, dt * 5f);
        emission = Mathf.Lerp(emission, target, 1f - Mathf.Exp(-(dead ? 5f : 16f) * dt));
        if (glow == null) return;
        Color c = Color.Lerp(Color.white, flare * 1.4f, Mathf.InverseLerp(1.2f, 4f, emission)) * (emission + flash * 1.5f);
        c.a = 1f;
        foreach (Renderer r in glow)
        {
            if (!r) continue;
            r.GetPropertyBlock(block);
            block.SetColor(EmissionId, c);
            r.SetPropertyBlock(block);
        }
    }

    protected Vector3 ActorPosition => dead || !actor ? transform.position : actor.position;
    protected Quaternion ActorRotation => dead || !actor ? transform.rotation : actor.rotation;
    protected void Sound(SoundCue cue, float gain, float pitch = 1f) => SoundscapeRuntime.Play(cue, ActorPosition, gain, pitch);
    protected static GameObject Spawn(GameObject prefab, Vector3 at, Quaternion rotation) => prefab ? Instantiate(prefab, at, rotation) : null;

    protected static void Trail(TrailRenderer[] trails, bool on)
    {
        if (trails == null) return;
        foreach (TrailRenderer t in trails)
        {
            if (!t) continue;
            if (on && !t.emitting) t.Clear();
            t.emitting = on;
        }
    }
}
