using UnityEngine;

// Future Earth/Water components must prove their real puzzle state through these C5 slots.
// A missing slot always fails closed; no placeholder implements this contract.
public abstract class EscapeChallengeProof : MonoBehaviour
{
    public abstract bool IsReady { get; }
    public abstract bool IsSatisfied { get; }
    public abstract void ResetAttempt();
}
