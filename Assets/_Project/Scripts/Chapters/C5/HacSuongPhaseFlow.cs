using System;

// Scene-independent C5 lifecycle. Persistence callbacks must commit before returning true.
public sealed class HacSuongPhaseFlow
{
    public const float HealthPerPhase = 120f;
    public const float TransitionSeconds = 3f;
    public enum PhaseState { Dormant, Active, Transition, AwaitingPhaseSave, AwaitingVictorySave, Defeated }
    public int Phase { get; private set; } = 1;
    public PhaseState State { get; private set; } = PhaseState.Dormant;
    public float TransitionRemaining { get; private set; }
    public bool SavePending => State == PhaseState.AwaitingPhaseSave || State == PhaseState.AwaitingVictorySave;
    public event Action Changed;

    public void Restore(int phase, bool defeated)
    {
        if (phase < 1 || phase > 4 || (defeated && phase != 4)) throw new ArgumentOutOfRangeException(nameof(phase));
        Phase = phase;
        TransitionRemaining = 0;
        State = defeated ? PhaseState.Defeated : PhaseState.Dormant;
        Changed?.Invoke();
    }

    public bool Activate()
    {
        if (State != PhaseState.Dormant) return false;
        State = PhaseState.Active;
        Changed?.Invoke();
        return true;
    }

    public bool HealthDepleted()
    {
        if (State != PhaseState.Active) return false;
        if (Phase == 4) State = PhaseState.AwaitingVictorySave;
        else { State = PhaseState.Transition; TransitionRemaining = TransitionSeconds; }
        Changed?.Invoke();
        return true;
    }

    public void Tick(float deltaTime, bool canAct, Func<int, bool> savePhase)
    {
        if (State != PhaseState.Transition || !canAct || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime <= 0) return;
        TransitionRemaining = Math.Max(0, TransitionRemaining - deltaTime);
        if (TransitionRemaining > 0) return;
        State = PhaseState.AwaitingPhaseSave;
        RetrySave(savePhase, null);
    }

    public bool RetrySave(Func<int, bool> savePhase, Func<bool> saveVictory)
    {
        if (State == PhaseState.AwaitingPhaseSave)
        {
            if (savePhase == null || !savePhase(Phase + 1)) { Changed?.Invoke(); return false; }
            Phase++;
            State = PhaseState.Active;
        }
        else if (State == PhaseState.AwaitingVictorySave)
        {
            if (saveVictory == null || !saveVictory()) { Changed?.Invoke(); return false; }
            State = PhaseState.Defeated;
        }
        else return false;
        Changed?.Invoke();
        return true;
    }
}
