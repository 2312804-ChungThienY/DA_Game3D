using UnityEngine;

// C5 extension point for future light/wind/earth/water implementations.
// An empty slot fails closed; stage A never substitutes a different ability.
public abstract class HacSuongPhaseMechanic : MonoBehaviour
{
    public abstract bool IsReady { get; }
    public abstract bool CanReceiveDamage { get; }
    public virtual void EnterPhase(BossHacSuongVuong boss) { }
    public virtual void LeavePhase() { }
    public virtual void ResetPhase() { }
}
