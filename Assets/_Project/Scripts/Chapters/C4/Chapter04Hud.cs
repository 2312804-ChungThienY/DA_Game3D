using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD riêng của chương 4: lời nhắc đền nước, thước mực nước, đếm ngược triều và lời báo theo pha của Thuồng Luồng.
// Chỉ đọc trạng thái; BossBase bật/tắt và kéo thanh máu.
[DefaultExecutionOrder(200)]
public class Chapter04Hud : MonoBehaviour
{
    [SerializeField] private InteractionScanner scanner;
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private TMP_Text genericPrompt;

    [Header("Ngọc Nước")]
    [SerializeField] private GameObject shrineGroup;
    [SerializeField] private TMP_Text shrinePrompt;
    [SerializeField] private GameObject levelGroup;
    [SerializeField] private RectTransform levelFill;
    [Tooltip("Cột nước Filled theo chiều dọc, gốc ở đáy.")]
    [SerializeField] private Image levelImage;
    [SerializeField] private TMP_Text[] levelLabels;
    [SerializeField] private Color levelOn = new Color(0.235f, 0.89f, 0.9f);
    [SerializeField] private Color levelOff = new Color(0.95f, 0.92f, 0.83f, 0.5f);
    [SerializeField] private float[] levelHeights = { 31f, 94f, 157f };

    [Header("Triều")]
    [SerializeField] private GameObject tideGroup;
    [SerializeField] private TMP_Text tideText;
    [SerializeField] private WaterShrine[] timedShrines;

    [Header("Thuồng Luồng")]
    [SerializeField] private BossThuongLuong boss;
    [SerializeField] private ThuongLuongFocusReceiver focus;
    [SerializeField] private WaterShrine arenaShrine;
    [SerializeField] private GameObject warningGroup;
    [SerializeField] private TMP_Text warningText;

    private Transform player;
    private bool saidStart, saidDrained, saidRefill, saidHeal, saidEnraged;

    private void Awake()
    {
        bool ok = scanner != null && worldState != null && genericPrompt != null && shrineGroup != null && shrinePrompt != null && levelGroup != null &&
                  levelFill != null && levelLabels?.Length == 3 && levelHeights?.Length == 3 && tideGroup != null && tideText != null &&
                  timedShrines?.Length > 0 && boss != null && focus != null && arenaShrine != null &&
                  warningGroup != null && warningText != null;
        if (!ok)
        {
            Debug.LogError($"{name}: Chapter04Hud thiếu tham chiếu.", this);
            enabled = false;
            return;
        }
        shrineGroup.SetActive(false);
        levelGroup.SetActive(false);
        tideGroup.SetActive(false);
    }

    private void OnEnable()
    {
        if (boss == null || arenaShrine == null) return;
        boss.StateChanged += OnBossState;
        boss.HealingStarted += OnHealing;
        arenaShrine.Refilling += OnRefilling;
    }

    private void OnDisable()
    {
        if (boss != null)
        {
            boss.StateChanged -= OnBossState;
            boss.HealingStarted -= OnHealing;
        }
        if (arenaShrine != null) arenaShrine.Refilling -= OnRefilling;
        if (genericPrompt != null) genericPrompt.enabled = true;
    }

    private void Start()
    {
        PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
        if (motor != null) player = motor.transform;
    }

