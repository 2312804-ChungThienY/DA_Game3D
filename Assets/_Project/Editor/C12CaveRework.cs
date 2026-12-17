using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Lớp hình hang động Chương 1–2 theo hồ sơ kỹ thuật 3D (PDF 32 trang). Hình sinh bởi SourceAssets/C1C2/Env/*.py.
/// Chỉ thêm hình dưới root C12_Env và tắt MeshRenderer/đèn trang trí cũ; không đụng collider, script, ID hay vị trí gameplay. Chạy lại được nhiều lần.
/// </summary>
public static partial class C12CaveRework
{
    const string Art = "Assets/_Project/Art/Chapter01_02/Env/", Models = Art + "Models/", Tex = Art + "Textures/T_C12_", Tex34 = "Assets/_Project/Art/Chapter03_04/Textures/T_C34", MatDir = "Assets/_Project/Materials/Chapter01_02/";
    const string RootName = "C12_Env", LightName = "C12_EnvLight", Tag = "c12e14";
    static bool C1 { get { return EditorSceneManager.GetActiveScene().name.StartsWith("02_"); } }
    static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString(h, out c); return c; }

    [MenuItem("Tools/Chapter 1-2/Environment/Apply cave art to open scene")]
    public static void ApplyMenu() { Debug.Log(Apply()); }

    public static string Apply()
    {
        string s = EditorSceneManager.GetActiveScene().name;
        if (!s.StartsWith("02_") && !s.StartsWith("03_")) return "Chỉ dùng cho scene 02/03.";
        Materials(); Importers(); int hid = HideOld(); int n = Rooms(); string p = Props(); int l = Lights();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        return s + ": tắt " + hid + " renderer cũ, " + n + " phòng, " + l + " đèn; " + p;
    }

    // ------------------------------------------------------------------ texture + material
    static Texture2D T(string p, bool normal = false, bool clamp = false, bool alpha = false, int size = 1024, bool linear = false)
    {
        if (!p.Contains("/")) p = (p.StartsWith("R_") || p.StartsWith("_") ? Tex34 : Tex) + p; if (!p.EndsWith(".png")) p += ".png";
        var ti = AssetImporter.GetAtPath(p) as TextureImporter; if (!ti) return null; bool d = false;
        if (p.StartsWith(Tex))          // chỉ đổi thiết lập của texture do mình tạo
        {
            if (normal && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; d = true; }
            if (ti.maxTextureSize != size) { ti.maxTextureSize = size; d = true; }
            if (ti.anisoLevel != 6) { ti.anisoLevel = 6; d = true; }
            if (clamp && ti.wrapMode != TextureWrapMode.Clamp) { ti.wrapMode = TextureWrapMode.Clamp; d = true; }
            if (linear && ti.sRGBTexture) { ti.sRGBTexture = false; d = true; }
            if (alpha && !ti.alphaIsTransparency) { ti.alphaIsTransparency = true; ti.mipMapsPreserveCoverage = true; ti.alphaTestReferenceValue = .42f; d = true; }
            if (d) ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    static Material New(string name, string shader = "Universal Render Pipeline/Lit")
    {
        Directory.CreateDirectory(MatDir); string path = MatDir + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
        EditorUtility.SetDirty(m); return m;
    }

    static Material Lit(string name, Texture2D d, Texture2D n, string tint, float smooth, float metal = 0, float bump = 1f, float macro = 0f, float macroTile = .17f)
    {
        var m = New(name); m.SetColor("_BaseColor", Hex(tint)); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal); m.SetTexture("_BaseMap", d);
        if (n) { m.SetTexture("_BumpMap", n); m.SetFloat("_BumpScale", bump); m.EnableKeyword("_NORMALMAP"); }
        if (macro > 0) { m.SetTexture("_DetailAlbedoMap", T("R_Macro")); m.SetTextureScale("_DetailAlbedoMap", Vector2.one * macroTile); m.SetFloat("_DetailAlbedoMapScale", macro); m.EnableKeyword("_DETAIL_SCALED"); }
        return m;
    }

    static void Glow(Material m, Texture2D e, string hex, float k) { m.EnableKeyword("_EMISSION"); m.SetTexture("_EmissionMap", e); m.SetColor("_EmissionColor", Hex(hex) * k); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }

    static void Cut(Material m) { m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", .40f); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cull", 0); m.doubleSidedGI = true; m.renderQueue = (int)RenderQueue.AlphaTest; m.SetOverrideTag("RenderType", "TransparentCutout"); }

    static void Blend(Material m, float a)
    {
        var c = m.GetColor("_BaseColor"); c.a = a; m.SetColor("_BaseColor", c); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)RenderQueue.Transparent - 20;
    }

    static void Materials()
    {
        // Tên giữ nguyên trong FBX; bản …C2 thay bằng đá vôi sáng của Giếng Trời khi ráp cảnh 03.
        Lit("M12_Karst", T("R_Karst_D"), T("R_Karst_N"), "#CFD1C0", .25f, 0, 1.25f, .7f); Lit("M12_KarstC2", T("R_Karst_D"), T("R_Karst_N"), "#E4DEC8", .27f, 0, 1.2f, .6f);
        Lit("M12_Flowstone", T("R_Flowstone_D"), T("R_Flowstone_N"), "#CFC8B0", .40f, 0, .9f, .6f); Lit("M12_FlowstoneC2", T("R_Flowstone_D"), T("R_Flowstone_N"), "#D8D0B4", .38f, 0, .9f, .6f);
        Lit("M12_Masonry", T("R_Masonry_D"), T("R_Masonry_N"), "#CEC9B2", .28f, 0, 1.2f, .8f, .11f); Lit("M12_MasonryC2", T("R_Masonry_D"), T("R_Masonry_N"), "#DCD3B6", .28f, 0, 1.2f, .7f, .11f);
        Lit("M12_Dirt", T("R_Dirt_D"), T("R_Dirt_N"), "#8F8268", .26f, 0, 1f, .5f); Lit("M12_Moss", T("R_Moss_D"), T("R_Moss_N"), "#D0D6A0", .08f, 0, 1.2f, .5f, .25f);
        Lit("M12_Root", T("Bark_D"), T("Bark_N"), "#A08A70", .16f); Lit("M12_RootBark", T("Bark_D"), T("Bark_N"), "#C4AE90", .14f);
        var f = Lit("M12_Foliage", T("R_Foliage"), null, "#E8F2C8", .10f); Cut(f); Glow(f, T("R_Foliage"), "#E4F0B8", .16f); var lf = Lit("M12_Leaf", T("Leaf", alpha: true), null, "#E8F0D0", .14f); Cut(lf); Glow(lf, T("Leaf", alpha: true), "#FFFFFF", .17f);
        Lit("M12_Trim", T("Trim_D"), T("Trim_N", true), "#C9C6B4", .26f, 0, 1.6f); Lit("M12_TrimC2", T("Trim_D"), T("Trim_N", true), "#F2E8C8", .26f, 0, 1.6f);
        Lit("M12_ArenaC1", T("ArenaC1_D", size: 2048), T("ArenaC1_N", true, size: 2048), "#E8E6DA", .27f, 0, 1.9f); Lit("M12_ArenaC2", T("ArenaC2_D", size: 2048), T("ArenaC2_N", true, size: 2048), "#FFFFFF", .27f, 0, 1.9f);
        Lit("M12_StoneBlue", T("_Stone_D"), T("_Stone_N"), "#5E8E9C", .34f, 0, 1f);
        Lit("M12_WoodDark", T("_Wood_D"), T("_Wood_N"), "#3A2418", .25f); var rl = Lit("M12_ReliefStone", T("R_Masonry_D"), T("R_Masonry_N"), "#F4ECD0", .24f, 0, .9f, .4f); Glow(rl, null, "#B8A878", .05f);
        var wr = New("M12_WindRibbon", "Universal Render Pipeline/Unlit"); wr.SetTexture("_BaseMap", T("Fall", alpha: true)); wr.SetColor("_BaseColor", Hex("#8FF2E4") * 1.2f); Blend(wr, .17f); wr.SetFloat("_Cull", 0);
        Lit("M12_StatueBronze", T("_Bronze_2K_D"), T("_Bronze_2K_N"), "#F0C070", .48f, .30f); Lit("M12_StatueGold", T("_Bronze_2K_D"), T("_Bronze_2K_N"), "#FFD890", .50f, .35f);
        Lit("M12_ArenaP1", T("ArenaC1_D", size: 2048), T("ArenaC1_N", true, size: 2048), "#FFF4DC", .25f, 0, 1.9f);
        var fl = New("M12_Fall", "Universal Render Pipeline/Unlit"); fl.SetTexture("_BaseMap", T("Fall", alpha: true)); fl.SetColor("_BaseColor", Hex("#DDF2EE")); Blend(fl, .8f); fl.SetFloat("_Cull", 0);
        Lit("M12_SealDoor", T("SealDoor_D"), T("SealDoor_N", true), "#D4D6C8", .30f, 0, 1.8f);
        var b = Lit("M12_DrumFace", T("DrumFace_D", size: 2048), T("DrumFace_N", true, size: 2048), "#FFFFFF", 1f, 1, 1.2f); b.SetTexture("_MetallicGlossMap", T("DrumFace_M", linear: true)); b.EnableKeyword("_METALLICSPECGLOSSMAP"); b.SetFloat("_Smoothness", .95f);
        var bg = Lit("M12_DrumFaceGlow", T("DrumFace_D", size: 2048), T("DrumFace_N", true, size: 2048), "#FFFFFF", .95f, 1, 1.2f); bg.SetTexture("_MetallicGlossMap", T("DrumFace_M", linear: true)); bg.EnableKeyword("_METALLICSPECGLOSSMAP"); Glow(bg, T("DrumFace_E"), "#FFC65A", 1.1f);
        Lit("M12_Bronze", T("_Bronze_2K_D"), T("_Bronze_2K_N"), "#D8B070", .55f, .80f); Lit("M12_Patina", T("_Bronze_2K_D"), T("_Bronze_2K_N"), "#6FA894", .42f, .55f); Lit("M12_Gold", null, null, "#E2AE4A", .62f, .85f);
        Lit("M12_Wood", T("_Wood_D"), T("_Wood_N"), "#A89478", .20f); Lit("M12_WoodRed", T("_Wood_D"), T("_Wood_N"), "#70463A", .25f); Lit("M12_Tile", T("_Stone_D"), T("_Stone_N"), "#4E8A62", .40f, 0, .8f); Lit("M12_TileC2", T("_Stone_D"), T("_Stone_N"), "#6C8A5C", .30f, 0, .8f);
        Lit("M12_Cloth", null, null, "#CDBB92", .08f); Lit("M12_Rope", null, null, "#9C7F52", .1f); Lit("M12_Paper", null, null, "#E6D7AE", .12f); Lit("M12_Iron", null, null, "#2A2622", .35f, .6f); Lit("M12_Jade", T("_Stone_D"), T("_Stone_N"), "#5FB08A", .62f, 0, .5f); Lit("M12_StoneGreen", T("R_Masonry_D"), T("R_Masonry_N"), "#8FA894", .32f, 0, 1.2f);
        foreach (var q in new[] { new[] { "M12_CrystalBlue", "#1E9CFF", "#0F5C96" }, new[] { "M12_CrystalViolet", "#7A35F5", "#4A2296" }, new[] { "M12_CrystalTeal", "#1FD0C4", "#0E6E6C" } }) { var m = Lit(q[0], null, null, q[2], .86f, .05f); Glow(m, T("Crystal_E"), q[1], 1.7f); }
        var lamp = Lit("M12_LampGlow", null, null, "#5A3010", .2f); Glow(lamp, null, "#FF9A36", 1.7f); var ember = Lit("M12_Ember", null, null, "#3A140A", .1f); Glow(ember, null, "#FF6A1A", 2.4f);
        var gg = Lit("M12_GoldGlow", null, null, "#E2AE4A", .6f, .7f); Glow(gg, null, "#FFC04A", 1.3f); var cg = Lit("M12_WindGlow", null, null, "#2A5E70", .5f); Glow(cg, null, "#62DDF0", 1.7f);
        var wv = Lit("M12_WindVeil", null, null, "#1A4A58", .6f); Glow(wv, T("Crystal_E"), "#4FD6E8", 1.2f); Blend(wv, .55f);
        var w = Lit("M12_Water", null, T("Water_N", true), "#174A5C", .92f, .1f, .14f); Blend(w, .93f); w.SetFloat("_EnvironmentReflections", 0); w.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); var mr = Lit("M12_MirrorGlass", null, null, "#B8D8DC", .97f, .95f); Glow(mr, null, "#2C4C52", .35f);
        var v = New("M12_Void", "Universal Render Pipeline/Unlit"); v.SetColor("_BaseColor", Hex("#05090B")); v.SetFloat("_Cull", 0);
        var s1 = New("M12_SkyWarm", "Universal Render Pipeline/Unlit"); s1.SetColor("_BaseColor", Hex("#F4F0C4") * 1.9f); s1.SetFloat("_Cull", 0);
        AssetDatabase.SaveAssets();
    }

    public static Material Mat(string n) { return AssetDatabase.LoadAssetAtPath<Material>(MatDir + n + ".mat"); }
    static string ForScene(string n) { if (C1) return n; return Mat(n + "C2") ? n + "C2" : n; }

    static void Importers()
    {
        var names = Directory.GetFiles(MatDir, "M12_*.mat").Select(p => Path.GetFileNameWithoutExtension(p)).ToArray();
        foreach (string p in Directory.GetFiles(Models, "*.fbx").Select(x => x.Replace('\\', '/')))
        {
            var mi = AssetImporter.GetAtPath(p) as ModelImporter; if (!mi || mi.userData == Tag) continue; bool room = Path.GetFileName(p).StartsWith("E_");
            mi.userData = Tag; mi.importAnimation = false; mi.animationType = ModelImporterAnimationType.None; mi.importCameras = mi.importLights = mi.importBlendShapes = false; mi.addCollider = false; mi.importNormals = ModelImporterNormals.Calculate; mi.normalSmoothingAngle = room ? 42 : 38;
            mi.normalCalculationMode = ModelImporterNormalCalculationMode.AreaAndAngleWeighted; mi.importTangents = ModelImporterTangents.CalculateMikk; mi.meshCompression = room ? ModelImporterMeshCompression.Medium : ModelImporterMeshCompression.Low; mi.isReadable = false; mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; mi.indexFormat = ModelImporterIndexFormat.Auto;
            foreach (var id in mi.GetExternalObjectMap().Keys.ToArray()) mi.RemoveRemap(id);
            foreach (string n in names) mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), n), Mat(n));
            mi.SaveAndReimport();
        }
    }

    // ------------------------------------------------------------------ hình cũ
    static string PathOf(Transform t) { return t.parent ? PathOf(t.parent) + "/" + t.name : t.name; }
    static Transform Fresh(string parent, string name) { var p = GameObject.Find(parent).transform; var o = p.Find(name); if (o) Object.DestroyImmediate(o.gameObject); var g = new GameObject(name); g.transform.SetParent(p, false); return g.transform; }

    static readonly string[] Keep1 = { "/Clue_Papers/", "/Camp_And_KimQuy_Guides/", "/Camp_Fire/Fire", "/Flame", "/Revised_Mirrors/", "/Revised_Drums/" };
    static readonly string[] Keep2 = { "/Guide_", "/VIS_User_FloorFeather" };

    static int HideOld()
    {
        int n = 0; var keep = C1 ? Keep1 : Keep2;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
        {
            string p = PathOf(r.transform); if (!p.StartsWith("World_Geometry/") || p.Contains("/" + RootName) || keep.Any(k => p.Contains(k)) || r.GetComponent<TMPro.TMP_Text>()) continue;
            if (r.enabled) { n++; r.enabled = false; }
        }
        return n;
    }

    static int Rooms()
    {
        var root = Fresh("World_Geometry", RootName); int n = 0;
        foreach (string p in Directory.GetFiles(Models, C1 ? "E_C1_*.fbx" : "E_C2_*.fbx").Select(x => x.Replace('\\', '/')).OrderBy(x => x))
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(p), root); go.name = Path.GetFileNameWithoutExtension(p); n++;
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>())
            {
                string k = r.name; bool cast = k.StartsWith("Cave") || k.StartsWith("Stalac") || k.StartsWith("Boulder") || k.StartsWith("Roots") || k.StartsWith("Trees") || k.StartsWith("Leaves") || k.StartsWith("Build");
                r.shadowCastingMode = !cast ? ShadowCastingMode.Off : k.StartsWith("Cave") ? ShadowCastingMode.TwoSided : ShadowCastingMode.On; r.lightProbeUsage = LightProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
                if (!C1) r.sharedMaterials = r.sharedMaterials.Select(m => m ? Mat(ForScene(m.name)) ?? m : m).ToArray();
                GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.OccludeeStatic | (k.StartsWith("Cave") ? StaticEditorFlags.OccluderStatic : 0));
            }
        }
        return n;
    }

    // ------------------------------------------------------------------ đèn
    struct Sky { public float x, z, r, top, bot, k, angle; public string hex; public Sky(float a, float b, float c, float t, float f, float i, float an, string h) { x = a; z = b; r = c; top = t; bot = f; k = i; angle = an; hex = h; } }

    static int Lights()
    {
        var root = Fresh("Lighting", LightName); int n = 0; int[] cnt = { 0 };
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude))
        {
            string p = PathOf(l.transform); if (l.transform.IsChildOf(root) || !(p.StartsWith("Lighting/") || p.StartsWith("World_Geometry/"))) continue;
            if (p.Contains("Camp_Fire") || p.Contains(RootName)) continue; l.enabled = false;
        }
        System.Action<Vector3, string, float, float> P = (pos, hex, range, k) => { C34ArtLibrary.PointLight("Fill_" + (++cnt[0]), root, pos, hex, range * 1.15f, k * 1.7f); }; Grade(root);
        if (C1) Light1(root, P); else Light2(root, P);
        n = cnt[0]; return n;
    }

    // Chỉnh màu riêng cho C1/C2, ưu tiên cao hơn Global Volume chung (không sửa profile chung).
    static void Grade(Transform root)
    {
        string path = Art + "VP_C12_" + (C1 ? "C1" : "C2") + ".asset"; var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path); if (!p) { p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path); }
        UnityEngine.Rendering.Universal.ColorAdjustments c; if (!p.TryGet(out c)) { c = p.Add<UnityEngine.Rendering.Universal.ColorAdjustments>(true); AssetDatabase.AddObjectToAsset(c, p); }
        c.postExposure.Override(C1 ? .45f : .05f); c.contrast.Override(C1 ? 10 : 8); c.saturation.Override(C1 ? 14 : 10); c.colorFilter.Override(Color.white); c.hueShift.Override(0);
        EditorUtility.SetDirty(c); EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); var g = new GameObject("Grade_C12"); g.transform.SetParent(root, false); var v = g.AddComponent<Volume>(); v.isGlobal = true; v.priority = 5; v.sharedProfile = p;
    }

    static void Beam(Transform root, string name, Vector3 top, Vector3 bot, float r, string hex, float angle, float k, float shaft, string sky)
    {
        var l = C34ArtLibrary.SpotLight("Sky_" + name, root, top, bot, hex, (top - bot).magnitude + 14, angle, k); l.innerSpotAngle = angle * .45f; l.shadowStrength = .9f;
        if (shaft > 0) { C34ArtLibrary.LightShaft(root, top, bot, r, hex, shaft); C34ArtLibrary.LightShaft(root, top + new Vector3(r * .35f, 0, r * .2f), bot + new Vector3(r * .75f, 0, -r * .3f), r * .45f, hex, shaft); }
        if (sky != null) { var d = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(d.GetComponent<Collider>()); d.name = "SkyDisc_" + name; d.transform.SetParent(root, false); d.transform.SetPositionAndRotation(new Vector3(top.x, 34.5f, top.z), Quaternion.Euler(90, 0, 0)); d.transform.localScale = Vector3.one * (r * 2 + 12); var q = d.GetComponent<Renderer>(); q.sharedMaterial = Mat(sky); q.shadowCastingMode = ShadowCastingMode.Off; q.receiveShadows = false; }
    }

    static void Mote(Transform root, Vector3 c, Vector3 box, string hex, int max)
    {
        var dust = C34ArtLibrary.ParticleMat("M34_FX_Dust", "#E8D8B0", true, .5f); Color a = Hex(hex), b = a; a.a = .55f; b.a = .25f;
        C34ArtLibrary.Particles("VFX_Dust", root, c, dust, max / 9f, 9, .12f, .055f, a, b, ParticleSystemShapeType.Box, euler: Vector3.zero, box: box, max: max, sizeEnd: 1);
    }

    static void Light1(Transform root, System.Action<Vector3, string, float, float> P)
    {
        Beam(root, "K1", new Vector3(0, 27, 1.5f), new Vector3(2.5f, 0, 6), 5.2f, "#FFE3A3", 62, 3000, .13f, "M12_SkyWarm");
        Beam(root, "K2", new Vector3(16, 28, 72), new Vector3(18.5f, 0, 69), 4.2f, "#F4EBA8", 60, 3000, .13f, "M12_SkyWarm");
        Beam(root, "K3", new Vector3(-13, 22, 134), new Vector3(-14, 0, 141), 1.6f, "#BFE6E2", 56, 900, .05f, "M12_SkyWarm");
        Beam(root, "K4", new Vector3(25, 23, 212), new Vector3(27, 0, 215), 1.8f, "#A8DDF0", 60, 900, .05f, "M12_SkyWarm");
        Beam(root, "K5", new Vector3(5, 26, 297), new Vector3(0, 0, 292), 4.0f, "#FFE9B4", 62, 2800, .12f, "M12_SkyWarm");
        string teal = "#4FA7A6", warm = "#FFB066", green = "#B8D488";
        // Khu 1: ánh trời dội lên vách, hốc sau xanh lạnh
        P(new Vector3(0, 13, 2), green, 24, 42); P(new Vector3(-12, 4, 10), teal, 15, 16); P(new Vector3(12, 5, -8), teal, 15, 13); P(new Vector3(0, 4.5f, 16), "#E8D6A0", 11, 16); P(new Vector3(-11, 4, -10), teal, 14, 12); P(new Vector3(13, 5, 9), green, 12, 10);
        // Khu 2
        P(new Vector3(17, 14, 71), green, 26, 50); P(new Vector3(4, 5, 84), teal, 17, 18); P(new Vector3(32, 5, 58), teal, 17, 18); P(new Vector3(33, 5, 82), teal, 16, 16); P(new Vector3(6, 5, 58), green, 15, 12); P(new Vector3(18, 2.4f, 68), "#FFD27A", 6, 8); P(new Vector3(16, 4, 92), warm, 9, 10);
        // Khu 3
        P(new Vector3(-14, 6, 143), "#8FC4BE", 22, 30); P(new Vector3(-26, 4, 137), teal, 14, 18); P(new Vector3(-3, 4, 135), teal, 14, 12); P(new Vector3(-14, 5, 157), teal, 15, 14);
        // Khu 4
        P(new Vector3(27, 7, 213), "#6CB8D8", 24, 30); P(new Vector3(12, 4, 206), "#4C7CFF", 15, 18); P(new Vector3(40, 4, 208), "#8A5CFF", 15, 20); P(new Vector3(40, 4, 221), "#4C9CFF", 14, 16); P(new Vector3(12, 4, 220), "#8A5CFF", 14, 18); P(new Vector3(25, 4, 229), "#5CA8D8", 14, 16);
        foreach (var q in new[] { new Vector3(19, 2.2f, 207.2f), new Vector3(19.2f, 2, 219), new Vector3(35.2f, 2.2f, 212.2f) }) P(q, "#3CA8FF", 9, 12); foreach (var q in new[] { new Vector3(18.8f, 2, 213.4f), new Vector3(34.8f, 2, 206.4f), new Vector3(34.6f, 2, 218.2f) }) P(q, "#9A5CFF", 9, 12);
        // Khu 5
        P(new Vector3(0, 12, 291), "#D8D8A0", 28, 46); P(new Vector3(-15, 4, 284), teal, 15, 16); P(new Vector3(15, 4, 284), teal, 15, 16); P(new Vector3(0, 5.5f, 303), "#FFD59A", 15, 26); P(new Vector3(-15, 4, 302), teal, 14, 14); P(new Vector3(15, 4, 302), teal, 14, 14); P(new Vector3(0, 4, 266), warm, 9, 10);
        // đường nối: cứ ~13 m một điểm sáng lạnh
        var path = JsonUtility.FromJson<PathData>("{\"p\":" + File.ReadAllText("SourceAssets/C1C2/Env/data/c1_path.json").Replace("[[", "[").Replace("]]", "]").Replace("], [", ", ") + "}").p; float last = -99;
        for (int i = 0; i + 1 < path.Length; i += 2) { float z = path[i + 1]; bool link = (z > 26 && z < 45) || (z > 98 && z < 122) || (z > 167 && z < 193) || (z > 239 && z < 262); if (!link || i / 2 < last + 9) continue; float dx = i >= 2 ? Vector2.Distance(new Vector2(path[i], z), lastP) : 99; if (dx < 10) continue; lastP = new Vector2(path[i], z); P(new Vector3(path[i], 3.6f, z), teal, 13, 15); }
        Mote(root, new Vector3(0, 8, 3), new Vector3(16, 16, 16), "#FFE9B0", 140); Mote(root, new Vector3(17, 8, 71), new Vector3(22, 16, 24), "#E8F0A8", 160); Mote(root, new Vector3(-14, 5, 143), new Vector3(24, 9, 20), "#A8E0DC", 90); Mote(root, new Vector3(27, 5, 213), new Vector3(28, 9, 22), "#8CC8FF", 110); Mote(root, new Vector3(0, 7, 292), new Vector3(28, 13, 28), "#FFE9B0", 150);
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Hex("#72888A"); RenderSettings.ambientEquatorColor = Hex("#4E6668"); RenderSettings.ambientGroundColor = Hex("#464A3A");
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogColor = Hex("#24484A"); RenderSettings.fogDensity = .010f;
    }
    static Vector2 lastP = new Vector2(-999, 0);
    [System.Serializable] class PathData { public float[] p; }
    static partial void PropsImpl(ref string report);
    static string Props() { string r = ""; PropsImpl(ref r); return r; }

    static void Cloud(Transform root, string name, Vector3 c, Vector3 box, int max, float size, string hex, float alpha)
    {
        var m = C34ArtLibrary.ParticleMat("M12_FX_Cloud", "#FFFFFF", false, 1); m.SetTexture("_BaseMap", T("Cloud", alpha: true)); m.SetFloat("_SoftParticlesEnabled", 1); m.SetVector("_SoftParticleFadeParams", new Vector4(0, .35f, 0, 0)); m.EnableKeyword("_SOFTPARTICLES_ON"); EditorUtility.SetDirty(m);
        Color a = Hex(hex), b = a; a.a = alpha; b.a = alpha; var ps = C34ArtLibrary.Particles(name, root, c, m, max / 22f, 26, .22f, size, a, b, ParticleSystemShapeType.Box, euler: Vector3.zero, box: box, max: max, sizeEnd: 1.25f);
        var mn = ps.main; mn.prewarm = true; mn.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f); ps.GetComponent<ParticleSystemRenderer>().maxParticleSize = 3; ps.GetComponent<ParticleSystemRenderer>().sortingFudge = 20;
    }

    static void Light2(Transform root, System.Action<Vector3, string, float, float> P)
    {
        // Nắng qua miệng giếng: một mặt trời chính nghiêng, vài cột nắng mềm xuống từng tầng
        Beam(root, "Main", new Vector3(12, 46, 15), new Vector3(16, 0, 13), 10, "#FFE3A3", 96, 9500, 0, "M12_SkyWarm");
        Beam(root, "P1", new Vector3(5, 41, 9), new Vector3(0, 0, 0), 3.4f, "#FFE9B4", 24, 5200, .05f, null); Beam(root, "P3", new Vector3(19, 41, 16), new Vector3(38, 13, 17), 3.4f, "#FFE9B4", 30, 5200, .045f, null); Beam(root, "P5", new Vector3(5, 41, 20), new Vector3(-6.2f, 18, 29), 3.8f, "#FFE3A3", 40, 4200, .06f, null);
        string cool = "#7FB0B4", warm = "#FFD9A0", teal = "#5CC8C0";
        P(new Vector3(0, 8, 1), "#CFE0C0", 20, 26); P(new Vector3(-7, 3, -6), cool, 10, 8); P(new Vector3(-6, 3, 7), warm, 8, 8); P(new Vector3(7, 8, -5), teal, 9, 8);
        P(new Vector3(21, 12, -4), "#CFE0C0", 18, 24); P(new Vector3(26, 8, -9), cool, 11, 8); P(new Vector3(33, 16, -8), cool, 13, 14); P(new Vector3(42, 16, 2), cool, 14, 16); P(new Vector3(12, 8, -5), teal, 8, 7);
        P(new Vector3(37.5f, 20, 17.5f), "#E0E2C0", 19, 30); P(new Vector3(33, 16.6f, 18.8f), warm, 8, 6); P(new Vector3(42, 16.6f, 20.5f), warm, 8, 6);
        P(new Vector3(32, 22, 29), "#D4E4D0", 16, 20); P(new Vector3(16, 23, 29), "#D4E4D0", 16, 20); P(new Vector3(24.3f, 24.6f, 33.6f), cool, 9, 5); P(new Vector3(24.3f, 24, 22), cool, 9, 8);
        P(new Vector3(-6, 26, 29), "#FFF0C8", 20, 30); P(new Vector3(-14, 21, 29), warm, 10, 12); P(new Vector3(-6, 4, 24), "#8CC0C8", 24, 30); P(new Vector3(22, 5, 14), "#8CC0C8", 26, 40); P(new Vector3(30, 8, 36), "#8CC0C8", 20, 26); P(new Vector3(46, 30, 34), cool, 22, 26); P(new Vector3(-12, 30, 5), cool, 22, 26); P(new Vector3(30, 30, -6), cool, 22, 26);
        // biển mây trong vực + sương mỏng ven vách
        Cloud(root, "VFX_CloudSea_Mid", new Vector3(22, 3.5f, 15), new Vector3(22, 5, 20), 44, 13, "#C4D6D4", .34f); Cloud(root, "VFX_CloudSea_P5", new Vector3(-6, 5.5f, 30), new Vector3(24, 6, 24), 40, 13, "#C4D6D4", .34f); Cloud(root, "VFX_CloudSea_Bridge", new Vector3(22, 7, 34), new Vector3(34, 5, 12), 40, 12, "#D0DEDA", .32f);
        Cloud(root, "VFX_MistHigh", new Vector3(18, 24, 18), new Vector3(44, 8, 34), 22, 12, "#E8E4CC", .10f); Cloud(root, "VFX_CloudShelf", new Vector3(35, 4, 1), new Vector3(10, 6, 16), 18, 9, "#C4D6D4", .30f);
        Mote(root, new Vector3(0, 6, 0), new Vector3(16, 12, 16), "#FFE9B0", 110); Mote(root, new Vector3(34, 18, 14), new Vector3(26, 12, 26), "#FFE9B0", 130); Mote(root, new Vector3(-6, 24, 29), new Vector3(22, 12, 22), "#FFE9B0", 130);
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Hex("#9FB0AA"); RenderSettings.ambientEquatorColor = Hex("#6C8080"); RenderSettings.ambientGroundColor = Hex("#5A5C4A");
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogColor = Hex("#7E9C9C"); RenderSettings.fogDensity = .010f;
    }
}

public static partial class C12CaveRework
{
    /// Nướng lại NavMesh vào đúng asset cũ (giữ GUID), không tạo asset mới.
    public static string BakeNav()
    {
        Physics.SyncTransforms(); var nav = Object.FindAnyObjectByType<Unity.AI.Navigation.NavMeshSurface>(); var data = nav.navMeshData; string path = AssetDatabase.GetAssetPath(data);
        nav.BuildNavMesh(); if (nav.navMeshData != data) { var fresh = nav.navMeshData; EditorUtility.CopySerialized(fresh, data); data.name = Path.GetFileNameWithoutExtension(path); nav.RemoveData(); nav.navMeshData = data; nav.AddData(); EditorUtility.SetDirty(data); EditorUtility.SetDirty(nav); AssetDatabase.SaveAssets(); }
        var t = UnityEngine.AI.NavMesh.CalculateTriangulation(); return path + " tam giác " + t.indices.Length / 3;
    }
}
