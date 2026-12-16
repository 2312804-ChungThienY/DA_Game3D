using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Lớp hình hang động cổ cho C3/C4 (hướng dẫn cải tạo đồ họa). Chỉ thêm hình dưới root C34_CaveRework và tắt MeshRenderer cũ;
// không đụng collider, script, vị trí hay pivot. Chạy lại được nhiều lần; chạy lại sau khi dùng BuildC3/BuildC4.
public static class C34CaveRework
{
    const string Art = "Assets/_Project/Art/Chapter03_04/", Models = Art + "Models/Rework/", Tex = Art + "Textures/T_C34R_", MatDir = "Assets/_Project/Materials/Chapter03_04/";
    const string RootName = "C34_CaveRework", LightName = "C34_CaveRework_Light";

    static bool C3 => EditorSceneManager.GetActiveScene().name.StartsWith("04_");
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    [MenuItem("Tools/Son Doong/C3-C4/Ap lop hinh hang dong co")]
    public static void ApplyMenu() => Debug.Log(Apply());

    public static string Apply()
    {
        string s = EditorSceneManager.GetActiveScene().name;
        if (!s.StartsWith("04_") && !s.StartsWith("05_")) return "Chỉ dùng cho scene 04/05.";
        Materials(); Importers();
        int hid = HideOld(), tiles = Tiles(), fire = Basins();
        Rooms(); Lights();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        return $"{s}: tắt {hid} renderer cũ, {tiles} khối rune, {fire} bệ lửa/phiến rune";
    }

