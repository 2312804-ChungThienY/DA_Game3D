using UnityEngine;

// C5 presentation only. Native boss/health/phase components remain the sole gameplay owners.
[DefaultExecutionOrder(500), DisallowMultipleComponent]
public sealed class C5BossVisualPresentation : MonoBehaviour
{
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private EnemyHealth health;
    [SerializeField] private HacSuongShieldPhase shield;
    [SerializeField] private HacSuongAirPhase air;
    [SerializeField] private WorldStateStore world;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject defeatedRoot;
    [SerializeField] private Animator defeatedAnimator;
    [SerializeField] private Transform shieldOrbit;
    [SerializeField] private ParticleSystem shieldBreakFx, transitionFx, orbFx, airFx, hitFx, defeatedFx;

    private Vector3 previousPosition;
    private uint restoreVersion;
    private float previousHealth, hurtUntil, releaseUntil, defeatedUntil;
    private int previousOrbs, previousSlams, previousStuns;
    private bool previousShield, engaged, defeatPlayed;
    private HacSuongPhaseFlow.PhaseState previousFlow;
    public string VisualState { get; private set; }
    public int HitVisuals { get; private set; }
    public int ShieldBreakVisuals { get; private set; }
    public int PhaseVisuals { get; private set; }
    public int OrbVisuals { get; private set; }
    public int WindVisuals { get; private set; }
    public int DefeatedVisuals { get; private set; }
    public bool DefeatedVisualPlaying => defeatedRoot && defeatedRoot.activeSelf;

    private void Awake()
    {
        if (!boss || !health || !shield || !air || !world || !animator || !defeatedRoot || !defeatedAnimator)
        {
            Debug.LogError("C5 boss presentation: missing visual/native reference.", this);
            enabled = false;
            return;
        }
        animator.applyRootMotion = false;
        defeatedAnimator.applyRootMotion = false;
    }

    private void OnEnable()
    {
        if (!boss || !health || !world) return;
        health.Changed += OnHealth;
        boss.Flow.Changed += OnFlow;
        ResetPresentation();
    }

    private void OnDisable()
    {
        if (health) health.Changed -= OnHealth;
        if (boss) boss.Flow.Changed -= OnFlow;
        if (defeatedRoot) defeatedRoot.SetActive(false);
        ClearEffects();
    }

    private void ClearEffects()
    {
        Clear(shieldBreakFx); Clear(transitionFx); Clear(orbFx);
        Clear(airFx); Clear(hitFx); Clear(defeatedFx);
    }

