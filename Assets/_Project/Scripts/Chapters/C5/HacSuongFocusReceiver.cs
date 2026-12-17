using UnityEngine;

// Lõi Trống Đồng trước ngực Hắc Sương Vương: rọi Đèn Sen liên tục 1,5 giây thì choáng lộ lõi. Mất chiếu quá thời gian ân hạn thì đếm lại.
public class HacSuongFocusReceiver : MonoBehaviour, IEnemyLanternTarget
{
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private float requiredTime = 1.5f;
    [SerializeField] private float graceTime = 0.25f;

    private float progress, lastFocusTime = float.NegativeInfinity;

    public Transform AimPoint => aimPoint;
    public float Progress => Time.time - lastFocusTime > graceTime ? 0f : Mathf.Clamp01(progress / requiredTime);
    public bool CanReceiveFocus => isActiveAndEnabled && boss != null && boss.CanBeStunned;

    private void Awake()
    {
        if (boss != null && aimPoint != null) return;
        Debug.LogError($"{name}: HacSuongFocusReceiver thiếu Boss hoặc AimPoint.", this);
        enabled = false;
    }

    public void ReceiveFocus(float deltaTime)
    {
        if (!CanReceiveFocus || !(deltaTime > 0f) || Time.timeScale <= 0f) return;
        if (Time.time - lastFocusTime > graceTime) progress = 0f;
        lastFocusTime = Time.time;
        progress += deltaTime;
        if (progress >= requiredTime) { boss.Expose(); ResetProgress(); }
    }

    public void ResetProgress()
    {
        progress = 0f;
        lastFocusTime = float.NegativeInfinity;
    }
}
