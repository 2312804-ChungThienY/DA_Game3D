using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// HUD Việt Nam dùng chung C1-C4: nhập sprite render từ Blender, tạo font, dựng prefab rồi thay HUD cũ trong scene.
// Thay HUD bằng cách chuyển mọi tham chiếu sang nhãn/khung mới; không đụng logic, ID hay save.
// Số đo lấy từ Hình 3, 4 quy về canvas 1920x1080.
public static class VietnameseHudSetup
{
    const string Art = "Assets/_Project/Art/UI/VietnameseHUD/", PrefabPath = "Assets/_Project/Prefabs/UI/PF_HUD_VietNam.prefab";
    const string ToastPrefab = "Assets/_Project/Prefabs/UI/Resources/PF_AppRootUI.prefab", RootName = "HUD_VietNam";
    static readonly string[] Scenes = { "02_HangLinhMach", "03_GiengTroiChimLac", "04_ThanhDaSonTinh", "05_SongNgamThuyTinh" };
    static readonly string[] Titles = { "HANG LINH MẠCH · KIM QUY", "GIẾNG TRỜI · CHIM LẠC", "THÀNH ĐÁ · SƠN TINH", "SÔNG NGẦM · THỦY TINH" };
    static readonly string[] BossPlaces = { "TRÙM CHƯƠNG 1 · ĐÀN KIM QUY", "TRÙM CHƯƠNG 2 · ĐỈNH TỔ CHIM", "TRÙM CHƯƠNG 3 · ĐIỆN SƠN TINH", "TRÙM CHƯƠNG 4 · ĐIỆN THỦY TINH" };
    static readonly Color Ivory = C("#F2EAD3"), Gold = C("#E6C27A"), Cyan = C("#3CE3E6");
    static readonly Vector2 TL = new Vector2(0, 1), TR = Vector2.one, BL = Vector2.zero, BR = new Vector2(1, 0), TC = new Vector2(.5f, 1), BC = new Vector2(.5f, 0), MC = Vector2.one * .5f, ML = new Vector2(0, .5f), MR = new Vector2(1, .5f);

