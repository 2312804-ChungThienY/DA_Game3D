using TMPro;
using UnityEngine;

// HUD riêng của chương 5: lời báo chiêu của Hắc Sương Vương và lời nhắc bệ Ngọc Nước. Chỉ đọc trạng thái.
[DefaultExecutionOrder(200)]
public sealed class Chapter05Hud : MonoBehaviour
{
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private GameObject warningGroup;
    [SerializeField] private TMP_Text warningText;
    private bool saidStart, saidPhase, saidPool, saidStun;
    private Transform player;

    private void Awake()
    {
        if (boss == null || warningGroup == null || warningText == null)
        {
            Debug.LogError($"{name}: Chapter05Hud thiếu tham chiếu.", this);
            enabled = false;
            return;
        }
        warningGroup.SetActive(false);
    }

    private void OnEnable() { if (boss != null) boss.StateChanged += OnBossState; }
    private void OnDisable() { if (boss != null) boss.StateChanged -= OnBossState; }

    private void Start()
    {
        PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
        if (motor != null) player = motor.transform;
    }

    private void LateUpdate()
    {
        string warning = boss.IsActive ? Warning() : null;
        if (warningGroup.activeSelf != (warning != null)) warningGroup.SetActive(warning != null);
        if (warning != null && warningText.text != warning) warningText.text = warning;
    }

    private string Warning()
    {
        switch (boss.State)
        {
            case BossHacSuongVuong.VuongState.Quake: return "SÓNG ĐỊA CHẤN! LÊN CỘT GIÓ";
            case BossHacSuongVuong.VuongState.Beam: return "TIA HỦY DIỆT! NẤP SAU KHỐI ẤN NÚI";
            case BossHacSuongVuong.VuongState.Corrosion: return "TÀ KHÍ ĂN MÒN! RỜI CHỖ ĐỨNG";
            case BossHacSuongVuong.VuongState.Storm: return "BÃO VÒNG TRỐNG! LĂN QUA MẢNH VÒNG";
            case BossHacSuongVuong.VuongState.Clones: return "NÓ PHÂN THÂN! SOI ĐÈN SEN";
            case BossHacSuongVuong.VuongState.Stun: return "LÕI NGỰC LỘ RA, CHÉM!";
            case BossHacSuongVuong.VuongState.StunRecover: return "NÓ ĐANG GƯỢNG DẬY, LÙI RA";
        }
        if (player != null && CorrosivePool.Covers(player.position, 0f)) return "ĐANG ĐỨNG TRONG TÀ KHÍ! XẢ NGỌC NƯỚC";
        if (boss.FocusProgress > 0f) return $"ĐANG CHIẾU LÕI {Mathf.RoundToInt(boss.FocusProgress * 100f)}%";
        return boss.HasClones ? "BÓNG NÀO LÀ THẬT? SOI ĐÈN SEN" : null;
    }

    private void OnBossState(BossHacSuongVuong.VuongState state)
    {
        switch (state)
        {
            case BossHacSuongVuong.VuongState.Waiting: saidStart = saidPhase = saidPool = saidStun = false; break;
            case BossHacSuongVuong.VuongState.Awaken: Once(ref saidStart, "Bốn Linh Thần: “Gió, Núi, Nước, Ánh sáng đều ở quanh con. Dùng cả bốn!”"); break;
            case BossHacSuongVuong.VuongState.Corrosion: Once(ref saidPool, "Thủy Tinh: “Bệ nước rửa được tà khí. Xả đi!”"); break;
            case BossHacSuongVuong.VuongState.Clones: Once(ref saidPhase, "Rùa Vàng: “Bóng giả không chịu nổi ánh sen.”"); break;
            case BossHacSuongVuong.VuongState.Stun: Once(ref saidStun, "Sơn Tinh: “Lõi nó hở rồi!”"); break;
        }
    }

    private static void Once(ref bool said, string line)
    {
        if (said) return;
        said = true;
        SpiritEcho.Say(line);
    }
}
