using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Khung hình HUD riêng của C3/C4 (Hình 20, 21): ngọc lục #0D2622, đồng #C99D52, ngà #F2EAD3.
// Chỉ là phần hình, mặc định tắt; script cơ chế/trùm C3-C4 sẽ bật và cập nhật sau.
// Thanh trùm dùng răng cưa Đông Sơn thay cho hai đầu rồng trong hình concept.
public static class C34Hud
{
    const string UiDir = "Assets/_Project/UI/Approved/";
    static readonly Color Jade = C("#0D2622"), Bronze = C("#C99D52"), Ivory = C("#F2EAD3"), Amber = C("#F28C28"), Alert = C("#D94A26"), Cyan = C("#3CE3E6");
    static TMP_FontAsset font;

    static Color C(string hex, float a = 1f) { ColorUtility.TryParseHtmlString(hex, out Color c); c.a = a; return c; }

    public static void Install(int chapter)
    {
        var canvas = BuilderUtil.FindInScene("Canvas_Gameplay");
        if (!canvas) { Debug.LogWarning("[C34] Không thấy Canvas_Gameplay, bỏ qua HUD."); return; }
        var objective = BuilderUtil.FindInScene("TXT_QuestObjective");
        font = objective ? objective.GetComponent<TMP_Text>().font : TMP_Settings.defaultFontAsset;

        var root = Rect("C34_UI_Hud", canvas.transform, Vector2.zero, Vector2.zero);
        root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.offsetMin = root.offsetMax = Vector2.zero;
        if (chapter == 3)
        {
            Prompt(root, "HUD_EarthTilePrompt", "ẤN NÚI:", "[E]", "Nâng khối đất (Mức 1)", Amber, 1);
            BossBar(root, "RẾT ĐÁ", "220 / 220", Amber, "MỞ KHỐI ĐẤT CHẶN HANG");
        }
        else
        {
            Prompt(root, "HUD_WaterShrinePrompt", "NGỌC NƯỚC:", "[E]", "Đổi mực nước", Cyan, -1);
            BossBar(root, "THUỒNG LUỒNG", "240 / 240", Cyan, "MẶT NƯỚC DẬY SÓNG");
            WaterLevel(root);
            TideCountdown(root);
        }
        foreach (Transform t in root) t.gameObject.SetActive(false);
        Frames(canvas.transform, objective, chapter);
    }

    // Khung nền tĩnh (Hình 21) nằm sau HUD dùng chung: không sửa thanh máu/mục tiêu gốc.
    static void Frames(Transform canvas, GameObject objective, int chapter)
    {
        var f = Rect("C34_UI_HudFrame", canvas, Vector2.zero, Vector2.zero);
        f.anchorMin = Vector2.zero; f.anchorMax = Vector2.one; f.offsetMin = f.offsetMax = Vector2.zero;
        f.SetAsFirstSibling();
        Panel("Frame_Vitals", f, new Vector2(0, 1), new Vector2(230, -118), new Vector2(432, 208));
        Panel("Frame_Objective", f, new Vector2(1, 1), new Vector2(-262, -104), new Vector2(496, 180));
        var plate = Rect("Plate_Chapter", f, new Vector2(-262, -216), new Vector2(380, 40));
        plate.anchorMin = plate.anchorMax = new Vector2(1, 1);
        Img("Border", plate, Vector2.zero, new Vector2(380, 40), Bronze);
        Img("Fill", plate, Vector2.zero, new Vector2(374, 34), Jade);
        Text("TXT_Chapter", plate, Vector2.zero, new Vector2(370, 36), chapter == 3 ? "THÀNH ĐÁ · SƠN TINH" : "SÔNG NGẦM · THỦY TINH", 22, chapter == 3 ? Amber : Cyan);
        if (objective) { var rt = (RectTransform)objective.transform; rt.sizeDelta = new Vector2(450, rt.sizeDelta.y); }
    }