    static TMP_FontAsset serif, sans;
    static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out Color c); return c; }
    static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png") ?? throw new Exception("Thiếu sprite " + name);
    static Sprite Icon(int i) => AssetDatabase.LoadAllAssetsAtPath(Art + "UI_Icons_MiniSheet.png").OfType<Sprite>().First(s => s.name == "UI_Icon_" + i);

    [MenuItem("Tools/Son Doong/HUD Viet Nam/Tat ca (import, prefab, 4 scene)")]
    public static void All()
    {
        if (EditorApplication.isPlaying) throw new Exception("Dừng Play Mode trước.");
        if (SceneManager.GetActiveScene().isDirty) throw new Exception("Scene đang mở còn thay đổi chưa lưu.");
        string current = SceneManager.GetActiveScene().path;
        Import(); Fonts(); BuildPrefab(); Toast();
        foreach (string scene in Scenes)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + scene + ".unity");
            Install();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }
        EditorSceneManager.OpenScene(current);
    }

    // ------------------------------------------------------------------ sprite và font
    [MenuItem("Tools/Son Doong/HUD Viet Nam/1. Import sprite")]
    public static void Import()
    {
        AssetDatabase.Refresh();
        var borders = new Dictionary<string, Vector4>   // trái, dưới, phải, trên
        {
            ["UI_Bar_Frame_Slanted"] = new Vector4(24, 0, 124, 0), ["UI_Bar_Mask_Slanted"] = new Vector4(24, 0, 124, 0),
            ["UI_Quest_Panel"] = new Vector4(8, 120, 124, 120), ["UI_Quest_Panel_Framed"] = new Vector4(124, 120, 124, 120),
            ["UI_Chapter_Ribbon"] = new Vector4(148, 0, 148, 0), ["UI_Prompt_Banner"] = new Vector4(146, 0, 146, 0),
            ["UI_BossBar_Frame"] = new Vector4(165, 0, 165, 0), ["UI_Hint_Pill"] = new Vector4(20, 20, 20, 20), ["UI_C4_LevelPlate"] = new Vector4(24, 24, 24, 24)
        };
        foreach (string path in Directory.GetFiles(Art, "*.png").Select(p => p.Replace('\\', '/')))
        {
            string name = Path.GetFileNameWithoutExtension(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = name == "UI_Icons_MiniSheet" ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            importer.mipmapEnabled = false; importer.alphaIsTransparency = true; importer.filterMode = FilterMode.Bilinear; importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ; importer.spritePixelsPerUnit = 100;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings); settings.spriteMeshType = SpriteMeshType.FullRect; settings.spriteGenerateFallbackPhysicsShape = false; importer.SetTextureSettings(settings);
            if (borders.TryGetValue(name, out Vector4 border)) importer.spriteBorder = border;
#pragma warning disable 618
            if (name == "UI_Icons_MiniSheet")
                importer.spritesheet = Enumerable.Range(0, 4).Select(i => new SpriteMetaData { name = "UI_Icon_" + i, rect = new Rect(i * 128, 0, 128, 128), pivot = MC, alignment = 0 }).ToArray();
#pragma warning restore 618
            importer.SaveAndReimport();
        }
    }

    [MenuItem("Tools/Son Doong/HUD Viet Nam/2. Tao font TMP")]
    public static void Fonts()
    {
        serif = Font("NotoSerif-Bold"); sans = Font("BeVietnamPro-SemiBold");
    }

    static TMP_FontAsset Font(string name)
    {
        string path = Art + "Fonts/" + name + " SDF.asset";
        var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (asset != null) return asset;
        AssetDatabase.ImportAsset(Art + "Fonts/" + name + ".ttf");
        var font = AssetDatabase.LoadAssetAtPath<Font>(Art + "Fonts/" + name + ".ttf");
        asset = TMP_FontAsset.CreateFontAsset(font, 80, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, false);
        const string vowels = "aàáảãạăằắẳẵặâầấẩẫậeèéẻẽẹêềếểễệiìíỉĩịoòóỏõọôồốổỗộơờớởỡợuùúủũụưừứửữựyỳýỷỹỵđ";
        string chars = new string(Enumerable.Range(32, 95).Select(i => (char)i).ToArray()) + vowels + vowels.ToUpperInvariant() + "“”‘’–—…·•×°€";
        if (!asset.TryAddCharacters(chars, out string missing)) Debug.LogWarning($"[HUD VN] {name} thiếu ký tự: {missing}");
        asset.atlasPopulationMode = AtlasPopulationMode.Static;
        asset.name = name + " SDF";
        AssetDatabase.CreateAsset(asset, path);
        asset.atlasTexture.name = name + " Atlas"; AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
        Material m = asset.material; m.name = name + " Material";
        m.EnableKeyword("OUTLINE_ON"); m.SetFloat("_OutlineWidth", .15f); m.SetColor("_OutlineColor", new Color(0, 0, 0, .9f)); m.SetFloat("_FaceDilate", .12f);
        m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_UnderlayColor", new Color(0, 0, 0, .55f)); m.SetFloat("_UnderlayOffsetX", .25f); m.SetFloat("_UnderlayOffsetY", -.45f); m.SetFloat("_UnderlaySoftness", .35f);
        AssetDatabase.AddObjectToAsset(m, asset);
        asset.fallbackFontAssetTable = new List<TMP_FontAsset> { AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BuilderUtil.FontPath) };
        EditorUtility.SetDirty(asset); AssetDatabase.SaveAssets();
        return asset;
    }

    // ------------------------------------------------------------------ khối dựng
    static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        r.gameObject.layer = LayerMask.NameToLayer("UI");
        r.SetParent(parent, false); r.anchorMin = r.anchorMax = anchor; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size;
        return r;
    }

    static RectTransform Fill(RectTransform r, float left = 0, float bottom = 0, float right = 0, float top = 0)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(left, bottom); r.offsetMax = new Vector2(-right, -top);
        return r;
    }

    // ppu > 0: Sliced, là tỉ số px sprite trên px canvas.
    static Image Img(RectTransform r, Sprite sprite, float ppu = 0)
    {
        var i = r.gameObject.AddComponent<Image>();
        i.sprite = sprite; i.raycastTarget = false;
        if (ppu > 0) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = ppu; }
        return i;
    }

    static TMP_Text Text(RectTransform r, TMP_FontAsset font, float size, Color color, TextAlignmentOptions align, string sample, bool wrap = false)
    {
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.fontSize = size; t.color = color; t.alignment = align; t.text = sample; t.raycastTarget = false;
        t.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        if (font == serif) t.characterSpacing = 6;
        return t;
    }

    static void Format(TMP_Text text, HudLabelFormat.Mode mode) => BuilderUtil.Set(text.gameObject.AddComponent<HudLabelFormat>(), "mode", mode);

    // Khung tự co giãn theo chữ bên trong.
    static RectTransform AutoFrame(string name, Transform parent, Vector2 anchor, Vector2 pos, float height, Sprite sprite, float ppu, int left, int right, float minWidth)
    {
        RectTransform r = Rect(name, parent, anchor, anchor, pos, new Vector2(minWidth, height));
        Img(r, sprite, ppu);
        var layout = r.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(left, right, 0, 0); layout.childAlignment = TextAnchor.MiddleCenter; layout.spacing = 12;
        layout.childControlWidth = layout.childControlHeight = true; layout.childForceExpandWidth = false; layout.childForceExpandHeight = true;
        var element = r.gameObject.AddComponent<LayoutElement>(); element.minWidth = minWidth; element.preferredHeight = height; element.layoutPriority = 2;
        var fit = r.gameObject.AddComponent<ContentSizeFitter>(); fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        return r;
    }

    // Frame -> MaskObj (TrailFill, MainFill) -> viền, icon, chữ. x0 và ô màu tính từ mép trái khung.
    static RectTransform Bar(string name, Transform parent, float y, float tip, string fill, int icon, string sample, out RectTransform source, out TMP_Text label)
    {
        const float H = 49, ppu = 96f / H, start = 50;
        RectTransform r = Rect(name, parent, TL, ML, new Vector2(107 + start, y), new Vector2(tip - start, H));
        RectTransform mask = Fill(Rect("MaskObj", r, MC, MC, Vector2.zero, Vector2.zero));
        Img(mask, S("UI_Bar_Mask_Slanted"), ppu); mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        Img(Fill(Rect("Track", mask, MC, MC, Vector2.zero, Vector2.zero), 46, 0, 20), S("UI_Bar_Track"));
        Image Filled(string n, Sprite sprite, Color color)
        {
            Image i = Img(Fill(Rect(n, mask, MC, MC, Vector2.zero, Vector2.zero), 46, 0, 20), sprite);
            i.type = Image.Type.Filled; i.fillMethod = Image.FillMethod.Horizontal; i.fillOrigin = 0; i.color = color; return i;
        }
        Image trail = Filled("TrailFill", S("UI_Bar_Fill_Trail"), Color.white);
        Image main = Filled("MainFill", S(fill), Color.white);
        source = Fill(Rect("Value", r, MC, MC, Vector2.zero, Vector2.zero));
        Img(Fill(Rect("Frame", r, MC, MC, Vector2.zero, Vector2.zero)), S("UI_Bar_Frame_Slanted"), ppu);
        Img(Rect("Icon", r, ML, MC, new Vector2(84, 0), new Vector2(34, 34)), Icon(icon));
        label = Text(Rect("Label", r, ML, ML, new Vector2(110, 0), new Vector2(300, 40)), sans, 24, Color.white, TextAlignmentOptions.Left, sample);
        var driver = r.gameObject.AddComponent<HudFillBar>();
        BuilderUtil.Set(driver, "source", source); BuilderUtil.Set(driver, "mainFill", main); BuilderUtil.Set(driver, "trailFill", trail);
        return r;
    }

    // ------------------------------------------------------------------ prefab
    [MenuItem("Tools/Son Doong/HUD Viet Nam/3. Dung prefab")]
    public static void BuildPrefab()
    {
        Fonts();
        RectTransform root = Rect(RootName, null, MC, MC, Vector2.zero, Vector2.zero);
        Fill(root);

        // 1. Cụm trạng thái
        RectTransform status = Rect("StatusCluster", root, TL, TL, new Vector2(42, -36), new Vector2(772, 215));
        Img(Rect("Bracket", status, TL, MC, new Vector2(169, -107), new Vector2(190, 190)), S("UI_Status_Bracket"));
        RectTransform bars = Fill(Rect("BarsGroup", status, MC, MC, Vector2.zero, Vector2.zero));
        Bar("HP", bars, -50, 665, "UI_Bar_Fill_HP", 0, "Máu 100/100", out _, out _);
        Bar("Stamina", bars, -107, 611, "UI_Bar_Fill_Stamina", 1, "Thể lực 100/100", out _, out _);
        Bar("Lantern", bars, -164, 555, "UI_Bar_Fill_Lantern", 2, "Đèn Sen 100/100", out _, out _);
        RectTransform medal = Rect("Medallion_LotusSun", status, TL, MC, new Vector2(107, -107), new Vector2(215, 215));
        Img(medal, S("UI_Medallion_LotusSun"));
        Image low = Img(Rect("LowHealthRing", medal, MC, MC, Vector2.zero, new Vector2(221, 221)), S("UI_Medallion_LowHP"));
        Image glow = Img(Rect("Glow", medal, MC, MC, Vector2.zero, new Vector2(224, 224)), S("UI_Medallion_Glow"));
        low.color = glow.color = new Color(1, 1, 1, 0);

        // 2. Bảng mục tiêu
        RectTransform quest = Rect("QuestCluster", root, TR, TR, new Vector2(-42, -36), new Vector2(710, 190));
        RectTransform panel = Rect("QuestPanel_BG", quest, TR, TR, new Vector2(0, -22), new Vector2(710, 160));
        Img(panel, S("UI_Quest_Panel"), 1.55f);
        Img(Rect("Diamond", panel, TL, MC, new Vector2(38, -105), new Vector2(26, 26)), S("UI_Quest_Diamond"));
        Text(Rect("TXT_QuestHeader", panel, TL, ML, new Vector2(26, -62), new Vector2(400, 40)), serif, 25, Gold, TextAlignmentOptions.Left, "MỤC TIÊU");
        TMP_Text objective = Text(Rect("TXT_QuestObjective", panel, TL, TL, new Vector2(60, -88), new Vector2(590, 34)), sans, 23, Ivory, TextAlignmentOptions.TopLeft, "Vượt hầm và Hành Lang Đá Lăn, nhận Ấn Núi Lớn.", true);
        Format(objective, HudLabelFormat.Mode.Objective);
        TMP_Text progress = Text(Rect("Quest_Progress", panel, BL, BL, new Vector2(60, 18), new Vector2(590, 30)), sans, 19, Gold, TextAlignmentOptions.Left, "");
        RectTransform ribbon = AutoFrame("ChapterRibbon", quest, TC, Vector2.zero, 52, S("UI_Chapter_Ribbon"), 80f / 52, 98, 98, 400);
        Text(Rect("TXT_Chapter", ribbon, MC, MC, Vector2.zero, Vector2.zero), serif, 23, Gold, TextAlignmentOptions.Center, Titles[2]);

        // 3. Ô vật phẩm nhanh
        RectTransform slot = Rect("QuickSlot_Q", root, BL, BL, new Vector2(42, 33), new Vector2(380, 160));
        RectTransform tag = AutoFrame("Label_Frame", slot, ML, new Vector2(60, 0), 56, S("UI_Hint_Pill"), 1.15f, 102, 24, 120);
        Text(Rect("TXT_Potions", tag, MC, MC, Vector2.zero, Vector2.zero), sans, 25, Gold, TextAlignmentOptions.Left, "[Q] Túi sơ cứu");
        Img(Rect("Slot_Octagon", slot, ML, MC, new Vector2(80, 0), new Vector2(164, 164)), S("UI_Slot_Octagon"));
        Img(Rect("Icon_Pouch", slot, ML, MC, new Vector2(80, 1), new Vector2(134, 134)), S("UI_Icon_MedPouch"));
        RectTransform count = Rect("CountBadge", slot, ML, MC, new Vector2(133, -54), new Vector2(48, 48));
        Img(count, S("UI_Count_Badge"));
        Text(Fill(Rect("CountBadge_TMP", count, MC, MC, Vector2.zero, Vector2.zero)), sans, 25, Gold, TextAlignmentOptions.Center, "2");

        // 5. Gợi ý Đèn Sen
        RectTransform hint = AutoFrame("LanternHint_Pill", root, BR, new Vector2(-42, 36), 56, S("UI_Hint_Pill"), 1.15f, 16, 22, 200);
        Img(Rect("Icon_Lotus", hint, MC, MC, Vector2.zero, Vector2.zero), Icon(2)).preserveAspect = true;
        var lotus = hint.GetChild(0).gameObject.AddComponent<LayoutElement>(); lotus.preferredWidth = 50; lotus.preferredHeight = 50;
        TMP_Text hintText = Text(Rect("TXT_LanternEnergy", hint, MC, MC, Vector2.zero, Vector2.zero), sans, 24, Ivory, TextAlignmentOptions.Left, "Giữ chuột phải để chiếu tập trung");
        Format(hintText, HudLabelFormat.Mode.LanternHint);
        BuilderUtil.Set(hint.gameObject.AddComponent<HudTextFrame>(), "label", hintText);

        // 4. Nhắc tương tác
        TMP_Text prompt = Prompt("InteractPrompt", "TXT_InteractionPrompt", root, "[E] Nhận Ấn Núi Lớn");
        BuilderUtil.Set(prompt.transform.parent.gameObject.AddComponent<HudTextFrame>(), "label", prompt);
        Prompt("HUD_WaterShrinePrompt", "TXT_Prompt", root, "[E] Đổi mực nước").transform.parent.gameObject.SetActive(false);

        RectTransform tile = Rect("HUD_EarthTilePrompt", root, BC, BC, new Vector2(-44, 36), new Vector2(900, 110));
        var row = tile.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.childAlignment = TextAnchor.LowerCenter; row.spacing = 22; row.childControlWidth = row.childControlHeight = true; row.childForceExpandWidth = row.childForceExpandHeight = false;
        TMP_Text tileText = Prompt("PromptBanner_9Slice", "TXT_Prompt", tile, "[E] Nâng khối đất");
        Object.DestroyImmediate(tileText.transform.parent.GetComponent<ContentSizeFitter>());
        tileText.transform.parent.GetComponent<HorizontalLayoutGroup>().padding.left = 112;
        RectTransform hex = Rect("Badge_Mountain", tileText.transform.parent, ML, MC, new Vector2(52, 0), new Vector2(102, 102));
        hex.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        Img(hex, S("UI_Badge_Hexagon")); Img(Rect("Icon", hex, MC, MC, Vector2.zero, new Vector2(56, 56)), Icon(3));
        RectTransform runes = Rect("C3_RuneSteps_012", tile, MC, MC, Vector2.zero, Vector2.zero);
        var steps = runes.gameObject.AddComponent<LayoutElement>(); steps.preferredWidth = 312; steps.preferredHeight = 104;
        for (int i = 0; i < 3; i++)
        {
            RectTransform step = Rect("RuneStep_" + i, runes, BL, BC, new Vector2(52 + i * 104, -4), new Vector2(112, 112));
            Img(step, S("UI_C3_RuneStep_" + i));
            Text(Rect("TXT_Level", step, BC, MC, new Vector2(0, new[] { 23, 28, 34 }[i]), new Vector2(60, 30)), sans, 19, Ivory, TextAlignmentOptions.Center, $"[{i}]");
        }
        tile.gameObject.SetActive(false);

        // 6. Trùm và cơ chế C4
        const float bw = 790, k = bw / 1024f;
        RectTransform boss = Rect("BossBar_Root", root, TC, TC, new Vector2(0, -10), new Vector2(bw, 160 * k));
        RectTransform bossMask = Fill(Rect("MaskObj", boss, MC, MC, Vector2.zero, Vector2.zero));
        Img(bossMask, S("UI_BossBar_Mask")); bossMask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        Img(Fill(Rect("Track", bossMask, MC, MC, Vector2.zero, Vector2.zero)), S("UI_BossBar_Track"));
        Image BossFill(string n, string sprite, float width)
        {
            Image i = Img(Rect(n, bossMask, MC, MC, Vector2.zero, new Vector2(width, 160 * k)), S(sprite)); i.type = Image.Type.Filled; i.fillMethod = Image.FillMethod.Horizontal; i.fillOrigin = 0; return i;
        }
        Image bossTrail = BossFill("TrailFill", "UI_Bar_Fill_Trail", 749 * k), bossMain = BossFill("MainFill", "UI_BossBar_Fill", bw);
        RectTransform bossValue = Fill(Rect("Value", boss, MC, MC, Vector2.zero, Vector2.zero));
        Img(Fill(Rect("Frame", boss, MC, MC, Vector2.zero, Vector2.zero)), S("UI_BossBar_Frame"));
        TMP_Text bossLabel = Text(Rect("TXT_BossName", boss, MC, MC, new Vector2(0, -7), new Vector2(560, 40)), sans, 22, Color.white, TextAlignmentOptions.Center, "Rết Đá  220/220");
        Format(bossLabel, HudLabelFormat.Mode.BossTitle);
        Text(Rect("TXT_BossPlace", boss, MC, MC, new Vector2(0, -44), new Vector2(270, 24)), serif, 12.5f, Gold, TextAlignmentOptions.Center, BossPlaces[2]);
        var bossBar = boss.gameObject.AddComponent<HudFillBar>();
        BuilderUtil.Set(bossBar, "source", bossValue); BuilderUtil.Set(bossBar, "mainFill", bossMain); BuilderUtil.Set(bossBar, "trailFill", bossTrail);
        var range = new SerializedObject(bossBar); range.FindProperty("mainRange").vector2Value = new Vector2(.5f - 374.5f / 1024, .5f + 374.5f / 1024); range.ApplyModifiedPropertiesWithoutUndo();   // lòng thanh rộng 749/1024
        RectTransform warn = AutoFrame("Warning", boss, TC, new Vector2(0, -126), 44, S("UI_Prompt_Banner"), 96f / 44, 66, 66, 300);
        Text(Rect("TXT_Warning", warn, MC, MC, Vector2.zero, Vector2.zero), sans, 20, C("#FFB45E"), TextAlignmentOptions.Center, "NÂNG KHỐI ĐẤT CHẶN HANG");
        warn.gameObject.SetActive(false); boss.gameObject.SetActive(false);

        RectTransform tide = Rect("C4_TideWarning", root, TC, TC, new Vector2(0, -262), new Vector2(620, 78));
        Img(tide, S("UI_C4_TideBanner"));
        Text(Fill(Rect("TXT_Tide", tide, MC, MC, Vector2.zero, Vector2.zero)), sans, 25, Cyan, TextAlignmentOptions.Center, "NƯỚC SẮP DÂNG · 03s");
        tide.gameObject.SetActive(false);

        RectTransform gauge = Rect("C4_WaterGauge", root, MR, MR, new Vector2(-42, 0), new Vector2(232, 244));
        Img(Rect("Level_Plate", gauge, ML, ML, new Vector2(92, 0), new Vector2(140, 222)), S("UI_C4_LevelPlate"), 1.08f);
        RectTransform tube = Rect("Tube", gauge, ML, ML, Vector2.zero, new Vector2(120, 240));
        const float inner = 206 * 240f / 256;
        Img(Fill(Rect("Back", tube, MC, MC, Vector2.zero, Vector2.zero)), S("UI_C4_WaterGauge_Back"));
        RectTransform clipWater = Rect("WaterClip", tube, MC, MC, Vector2.zero, new Vector2(120, inner)); clipWater.gameObject.AddComponent<RectMask2D>();
        Image water = Img(Rect("Gauge_Fill", clipWater, MC, MC, Vector2.zero, new Vector2(120, 240)), S("UI_C4_WaterGauge_Fill"));
        water.type = Image.Type.Filled; water.fillMethod = Image.FillMethod.Vertical; water.fillOrigin = 0;
        RectTransform level = Rect("Level", clipWater, BC, BC, Vector2.zero, new Vector2(120, 94));
        Img(Rect("Crest", level, TC, MC, new Vector2(0, 0), new Vector2(120, 30)), S("UI_C4_WaterCrest"));
        Img(Fill(Rect("Frame", tube, MC, MC, Vector2.zero, Vector2.zero)), S("UI_C4_WaterGauge"));
        for (int i = 0; i < 3; i++)      // 0 Thấp ở dưới, 1 Giữa, 2 Cao ở trên
            Text(Rect("TXT_Level_" + i, gauge, ML, ML, new Vector2(124, (i - 1) * 74), new Vector2(100, 40)), sans, 23, Ivory, TextAlignmentOptions.Left, new[] { "Thấp", "Giữa", "Cao" }[i]);
        gauge.gameObject.SetActive(false);

        var hud = root.gameObject.AddComponent<VietnameseHud>();
        foreach ((string field, Object value) in new (string, Object)[] { ("glow", glow), ("lowHealthRing", low), ("questPanel", panel), ("objective", objective), ("progress", progress),
            ("status", status), ("quest", quest), ("bossBar", boss), ("tideWarning", tide) }) BuilderUtil.Set(hud, field, value);

        PrefabUtility.SaveAsPrefabAsset(root.gameObject, PrefabPath);
        Object.DestroyImmediate(root.gameObject);
    }

    static TMP_Text Prompt(string name, string textName, Transform parent, string sample)
    {
        RectTransform r = AutoFrame(name, parent, BC, new Vector2(0, 36), 80, S("UI_Prompt_Banner"), 1.2f, 88, 88, 360);
        return Text(Rect(textName, r, MC, MC, Vector2.zero, Vector2.zero), sans, 26, Gold, TextAlignmentOptions.Center, sample);
    }

    // Dòng báo ngắn nằm trên khung [E] để hai bên không che nhau.
    static void Toast()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(ToastPrefab);
        Transform toast = root.GetComponentsInChildren<Transform>(true).First(t => t.name == "Toast_Jade");
        var r = (RectTransform)toast; r.anchoredPosition = new Vector2(0, 150); r.sizeDelta = new Vector2(980, 64);
        var image = toast.GetComponent<Image>(); image.sprite = S("UI_Prompt_Banner"); image.type = Image.Type.Sliced; image.pixelsPerUnitMultiplier = 1.5f; image.color = Color.white;
        foreach (Outline o in toast.GetComponents<Outline>()) o.enabled = false;
        foreach (Transform child in toast) if (!child.GetComponent<TMP_Text>()) child.gameObject.SetActive(false);
        var text = toast.GetComponentInChildren<TMP_Text>(true); text.font = sans; text.color = Ivory; text.fontSize = 22;
        text.enableAutoSizing = true; text.fontSizeMin = 15; text.fontSizeMax = 22; text.margin = new Vector4(80, 0, 80, 0);
        PrefabUtility.SaveAsPrefabAsset(root, ToastPrefab); PrefabUtility.UnloadPrefabContents(root);
    }

    // ------------------------------------------------------------------ thay trong scene
    static T[] InScene<T>() where T : Component => SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
    static T One<T>() where T : Component => InScene<T>().Single();
    static Object Get(Object target, string field) => new SerializedObject(target).FindProperty(field).objectReferenceValue;

    // Chuyển mọi tham chiếu serialize trong scene từ đối tượng cũ sang mới.
    static int Repoint(Object from, Object to)
    {
        if (from == null || to == null || from == to) return 0;
        int n = 0;
        foreach (MonoBehaviour c in InScene<MonoBehaviour>())
        {
            if (c == null) continue;
            var so = new SerializedObject(c); SerializedProperty p = so.GetIterator(); bool changed = false;
            while (p.Next(true))
                if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue == from && p.name != "m_GameObject") { p.objectReferenceValue = to; changed = true; n++; }
            if (changed) so.ApplyModifiedPropertiesWithoutUndo();
        }
        return n;
    }

    [MenuItem("Tools/Son Doong/HUD Viet Nam/4. Thay HUD trong scene dang mo")]
    public static void Install()
    {
        Fonts();
        int chapter = Array.IndexOf(Scenes, SceneManager.GetActiveScene().name) + 1;
        if (chapter == 0) throw new Exception("Chỉ cài vào bốn scene C1-C4.");
        Transform canvas = InScene<Canvas>().Single(c => c.name == "Canvas_Gameplay").transform;
        if (canvas.Find(RootName)) throw new Exception("Scene đã có HUD Việt Nam.");
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; scaler.matchWidthOrHeight = .5f;

        var hud = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath), canvas);
        hud.name = RootName; hud.transform.SetAsFirstSibling();
        Transform F(string path) => hud.transform.Find(path) ?? throw new Exception("HUD thiếu " + path);
        TMP_Text T(string path) => F(path).GetComponent<TMP_Text>();

        var bars = One<HudBars>(); var player = One<PlayerMotor>().gameObject;
        var lantern = player.GetComponent<LanternController>(); var ui = hud.GetComponent<VietnameseHud>();
        BuilderUtil.Set(ui, "vitals", player.GetComponent<PlayerVitals>()); BuilderUtil.Set(ui, "lantern", lantern);

        // Gom HUD cũ trước khi đổi tham chiếu.
        var old = new List<GameObject>();
        void Old(string name) { foreach (Transform t in canvas.GetComponentsInChildren<Transform>(true)) if (t.name == name && !t.IsChildOf(hud.transform)) old.Add(t.gameObject); }
        foreach (string name in new[] { "Vitals_Frame", "Resource_Card", "Potion_Quickslot", "Quest_Frame", "Quest_Card", "C34_UI_HudFrame", "TXT_QuestObjective", "TXT_InteractionPrompt", "TXT_LanternEnergy",
            "TXT_PlayerHealth", "TXT_PlayerStamina", "BossBar", "HUD_EarthTilePrompt", "HUD_BossBar", "HUD_WaterShrinePrompt", "HUD_WaterLevel", "HUD_TideCountdown" }) Old(name);
        foreach (Transform t in bars.transform) old.Add(t.gameObject);

        // HudBars
        string[] rows = { "HP", "Stamina", "Lantern" }, fills = { "healthFill", "staminaFill", "lanternFill" }, labels = { "healthLabel", "staminaLabel", "lanternLabel" };
        for (int i = 0; i < 3; i++)
        {
            BuilderUtil.Set(bars, fills[i], (RectTransform)F("StatusCluster/BarsGroup/" + rows[i] + "/Value"));
            BuilderUtil.Set(bars, labels[i], T("StatusCluster/BarsGroup/" + rows[i] + "/Label"));
        }
        BuilderUtil.Set(bars, "lanternGroup", F("StatusCluster/BarsGroup/Lantern").gameObject);
        BuilderUtil.Set(bars, "potionText", T("QuickSlot_Q/Label_Frame/TXT_Potions")); BuilderUtil.Set(bars, "potionCount", T("QuickSlot_Q/CountBadge/CountBadge_TMP"));
        BuilderUtil.Set(bars, "potionIcon", F("QuickSlot_Q/Icon_Pouch").GetComponent<Image>());
        BuilderUtil.Set(bars, "potionSprite", S("UI_Icon_MedPouch")); BuilderUtil.Set(bars, "potionEmptySprite", S("UI_Icon_MedPouch_Empty"));

        // Nhiệm vụ, nhắc E, gợi ý đèn: đổi theo tham chiếu nên Nhật ký, HUD chương cũng đi theo.
        MonoBehaviour tracker = (MonoBehaviour)InScene<QuestTracker>().FirstOrDefault() ?? One<ChapterQuestTracker>();
        TMP_Text progress = T("QuestCluster/QuestPanel_BG/Quest_Progress");
        Repoint(Get(tracker, "objectiveText"), T("QuestCluster/QuestPanel_BG/TXT_QuestObjective"));
        if (tracker is QuestTracker) Repoint(Get(tracker, "progressText"), progress);
        foreach (Chapter02Atmosphere air in InScene<Chapter02Atmosphere>()) Repoint(Get(air, "progressText"), progress);
        Repoint(Get(One<InteractionScanner>(), "promptText"), T("InteractPrompt/TXT_InteractionPrompt"));
        Repoint(Get(lantern, "energyText"), T("LanternHint_Pill/TXT_LanternEnergy"));
        T("QuestCluster/ChapterRibbon/TXT_Chapter").text = Titles[chapter - 1]; T("BossBar_Root/TXT_BossPlace").text = BossPlaces[chapter - 1];
        if (chapter == 4) Framed(F("QuestCluster"));

        // Thanh trùm
        MonoBehaviour boss = (MonoBehaviour)InScene<BossBase>().FirstOrDefault() ?? One<StoneGuardian>();
        BuilderUtil.Set(boss, "bossBar", F("BossBar_Root").gameObject); BuilderUtil.Set(boss, "bossBarFill", (RectTransform)F("BossBar_Root/Value")); BuilderUtil.Set(boss, "bossBarLabel", T("BossBar_Root/TXT_BossName"));

        foreach (Chapter03Hud c3 in InScene<Chapter03Hud>())
        {
            BuilderUtil.Set(c3, "tileGroup", F("HUD_EarthTilePrompt").gameObject); BuilderUtil.Set(c3, "tilePrompt", T("HUD_EarthTilePrompt/PromptBanner_9Slice/TXT_Prompt"));
            BuilderUtil.Set(c3, "pips", Enumerable.Range(0, 3).Select(i => F("HUD_EarthTilePrompt/C3_RuneSteps_012/RuneStep_" + i).GetComponent<Image>()).ToArray());
            BuilderUtil.Set(c3, "pipLabels", Enumerable.Range(0, 3).Select(i => T("HUD_EarthTilePrompt/C3_RuneSteps_012/RuneStep_" + i + "/TXT_Level")).ToArray());
            BuilderUtil.Set(c3, "pipOn", Color.white); BuilderUtil.Set(c3, "pipOff", new Color(.55f, .55f, .55f, .8f));
            Warning(c3);
        }
        foreach (Chapter04Hud c4 in InScene<Chapter04Hud>())
        {
            BuilderUtil.Set(c4, "shrineGroup", F("HUD_WaterShrinePrompt").gameObject); BuilderUtil.Set(c4, "shrinePrompt", T("HUD_WaterShrinePrompt/TXT_Prompt"));
            BuilderUtil.Set(c4, "levelGroup", F("C4_WaterGauge").gameObject); BuilderUtil.Set(c4, "levelFill", (RectTransform)F("C4_WaterGauge/Tube/WaterClip/Level"));
            BuilderUtil.Set(c4, "levelImage", F("C4_WaterGauge/Tube/WaterClip/Gauge_Fill").GetComponent<Image>());
            BuilderUtil.Set(c4, "levelLabels", Enumerable.Range(0, 3).Select(i => T("C4_WaterGauge/TXT_Level_" + i)).ToArray());
            BuilderUtil.Set(c4, "levelHeights", new[] { 32f, 96f, 160f });
            BuilderUtil.Set(c4, "tideGroup", F("C4_TideWarning").gameObject); BuilderUtil.Set(c4, "tideText", T("C4_TideWarning/TXT_Tide"));
            Warning(c4);
        }
        void Warning(Object target) { BuilderUtil.Set(target, "warningGroup", F("BossBar_Root/Warning").gameObject); BuilderUtil.Set(target, "warningText", T("BossBar_Root/Warning/TXT_Warning")); }

        Leftovers(canvas, hud.transform);

        // Báo tham chiếu còn trỏ vào HUD cũ trước khi xóa; có thì dừng.
        var doomed = new HashSet<Object>(old.Where(o => o).SelectMany(o => o.GetComponentsInChildren<Transform>(true)).SelectMany(t => t.GetComponents<Component>().Cast<Object>().Append(t.gameObject)));
        var stuck = new List<string>();
        foreach (MonoBehaviour c in InScene<MonoBehaviour>())
        {
            if (c == null || doomed.Contains(c)) continue;
            SerializedProperty p = new SerializedObject(c).GetIterator();
            while (p.NextVisible(true)) if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue != null && doomed.Contains(p.objectReferenceValue)) stuck.Add($"{c.name}.{c.GetType().Name}.{p.propertyPath} -> {p.objectReferenceValue.name}");
        }
        if (stuck.Count > 0) throw new Exception("Còn tham chiếu vào HUD cũ:\n" + string.Join("\n", stuck));
        foreach (GameObject o in old) if (o) Object.DestroyImmediate(o);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log($"[HUD VN] Đã thay HUD chương {chapter}.");
    }

    // Hình 4: bảng gọn, viền kín, bốn góc hồi văn.
    static void Framed(Transform quest)
    {
        var panel = (RectTransform)quest.Find("QuestPanel_BG");
        panel.sizeDelta = new Vector2(576, 186); panel.GetComponent<Image>().sprite = S("UI_Quest_Panel_Framed");
        var ribbon = (RectTransform)quest.Find("ChapterRibbon"); ribbon.anchorMin = ribbon.anchorMax = TR; ribbon.anchoredPosition = new Vector2(-288, 0);
        void Move(string n, float dx, float width = 0) { var r = (RectTransform)panel.Find(n); r.anchoredPosition += new Vector2(dx, 0); if (width > 0) r.sizeDelta = new Vector2(width, r.sizeDelta.y); }
        Move("Diamond", 26); Move("TXT_QuestHeader", 26); Move("TXT_QuestObjective", 26, 442); Move("Quest_Progress", 26, 442);
    }

    // Phần HUD riêng của C1, C2 còn giữ chức năng: đổi font, khung và dời khỏi vùng của HUD mới.
    static void Leftovers(Transform canvas, Transform hud)
    {
        foreach (Transform t in canvas.GetComponentsInChildren<Transform>(true).ToArray())
        {
            if (t.IsChildOf(hud)) continue;
            var r = t as RectTransform; var text = t.GetComponent<TMP_Text>();
            void Style(float size, Color color, TMP_FontAsset font) { text.font = font; text.fontSize = size; text.color = color; if (font == serif) text.characterSpacing = 6; foreach (Shadow s in t.GetComponents<Shadow>()) s.enabled = false; }
            void Frame(string sprite, float ppu)
            {
                var i = t.GetComponent<Image>(); i.sprite = S(sprite); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = ppu; i.color = Color.white; i.raycastTarget = false;
                foreach (Shadow s in t.GetComponents<Shadow>()) s.enabled = false;
                foreach (Transform child in t) if (child.name.StartsWith("REV_Border") || child.name == "Kenney_Frame") child.gameObject.SetActive(false);
            }
            switch (t.name)
            {
                case "Controls": Style(15, new Color(.95f, .92f, .83f, .8f), sans); r.anchoredPosition = new Vector2(0, 8); r.sizeDelta = new Vector2(960, 24); break;
                case "Area_Title": Style(27, Gold, serif); r.anchoredPosition = new Vector2(0, -270); break;
                case "TXT_SealProgress": case "TXT_DrumPuzzleStatus": case "TXT_MirrorStatus": Style(21, Ivory, sans); break;
                case "C2_ZoneBanner": Frame("UI_Chapter_Ribbon", 80f / 56); r.anchoredPosition = new Vector2(0, -262); r.sizeDelta = new Vector2(720, 56); break;
                case "ZoneName": Style(22, Gold, serif); break;
                case "Combat_Hint_Backdrop": Frame("UI_Prompt_Banner", 1.5f); r.anchoredPosition = new Vector2(0, 222); r.sizeDelta = new Vector2(1100, 64); break;
                case "Combat_Hint": Style(21, Ivory, sans); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(90, 0); r.offsetMax = new Vector2(-90, 0); text.alignment = TextAlignmentOptions.Center; break;
                case "Focus_Progress":
                    r.anchoredPosition = new Vector2(0, -150); r.sizeDelta = new Vector2(660, 48);
                    var fill = (RectTransform)t.Find("Fill"); var old = t.GetComponent<Image>(); old.enabled = false; fill.GetComponent<Image>().enabled = false;
                    foreach (Shadow s in t.GetComponents<Shadow>()) s.enabled = false;
                    foreach (Transform child in t) if (child.name.StartsWith("REV_Border") || child.name == "Kenney_Frame") child.gameObject.SetActive(false);
                    RectTransform mask = Fill(Rect("MaskObj", t, MC, MC, Vector2.zero, Vector2.zero)); Img(mask, S("UI_Bar_Mask_Slanted"), 2); mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                    Img(Fill(Rect("Track", mask, MC, MC, Vector2.zero, Vector2.zero)), S("UI_Bar_Track"));
                    Image main = Img(Fill(Rect("MainFill", mask, MC, MC, Vector2.zero, Vector2.zero)), S("UI_Bar_Fill_Lantern")); main.type = Image.Type.Filled; main.fillMethod = Image.FillMethod.Horizontal; main.fillOrigin = 0;
                    Img(Fill(Rect("Frame", t, MC, MC, Vector2.zero, Vector2.zero)), S("UI_Bar_Frame_Slanted"), 2);
                    var driver = t.gameObject.AddComponent<HudFillBar>(); BuilderUtil.Set(driver, "source", fill); BuilderUtil.Set(driver, "mainFill", main);
                    var label = t.Find("Label").GetComponent<TMP_Text>(); label.transform.SetAsLastSibling(); label.font = sans; label.fontSize = 19; label.color = Color.white;
                    Fill(label.rectTransform, 20, 0, 60); label.alignment = TextAlignmentOptions.Center; break;
            }
        }
    }
}
