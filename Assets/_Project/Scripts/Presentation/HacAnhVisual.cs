using UnityEngine;

// Hắc Ảnh Hang Linh Mạch: lơ lửng 0,3 m, vồ F13–F18, mặt nạ vỡ F13 khi tan biến (H14).
public sealed class HacAnhVisual : DongSonCreatureVisual
{
    [SerializeField] private EnemyAttackHitbox hitbox;
    [SerializeField] private GameObject slashFx;
    [SerializeField] private TrailRenderer[] claws;
    [SerializeField] private FolkDebris maskDebris;
    [SerializeField] private Transform mask;

    private EnemyBrain brain;
    private bool attacking;
    private float nextVoice, deadTime;

    public EnemyAttackHitbox Hitbox => hitbox;
    protected override string Prefix => "HacAnh_";
    protected override bool Attacking => brain && brain.State == EnemyState.Attack;
    protected override float StunRecoverFrames => 20f;

    protected override void Bind() { brain = health.GetComponent<EnemyBrain>(); Trail(claws, false); }

    protected override void Tick(float dt)
    {
        bool attack = Attacking;
        if (attack && !attacking)
        {
            PlayOnce("Attack", 36f, 0.06f);
            Sound(SoundCue.Ghost, 0.45f, 0.9f);
        }
        attacking = attack;
        if (attack || Busy) return;
        if (speed > 0.25f)
        {
            Loop("Float", 0.16f, Mathf.Clamp(speed / 2.2f, 0.7f, 1.6f));
            if (Time.time >= nextVoice) { Sound(SoundCue.Ghost, 0.23f); nextVoice = Time.time + 7f; }
        }
        else if (Mathf.Abs(turn) > 70f) PlayOnce("Turn", 15f, 0.08f);
        else Loop("Idle", 0.18f);
    }

    protected override float Charge() =>
        !attacking ? 1f : brain.StateElapsed < brain.Definition.attackTelegraph ? Mathf.Lerp(1.3f, 4f, brain.StateElapsed / brain.Definition.attackTelegraph) : 1.8f;

    protected override void StunBegan() { Trail(claws, false); attacking = false; }

    protected override void Died()
    {
        Trail(claws, false);
        PlayOnce("Death", 45f, 0.05f);
        Sound(SoundCue.Ghost, 0.7f, 0.8f);
    }

    // Sau khi mặt nạ vỡ, thân khói co lại trong làn Hắc Sương.
    protected override void TickDead(float dt)
    {
        deadTime += dt;
        float k = Mathf.InverseLerp(1.1f, 1.5f, deadTime);
        if (k > 0f) transform.localScale = Vector3.one * Mathf.Max(0.01f, 1f - k);
    }

    private void AE_HitboxOn()
    {
        if (dead || !attacking) return;
        if (hitbox) hitbox.Open();
        Trail(claws, true);
        Spawn(slashFx, ActorPosition, ActorRotation);
        Sound(SoundCue.Slash, 0.6f, 0.85f);
    }

    private void AE_HitboxOff() { if (hitbox) hitbox.Close(); Trail(claws, false); }

    private void AE_MaskBreak()
    {
        if (!dead) return;
        Vector3 at = mask ? mask.position : transform.position + Vector3.up * 1.7f;
        Spawn(deathFx, transform.position + Vector3.up * 0.9f, transform.rotation);
        if (maskDebris) Instantiate(maskDebris, transform.position, transform.rotation).Launch(transform.forward * 0.5f, transform);
        if (mask) foreach (Renderer r in mask.GetComponentsInChildren<Renderer>()) r.enabled = false;
        SoundscapeRuntime.Play(SoundCue.Stone, at, 0.5f, 1.4f);
    }
}