    // ------------------------------------------------------------------ khối dựng
    static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static Image Img(string name, Transform parent, Vector2 pos, Vector2 size, Color color, float rot = 0f, Sprite sprite = null)
    {
        var rt = Rect(name, parent, pos, size);
        rt.localRotation = Quaternion.Euler(0, 0, rot);
        var i = rt.gameObject.AddComponent<Image>();
        i.color = color; i.sprite = sprite; i.raycastTarget = false; i.preserveAspect = sprite;
        return i;
    }

    static TMP_Text Text(string name, Transform parent, Vector2 pos, Vector2 size, string s, float fs, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = true)
    {
        var rt = Rect(name, parent, pos, size);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = s; t.fontSize = fs; t.color = color; t.alignment = align; t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        return t;
    }

    static RectTransform Panel(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var rt = Rect(name, parent, pos, size);
        rt.anchorMin = rt.anchorMax = anchor;
        Img("Border", rt, Vector2.zero, size, Bronze);
        Img("Fill", rt, Vector2.zero, size - new Vector2(6, 6), new Color(Jade.r, Jade.g, Jade.b, 1f));
        Img("Inner", rt, Vector2.zero, size - new Vector2(16, 16), new Color(Bronze.r, Bronze.g, Bronze.b, 0.35f));
        Img("InnerFill", rt, Vector2.zero, size - new Vector2(19, 19), Jade);
        foreach (int sx in new[] { -1, 1 })
            foreach (int sy in new[] { -1, 1 })
                Img("Corner", rt, new Vector2(sx * (size.x / 2 - 3), sy * (size.y / 2 - 3)), new Vector2(13, 13), Bronze, 45f);
        return rt;
    }

    // Dải răng cưa Đông Sơn: hàng ô vuông xoay 45° nửa chìm trong viền.
    static void Teeth(Transform parent, float width, float y, float step, Color color)
    {
        int n = Mathf.FloorToInt(width / step);
        for (int i = 0; i < n; i++)
            Img("Tooth", parent, new Vector2((i - (n - 1) / 2f) * step, y), new Vector2(step * 0.6f, step * 0.6f), color, 45f);
    }

    static void Alarm(Transform parent, Vector2 pos, float size)
    {
        Img("AlarmDiamond", parent, pos, new Vector2(size, size), Alert, 45f);
        Text("AlarmMark", parent, pos, new Vector2(size, size * 1.4f), "!", size * 0.95f, Ivory);
    }

