// Transient attempt only. Never exported to WorldSnapshot or SaveData.
public sealed class EscapeRunState
{
    public enum RunState { Locked, Waiting, Running, Failed, Exited }
    public const float Duration = 90;
    public RunState State { get; private set; } = RunState.Locked;
    public float Remaining { get; private set; } = Duration;
    public int Completed { get; private set; }
    public void Reset(bool bossDefeated)
    { State = bossDefeated ? RunState.Waiting : RunState.Locked; Remaining = Duration; Completed = 0; }
    public bool Start(bool bossDefeated)
    {
        if (!bossDefeated || (State != RunState.Waiting && State != RunState.Locked)) return false;
        Remaining = Duration; Completed = 0; State = RunState.Running; return true;
    }
    public bool Complete(int stage, bool verified)
    {
        if (State != RunState.Running || !verified || stage != Completed + 1 || stage > 4) return false;
        Completed = stage; return true;
    }
    public bool Tick(float seconds, bool canAct)
    {
        if (State != RunState.Running || !canAct || seconds <= 0 || float.IsNaN(seconds) || float.IsInfinity(seconds)) return false;
        Remaining = System.Math.Max(0, Remaining - seconds);
        if (Remaining > 0) return false;
        State = RunState.Failed; return true;
    }
    public bool Exit(bool validatedExit)
    {
        if (State != RunState.Running || Completed != 4 || Remaining <= 0 || !validatedExit) return false;
        State = RunState.Exited; return true;
    }
}
