using UnityEngine;

// Đối thủ của trùm nhìn từ phía trùm: An trong game hoặc bot trong cảnh huấn luyện.
// Chỉ lộ trạng thái đang diễn ra; không có phím bấm hay ý định sắp tới của người chơi.
public interface IBossFoe
{
    Vector3 LookDirection { get; }
    bool Slashing { get; }
    bool Focusing { get; }
    bool Healing { get; }
    bool Dodging { get; }
    bool OnWindColumn { get; }
    bool Hovering { get; }
    void Push(Vector3 horizontalVelocity);
}

// Cầu nối tới các component sẵn có của An; trùm tự gắn khi vào trận.
public sealed class AnBossFoe : MonoBehaviour, IBossFoe
{
    private const float HealShown = 0.8f;
    private PlayerMotor motor;
    private LanternController lantern;
    private CombatController combat;
    private DodgeController dodge;
    private PotionUser potion;
    private Transform view;
    private float potionReady, healedAt = float.NegativeInfinity;

    public static IBossFoe Of(PlayerVitals player)
    {
        IBossFoe found = player.GetComponent<IBossFoe>();
        return found ?? player.gameObject.AddComponent<AnBossFoe>();
    }

    private void Awake()
    {
        motor = GetComponent<PlayerMotor>();
        lantern = GetComponent<LanternController>();
        combat = GetComponent<CombatController>();
        dodge = GetComponent<DodgeController>();
        potion = GetComponent<PotionUser>();
        if (Camera.main != null) view = Camera.main.transform;
    }

    private void Update()
    {
        if (potion == null) return;
        // Uống thuốc là tức thời: nhận ra qua thời gian hồi vừa nhảy lên.
        float left = potion.CooldownRemaining;
        if (left > potionReady + 0.5f) healedAt = Time.time;
        potionReady = left;
    }

    public Vector3 LookDirection
    {
        get
        {
            Vector3 d = view != null ? view.forward : transform.forward;
            d.y = 0f;
            return d.sqrMagnitude > 0.0001f ? d.normalized : transform.forward;
        }
    }

    public bool Slashing => combat != null && combat.IsAttacking;
    public bool Focusing => lantern != null && lantern.IsFocusing;
    public bool Healing => Time.time - healedAt < HealShown;
    public bool Dodging => dodge != null && dodge.IsDodging;
    public bool OnWindColumn => WindColumn.PlayerInActiveColumn;
    public bool Hovering => motor != null && motor.IsHovering;
    public void Push(Vector3 horizontalVelocity) { if (motor != null) motor.AddExternalVelocity(horizontalVelocity); }
}
