using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD riêng của chương 3: khung Ấn Núi (mức ô đất đang ngắm) và lời báo theo pha của Rết Đá.
// Chỉ đọc trạng thái; BossBase bật/tắt và kéo thanh máu.
[DefaultExecutionOrder(200)]
public class Chapter03Hud : MonoBehaviour
{
    [SerializeField] private InteractionScanner scanner;
    [SerializeField] private TMP_Text genericPrompt;

    [Header("Ấn Núi")]
    [SerializeField] private GameObject tileGroup;
    [SerializeField] private TMP_Text tilePrompt;
    [SerializeField] private Image[] pips;
    [SerializeField] private TMP_Text[] pipLabels;
    [SerializeField] private Color pipOn = Color.white;
    [SerializeField] private Color pipOff = new Color(0.55f, 0.55f, 0.55f, 0.8f);

    [Header("Rết Đá")]
    [SerializeField] private BossRetDa boss;
    [SerializeField] private RetDaFocusReceiver focus;
    [SerializeField] private GameObject warningGroup;
    [SerializeField] private TMP_Text warningText;

    private bool saidStart, saidStuck, saidEnraged, saidHit;

    private void Awake()
    {
        bool ok = scanner != null && genericPrompt != null && tileGroup != null && tilePrompt != null && pips?.Length == 3 &&
                  pipLabels?.Length == 3 && boss != null && focus != null && warningGroup != null && warningText != null;
        if (!ok)
        {
            Debug.LogError($"{name}: Chapter03Hud thiếu tham chiếu.", this);
            enabled = false;
            return;
        }
        tileGroup.SetActive(false);
    }

    private void OnEnable()
    {
        if (boss == null) return;
        boss.StateChanged += OnBossState;
        boss.HitPlayer += OnPlayerHit;
    }

    private void OnDisable()
    {
        if (boss != null)
        {
            boss.StateChanged -= OnBossState;
            boss.HitPlayer -= OnPlayerHit;
        }
        if (genericPrompt != null) genericPrompt.enabled = true;
    }

    private void LateUpdate()
    {
        EarthTile tile = scanner.isActiveAndEnabled ? scanner.CurrentTarget as EarthTile : null;
        bool show = tile != null && tile.HasAbility;
        if (tileGroup.activeSelf != show) tileGroup.SetActive(show);
        genericPrompt.enabled = !show;
        if (show)
        {
            Set(tilePrompt, $"[E] {tile.Prompt}");
            for (int i = 0; i < pips.Length; i++)
            {
                bool current = i == tile.Level;
                pips[i].color = current ? pipOn : pipOff;
                pips[i].rectTransform.localScale = Vector3.one * (current ? 1.12f : 0.92f);
                pipLabels[i].alpha = current ? 1f : 0.5f;
            }
        }

        if (!boss.IsActive) return;
        string warning = Warning();
        if (warningGroup.activeSelf != (warning != null)) warningGroup.SetActive(warning != null);
        if (warning != null) Set(warningText, warning);
    }

    private string Warning()
    {
        switch (boss.State)
        {
            case BossRetDa.RetState.Burrowed: return "NGHE ĐẤT: HANG NÀO RUNG?";
            case BossRetDa.RetState.Rumble: return "NÂNG KHỐI ĐẤT CHẶN HANG";
            case BossRetDa.RetState.ChargeTelegraph: return "SẮP LAO! TRÁNH LÀN NỨT";
            case BossRetDa.RetState.Slam: return "NÓ NGẨNG CAO! CHẠY KHỎI CHỖ BỔ XUỐNG";
            case BossRetDa.RetState.Sweep: return "SẮP QUÉT ĐUÔI! LÙI XA";
            case BossRetDa.RetState.Diving: return "NÓ ĐÀO XUỐNG, NGHE ĐẤT";
            case BossRetDa.RetState.Stuck:
                if (boss.IsWeakened) return $"ĐẦU RẾT YẾU ĐI, CHÉM! {boss.StuckRemaining:0.0}s";
                return focus.Progress > 0f
                    ? $"ĐANG CHIẾU ĐÈN {Mathf.RoundToInt(focus.Progress * 100f)}%"
                    : $"RẾT KẸT, CHÉM VÀO ĐẦU! {boss.StuckRemaining:0.0}s";
            default: return null;
        }
    }

    private void OnBossState(BossRetDa.RetState state)
    {
        switch (state)
        {
            case BossRetDa.RetState.Waiting:
                saidStart = saidStuck = saidEnraged = saidHit = false;
                break;
            case BossRetDa.RetState.Burrowed:
                if (!saidStart) { saidStart = true; SpiritEcho.Say("Sơn Tinh: “Nghe đất! Hang nào rung, nó ra từ hang đó!”"); }
                else if (boss.Enraged && !saidEnraged) { saidEnraged = true; SpiritEcho.Say("Sơn Tinh: “Nó nhanh hơn rồi. Đừng chần chừ!”"); }
                break;
            case BossRetDa.RetState.Stuck:
                if (!saidStuck) { saidStuck = true; SpiritEcho.Say("Sơn Tinh: “Nó kẹt rồi, chém vào đầu! Rọi đèn vào đầu nó!”"); }
                break;
        }
    }

    private void OnPlayerHit()
    {
        if (saidHit) return;
        saidHit = true;
        SpiritEcho.Say("Sơn Tinh: “Đất đã báo trước. Đừng chỉ nhìn, hãy nghe.”");
    }

    private static void Set(TMP_Text label, string text)
    {
        if (label.text != text) label.text = text;
    }
}
