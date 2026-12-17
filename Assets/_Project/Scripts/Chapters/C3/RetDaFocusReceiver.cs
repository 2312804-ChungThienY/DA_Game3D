using UnityEngine;

// Đầu Rết Đá nhận chiếu Focus khi đang kẹt: đủ 1 giây liên tục thì bị làm yếu (spec C3 mục 2).
public class RetDaFocusReceiver : MonoBehaviour, IEnemyLanternTarget
{
    [SerializeField] private BossRetDa boss;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private float requiredTime = 1f;
    [SerializeField] private float graceTime = 0.25f;

    private float progress, lastFocusTime = float.NegativeInfinity;

    public Transform AimPoint => aimPoint;
    public float Progress => Mathf.Clamp01(progress / requiredTime);
    public bool CanReceiveFocus => isActiveAndEnabled && aimPoint != null && boss != null && boss.IsActive &&
                                   boss.State == BossRetDa.RetState.Stuck && !boss.IsWeakened;

    private void Awake()
    {
        if (boss != null && aimPoint != null && requiredTime > 0f) return;
        Debug.LogError($"{name}: RetDaFocusReceiver thiếu Boss hoặc AimPoint.", this);
        enabled = false;
    }

    public void ReceiveFocus(float deltaTime)
    {
        if (!CanReceiveFocus || !(deltaTime > 0f) || Time.timeScale <= 0f) return;
        if (Time.time - lastFocusTime > graceTime) progress = 0f;
        lastFocusTime = Time.time;
        progress += deltaTime;
        if (progress >= requiredTime) boss.Weaken();
    }

    public void ResetProgress()
    {
        progress = 0f;
        lastFocusTime = float.NegativeInfinity;
    }
}
