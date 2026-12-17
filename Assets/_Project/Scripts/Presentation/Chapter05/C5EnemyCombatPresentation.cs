using UnityEngine;

// Additive C5-only hit/charge dust. Existing AI, rigs, animations and stun stars own their behavior.
[DefaultExecutionOrder(450), DisallowMultipleComponent]
public sealed class C5EnemyCombatPresentation : MonoBehaviour
{
    [SerializeField] private EnemyHealth health;
    [SerializeField] private ThrowerBrain thrower;
    [SerializeField] private StoneGuardian guardian;
    [SerializeField] private ParticleSystem sparks;
    private float previousHealth;
    private ThrowerBrain.ThrowerState previousThrower;
    private StoneGuardian.GuardianState previousGuardian;
    public int HitVisuals { get; private set; }
    public int ChargeVisuals { get; private set; }

    private void OnEnable()
    {
        if (!health) return;
        previousHealth = health.Current;
        health.Changed += OnHealth;
        if (thrower) previousThrower = thrower.State;
        if (guardian) previousGuardian = guardian.State;
    }
    private void OnDisable()
    {
        if (health) health.Changed -= OnHealth;
        if (sparks) sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
    private void OnHealth()
    {
        if (health.Current < previousHealth && sparks)
        {
            HitVisuals++;
            sparks.transform.position = health.transform.position + Vector3.up * 1.2f;
            if (!sparks.isPlaying) sparks.Play();
            sparks.Emit(health.IsDead ? 12 : 6);
        }
        previousHealth = health.Current;
    }
    private void LateUpdate()
    {
        if (!health || health.IsDead || !sparks || Time.timeScale <= 0) return;
        bool charge = thrower && thrower.State == ThrowerBrain.ThrowerState.Aim && previousThrower != thrower.State;
        charge |= guardian && (guardian.State == StoneGuardian.GuardianState.Slam ||
            guardian.State == StoneGuardian.GuardianState.Sweep) && previousGuardian != guardian.State;
        if (charge)
        {
            ChargeVisuals++;
            sparks.transform.position = health.transform.position + Vector3.up * (thrower ? 1.5f : .2f);
            if (!sparks.isPlaying) sparks.Play();
            sparks.Emit(5);
        }
        if (thrower) previousThrower = thrower.State;
        if (guardian) previousGuardian = guardian.State;
    }
}
