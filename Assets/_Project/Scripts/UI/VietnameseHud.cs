using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Phản hồi động và bố cục của HUD Việt Nam. Chỉ đọc trạng thái; số liệu vẫn do HudBars, nhiệm vụ, trùm cập nhật.
[DefaultExecutionOrder(240)]
public class VietnameseHud : MonoBehaviour
{
    [SerializeField] private PlayerVitals vitals;
    [SerializeField] private LanternController lantern;

    [Header("Huy hiệu")]
    [SerializeField] private Image glow;
    [SerializeField] private Image lowHealthRing;
    [SerializeField, Range(0f, 1f)] private float lowHealth = 0.3f;
    [SerializeField, Min(0.2f)] private float lowHealthPeriod = 1.6f;

    [Header("Bảng mục tiêu")]
    [SerializeField] private RectTransform questPanel;
    [SerializeField] private TMP_Text objective;
    [SerializeField] private TMP_Text progress;
    [SerializeField] private float questMinHeight = 160f;
    [SerializeField] private float questTextTop = 86f;

    [Header("Khi đấu trùm")]
    [Tooltip("Hai cụm góc thu về đúng số đo px của bản thiết kế để thanh trùm nằm giữa mà không chồng lấn.")]
    [SerializeField] private RectTransform status;
    [SerializeField] private RectTransform quest;
    [SerializeField] private RectTransform bossBar;
    [SerializeField] private RectTransform tideWarning;
    [SerializeField] private float compactScale = 0.667f;
    [SerializeField] private float tideTop = -262f;
    [SerializeField] private float tideTopWithBoss = -196f;

    private RectTransform canvasRect;
    private float compact;

    private void Awake()
    {
        if (vitals == null || lantern == null || glow == null || lowHealthRing == null || questPanel == null || objective == null ||
            progress == null || status == null || quest == null || bossBar == null || tideWarning == null)
        {
            Debug.LogError($"{name}: VietnameseHud thiếu tham chiếu.", this);
            enabled = false;
            return;
        }
        canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        SetAlpha(glow, 0f);
        SetAlpha(lowHealthRing, 0f);
    }

    private void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;

        bool focusing = lantern.HasLantern && lantern.IsFocusing;
        float pulse = 0.92f + 0.08f * Mathf.Sin(Time.unscaledTime * 5f);
        SetAlpha(glow, Mathf.MoveTowards(glow.color.a, focusing ? pulse : 0f, dt * 6f));

        bool low = !vitals.IsDead && vitals.CurrentHealth < vitals.MaxHealth * lowHealth;
        float beat = 0.45f + 0.35f * Mathf.Sin(Time.unscaledTime * 2f * Mathf.PI / lowHealthPeriod);
        SetAlpha(lowHealthRing, Mathf.MoveTowards(lowHealthRing.color.a, low ? beat : 0f, dt * 3f));

        bool hasProgress = !string.IsNullOrEmpty(progress.text);
        float height = Mathf.Max(questMinHeight, Mathf.Ceil(questTextTop + objective.preferredHeight + (hasProgress ? 58f : 26f)));
        if (!Mathf.Approximately(questPanel.sizeDelta.y, height)) questPanel.sizeDelta = new Vector2(questPanel.sizeDelta.x, height);

        bool fighting = bossBar.gameObject.activeSelf;
        compact = Mathf.MoveTowards(compact, fighting ? 1f : 0f, dt * 3f);
        Vector3 scale = Vector3.one * Mathf.Lerp(1f, compactScale, Mathf.SmoothStep(0f, 1f, compact));
        if (status.localScale != scale) status.localScale = quest.localScale = scale;
        if (fighting)
        {
            // Màn hình hẹp hơn 16:9 thì thanh trùm nhỏ lại theo khoảng trống giữa hai cụm góc.
            float room = canvasRect.rect.width - 2f * (status.anchoredPosition.x + status.rect.width * compactScale + 8f);
            bossBar.localScale = Vector3.one * Mathf.Clamp(room / bossBar.rect.width, 0.7f, 1f);
        }
        Vector2 tide = tideWarning.anchoredPosition;
        tide.y = fighting ? tideTopWithBoss : tideTop;
        if (tideWarning.anchoredPosition != tide) tideWarning.anchoredPosition = tide;
    }

    private static void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        if (color.a == alpha) return;
        color.a = alpha;
        image.color = color;
        image.enabled = alpha > 0.001f;
    }
}
