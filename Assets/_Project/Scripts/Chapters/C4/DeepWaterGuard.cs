using UnityEngine;

// An không bơi (spec C4 mục 2): nhớ chỗ khô gần nhất; nước ngập quá 1,2 m thì đưa An về đó, trừ 10 máu.
// Lần trừ máu này không bao giờ giết An.
public class DeepWaterGuard : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private float deepDepth = 1.2f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float checkInterval = 0.25f;
    [SerializeField] private ParticleSystem splash;

    private PlayerMotor motor;
    private PlayerVitals vitals;
    private Quaternion safeRotation;
    private float nextCheck, nextRescue;
    private uint restoreVersion;

    public Vector3 LastSafePosition { get; private set; }
    public int RescueCount { get; private set; }

    private void Start()
    {
        motor = FindAnyObjectByType<PlayerMotor>();
        vitals = motor != null ? motor.GetComponent<PlayerVitals>() : null;
        if (vitals == null || worldState == null)
        {
            Debug.LogError($"{name}: DeepWaterGuard thiếu WorldState hoặc An.", this);
            enabled = false;
            return;
        }
        MarkHere();
    }

    private void MarkHere()
    {
        restoreVersion = worldState.RestoreVersion;
        LastSafePosition = motor.transform.position;
        safeRotation = motor.transform.rotation;
    }

    private void LateUpdate()
    {
        // Vừa tải bản lưu: chỗ an toàn đầu tiên là điểm xuất hiện của mốc.
        if (worldState.RestoreVersion != restoreVersion) MarkHere();
        if (Time.timeScale <= 0f || vitals.IsDead) return;

        Vector3 feet = motor.transform.position;
        WaterBody here = null;
        foreach (WaterBody body in WaterBody.Active)
            if (body.Contains(feet)) { here = body; break; }

        // Nước đang rút thì sắp cạn: An nhảy xuống đáy sớm không bị kéo lên.
        if (here != null && !here.IsFalling && here.DepthAt(feet) > deepDepth && Time.time >= nextRescue)
        {
            Rescue(feet, here.SurfaceY);
            return;
        }
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + checkInterval;
        if (!motor.IsGrounded || !IsSafe(feet, here)) return;
        LastSafePosition = feet;
        safeRotation = motor.transform.rotation;
    }

    // Chỗ khô thật sự: không trên bè hay ô đất (đều có thể đổi chỗ), và mức Cao nhất cũng không ngập sâu.
    private bool IsSafe(Vector3 feet, WaterBody here)
    {
        if (here != null && (here.DepthAt(feet) > 0f || here.HighestY - feet.y > deepDepth - 0.1f)) return false;
        return Physics.Raycast(feet + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 0.7f, 1 << 3, QueryTriggerInteraction.Ignore) &&
               hit.collider.GetComponentInParent<FloatingPlatform>() == null && hit.collider.GetComponentInParent<EarthTile>() == null;
    }

    private void Rescue(Vector3 feet, float surface)
    {
        nextRescue = Time.time + 1f;
        RescueCount++;
        if (splash != null)
        {
            splash.transform.position = new Vector3(feet.x, surface, feet.z);
            splash.Play();
        }
        SoundscapeRuntime.Play(SoundCue.Gust, feet, 0.8f, 0.6f);
        float amount = Mathf.Min(damage, vitals.CurrentHealth - 1f);
        if (amount > 0f) vitals.TryTakeDamage(new DamageInfo(gameObject, amount, DamageTeam.Neutral) { AttackId = "deep_water" });
        motor.Teleport(LastSafePosition, safeRotation);
        if (AppRoot.Instance != null && AppRoot.Instance.UI != null) AppRoot.Instance.UI.ShowToast("Nước sâu! An được đẩy về chỗ khô", 2.5f);
    }
}
