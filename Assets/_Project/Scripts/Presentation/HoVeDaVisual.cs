using UnityEngine;

// Hộ Vệ Đá Kim Quy: chỉ đánh bằng hai nắm tay. Giáng tay chạm đất F25, đấm F19 (H15).
// Bộ clip SG_* của hồ sơ ML-Agents: ngủ, thức tỉnh, bước ngang, lùi, xoay, yếu 4 giây, choáng 2 giây, gầm miễn choáng.
// Báo đòn bằng dáng người, lõi ngọc và rune sáng dần; không có vòng báo trên nền.
public sealed class HoVeDaVisual : DongSonCreatureVisual
{
    [SerializeField] private GameObject slamFx;
    [SerializeField] private GameObject punchFx;
    [SerializeField] private GameObject stepFx;
    [SerializeField] private FolkDebris debris;
    [SerializeField] private TrailRenderer[] punchTrails;
    [SerializeField] private ParticleSystem[] chargeFx;
    [SerializeField] private float strideSpeed = 2.4f;

    [Header("Hồ sơ ML-Agents")]
    [SerializeField] private GameObject coreFx;
    [SerializeField] private GameObject roarFx;
    [SerializeField] private ParticleSystem immuneFx;
    [SerializeField] private Transform core;
    [Tooltip("Lớp vẽ cộng thêm mạch nứt vàng khi bị làm yếu.")]
    [SerializeField] private Material crackMaterial;
    [SerializeField] private Renderer[] cracked;

    private const float StrafeSpeed = 2f, BackSpeed = 1.7f;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly Color CrackColor = new Color(3.4f, 1.9f, 0.5f);
    private StoneGuardian guardian;
    private StoneGuardian.GuardianState last = StoneGuardian.GuardianState.Dormant;
    private Vector3 drift;
    private float crack;
    private bool ignited, crackOn;
    private MaterialPropertyBlock crackBlock;

    protected override string Prefix => "HoVe_";
    protected override bool Attacking => guardian && (guardian.State == StoneGuardian.GuardianState.Slam || guardian.State == StoneGuardian.GuardianState.Sweep);
    protected override bool CanFlinch => guardian && guardian.State == StoneGuardian.GuardianState.Chase;
    protected override SoundCue HitCue => SoundCue.Stone;
    protected override float HurtFrames => 14f;
    // Choáng theo trạng thái của trùm: một clip 60 khung liền mạch rồi tới tiếng gầm.
    protected override bool IsStunned => false;

    protected override void Bind() { guardian = health.GetComponent<StoneGuardian>(); Trail(punchTrails, false); crackBlock = new MaterialPropertyBlock(); }

    protected override void Tick(float dt)
    {
        StoneGuardian.GuardianState s = guardian.State;
        drift = Vector3.Lerp(drift, guardian.LocalVelocity, 1f - Mathf.Exp(-10f * dt));
        if (s != last)
        {
            last = s;
            Trail(punchTrails, false);
            Charging(false);
            switch (s)
            {
                case StoneGuardian.GuardianState.Slam: PlayOnce("Slam", 62f, 0.08f); Charging(true); Sound(SoundCue.Stone, 0.5f, 0.7f); break;
                case StoneGuardian.GuardianState.Sweep: PlayOnce("Punch", 48f, 0.08f, 1f); Charging(true); Trail(punchTrails, true); Sound(SoundCue.Stone, 0.4f, 0.85f); break;
                case StoneGuardian.GuardianState.Awaken: ignited = false; PlayOnce("SG_Awaken", 45f, 0.1f); Sound(SoundCue.Stone, 0.5f, 0.6f); break;
                case StoneGuardian.GuardianState.Stunned: PlayOnce("SG_Stunned", 60f, 0.05f); Sound(SoundCue.Stunned, 0.65f); break;
                case StoneGuardian.GuardianState.Roar: PlayOnce("SG_ImmunityRoar", 24f, 0.06f); break;
            }
        }
        Immune(guardian.Lantern.StunImmunityRemaining > 0f && s != StoneGuardian.GuardianState.Stunned && s != StoneGuardian.GuardianState.Dormant);
        Cracks(dt, guardian.Lantern.IsWeakened);
        if (s == StoneGuardian.GuardianState.Dormant) { Loop("SG_Dormant", 0.2f); return; }
        if (s != StoneGuardian.GuardianState.Chase || Busy) return;
        float side = Mathf.Abs(drift.x);
        if (side > 0.45f && side > Mathf.Abs(drift.z) * 0.8f) Loop(drift.x > 0f ? "SG_Strafe_R" : "SG_Strafe_L", 0.16f, Mathf.Clamp(drift.magnitude / StrafeSpeed, 0.55f, 1.35f));
        else if (drift.z < -0.35f) Loop("SG_Backstep", 0.16f, Mathf.Clamp(drift.magnitude / BackSpeed, 0.55f, 1.35f));
        else if (speed > 0.3f) Loop("Walk", 0.18f, Mathf.Clamp(speed / strideSpeed, 0.6f, 1.5f));
        else if (Mathf.Abs(turn) > 50f) PlayOnce("SG_TurnYaw", 22f, 0.12f);
        else Loop(guardian.Lantern.IsWeakened ? "SG_Weakened_Loop" : "Idle", 0.22f);
    }