    // ------------------------------------------------------------------ material
    static Texture2D T(string n, bool normal = false, bool clamp = false, bool alpha = false)
    {
        string p = Tex + n + ".png"; var ti = (TextureImporter)AssetImporter.GetAtPath(p);
        if (!ti) return null;
        bool dirty = false;
        if (normal && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; dirty = true; }
        if (ti.maxTextureSize != 1024) { ti.maxTextureSize = 1024; dirty = true; }
        if (ti.anisoLevel != 4) { ti.anisoLevel = 4; dirty = true; }
        if (clamp && ti.wrapMode != TextureWrapMode.Clamp) { ti.wrapMode = TextureWrapMode.Clamp; dirty = true; }
        if (alpha && !ti.alphaIsTransparency) { ti.alphaIsTransparency = true; ti.mipMapsPreserveCoverage = true; ti.alphaTestReferenceValue = .45f; dirty = true; }
        if (dirty) ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    static Material Lit(string name, string tex, string tint, float smooth, float bump = 1f, float macro = 0f, float macroTile = .17f)
    {
        string path = MatDir + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", Hex(tint)); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", 0);
        if (tex != null)
        {
            m.SetTexture("_BaseMap", T(tex + "_D"));
            var n = T(tex + "_N", true);
            if (n) { m.SetTexture("_BumpMap", n); m.SetFloat("_BumpScale", bump); m.EnableKeyword("_NORMALMAP"); }
        }
        if (macro > 0)
        {
            m.SetTexture("_DetailAlbedoMap", T("Macro")); m.SetTextureScale("_DetailAlbedoMap", Vector2.one * macroTile);
            m.SetFloat("_DetailAlbedoMapScale", macro); m.EnableKeyword("_DETAIL_SCALED");
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static void Materials()
    {
        // C3: đá ấm, khô hơn. C4 (…Wet): đá lạnh, ẩm, bóng hơn.
        Lit("M34R_Karst", "Karst", "#B0AFA6", .22f, 1.7f, .9f); Lit("M34R_KarstWet", "Karst", "#A3B2B2", .36f, 1.4f, .9f);
        Lit("M34R_Masonry", "Masonry", "#B0A795", .24f, 1.2f, .8f, .11f); Lit("M34R_MasonryWet", "Masonry", "#A5B0AA", .42f, 1.2f, .8f, .11f);
        Lit("M34R_Flowstone", "Flowstone", "#A9A699", .50f, .9f, .6f); Lit("M34R_Dirt", "Dirt", "#9C917F", .34f, 1f, .5f);
        Lit("M34R_Moss", "Moss", "#FFFFFF", .08f, 1.2f, .5f, .25f);
        Lit("M34R_Root", null, "#3B2E22", .18f);
        Lit("M34R_Coal", null, "#14110F", .12f);
        var e = Lit("M34R_Ember", null, "#3A140A", .1f); e.EnableKeyword("_EMISSION"); e.SetColor("_EmissionColor", Hex("#FF6A1A") * 2.4f); e.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        var f = Lit("M34R_Foliage", null, "#E2EACB", .12f); f.SetTexture("_BaseMap", T("Foliage", alpha: true));
        f.SetFloat("_AlphaClip", 1); f.SetFloat("_Cutoff", .42f); f.EnableKeyword("_ALPHATEST_ON"); f.SetFloat("_Cull", 0); f.doubleSidedGI = true; f.renderQueue = (int)RenderQueue.AlphaTest; f.SetOverrideTag("RenderType", "TransparentCutout");
        var p = Lit("M34R_Puddle", null, "#56665F", .96f); p.SetFloat("_Metallic", .6f); Blend(p, .80f);
        var s = Lit("M34R_Soot", null, "#050403", .05f); s.SetTexture("_BaseMap", T("Soot", clamp: true, alpha: true)); Blend(s, .85f);
        foreach (var (n, hex, k) in new[] { ("M34R_SkyC3", "#9FE0D6", 2.1f), ("M34R_SkyC4", "#5FD6E8", 2.3f) })
        {
            string path = MatDir + n + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", Hex(hex) * k); m.SetFloat("_Cull", 0); EditorUtility.SetDirty(m);
        }
    }

    static void Blend(Material m, float a)
    {
        var c = m.GetColor("_BaseColor"); c.a = a; m.SetColor("_BaseColor", c);
        m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)RenderQueue.Transparent - 20;
    }

    static Material Mat(string n) => AssetDatabase.LoadAssetAtPath<Material>(MatDir + n + ".mat");

    static void Importers()
    {
        foreach (string p in Directory.GetFiles(Models, "*.fbx").Select(x => x.Replace('\\', '/')))
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(p);
            if (!mi || mi.userData == "c34r3") continue;
            mi.userData = "c34r3"; mi.importAnimation = false; mi.animationType = ModelImporterAnimationType.None; mi.importCameras = mi.importLights = mi.importBlendShapes = false; mi.addCollider = false;
            mi.importNormals = ModelImporterNormals.Calculate; mi.normalSmoothingAngle = 42; mi.normalCalculationMode = ModelImporterNormalCalculationMode.AreaAndAngleWeighted;
            mi.importTangents = ModelImporterTangents.CalculateMikk; mi.meshCompression = ModelImporterMeshCompression.Medium; mi.isReadable = false; mi.generateSecondaryUV = false;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; mi.indexFormat = ModelImporterIndexFormat.Auto;
            foreach (var id in mi.GetExternalObjectMap().Keys.ToArray()) mi.RemoveRemap(id);
            foreach (string n in new[] { "M34R_Karst", "M34R_KarstWet", "M34R_Flowstone", "M34R_Masonry", "M34R_MasonryWet", "M34R_Moss", "M34R_Dirt", "M34R_Foliage", "M34R_Puddle", "M34R_Soot", "M34R_Root", "M34R_Coal", "M34R_Ember", "M34_Crystal", "M34_RuneGlow" })
                mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), n), Mat(n));
            mi.SaveAndReimport();
        }
    }

    // ------------------------------------------------------------------ hình cũ
    static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;
    [System.Serializable] class Out { public string[] hide_cubes; }

    static int HideOld()
    {
        var cubes = new HashSet<string>(JsonUtility.FromJson<Out>(File.ReadAllText($"SourceAssets/C3C4/Rework/{(C3 ? "c3" : "c4")}_out.json")).hide_cubes);
        int n = 0;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            if (!r.TryGetComponent(out MeshFilter mf) || !mf.sharedMesh) continue;
            string m = mf.sharedMesh.name, p = PathOf(r.transform), leaf = r.name;
            if (p.Contains(RootName) || !p.Contains("_World/")) continue;
            bool old = m.StartsWith("C3_Wall_") || m.StartsWith("C4_Wall_") || m.StartsWith("C3_FloorTile_") || m.StartsWith("CaveRock_") || m == "C4_Stalactite" || m == "C3_Stalactite" || m == "C3_MossTuft" || m == "C4_GlowMoss" || m == "C34_Rubble" || m == "C3_FireBasin"
                || (m == "Cube" && (cubes.Contains(leaf) || leaf.StartsWith("CaveBackdrop") || (leaf.StartsWith("Slab_")) || leaf.EndsWith("_Slab") || leaf.EndsWith("LinkSlab")));
            if (!old) continue;
            if (r.enabled) n++;
            r.enabled = false;
        }
        return n;
    }

    static GameObject Put(string model, Transform parent, Vector3 pos, Quaternion rot, string name)
    {
        var src = AssetDatabase.LoadAssetAtPath<GameObject>(Models + model + ".fbx");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(src, parent); go.name = name; go.transform.SetPositionAndRotation(pos, rot);
        foreach (var g in go.GetComponentsInChildren<LODGroup>()) { var l = g.GetLODs(); if (l.Length > 1) { l[0].screenRelativeTransitionHeight = .22f; l[1].screenRelativeTransitionHeight = .01f; g.SetLODs(l); } }
        return go;
    }

    static void Wet(GameObject go)
    {
        foreach (var r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterials = r.sharedMaterials.Select(m => m && m.name == "M34R_Masonry" ? Mat("M34R_MasonryWet") : m).ToArray();
    }

    static int Tiles()
    {
        int n = 0;
        foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include))
        {
            if (!mf || !mf.sharedMesh || !mf.sharedMesh.name.StartsWith("C3_RuneTile_")) continue;
            var t = mf.transform; if (t.Find("Visual_KhoiDaNang")) continue;   // đã thay bằng Khối Đá Nâng (C34FolkSetup)
            var old = t.Find("Visual_RuneMonolith"); if (old) Object.DestroyImmediate(old.gameObject);
            mf.GetComponent<MeshRenderer>().enabled = false;
            var go = Put("R_RuneTile_" + mf.sharedMesh.name.Substring("C3_RuneTile_".Length), t, t.position, t.rotation, "Visual_RuneMonolith");
            if (!C3) Wet(go);
            n++;
        }
        return n;
    }

    static Transform Fresh(string parent, string name)
    {
        var p = GameObject.Find(parent).transform; var o = p.Find(name); if (o) Object.DestroyImmediate(o.gameObject);
        var g = new GameObject(name); g.transform.SetParent(p, false); return g.transform;
    }

    static int Basins()
    {
        var root = Fresh("World_Geometry", RootName); int n = 0;
        foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include).Where(m => m.sharedMesh && (m.sharedMesh.name == "C3_FireBasin" || m.sharedMesh.name == "C3_FloorTile_Rune")).OrderBy(m => m.transform.position.z * 100 + m.transform.position.x))
        {
            var t = mf.transform; bool fire = mf.sharedMesh.name == "C3_FireBasin";
            var go = Put(fire ? "R_FireBasin_" + "AB"[n % 2] : "R_FloorRune_2x2", root, t.position, fire ? Quaternion.Euler(0, n * 67, 0) : t.rotation, (fire ? "Torch_Holder_" : "FloorRune_") + n);
            go.transform.localScale = Vector3.one * (fire ? t.lossyScale.x : 1); n++;
        }
        return n;
    }

    static void Rooms()
    {
        var root = GameObject.Find("World_Geometry/" + RootName).transform;
        for (int i = 1; i <= 5; i++)
        {
            string id = (C3 ? "C3_P" : "C4_P") + i; var go = Put("R_" + id, root, Vector3.zero, Quaternion.identity, "Room_" + id);
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>())
            {
                bool cast = r.name.StartsWith("Cave_") || r.name.StartsWith("Ruin_") || r.name.StartsWith("Stalac") || r.name.StartsWith("Boulder") || r.name.StartsWith("Roots");
                r.shadowCastingMode = !cast ? ShadowCastingMode.Off : r.name.StartsWith("Cave_") ? ShadowCastingMode.TwoSided : ShadowCastingMode.On;
                r.lightProbeUsage = LightProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
                GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.OccludeeStatic);
            }
        }
    }

    // ------------------------------------------------------------------ ánh sáng: teal lạnh từ khe vòm, cam ấm từ lửa
    struct Sky { public float x, z, r, y, top, floor, k; public Sky(float a, float b, float c, float d, float t, float f, float i = 1) { x = a; z = b; r = c; y = d; top = t; floor = f; k = i; } }
    static readonly Sky[] Sky3 = { new Sky(-1.6f, 1.2f, 1.25f, 9.5f, 16.5f, 0), new Sky(1.8f, 20.2f, 1.5f, 9.5f, 16.5f, -4), new Sky(-3.4f, 39.2f, 1.1f, 7.2f, 14, -2), new Sky(2.2f, 52.2f, .9f, 5.2f, 12, -2, .8f), new Sky(3, 62, 1, 5, 12, -6, .9f), new Sky(-.6f, 90.6f, 1.35f, 8, 16, -3, 1.1f) };
    static readonly Sky[] Sky4 = { new Sky(1.4f, 3.6f, 1.2f, 5.6f, 13, -1), new Sky(-1, 19.6f, 1.35f, 7, 15, -1), new Sky(-1.6f, 39.4f, 1.2f, 8, 16, -3), new Sky(2.4f, 58.5f, 1.1f, 8.2f, 16, -1), new Sky(1.2f, 70.8f, .9f, 7.2f, 15, 0, .8f), new Sky(0, 85, 1.7f, 11, 18, 0, 1.2f), new Sky(-.4f, 99.6f, .9f, 7.4f, 15, .6f, .8f) };
    static readonly (Vector3 c, Vector3 s)[] Box3 = { (new Vector3(0, 5, 0), new Vector3(18, 12, 18)), (new Vector3(0, 3, 19), new Vector3(14, 18, 21)), (new Vector3(0, 2, 39.4f), new Vector3(16, 10, 16)), (new Vector3(0, 1, 59.5f), new Vector3(12, 10, 27)), (new Vector3(0, 1, 85), new Vector3(24, 14, 22)) };
    static readonly (Vector3 c, Vector3 s)[] Box4 = { (new Vector3(0, 3, 1), new Vector3(18, 13, 20)), (new Vector3(0, 3, 20), new Vector3(16, 13, 21)), (new Vector3(-1, 2, 39), new Vector3(20, 14, 16)), (new Vector3(0, 3, 61), new Vector3(14, 13, 29)), (new Vector3(0, 4, 90), new Vector3(24, 16, 30)) };

    static void Lights()
    {
        var root = Fresh("Lighting", LightName); string hex = C3 ? "#9FE0D6" : "#62D2EA";
        var disc = Mat(C3 ? "M34R_SkyC3" : "M34R_SkyC4"); int i = 0;
        foreach (var s in C3 ? Sky3 : Sky4)
        {
            i++; float lean = .08f * (s.top - s.y); var top = new Vector3(s.x + lean, s.top, s.z); var bot = new Vector3(s.x - .5f, s.floor, s.z + .4f);
            var d = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(d.GetComponent<Collider>()); d.name = "SkyCrack_" + i; d.transform.SetParent(root, false);
            d.transform.SetPositionAndRotation(top + Vector3.up * .3f, Quaternion.Euler(90, 0, 0)); d.transform.localScale = Vector3.one * (s.r * 2 + 4); d.GetComponent<Renderer>().sharedMaterial = disc; d.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            // đèn đặt dưới khe để vách khe không cắt mất chùm sáng
            var l = C34ArtLibrary.SpotLight("Light_SkyCrack_" + i, root, new Vector3(s.x + .02f, s.y + .6f, s.z), bot, hex, s.y - s.floor + 8, 74, (C3 ? 230 : 420) * s.k);
            l.innerSpotAngle = 22; l.shadowStrength = .85f;
            C34ArtLibrary.PointLight("Light_SkyBounce_" + i, root, new Vector3(s.x, Mathf.Lerp(s.floor, s.y, .62f), s.z), hex, C3 ? 13 : 16, (C3 ? 9f : 26f) * s.k);
            C34ArtLibrary.PointLight("Light_SkyRim_" + i, root, new Vector3(s.x + lean * .6f, s.y + 2.2f, s.z), hex, 5.5f, 22 * s.k);
            C34ArtLibrary.LightShaft(root, top, bot, s.r * 1.1f, hex, C3 ? .10f : .085f);
        }
        // đèn cũ: bỏ chùm vàng trùng khe trời, hạ đèn nền phẳng
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
        {
            if (l.transform.IsChildOf(root)) continue;
            if (l.name == "Light_RoomFill") l.intensity = C3 ? 1.5f : 6f;
            if (l.name == "Light_P1_Crack") l.enabled = false;
            if (l.name == "Light_Fire") { l.intensity = 6.5f; l.range = 9.5f; l.color = Hex("#F2A05E"); }
            if (l.name == "Directional Light" && l.type == LightType.Directional) l.intensity = C3 ? .16f : .18f;
        }
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include)) if (r.name == "VFX_LightShaft" && !r.transform.IsChildOf(root)) r.enabled = false;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Hex(C3 ? "#5A6C68" : "#5C8EA0"); RenderSettings.ambientEquatorColor = Hex(C3 ? "#4A4D46" : "#456E7E"); RenderSettings.ambientGroundColor = Hex(C3 ? "#37322A" : "#2C4851");
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogColor = Hex(C3 ? "#22302E" : "#15323B"); RenderSettings.fogDensity = C3 ? .016f : .021f;
        int k = 0;
        foreach (var (c, s) in C3 ? Box3 : Box4)
        {
            k++; var g = new GameObject("Probe_P" + k); g.transform.SetParent(root, false); g.transform.position = c;
            var p = g.AddComponent<ReflectionProbe>(); p.size = s; p.resolution = 128; p.hdr = true; p.mode = ReflectionProbeMode.Custom; p.intensity = C3 ? .75f : .9f; p.blendDistance = 1.5f; p.boxProjection = true; p.nearClipPlane = .1f; p.farClipPlane = 40; p.clearFlags = ReflectionProbeClearFlags.SolidColor; p.backgroundColor = Color.black;
            p.customBakedTexture = AssetDatabase.LoadAssetAtPath<Texture>(ProbePath(k));
            var dust = C34ArtLibrary.ParticleMat("M34_FX_Dust", "#E8D8B0", true, .5f);
            C34ArtLibrary.Particles("VFX_CaveDust_P" + k, root, c, dust, 9, 9, .10f, .045f, C3 ? new Color(.95f, .9f, .75f, .5f) : new Color(.65f, .95f, 1f, .5f), C3 ? new Color(1, .75f, .5f, .3f) : new Color(.5f, .8f, 1f, .3f), ParticleSystemShapeType.Box, euler: Vector3.zero, box: s * .75f, max: 90, sizeEnd: 1);
        }
    }

    static string ProbePath(int k) => $"{Art}Settings/Probe_{(C3 ? "C3" : "C4")}_P{k}.exr";

    // Nướng phản chiếu cho vũng nước/đá ẩm. Gọi riêng sau Apply.
    public static string BakeProbes()
    {
        int n = 0;
        foreach (var p in Object.FindObjectsByType<ReflectionProbe>(FindObjectsInactive.Exclude).Where(p => p.name.StartsWith("Probe_P")))
        {
            string path = ProbePath(p.name[p.name.Length - 1] - '0'); p.customBakedTexture = null;
            if (Lightmapping.BakeReflectionProbe(p, path)) { AssetDatabase.ImportAsset(path); p.customBakedTexture = AssetDatabase.LoadAssetAtPath<Texture>(path); if (p.customBakedTexture) n++; }
        }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        return n + " reflection probe";
    }
}