    private void LateUpdate()
    {
        bool water = worldState.Has(StateSet.Abilities, WorldIds.AbilityWater);
        WaterShrine target = scanner.isActiveAndEnabled ? scanner.CurrentTarget as WaterShrine : null;
        bool show = target != null && water;
        Toggle(shrineGroup, show);
        genericPrompt.enabled = !show;
        if (show) Set(shrinePrompt, target.CanUseNow ? $"[E] {target.Prompt}" : target.Prompt);

        WaterBody room = null;
        if (water && player != null)
            foreach (WaterBody body in WaterBody.Active)
                if (body.Adjustable && body.InRoom(player.position)) { room = body; break; }
        Toggle(levelGroup, room != null);
        if (room != null)
        {
            float at = room.LevelPosition;
            int low = Mathf.Clamp(Mathf.FloorToInt(at), 0, 1);
            levelFill.sizeDelta = new Vector2(levelFill.sizeDelta.x, Mathf.Lerp(levelHeights[low], levelHeights[low + 1], at - low));
            if (levelImage != null)
            {
                // Ảnh nước cao hơn lòng ống một đoạn bằng nhau ở hai đầu.
                float full = levelImage.rectTransform.rect.height, inner = ((RectTransform)levelFill.parent).rect.height;
                levelImage.fillAmount = (levelFill.sizeDelta.y + (full - inner) * 0.5f) / full;
            }
            for (int i = 0; i < 3; i++) levelLabels[i].color = i == room.Level ? levelOn : levelOff;
        }

        WaterShrine tide = null;
        foreach (WaterShrine shrine in timedShrines) if (shrine.Phase == WaterShrine.ShrinePhase.Holding) tide = shrine;
        Toggle(tideGroup, tide != null);
        if (tide != null)
            Set(tideText, $"{(tide.IsWarning ? "<color=#3CE3E6>NƯỚC SẮP DÂNG</color>" : "NƯỚC ĐANG RÚT")} · <color=#3CE3E6>{Mathf.CeilToInt(tide.HoldRemaining):00}s</color>");

        if (!boss.IsActive) return;
        string warning = Warning();
        Toggle(warningGroup, warning != null);
        if (warning != null) Set(warningText, warning);
    }

    private string Warning()
    {
        switch (boss.State)
        {
            case BossThuongLuong.LuongState.Submerged: return boss.IsHealing ? "NÓ LẶN VÀ ĐANG LÀNH LẠI" : "NHÌN MẶT NƯỚC: SÓNG Ở ĐÂU?";
            case BossThuongLuong.LuongState.SurfaceTelegraph: return "ĐUÔI SẮP QUẤT! RỜI LÀN NỨT";
            case BossThuongLuong.LuongState.Cannon: return "SẮP PHUN THỦY PHÁO! LĂN QUA TIA";
            case BossThuongLuong.LuongState.Bite: return "SẮP VỒ! TRÁNH XA MIỆNG";
            case BossThuongLuong.LuongState.Stranded:
                if (!boss.IsVulnerable) return "NƯỚC RÚT, XUỐNG ĐÁY!";
                if (boss.IsWeakened) return "ĐẦU THUỒNG LUỒNG YẾU ĐI, CHÉM!";
                return focus.Progress > 0f ? $"ĐANG CHIẾU ĐÈN {Mathf.RoundToInt(focus.Progress * 100f)}%" : "MẮC CẠN, CHÉM VÀO ĐẦU!";
            default: return null;
        }
    }

    private void OnBossState(BossThuongLuong.LuongState state)
    {
        switch (state)
        {
            case BossThuongLuong.LuongState.Waiting:
                saidStart = saidDrained = saidRefill = saidHeal = saidEnraged = false;
                break;
            case BossThuongLuong.LuongState.Submerged:
                if (!saidStart) { saidStart = true; SpiritEcho.Say("Thủy Tinh: “Sóng nổi chỗ nào, đuôi nó quất chỗ đó!”"); }
                else if (boss.Enraged && !saidEnraged) { saidEnraged = true; SpiritEcho.Say("Thủy Tinh: “Nó giận rồi, quất hai lần đấy, coi chừng!”"); }
                break;
            case BossThuongLuong.LuongState.Stranded:
                if (!saidDrained) { saidDrained = true; SpiritEcho.Say("Thủy Tinh: “Nước rút rồi. Xuống đáy, nhanh!”", 2.5f); }
                break;
        }
    }

    private void OnRefilling()
    {
        if (saidRefill || !boss.IsActive) return;
        saidRefill = true;
        SpiritEcho.Say("Thủy Tinh: “Lên! Nước về rồi!”", 2.5f);
    }

    private void OnHealing()
    {
        if (saidHeal) return;
        saidHeal = true;
        SpiritEcho.Say("Thủy Tinh: “Để nó lặn lâu thì nó sẽ lành lại.”");
    }

    private static void Toggle(GameObject go, bool on) { if (go.activeSelf != on) go.SetActive(on); }

    private static void Set(TMP_Text label, string text)
    {
        if (label.text != text) label.text = text;
    }
}