    protected override float Charge()
    {
        if (last == StoneGuardian.GuardianState.Dormant) return 0.08f;
        if (last == StoneGuardian.GuardianState.Awaken) return ignited ? 1.6f : 0.08f;
        if (last == StoneGuardian.GuardianState.Stunned) return 0.4f + 0.3f * Mathf.Sin(Time.time * 21f);
        if (last == StoneGuardian.GuardianState.Roar) return 2.6f;
        if (!Attacking) return 1f;
        float k = guardian.StateElapsed / guardian.AttackWindup;
        return k < 1f ? Mathf.Lerp(1.4f, 5f, k) : 2.2f;
    }

    // ------------------------------------------------------------ mạch nứt vàng
    private void Cracks(float dt, bool on)
    {
        crack = Mathf.MoveTowards(crack, on ? 1f : 0f, dt * (on ? 5f : 2f));
        if (cracked == null || crackMaterial == null) return;
        if (crack > 0f != crackOn)
        {
            crackOn = crack > 0f;
            foreach (Renderer r in cracked)
            {
                if (!r) continue;
                Material body = r.sharedMaterials[0];
                r.sharedMaterials = crackOn ? new[] { body, crackMaterial } : new[] { body };
            }
        }
        if (!crackOn) return;
        crackBlock.SetColor(BaseColorId, CrackColor * (crack * (0.8f + 0.2f * Mathf.Sin(Time.time * 7f))));
        foreach (Renderer r in cracked) if (r) r.SetPropertyBlock(crackBlock, 1);
    }

    private void Immune(bool on)
    {
        if (immuneFx == null || immuneFx.isEmitting == on) return;
        if (on) immuneFx.Play(true); else immuneFx.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void Charging(bool on)
    {
        if (chargeFx == null) return;
        foreach (ParticleSystem p in chargeFx)
            if (p) { if (on) p.Play(true); else p.Stop(true, ParticleSystemStopBehavior.StopEmitting); }
    }

    protected override void Died()
    {
        Trail(punchTrails, false);
        Charging(false);
        Immune(false);
        Cracks(10f, false);
        PlayOnce("Death", 60f, 0.06f);
        Sound(SoundCue.Stone, 0.8f, 0.7f);
    }

    private Vector3 Ground(Vector3 p) { p.y = ActorPosition.y + 0.03f; return p; }

    // ------------------------------------------------------------ Animation Event
    private void AE_CoreIgnite()
    {
        if (dead || last != StoneGuardian.GuardianState.Awaken) return;
        ignited = true;
        Spawn(coreFx, (core ? core.position : ActorPosition + Vector3.up * 1.6f) + ActorRotation * Vector3.forward * 0.6f, ActorRotation);
        Sound(SoundCue.Slam, 0.55f, 0.6f);
    }

    private void AE_Roar()
    {
        if (dead || last != StoneGuardian.GuardianState.Roar) return;
        Spawn(roarFx, Ground(ActorPosition), ActorRotation);
        Sound(SoundCue.Stone, 0.9f, 0.5f);
    }

    private void AE_Kneel() { if (!dead && last == StoneGuardian.GuardianState.Stunned) { Spawn(stepFx, Ground(ActorPosition), ActorRotation); Sound(SoundCue.Slam, 0.4f, 0.8f); } }

    private void AE_Slam()
    {
        if (dead || !Attacking) return;
        Charging(false);
        Spawn(slamFx, Ground(guardian.SlamPoint), ActorRotation);
    }

    private void AE_Punch()
    {
        if (dead || !Attacking) return;
        Charging(false);
        Spawn(punchFx, ActorPosition, ActorRotation);
    }

    private void AE_PunchEnd() => Trail(punchTrails, false);

    private void AE_Step()
    {
        if (dead || speed < 0.3f && last == StoneGuardian.GuardianState.Chase) return;
        Spawn(stepFx, Ground(ActorPosition + ActorRotation * Vector3.forward * 0.4f), ActorRotation);
        Sound(SoundCue.Stone, 0.26f, 0.75f);
    }

    private void AE_Fall() { if (dead) Sound(SoundCue.Slam, 0.6f, 0.8f); }

    private void AE_Shatter()
    {
        if (!dead) return;
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        Spawn(deathFx, transform.position, transform.rotation);
        if (debris) Instantiate(debris, transform.position, transform.rotation).Launch(Vector3.down * 0.8f, transform);
        Sound(SoundCue.Slam, 0.75f, 0.7f);
    }
}
