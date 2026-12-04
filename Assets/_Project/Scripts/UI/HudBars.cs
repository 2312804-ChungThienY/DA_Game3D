using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD dạng thanh: máu, thể lực, năng lượng đèn, số thuốc (spec phần 20, C1-R07).
public class HudBars : MonoBehaviour
{
    [SerializeField] private PlayerVitals vitals;
    [SerializeField] private PlayerStamina stamina;
    [SerializeField] private LanternController lantern;
    [SerializeField] private InventoryService inventory;

    [Header("Thanh (anchorMax.x = tỉ lệ)")]
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private RectTransform staminaFill;
    [SerializeField] private RectTransform lanternFill;
    [SerializeField] private GameObject lanternGroup;

    [Header("Nhãn")]
    [SerializeField] private TMP_Text healthLabel;
    [SerializeField] private TMP_Text staminaLabel;
    [SerializeField] private TMP_Text lanternLabel;
    [SerializeField] private TMP_Text potionText;
    [SerializeField] private Image focusReticle;

    private void Awake()
    {
        if (vitals == null || stamina == null || lantern == null || inventory == null ||
            healthFill == null || staminaFill == null || lanternFill == null || lanternGroup == null ||
            healthLabel == null || staminaLabel == null || lanternLabel == null || potionText == null)
        {
            Debug.LogError($"{name}: HudBars thiếu tham chiếu.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        SetBar(healthFill, healthLabel, "Máu", vitals.CurrentHealth, vitals.MaxHealth);
        SetBar(staminaFill, staminaLabel, "Thể lực", stamina.CurrentStamina, stamina.MaxStamina);

        bool hasLantern = lantern.HasLantern;
        if (lanternGroup.activeSelf != hasLantern) lanternGroup.SetActive(hasLantern);
        if (hasLantern) SetBar(lanternFill, lanternLabel, "Đèn", lantern.Energy, lantern.MaxEnergy);

        string potions = $"[Q] Túi sơ cứu: {inventory.Count(InventoryService.ThuocMau)}";
        if (potionText.text != potions) potionText.text = potions;

        if (focusReticle != null)
        {
            bool focused = lantern.HasLantern && lantern.IsFocusing;
            Color tint = focused
                ? new Color(1f, 0.84f, 0.46f, 0.95f)
                : new Color(0.91f, 0.88f, 0.70f, 0.42f);
            if (focusReticle.color != tint) focusReticle.color = tint;
            float size = focused ? 45f : 30f;
            RectTransform rect = focusReticle.rectTransform;
            if (rect.sizeDelta.x != size) rect.sizeDelta = new Vector2(size, size);
        }
    }

    private static void SetBar(RectTransform fill, TMP_Text label, string name, float value, float max)
    {
        float ratio = max > 0f ? Mathf.Clamp01(value / max) : 0f;
        Vector2 anchor = fill.anchorMax;
        if (!Mathf.Approximately(anchor.x, ratio))
        {
            anchor.x = ratio;
            fill.anchorMax = anchor;
        }

        string text = $"{name} {Mathf.CeilToInt(value)}/{Mathf.CeilToInt(max)}";
        if (label.text != text) label.text = text;
    }
}
