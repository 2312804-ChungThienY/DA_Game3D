using UnityEngine;

[DefaultExecutionOrder(200)]
public sealed class HacSuongFocusTarget : MonoBehaviour, IEnemyLanternTarget
{
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private HacSuongShieldPhase shield;
    [SerializeField] private HacSuongAirPhase air;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private CharacterController playerCollider;
    private Collider targetCollider;
    private float progress, lastFocus = float.NegativeInfinity;
    public Transform AimPoint => aimPoint;
    public float Progress => progress;
    public bool CanReceiveFocus => isActiveAndEnabled && boss && boss.CanRunMechanic &&
        ((boss.Phase == 1 && shield.Running && shield.ShieldClosed) || (boss.Phase == 2 && air.CanBeFocused));
    private void Awake()
    {
        targetCollider = GetComponent<Collider>();
        if (!boss || !shield || !air || !aimPoint || !playerCollider || !targetCollider)
        { Debug.LogError($"{name}: thiếu bia chiếu boss P5.", this); enabled = false; }
    }
    private void FixedUpdate()
    { if (targetCollider && playerCollider && targetCollider.enabled && playerCollider.enabled && !Physics.GetIgnoreCollision(playerCollider, targetCollider)) Physics.IgnoreCollision(playerCollider, targetCollider, true); }
    private void LateUpdate()
    { if (Time.timeScale > 0 && (!CanReceiveFocus || Time.time - lastFocus > .25f)) progress = 0; }
    public void ReceiveFocus(float deltaTime)
    {
        if (!CanReceiveFocus || Time.timeScale <= 0 || deltaTime <= 0 || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime)) return;
        if (Time.time - lastFocus > .25f + Time.deltaTime) progress = 0;
        lastFocus = Time.time; progress += deltaTime;
        if (progress < (boss.Phase == 1 ? 2 : 1.5f)) return;
        if (boss.Phase == 1) shield.BreakShield(); else air.RequestFocusStun();
        progress = 0;
    }
    public void ResetFocus() { progress = 0; lastFocus = float.NegativeInfinity; }
    private void OnDisable() => ResetFocus();
}
