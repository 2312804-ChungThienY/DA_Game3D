using System;
using System.Collections;
using UnityEngine;

public sealed class BossHacSuongVuong : BossBase, IArenaBoss
{
    [SerializeField] private Chapter05P5Progress progress;
    [SerializeField] private HacSuongPhaseMechanic[] phaseMechanics = new HacSuongPhaseMechanic[4];
    private readonly HacSuongPhaseFlow flow = new HacSuongPhaseFlow();
    private Func<float, float> baseFilter;
    private uint restoreVersion;
    private int enteredPhase;
    public HacSuongPhaseFlow Flow => flow;
    public int Phase => flow.Phase;
    public EnemyHealth Health => health;
    public bool CanRunMechanic => isActiveAndEnabled && IsActive && flow.State == HacSuongPhaseFlow.PhaseState.Active && CanAct;
    public void BeginPhaseStun(float seconds, float damageCap)
    {
        if (!CanRunMechanic) return;
        StunDamageMultiplier = 1f;
        BeginStunWindow(seconds, damageCap);
    }
    public void ClearPhaseStun() { BeginStunWindow(0, 0); }
    public bool HasCurrentMechanic => phaseMechanics != null && phaseMechanics.Length == 4 &&
        phaseMechanics[Phase - 1] && phaseMechanics[Phase - 1].IsReady;

    // A loaded victory can keep this object inactive, so Awake/OnEnable may never run.
    public void RestoreDefeatedState()
    {
        if (progress && progress.IsDefeated && flow.State != HacSuongPhaseFlow.PhaseState.Defeated)
            flow.Restore(4, true);
    }

    protected override void Awake()
    {
        base.Awake();
        baseFilter = health.DamageFilter;
        health.DamageFilter = FilterPhaseDamage;
        if (!progress || phaseMechanics == null || phaseMechanics.Length != 4 || Mathf.Abs(health.Max - HacSuongPhaseFlow.HealthPerPhase) > .01f)
        { Debug.LogError($"{name}: thiếu cấu hình P5/120HP/bốn slot pha.", this); enabled = false; }
        Invulnerable = true;
    }
    protected override void OnEnable()
    {
        // Deliberately do not subscribe BossBase.OnDied: one depleted phase is not victory.
        if (!health || !progress) return;
        health.Died += PhaseDepleted;
        flow.Changed += ApplyFlow;
        worldState.Changed += ApplySnapshot;
        restoreVersion = worldState.RestoreVersion;
        ResetFromWorld();
    }
    protected override void OnDisable()
    {
        if (health) health.Died -= PhaseDepleted;
        flow.Changed -= ApplyFlow;
        if (worldState) worldState.Changed -= ApplySnapshot;
        LeaveMechanics();
        if (health) base.OnDisable();
        // OnEnable restarts from the saved phase. Publish the stopped state now so
        // the arena cannot retain a closed gate around an inactive encounter.
        if (progress)
        {
            bool defeated = progress.IsDefeated;
            flow.Restore(defeated ? 4 : Mathf.Clamp(progress.SavedPhase, 1, 4), defeated);
        }
    }
    protected override void Start()
    {
        player = FindAnyObjectByType<PlayerVitals>();
        playerMotor = player ? player.GetComponent<PlayerMotor>() : null;
        ResetFromWorld();
    }
    private float FilterPhaseDamage(float amount)
    {
        if (!CanAct || flow.State != HacSuongPhaseFlow.PhaseState.Active || !HasCurrentMechanic ||
            !phaseMechanics[Phase - 1].CanReceiveDamage) return 0;
        return baseFilter != null ? baseFilter(amount) : 0;
    }
    public new void Activate()
    {
        if (!isActiveAndEnabled || !CanAct || !progress.IsReady || !progress.CanEnter || progress.SavedPhase < 1 || progress.IsDefeated || IsActive) return;
        ResetFromWorld();
        if (flow.Activate()) base.Activate();
    }
    protected override IEnumerator RunAI()
    {
        // Lifecycle remains independent of the scene's real phase mechanics.
        while (flow.State != HacSuongPhaseFlow.PhaseState.Defeated)
        {
            flow.Tick(Time.deltaTime, CanAct, progress.SaveNextPhase);
            ApplyDamageGate();
            yield return null;
        }
    }
    private void PhaseDepleted(EnemyHealth source)
    {
        if (!flow.HealthDepleted()) return;
        Invulnerable = true;
        if (flow.State == HacSuongPhaseFlow.PhaseState.AwaitingVictorySave) RetryPendingSave();
    }
    public bool RetryPendingSave()
    {
        if (!CanAct || !flow.SavePending) return false;
        return flow.RetrySave(progress.SaveNextPhase, progress.SaveVictory);
    }
    private void ApplyFlow()
    {
        if (flow.State == HacSuongPhaseFlow.PhaseState.Active)
        {
            if (enteredPhase != Phase)
            {
                LeaveMechanics();
                enteredPhase = Phase;
                health.ResetToFull();
                if (HasCurrentMechanic) phaseMechanics[Phase - 1].EnterPhase(this);
            }
        }
        else LeaveMechanics();
        ApplyDamageGate();
    }
    private void ApplyDamageGate()
    {
        Invulnerable = flow.State != HacSuongPhaseFlow.PhaseState.Active || !HasCurrentMechanic ||
            !phaseMechanics[Phase - 1].CanReceiveDamage;
    }
    private void LeaveMechanics()
    {
        if (phaseMechanics != null) foreach (var mechanic in phaseMechanics) if (mechanic) mechanic.LeavePhase();
        foreach (var focus in GetComponentsInChildren<HacSuongFocusTarget>(true)) focus.ResetFocus();
        enteredPhase = 0;
    }
    private void ApplySnapshot()
    {
        if (progress.IsCommitting) { restoreVersion = worldState.RestoreVersion; return; }
        if (restoreVersion == worldState.RestoreVersion) return;
        restoreVersion = worldState.RestoreVersion;
        ResetFromWorld();
    }
    private void ResetFromWorld()
    {
        if (!progress || progress.IsCommitting) return;
        if (progress.IsDefeated) { flow.Restore(4, true); return; }
        base.ResetBoss();
        Invulnerable = true;
    }
    protected override void OnReset()
    {
        LeaveMechanics();
        if (phaseMechanics != null) foreach (var mechanic in phaseMechanics) if (mechanic) mechanic.ResetPhase();
        flow.Restore(Mathf.Clamp(progress.SavedPhase, 1, 4), false);
        Invulnerable = true;
    }
}