    private static void Clear(ParticleSystem fx)
    {
        if (fx) fx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private static void Burst(ParticleSystem fx, Vector3 position, int count)
    {
        if (!fx) return;
        fx.transform.position = position;
        if (!fx.isPlaying) fx.Play();
        fx.Emit(count);
    }

    private void ResetPresentation()
    {
        restoreVersion = world.RestoreVersion;
        previousPosition = boss.transform.position;
        previousHealth = health.Current;
        previousOrbs = shield.OrbsLaunched;
        previousSlams = air.SlamsLaunched;
        previousStuns = air.StunsTriggered;
        previousShield = boss.Phase == 1 && shield.Running && shield.ShieldClosed;
        previousFlow = boss.Flow.State;
        hurtUntil = releaseUntil = 0;
        engaged = defeatPlayed = false;
        if (defeatedRoot) defeatedRoot.SetActive(false);
        ClearEffects();
        VisualState = null;
        if (animator && animator.gameObject.activeInHierarchy)
        {
            animator.Rebind();
            animator.Update(0);
        }
    }

    private void OnHealth()
    {
        if (!world || restoreVersion != world.RestoreVersion) return;
        if (health.Current < previousHealth && health.Current > 0 && boss.CanRunMechanic)
        {
            hurtUntil = Time.time + .3f;
            HitVisuals++;
            Burst(hitFx, boss.transform.position + Vector3.up * 2.6f, 8);
        }
        previousHealth = health.Current;
    }

    private void OnFlow()
    {
        if (!world || restoreVersion != world.RestoreVersion)
        {
            if (world) ResetPresentation();
            return;
        }
        var state = boss.Flow.State;
        if (state == HacSuongPhaseFlow.PhaseState.Transition && previousFlow != state)
        {
            PhaseVisuals++;
            Burst(transitionFx, boss.transform.position + Vector3.up * 2.7f, 16);
        }
        // A restored victory never replays death. This hook waits for a live encounter's committed defeat.
        if (state == HacSuongPhaseFlow.PhaseState.Defeated && engaged && !defeatPlayed)
            BeginDefeatedVisual();
        previousFlow = state;
    }

    private void BeginDefeatedVisual()
    {
        defeatPlayed = true;
        DefeatedVisuals++;
        defeatedRoot.transform.SetPositionAndRotation(boss.transform.position, boss.transform.rotation);
        defeatedRoot.SetActive(true);
        defeatedAnimator.speed = 1;
        defeatedAnimator.Play("Defeated", 0, 0);
        defeatedUntil = Time.time + 1.8f;
        Burst(defeatedFx, boss.transform.position + Vector3.up * 2.3f, 18);
    }

    private void LateUpdate()
    {
        if (!boss || !health || !world || !animator) return;
        if (restoreVersion != world.RestoreVersion) ResetPresentation();
        bool playing = Time.timeScale > 0 && (!AppRoot.Instance ||
            AppRoot.Instance.Session.State == GameSession.SessionState.Playing);
        animator.speed = playing ? 1 : 0;
        if (defeatedAnimator) defeatedAnimator.speed = playing ? 1 : 0;
        if (DefeatedVisualPlaying && Time.time >= defeatedUntil) defeatedRoot.SetActive(false);
        if (!playing) { previousPosition = boss.transform.position; return; }

        var delta = boss.transform.position - previousPosition;
        delta.y = 0;
        bool moving = Time.deltaTime > 0 && delta.sqrMagnitude > .000001f;
        previousPosition = boss.transform.position;
        var flow = boss.Flow.State;
        if (flow == HacSuongPhaseFlow.PhaseState.Active || flow == HacSuongPhaseFlow.PhaseState.Transition)
            engaged = true;

        bool closed = boss.Phase == 1 && shield.Running && shield.ShieldClosed;
        if (previousShield && !closed && boss.Phase == 1 && shield.Running)
        {
            ShieldBreakVisuals++;
            Burst(shieldBreakFx, boss.transform.position + Vector3.up * 2.5f, 14);
        }
        previousShield = closed;
        if (closed && shieldOrbit) shieldOrbit.Rotate(0, 12 * Time.deltaTime, 0, Space.Self);
        if (shield.OrbsLaunched > previousOrbs)
        {
            OrbVisuals++;
            releaseUntil = Time.time + .3f;
            Burst(orbFx, boss.transform.position + Vector3.up * 2 + boss.transform.forward * 1.1f, 8);
        }
        previousOrbs = shield.OrbsLaunched;
        if (air.SlamsLaunched > previousSlams || air.StunsTriggered > previousStuns)
        {
            WindVisuals++;
            Burst(airFx, boss.transform.position + Vector3.up * .2f, 14);
        }
        previousSlams = air.SlamsLaunched;
        previousStuns = air.StunsTriggered;

        string next = ResolveState(flow, boss.Phase, shield.ActionState, air.State,
            Time.time < hurtUntil, moving, Time.time < releaseUntil);
        if (next != VisualState && animator.gameObject.activeInHierarchy)
        {
            VisualState = next;
            animator.CrossFadeInFixedTime(next, .055f, 0, 0);
        }
    }

    public static string ResolveState(HacSuongPhaseFlow.PhaseState flow, int phase,
        string action, HacSuongAirPhase.AirState airState, bool hurt, bool moving, bool release)
    {
        if (flow == HacSuongPhaseFlow.PhaseState.Transition ||
            flow == HacSuongPhaseFlow.PhaseState.AwaitingPhaseSave ||
            flow == HacSuongPhaseFlow.PhaseState.AwaitingVictorySave) return "Transition";
        if (flow != HacSuongPhaseFlow.PhaseState.Active) return "Idle";
        if (phase == 1)
        {
            if (action == "CleaveTelegraph") return "CleaveWindup";
            if (action == "CleaveActive") return "CleaveStrike";
            if (action == "OrbTelegraph") return "OrbCharge";
            if (hurt) return "Hit";
            if (release) return "OrbRelease";
            return moving ? "Glide" : "Idle";
        }
        if (phase == 2)
        {
            switch (airState)
            {
                case HacSuongAirPhase.AirState.Ascending:
                case HacSuongAirPhase.AirState.Returning: return "AirRise";
                case HacSuongAirPhase.AirState.SlamTelegraph: return "SlamWindup";
                case HacSuongAirPhase.AirState.Diving: return "SlamDive";
                case HacSuongAirPhase.AirState.SlamActive: return "SlamLand";
                case HacSuongAirPhase.AirState.Landed: return hurt ? "Hit" : "SlamLand";
                case HacSuongAirPhase.AirState.FallingToStun:
                case HacSuongAirPhase.AirState.Stunned: return "Stun";
                default: return "AirHover";
            }
        }
        // Missing Earth/Water mechanics do not receive pretend attacks or support VFX.
        return "Idle";
    }
}