    static void Prompt(Transform root, string name, string title, string key, string action, Color accent, int level)
    {
        bool pips = level >= 0;
        var p = Panel(name, root, new Vector2(0.5f, 0f), new Vector2(0, 190), new Vector2(620, pips ? 104 : 72));
        float y = pips ? 18 : 0;
        Text("TXT_Prompt", p, new Vector2(0, y), new Vector2(590, 44),
            $"<color=#{ColorUtility.ToHtmlStringRGB(accent)}>{title}</color> <color=#C99D52>{key}</color> {action}", 27, Ivory);
        if (!pips) return;
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 92;
            bool on = i <= level;
            Img("PipFrame_" + i, p, new Vector2(x - 12, -26), new Vector2(23, 23), Bronze, 45f);
            Img("Pip_" + i, p, new Vector2(x - 12, -26), new Vector2(16, 16), on ? accent : Jade, 45f);
            Text("TXT_Pip_" + i, p, new Vector2(x + 18, -26), new Vector2(30, 30), i.ToString(), 21, on ? Ivory : C("#F2EAD3", 0.5f));
            if (i < 2) Img("PipLink_" + i, p, new Vector2(x + 46, -26), new Vector2(26, 3), C("#C99D52", 0.6f));
        }
    }

    static void BossBar(Transform root, string boss, string hp, Color accent, string warning)
    {
        var g = Rect("HUD_BossBar", root, new Vector2(0, -96), new Vector2(860, 120));
        g.anchorMin = g.anchorMax = new Vector2(0.5f, 1f);
        Img("NamePlate_Border", g, new Vector2(0, 40), new Vector2(330, 40), Bronze);
        Img("NamePlate", g, new Vector2(0, 40), new Vector2(324, 34), Jade);
        Text("TXT_BossName", g, new Vector2(0, 40), new Vector2(320, 36), boss, 25, Ivory);
        Teeth(g, 800, 17, 20, Bronze);
        Teeth(g, 800, -17, 20, Bronze);
        Img("Bar_Border", g, Vector2.zero, new Vector2(820, 36), Bronze);
        Img("Bar_Back", g, Vector2.zero, new Vector2(812, 28), Jade);
        var fill = Img("Bar_Fill", g, new Vector2(-402, 0), new Vector2(804, 20), C("#B8332A"));   // ruột đỏ theo Hình 21
        fill.rectTransform.pivot = new Vector2(0, 0.5f);
        Img("Bar_Shine", fill.transform, new Vector2(0, 6), new Vector2(804, 4), new Color(1, 1, 1, 0.28f));
        Text("TXT_BossHp", g, Vector2.zero, new Vector2(300, 30), hp, 19, Ivory);
        foreach (int s in new[] { -1, 1 })
        {   // hai đầu thanh: mặt trống đồng (vòng tròn đồng tâm) thay đầu rồng
            var ring = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "Focus_Ring.png");
            Img("Drum_" + s, g, new Vector2(s * 424, 0), new Vector2(40, 40), Bronze, 45f);
            Img("DrumIn_" + s, g, new Vector2(s * 424, 0), new Vector2(31, 31), Jade, 45f);
            Img("DrumRing_" + s, g, new Vector2(s * 424, 0), new Vector2(34, 34), Bronze, 0f, ring);
        }
        var w = Rect("Warning", g, new Vector2(0, -54), new Vector2(560, 40));
        Img("Back", w, Vector2.zero, new Vector2(520, 36), C("#0D2622", 0.88f));
        Alarm(w, new Vector2(-238, 0), 20); Alarm(w, new Vector2(238, 0), 20);
        Text("TXT_Warning", w, Vector2.zero, new Vector2(460, 36), warning, 22, accent);
    }

    static void WaterLevel(Transform root)
    {
        var p = Panel("HUD_WaterLevel", root, new Vector2(1f, 0.5f), new Vector2(-120, 0), new Vector2(176, 250));
        Text("TXT_Title", p, new Vector2(0, 96), new Vector2(150, 30), "MỰC NƯỚC", 19, Bronze);
        Img("Gauge_Border", p, new Vector2(-48, -14), new Vector2(32, 178), Bronze);
        Img("Gauge_Back", p, new Vector2(-48, -14), new Vector2(26, 172), C("#071412"));
        var f = Img("Gauge_Fill", p, new Vector2(-48, -100), new Vector2(26, 96), Cyan);
        f.rectTransform.pivot = new Vector2(0.5f, 0f);
        string[] names = { "Thấp", "Giữa", "Cao" };
        for (int i = 0; i < 3; i++)
        {
            float y = -74 + i * 70 - (i == 2 ? 8 : 0);
            bool on = i == 1;
            Img("Tick_" + i, p, new Vector2(-24, y), new Vector2(16, 3), Bronze);
            Text("TXT_Level_" + i, p, new Vector2(30, y), new Vector2(84, 30), names[i], on ? 23 : 20, on ? Cyan : C("#F2EAD3", 0.7f), TextAlignmentOptions.Left, on);
        }
    }

    static void TideCountdown(Transform root)
    {
        var p = Panel("HUD_TideCountdown", root, new Vector2(0.5f, 1f), new Vector2(0, -200), new Vector2(520, 76));
        Img("Lotus", p, new Vector2(-206, 0), new Vector2(54, 54), Color.white, 0f, AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "Lotus_Gold.png"));
        Alarm(p, new Vector2(-152, 0), 20);
        Text("TXT_Tide", p, new Vector2(42, 0), new Vector2(360, 46), "NƯỚC SẮP DÂNG · <color=#3CE3E6>03s</color>", 27, Ivory);
    }
}
