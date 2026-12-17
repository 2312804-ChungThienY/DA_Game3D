using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(950), DisallowMultipleComponent]
public sealed class C5C34UiAdapter : MonoBehaviour
{
    private static readonly Color Jade = Hex("#0D2622");
    private static readonly Color Bronze = Hex("#C99D52");
    private static readonly Color Ivory = Hex("#F2EAD3");
    private static readonly Color Amber = Hex("#F28C28");

    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Canvas hudCanvas;
    [SerializeField] private Canvas readingCanvas;

    private void Awake()
    {
        if (!font)
        {
            foreach (TMP_FontAsset candidate in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
                if (candidate.name == "F_C5_B07_NotoSans") { font = candidate; break; }
        }

        if (!hudCanvas)
            hudCanvas = FindCanvas("Canvas_C5_Exploration");
        if (!readingCanvas)
            readingCanvas = FindCanvas("Canvas_P4");

        C5UiPresentationB07 b07 = FindFirstObjectByType<C5UiPresentationB07>(FindObjectsInactive.Include);
        if (b07) b07.enabled = false;

        BuildC34Style();
    }

    private void BuildC34Style()
    {
        if (!hudCanvas) return;
        Transform existing = hudCanvas.transform.Find("C34_UI_Hud_C5");
        if (!existing)
        {
            GameObject root = new GameObject("C34_UI_Hud_C5", typeof(RectTransform));
            root.transform.SetParent(hudCanvas.transform, false);
            RectTransform rt = (RectTransform)root.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.SetAsFirstSibling();
            BuildFrame(rt);
        }

        Transform bars = hudCanvas.transform.Find("HUD_Bars");
        if (bars)
        {
            bars.gameObject.SetActive(false);
        }

        foreach (TMP_Text text in hudCanvas.GetComponentsInChildren<TMP_Text>(true))
            ApplyText(text);
        if (readingCanvas)
            foreach (TMP_Text text in readingCanvas.GetComponentsInChildren<TMP_Text>(true))
                ApplyText(text);

        Transform objective = hudCanvas.transform.Find("TXT_QuestObjective");
        if (objective)
        {
            RectTransform rt = (RectTransform)objective;
            rt.anchorMin = rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(1, 1);
            rt.anchoredPosition = new Vector2(-32, -28);
            rt.sizeDelta = new Vector2(520, 112);
        }
    }

    private void BuildFrame(RectTransform root)
    {
        RectTransform vitals = Panel("Frame_Vitals", root, new Vector2(0, 1), new Vector2(230, -118), new Vector2(432, 208));
        BuildVitals(vitals);
        RectTransform objective = Panel("Frame_Objective", root, new Vector2(1, 1), new Vector2(-262, -104), new Vector2(496, 180));
        Text("TXT_MucTieu", objective, "MỤC TIÊU", 22, Bronze);
        Text("TXT_Objective", objective, "Tiếp tục Chương 5", 25, Ivory);
        RectTransform chapter = Panel("Plate_Chapter", root, new Vector2(1, 1), new Vector2(-262, -216), new Vector2(380, 40));
        Text("TXT_Chapter", chapter, "TRỤC LINH MẠCH · CHƯƠNG 5", 22, Amber);
    }

    private void BuildVitals(RectTransform root)
    {
        RectTransform badge = Rect("VitalBadge", root, new Vector2(-170, 0), new Vector2(104, 104));
        badge.gameObject.AddComponent<Image>().color = Bronze;
        badge = Rect("VitalBadgeInner", root, new Vector2(-170, 0), new Vector2(88, 88));
        badge.gameObject.AddComponent<Image>().color = Jade;

        C34Bar("Máu", root, new Vector2(44, 52), 305, new Color(0.67f, 0.12f, 0.12f), "100/100");
        C34Bar("Thể lực", root, new Vector2(44, 0), 305, new Color(0.18f, 0.66f, 0.28f), "100/100");
        C34Bar("Đèn Sen", root, new Vector2(44, -52), 305, new Color(0.94f, 0.68f, 0.22f), "100/100");
    }

    private void C34Bar(string label, Transform parent, Vector2 position, float width, Color accent, string value)
    {
        RectTransform track = Rect(label + "_Track", parent, position, new Vector2(width, 32));
        track.gameObject.AddComponent<Image>().color = Jade;
        RectTransform fill = Rect(label + "_Fill", track, Vector2.zero, new Vector2(width - 18, 18));
        fill.gameObject.AddComponent<Image>().color = accent;
        Text(label + "_Label", track, label + " " + value, 20, Ivory);
    }

    private RectTransform Panel(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        RectTransform rt = Rect(name, parent, position, size);
        rt.anchorMin = rt.anchorMax = anchor;
        Image border = Image(rt, Bronze);
        RectTransform borderRt = border.rectTransform;
        borderRt.offsetMin = Vector2.zero;
        borderRt.offsetMax = Vector2.zero;
        RectTransform fill = Rect("Fill", rt, Vector2.zero, size - new Vector2(6, 6));
        fill.anchorMin = fill.anchorMax = new Vector2(0.5f, 0.5f);
        fill.pivot = new Vector2(0.5f, 0.5f);
        fill.gameObject.AddComponent<Image>().color = Jade;
        return rt;
    }

    private void ApplyText(TMP_Text text)
    {
        if (!text) return;
        if (font) text.font = font;
        text.color = text.name.Contains("Quest") || text.name.Contains("Objective") ? Ivory : (text.color.grayscale > 0.55f ? Ivory : text.color);
        text.enableAutoSizing = false;
        text.textWrappingMode = TextWrappingModes.Normal;
    }

    private TextMeshProUGUI Text(string name, Transform parent, string value, float size, Color color)
    {
        RectTransform rt = Rect(name, parent, Vector2.zero, new Vector2(370, 36));
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        TextMeshProUGUI text = rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        return rt;
    }

    private static Image Image(RectTransform parent, Color color)
    {
        Image image = parent.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static Canvas FindCanvas(string name)
    {
        foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (canvas.name == name) return canvas;
        return null;
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }
}
