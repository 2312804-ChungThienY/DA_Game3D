using UnityEngine;

// Hắc Ảnh Ném: khối đá Đông Sơn nằm trên tay F0–F18, rời tay F19 (ThrowerBrain sinh đạn); cận chiến F10–F15 (H28).
public sealed class HacAnhNemVisual : DongSonCreatureVisual
{
    [SerializeField] private GameObject stone;
    [SerializeField] private GameObject releaseFx;
    [SerializeField] private GameObject meleeFx;
    [SerializeField] private TrailRenderer[] claws;
    [SerializeField] private ParticleSystem chargeFx;

    private ThrowerBrain brain;
    private ThrowerBrain.ThrowerState last = ThrowerBrain.ThrowerState.Idle;
    private float idleTime, deadTime;

    protected override string Prefix => "Nem_";
    protected override bool Attacking => brain && (brain.State == ThrowerBrain.ThrowerState.Aim || brain.State == ThrowerBrain.ThrowerState.Melee);

    protected override void Bind() { brain = health.GetComponent<ThrowerBrain>(); Trail(claws, false); Hold(false); }

    protected override void Tick(float dt)
    {
        ThrowerBrain.ThrowerState s = brain.State;
        if (s != last)
        {
            bool thrown = last == ThrowerBrain.ThrowerState.Aim && s == ThrowerBrain.ThrowerState.Cooldown && brain.StateElapsed < 0.2f;
            last = s;
            Trail(claws, false);
            if (s == ThrowerBrain.ThrowerState.Aim) { PlayOnce("Throw", 48f, 0.06f); Hold(true); Sound(SoundCue.Ghost, 0.3f, 1.2f); }
            else if (s == ThrowerBrain.ThrowerState.Melee) { PlayOnce("Melee", 28f, 0.05f); Hold(false); }
            else
            {
                if (thrown) Spawn(releaseFx, stone ? stone.transform.position : ActorPosition + Vector3.up * 1.6f, ActorRotation);
                else if (Clip == "Throw" && ClipFrame < 17f) Loop("Idle", 0.15f);   // mất dấu An khi đang nhắm
                Hold(false);
            }
        }
        if (Attacking || Busy) return;
        idleTime += dt;
        if (s == ThrowerBrain.ThrowerState.Idle && idleTime % 6f > 3f) Loop("Perch", 0.25f);
        else Loop("Idle", 0.2f);
    }

    private void Hold(bool on)
    {
        if (stone) stone.SetActive(on);
        if (!chargeFx) return;
        if (on) chargeFx.Play(true); else chargeFx.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    protected override float Charge() => last == ThrowerBrain.ThrowerState.Aim ? Mathf.Lerp(1.3f, 4f, brain.StateElapsed / brain.AimDuration) : last == ThrowerBrain.ThrowerState.Melee ? 2.5f : 1f;
    protected override void StunBegan() { last = ThrowerBrain.ThrowerState.Stunned; Hold(false); Trail(claws, false); }

    protected override void Died()
    {
        Hold(false);
        Trail(claws, false);
        PlayOnce("Death", 42f, 0.05f);
        Sound(SoundCue.Ghost, 0.7f, 1.1f);
    }

    protected override void TickDead(float dt)
    {
        deadTime += dt;
        float k = Mathf.InverseLerp(1f, 1.4f, deadTime);
        if (k > 0f) transform.localScale = Vector3.one * Mathf.Max(0.01f, 1f - k);
    }

    private void AE_Melee()
    {
        if (dead || last != ThrowerBrain.ThrowerState.Melee) return;
        Trail(claws, true);
        Spawn(meleeFx, ActorPosition, ActorRotation);
    }

    private void AE_MeleeEnd() => Trail(claws, false);
    private void AE_Dissolve() { if (dead) Spawn(deathFx, transform.position + Vector3.up * 0.8f, transform.rotation); }
}
