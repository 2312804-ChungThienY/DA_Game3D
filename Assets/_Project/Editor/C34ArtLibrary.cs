using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Thư viện đồ họa dùng chung cho Chương 3 (Thành Đá) và Chương 4 (Sông Ngầm).
// Chỉ tạo/sửa asset trong các thư mục Chapter03_04; không đụng asset C1/C2.
public static class C34ArtLibrary
{
    public const string ModelDir = "Assets/_Project/Art/Chapter03_04/Models";
    public const string TexDir = "Assets/_Project/Art/Chapter03_04/Textures";
    public const string MatDir = "Assets/_Project/Materials/Chapter03_04";
    public const string PrefabDir = "Assets/_Project/Prefabs/Environment/Chapter03_04";
    public const string AnimDir = "Assets/_Project/Animations/Chapter03_04";
    public const string SettingsDir = "Assets/_Project/Art/Chapter03_04/Settings";

    const string A15 = "Assets/_Project/Art/Vendor/Imported/A15 - Ground 037/Ground037_2K-PNG_Color.png";
    const string AurwMat = "Assets/_Project/Art/Vendor/Imported/Phantom Studios/AURW/Material/AURW_URP_Free.mat";
    public const string GhostFbx = "Assets/_Project/Art/Vendor/Imported/A08 - Ultimate Monsters/Flying/FBX/Ghost.fbx";
    public const string GolemFbx = "Assets/_Project/Art/Vendor/Imported/Kevin Iglesias/Characters/Humanoid Giant/Models/GiantModel01_Flat - Golem_Flat.fbx";

    struct Spec
    {
        public string name, hex, tex, emis; public float smooth, metal, emisI, tiling;
        public Spec(string n, string h, float s, float m, string t = null, string e = null, float ei = 0f, float til = 1f)
        { name = n; hex = h; smooth = s; metal = m; tex = t; emis = e; emisI = ei; tiling = til; }
    }

    // Màu HEX theo PDF §2 (chính) và Hình 13/18 (phụ). Roughness 0.75 => Smoothness 0.25.
    static readonly Spec[] Specs =
    {
        new Spec("M34_Limestone", "#4B4E4B", 0.25f, 0f, "rock"),
        new Spec("M34_WeatheredLime", "#7A7D73", 0.22f, 0f, "rock"),
        new Spec("M34_EarthOld", "#665544", 0.25f, 0f, "rock"),
        new Spec("M34_MossOld", "#54683B", 0.15f, 0f, "rock"),
        new Spec("M34_RuneGlow", "#F28C28", 0.4f, 0f, null, "#F28C28", 0.34f),
        new Spec("M34_Warning", "#D94A26", 0.4f, 0f, null, "#D94A26", 0.5f),
        new Spec("M34_Bronze", "#B08A48", 0.5f, 0.55f, "rock"),
        new Spec("M34_BronzePatina", "#4E6B58", 0.45f, 0.55f, "rock"),
        new Spec("M34_Wood", "#6B4A2E", 0.2f, 0f, "wood"),
        new Spec("M34_Iron", "#2A2C2E", 0.45f, 0.8f),
        new Spec("M34_EmberGlow", "#E8641E", 0.3f, 0f, null, "#FF6A1A", 0.7f),
        new Spec("M34_WetStone", "#1F2D33", 0.8f, 0f, "rock"),
        new Spec("M34_DarkLime", "#333A3A", 0.75f, 0f, "rock"),
        new Spec("M34_MossGlow", "#27A89E", 0.2f, 0f, "moss", "#27A89E", 0.03f, 3f),
        new Spec("M34_Crystal", "#B82E7A", 0.85f, 0f, "crystal", "#B82E7A", 0.025f, 4f),
        new Spec("M34_JadeGlow", "#3CE3E6", 0.85f, 0f, null, "#3CE3E6", 0.5f),
        new Spec("M34_PatinaCyan", "#225A5E", 0.7f, 0.35f, "rock"),
        new Spec("M34_WoodWet", "#4A3A2A", 0.55f, 0f, "wood"),
        new Spec("M34_Rope", "#8A7550", 0.1f, 0f),
        new Spec("M34_RetDa_Stone", "#55574F", 0.3f, 0f, "rock2", null, 0f, 2f),
        new Spec("M34_RetDa_Glow", "#FF7A1A", 0.4f, 0f, null, "#FF7A1A", 0.42f),
        new Spec("M34_TL_Scale", "#3A7F70", 0.6f, 0.2f, "scale", null, 0f, 2f),
        new Spec("M34_TL_Belly", "#B89A62", 0.7f, 0.5f),
        new Spec("M34_TL_Fin", "#7A5BD9", 0.6f, 0f, null, "#5B3FC0", 0.14f),
        new Spec("M34_TL_Eye", "#C77DFF", 0.9f, 0f, null, "#C77DFF", 1.1f),
        new Spec("M34_StatueBronze", "#8A7C4C", 0.45f, 0.35f, "bronze", null, 0f, 2.4f),
        new Spec("M34_StatueBronzeTeal", "#4F7F7A", 0.5f, 0.35f, "bronze", null, 0f, 2.4f),
        new Spec("M34_StatueStone", "#4B4E4B", 0.25f, 0f, "rock2"),
        new Spec("M34_GemAmber", "#FFA21F", 0.9f, 0f, null, "#FFA21F", 0.8f),
        new Spec("M34_GemCyan", "#3CE3E6", 0.9f, 0f, null, "#3CE3E6", 0.7f),
        new Spec("M34_DrumStone", "#6E6A5C", 0.3f, 0.1f, "rock"),
        new Spec("M34_C3_Floor", "#5A5A52", 0.25f, 0f, "rock"),
        new Spec("M34_C4_Mud", "#3A3A30", 0.7f, 0f, "ground"),
        new Spec("M34_LakeBed", "#24606A", 0.3f, 0f, "ground", "#1FA9B6", 0.13f),
        new Spec("M34_CanalBed", "#2C7F88", 0.3f, 0f, "ground", "#3CE3E6", 0.12f),
        new Spec("M34_CaveDark", "#23262A", 0.15f, 0f, "rock"),
        new Spec("M34_Void", "#050606", 0f, 0f),
    };

    // ------------------------------------------------------------------ setup
    public static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        Folder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString(h, out Color c);
        return c;
    }

    static Texture2D Tex(string key)
    {
        string f = key == "rock" ? "Stone" : key == "rock2" ? "Stone_2K" : key == "bronze" ? "Bronze_2K" : key == "scale" ? "Scale_2K" : key == "wood" ? "Wood" : key == "crystal" ? "Crystal" : key == "moss" ? "Moss" : null;
        if (f != null) return AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/T_C34_{f}_D.png");
        return key == "ground" ? AssetDatabase.LoadAssetAtPath<Texture2D>(A15) : null;
    }

    static Texture2D NormalOf(Texture2D t)
    {
        string p = AssetDatabase.GetAssetPath(t);
        if (!p.EndsWith("_D.png")) return null;
        p = p.Substring(0, p.Length - 6) + "_N.png";
        var ti = AssetImporter.GetAtPath(p) as TextureImporter;
        if (!ti) return null;
        if (ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; ti.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    static readonly Dictionary<Texture, Color> avgCache = new Dictionary<Texture, Color>();

    // Màu trung bình (linear) của texture: dùng để bù màu sao cho kết quả gần đúng HEX của hồ sơ.
    static Color Average(Texture2D t)
    {
        if (avgCache.TryGetValue(t, out Color c)) return c;
        var rt = RenderTexture.GetTemporary(8, 8, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        Graphics.Blit(t, rt);
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var read = new Texture2D(8, 8, TextureFormat.RGBA32, false, true);
        read.ReadPixels(new Rect(0, 0, 8, 8), 0, 0);
        read.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        Color sum = Color.black;
        foreach (var p in read.GetPixels()) sum += p;
        UnityEngine.Object.DestroyImmediate(read);
        c = sum / 64f;
        avgCache[t] = c;
        return c;
    }

    public static Material M(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");

    public static void SetupMaterials(Action<string> log)
    {
        Folder(MatDir);
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        foreach (var s in Specs)
        {
            string path = $"{MatDir}/{s.name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(lit); AssetDatabase.CreateAsset(m, path); }
            m.shader = lit;
            Color target = Hex(s.hex);
            Texture2D t = s.tex != null ? Tex(s.tex) : null;
            if (t)
            {
                // _BaseColor nhân với texture: bù theo màu trung bình để ra đúng HEX.
                Color avg = Average(t);
                Color lin = target.linear;
                Color tint = new Color(Mathf.Clamp(lin.r / Mathf.Max(avg.r, 0.02f), 0f, 2.2f),
                                       Mathf.Clamp(lin.g / Mathf.Max(avg.g, 0.02f), 0f, 2.2f),
                                       Mathf.Clamp(lin.b / Mathf.Max(avg.b, 0.02f), 0f, 2.2f), 1f).gamma;
                m.SetTexture("_BaseMap", t);
                m.SetColor("_BaseColor", tint);
                float til = 0.5f * s.tiling;
                m.SetTextureScale("_BaseMap", new Vector2(til, til));
                var n = NormalOf(t);
                m.SetTexture("_BumpMap", n);
                m.SetFloat("_BumpScale", s.tex == "scale" ? 1f : s.smooth > 0.6f ? 0.22f : 0.7f);
                if (n) m.EnableKeyword("_NORMALMAP"); else m.DisableKeyword("_NORMALMAP");
            }
            else
            {
                m.SetTexture("_BaseMap", null);
                m.SetColor("_BaseColor", target);
            }
            m.SetFloat("_Smoothness", s.smooth);
            m.SetFloat("_Metallic", s.metal);
            // Đá ướt: giữ smoothness theo hồ sơ nhưng hạ F0 để mép gạch không chói trắng.
            bool wet = s.tex == "rock" && s.smooth >= 0.7f;
            m.SetFloat("_WorkflowMode", wet ? 0f : 1f);
            if (wet) { m.EnableKeyword("_SPECULAR_SETUP"); m.SetColor("_SpecColor", new Color(0.11f, 0.13f, 0.14f)); }
            else m.DisableKeyword("_SPECULAR_SETUP");
            if (s.emis != null)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                m.SetColor("_EmissionColor", Hex(s.emis).linear * s.emisI * 1.7f);   // _EmissionColor là HDR tuyến tính
                // nền tối để màu phát sáng không bị đèn làm bạc
                var bc = m.GetColor("_BaseColor"); if (s.emisI >= 0.45f) m.SetColor("_BaseColor", new Color(bc.r * 0.45f, bc.g * 0.45f, bc.b * 0.45f, 1));
            }
            else
            {
                m.DisableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", Color.black);
            }
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
        }
        // Nước: bản sao material AURW (Shader Graph URP có Depth Fade + Foam), đổi màu theo bảng C4.
        Water("M34_Water_C4", "#11707E", "#3CE3E6", "#0A3F4C", "#27A89E", 0.7f, 5f, new Color(0.17f, 0.58f, 0.6f, 1f), log);
        Water("M34_Water_C4_Glow", "#25B9C4", "#7CFFFB", "#1488A0", "#3CE3E6", 0.8f, 7f, new Color(0.24f, 0.82f, 0.84f, 1f), log);
        Water("M34_Water_C3_Chasm", "#14191A", "#2B2E2C", "#0A0C0C", "#2B2E2C", 0.6f, 2f, new Color(0.17f, 0.18f, 0.17f, 1f), log);
        log?.Invoke($"Materials: {Specs.Length} URP Lit + 3 nước (AURW Shader Graph).");
        AssetDatabase.SaveAssets();
    }

    static void Water(string name, string col, string near, string depth, string stain, float foam, float foamDist, Color foamCol, Action<string> log)
    {
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        var src = AssetDatabase.LoadAssetAtPath<Material>(AurwMat);
        if (!src) { log?.Invoke("THIẾU AURW_URP_Free.mat — không tạo được " + name); return; }
        if (!m) { m = new Material(src); AssetDatabase.CreateAsset(m, path); }
        Color a = Hex(col); a.a = 0.9f;
        Color n = Hex(near); n.a = 0.85f;
        Color d = Hex(depth); d.a = 0.95f;
        m.SetColor("_Water_color", a);
        m.SetColor("_Water_Near_Color", n);
        m.SetColor("_Depth_Color", d);
        m.SetColor("_Stain_color", Hex(stain));
        m.SetColor("_Foam_Color", foamCol);
        m.SetFloat("_Foam_Volume", foam);
        m.SetFloat("_Foam_Distance", foamDist);   // bọt theo độ sâu = quầng ngọc ven bờ
        m.SetFloat("_Depth_Distance", 12f);
        m.SetFloat("_Smoothness", 0.82f);
        m.SetColor("_Specular", new Color(0.2f, 0.24f, 0.26f));   // gốc 0,5 làm nước thành gương đen
        m.SetFloat("_Normal_Strength", 0.12f);
        m.SetFloat("_Speed", 0.08f);
        m.SetFloat("_Tilling", 6f);
        EditorUtility.SetDirty(m);
    }

    // ------------------------------------------------------------------ importers
    public static void ConfigureImporters(Action<string> log)
    {
        int n = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ModelDir }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(p) as ModelImporter;
            if (!imp) continue;
            imp.importCameras = false;
            imp.importLights = false;
            imp.importAnimation = false;
            imp.animationType = ModelImporterAnimationType.None;
            imp.importNormals = ModelImporterNormals.Calculate;
            imp.normalSmoothingSource = ModelImporterNormalSmoothingSource.PreferSmoothingGroups;
            imp.normalSmoothingAngle = 35f;
            imp.importTangents = ModelImporterTangents.CalculateMikk;
            imp.addCollider = false;
            imp.isReadable = false;
            imp.meshCompression = ModelImporterMeshCompression.Off;
            imp.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            imp.materialLocation = ModelImporterMaterialLocation.InPrefab;
            foreach (var s in Specs)
            {
                var mat = M(s.name);
                if (mat) imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), s.name), mat);
            }
            imp.SaveAndReimport();
            n++;
        }
        log?.Invoke($"Importer: {n} FBX (normals 35°, không collider, remap material M34_*).");
    }

    // ------------------------------------------------------------------ prefabs
    static readonly string[] Dynamic = { "RuneTile", "Raft", "Boulder", "Gate_P3", "SluiceGate", "Lever", "WaterShrine", "Statue", "Dais", "BoulderChute", "Bridge" };

    public static void BuildPrefabs(Action<string> log)
    {
        Folder(PrefabDir);
        int n = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ModelDir }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(p);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(model);
            go.name = "PF_C34_" + model.name;
            Colliders(go, model.name);
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                r.shadowCastingMode = ShadowCastingMode.On;
            string dst = $"{PrefabDir}/PF_C34_{model.name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, dst);
            UnityEngine.Object.DestroyImmediate(go);
            n++;
        }
        log?.Invoke($"Prefab: {n} PF_C34_* (bọc FBX, collider cho đạo cụ cơ chế).");
    }

    static void Colliders(GameObject go, string model)
    {
        int env = LayerMask.NameToLayer("Environment");
        void Box(Transform t, Vector3 c, Vector3 s)
        {
            var b = t.gameObject.AddComponent<BoxCollider>();
            b.center = c; b.size = s;
        }
        Transform child(string n) => go.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == n);
        switch (model)
        {
            case "C3_RuneTile_2x2": Box(go.transform, new Vector3(0, -1.25f, 0), new Vector3(2f, 2.5f, 2f)); break;
            case "C3_RuneTile_3x2": Box(go.transform, new Vector3(0, -1.25f, 0), new Vector3(3f, 2.5f, 2f)); break;
            case "C3_RuneTile_2p5x2": Box(go.transform, new Vector3(0, -1.25f, 0), new Vector3(2.5f, 2.5f, 2f)); break;
            case "C4_Raft_3x3": Box(go.transform, new Vector3(0, 0.0f, 0), new Vector3(3f, 0.4f, 3f)); break;
            case "C3_Boulder": go.AddComponent<SphereCollider>().radius = 1.2f; break;
            case "C3_Gate_P3":
                Box(child("C3_Gate_P3_Frame"), new Vector3(-2.1f, 2f, 0), new Vector3(1.2f, 4f, 1f));
                Box(child("C3_Gate_P3_Frame"), new Vector3(2.1f, 2f, 0), new Vector3(1.2f, 4f, 1f));
                Box(child("C3_Gate_P3_Frame"), new Vector3(0, 4f, 0), new Vector3(5.8f, 1.6f, 1.2f));
                Box(child("C3_Gate_P3_DoorL"), new Vector3(0.75f, 1.6f, 0), new Vector3(1.5f, 3.2f, 0.2f));
                Box(child("C3_Gate_P3_DoorR"), new Vector3(-0.75f, 1.6f, 0), new Vector3(1.5f, 3.2f, 0.2f));
                break;
            case "C4_SluiceGate":
                Box(go.transform, new Vector3(-2.65f, 2.5f, 0), new Vector3(0.7f, 5f, 0.8f));
                Box(go.transform, new Vector3(2.65f, 2.5f, 0), new Vector3(0.7f, 5f, 0.8f));
                Box(go.transform, new Vector3(0, 4.65f, 0), new Vector3(6.4f, 0.7f, 1f));
                Box(child("C4_SluiceGate_Panel"), new Vector3(0, 2.1f, 0), new Vector3(4.5f, 4.2f, 0.4f));
                break;
            case "C4_Lever": Box(child("C4_Lever_Base"), new Vector3(0, 0.35f, 0), new Vector3(1f, 0.7f, 0.8f)); break;
            case "C4_WaterShrine": Box(go.transform, new Vector3(0, 1.1f, 0), new Vector3(1.4f, 2.2f, 1.4f)); break;
            case "Statue_SonTinh":
            case "Statue_ThuyTinh": Box(go.transform, new Vector3(0, 1.9f, 0), new Vector3(1.6f, 3.8f, 1.6f)); break;
            case "C3_BoulderChute": Box(go.transform, new Vector3(-1.38f, 1.6f, 0), new Vector3(0.45f, 3.2f, 1.5f)); Box(go.transform, new Vector3(1.38f, 1.6f, 0), new Vector3(0.45f, 3.2f, 1.5f)); Box(go.transform, new Vector3(0, 2.9f, 0), new Vector3(3.2f, 0.7f, 1.5f)); break;
        }
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) c.gameObject.layer = env;
    }

    // ------------------------------------------------------------------ placement
    public static GameObject Prefab(string model) => AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/PF_C34_{model}.prefab");

    public static GameObject Place(string model, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f, string name = null, bool isStatic = true)
    {
        var pf = Prefab(model);
        if (!pf) throw new Exception("Thiếu prefab PF_C34_" + model);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, parent);
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        go.transform.localScale = Vector3.one * scale;
        if (name != null) go.name = name;
        if (isStatic) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
        return go;
    }

    public static GameObject PlaceS(string model, Transform parent, Vector3 pos, Vector3 euler, Vector3 scale, string name = null)
    {
        var go = Place(model, parent, pos, 0f, 1f, name);
        go.transform.rotation = Quaternion.Euler(euler);
        go.transform.localScale = scale;
        return go;
    }

    public static GameObject Group(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    // Khối va chạm vô hình (Environment): sàn, tường, gờ.
    public static GameObject Solid(string name, Transform parent, Vector3 min, Vector3 max)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = (min + max) * 0.5f;
        go.layer = LayerMask.NameToLayer("Environment");
        go.AddComponent<BoxCollider>().size = new Vector3(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y), Mathf.Abs(max.z - min.z));
        return go;
    }

    // Khối có hình (dùng material M34) + collider.
    public static GameObject Block(string name, Transform parent, Vector3 min, Vector3 max, string mat, bool collider = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = (min + max) * 0.5f;
        go.transform.localScale = new Vector3(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y), Mathf.Abs(max.z - min.z));
        go.GetComponent<Renderer>().sharedMaterial = M(mat);
        go.layer = LayerMask.NameToLayer("Environment");
        if (!collider) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        return go;
    }

    // Dốc đi bộ: hộp xoay từ điểm thấp tới điểm cao (tâm mép), rộng width.
    public static GameObject Ramp(string name, Transform parent, Vector3 low, Vector3 high, float width)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Vector3 d = high - low;
        float len = d.magnitude;
        go.transform.position = (low + high) * 0.5f + Vector3.down * 0.25f;
        go.transform.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        go.layer = LayerMask.NameToLayer("Environment");
        go.AddComponent<BoxCollider>().size = new Vector3(width, 0.5f, len);
        return go;
    }

    // Tường module 2 m dọc đoạn a→b, xếp rows hàng 4 m; mặt trang trí quay về hướng yaw.
    public static void WallLine(Transform parent, string module, Vector3 a, Vector3 b, int rows, float yaw, float moduleW = 2f, float rowH = 4f)
    {
        Vector3 d = b - a;
        float len = new Vector3(d.x, 0, d.z).magnitude;
        int n = Mathf.Max(1, Mathf.RoundToInt(len / moduleW));
        Vector3 step = d / n;
        float sx = len / n / moduleW;
        for (int r = 0; r < rows; r++)
            for (int i = 0; i < n; i++)
            {
                // C3: phù điêu núi 3 mô-đun một lần ở hàng dưới, hàng trên để đá trơn
                string mod = module != "C3_Wall_2x4" ? module : r > 0 ? "C3_Wall_Upper_2x4" : i % 3 == (n > 2 ? 1 : 0) ? module : "C3_Wall_Plain_2x4";
                var go = Place(mod, parent, a + step * (i + 0.5f) + Vector3.up * (r * rowH), yaw);
                go.transform.localScale = new Vector3(sx, 1f, 1f);
            }
    }

    public static void FloorTiles(Transform parent, float x0, float x1, float z0, float z1, float y, int seed, Func<int, int, bool> skip = null, string tile = "C3_FloorTile_2x2", string rune = "C3_FloorTile_Rune", float runeChance = 0.06f)
    {
        var rnd = new System.Random(seed);
        int nx = Mathf.RoundToInt((x1 - x0) / 2f), nz = Mathf.RoundToInt((z1 - z0) / 2f);
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                if (skip != null && skip(i, j)) continue;
                string m = rune != null && rnd.NextDouble() < runeChance ? rune : tile;
                Place(m, parent, new Vector3(x0 + 1 + i * 2, y, z0 + 1 + j * 2), 90f * rnd.Next(4));
            }
    }

    // Thể tích trong phòng (sàn → đỉnh tường): đá vỏ hang không được lấn vào.
    public static readonly List<Bounds> KeepOut = new List<Bounds>();
    public static void Keep(float x0, float y0, float z0, float x1, float y1, float z1)
    {
        var b = new Bounds(); b.SetMinMax(new Vector3(x0, y0, z0), new Vector3(x1, y1, z1)); KeepOut.Add(b);
    }
    static bool Intrudes(GameObject go)
    {
        var b = Bounds(go); b.size *= 0.86f;   // đá tròn hơn hộp bao
        foreach (var k in KeepOut) if (k.Intersects(b)) return true;
        return false;
    }

    // Vỏ hang: đá lớn sau tường + trần đá, tạo cảm giác hang Sơn Đoòng bao quanh phòng.
    public static void CaveShell(Transform parent, float x0, float x1, float z0, float z1, float floorY, float wallTop, float ceilY, string[] rocks, int seed, bool ceiling = true, float ceilingGapZ0 = 0, float ceilingGapZ1 = 0)
    {
        var rnd = new System.Random(seed);
        float R() => (float)rnd.NextDouble();
        void Rock(Vector3 p, float s, Vector3 push)
        {
            var go = Place(rocks[rnd.Next(rocks.Length)], parent, p, R() * 360f);
            go.transform.localScale = new Vector3(s * (0.8f + R() * 0.5f), s * (0.7f + R() * 0.6f), s * (0.8f + R() * 0.5f));
            go.transform.rotation = Quaternion.Euler(R() * 30 - 15, R() * 360, R() * 30 - 15);
            for (int i = 0; i < 14 && Intrudes(go); i++) go.transform.position += push * 0.45f;
            if (Intrudes(go)) UnityEngine.Object.DestroyImmediate(go);
        }
        // vành tường: đá sau 4 cạnh
        for (float x = x0; x <= x1 + 0.01f; x += 3.5f)
        {
            Rock(new Vector3(x, floorY + R() * (wallTop - floorY), z0 - 2.2f - R()), 2.4f + R() * 1.6f, Vector3.back);
            Rock(new Vector3(x, floorY + R() * (wallTop - floorY), z1 + 2.2f + R()), 2.4f + R() * 1.6f, Vector3.forward);
            Rock(new Vector3(x, wallTop + 0.5f + R() * 2f, z0 - 1.5f), 2.2f + R() * 1.5f, (Vector3.up + Vector3.back * 0.5f));
            Rock(new Vector3(x, wallTop + 0.5f + R() * 2f, z1 + 1.5f), 2.2f + R() * 1.5f, (Vector3.up + Vector3.forward * 0.5f));
        }
        for (float z = z0; z <= z1 + 0.01f; z += 3.5f)
        {
            Rock(new Vector3(x0 - 2.2f - R(), floorY + R() * (wallTop - floorY), z), 2.4f + R() * 1.6f, Vector3.left);
            Rock(new Vector3(x1 + 2.2f + R(), floorY + R() * (wallTop - floorY), z), 2.4f + R() * 1.6f, Vector3.right);
            Rock(new Vector3(x0 - 1.5f, wallTop + 0.5f + R() * 2f, z), 2.2f + R() * 1.5f, (Vector3.up + Vector3.left * 0.5f));
            Rock(new Vector3(x1 + 1.5f, wallTop + 0.5f + R() * 2f, z), 2.2f + R() * 1.5f, (Vector3.up + Vector3.right * 0.5f));
        }
        if (!ceiling) return;
        Block("CaveBackdrop_Top", parent, new Vector3(x0 - 5, ceilY + 4.5f, z0 - 3), new Vector3(x1 + 5, ceilY + 5.5f, z1 + 3), "M34_CaveDark", false);
        Block("CaveBackdrop_W", parent, new Vector3(x0 - 6, floorY, z0 - 1), new Vector3(x0 - 5, ceilY + 5, z1 + 1), "M34_CaveDark", false);
        Block("CaveBackdrop_E", parent, new Vector3(x1 + 5, floorY, z0 - 1), new Vector3(x1 + 6, ceilY + 5, z1 + 1), "M34_CaveDark", false);
        for (float x = x0 - 2; x <= x1 + 2.01f; x += 5f)
            for (float z = z0 - 2; z <= z1 + 2.01f; z += 5f)
            {
                if (z > ceilingGapZ0 && z < ceilingGapZ1 && Mathf.Abs(x - (x0 + x1) / 2) < 3f) continue;
                Rock(new Vector3(x + R() * 2 - 1, ceilY + R() * 2.5f, z + R() * 2 - 1), 3.6f + R() * 1.8f, Vector3.up);
            }
    }

    public static void Scatter(Transform parent, string model, int count, float x0, float x1, float z0, float z1, float y, int seed, float sMin = 0.7f, float sMax = 1.3f, Func<Vector3, bool> reject = null)
    {
        var rnd = new System.Random(seed);
        int made = 0, guard = 0;
        while (made < count && guard++ < count * 20)
        {
            var p = new Vector3(Mathf.Lerp(x0, x1, (float)rnd.NextDouble()), y, Mathf.Lerp(z0, z1, (float)rnd.NextDouble()));
            if (reject != null && reject(p)) continue;
            var go = Place(model, parent, p, (float)rnd.NextDouble() * 360f);
            go.transform.localScale = Vector3.one * Mathf.Lerp(sMin, sMax, (float)rnd.NextDouble());
            made++;
        }
    }

    // ------------------------------------------------------------------ lights
    public static Light PointLight(string name, Transform parent, Vector3 pos, string hex, float range, float intensity, bool shadows = false)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = Hex(hex);
        l.range = range;
        l.intensity = intensity;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        go.AddComponent<UniversalAdditionalLightData>();
        return l;
    }

    public static Light SpotLight(string name, Transform parent, Vector3 pos, Vector3 target, string hex, float range, float angle, float intensity, bool shadows = true, Texture cookie = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.LookRotation((target - pos).normalized);
        var l = go.AddComponent<Light>();
        l.type = LightType.Spot;
        l.color = Hex(hex);
        l.range = range;
        l.spotAngle = angle;
        l.innerSpotAngle = angle * 0.55f;
        l.intensity = intensity;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        if (cookie) l.cookie = cookie;
        go.AddComponent<UniversalAdditionalLightData>();
        return l;
    }

    public static void ApplyLighting(string ambientHex, bool linearFog, string fogHex, float start, float end, float density, string sunHex, float sunIntensity, Vector3 sunEuler)
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Hex(ambientHex);
        RenderSettings.fog = true;
        RenderSettings.fogMode = linearFog ? FogMode.Linear : FogMode.Exponential;
        RenderSettings.fogColor = Hex(fogHex);
        RenderSettings.fogStartDistance = start;
        RenderSettings.fogEndDistance = end;
        RenderSettings.fogDensity = density;
        RenderSettings.skybox = null;
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;   // trong hang không phản chiếu bầu trời
        RenderSettings.customReflectionTexture = null;
        RenderSettings.reflectionIntensity = 0.3f;
        var sun = GameObject.Find("Lighting/Directional Light");
        if (sun)
        {
            var l = sun.GetComponent<Light>();
            l.color = Hex(sunHex);
            l.intensity = sunIntensity;
            l.shadows = LightShadows.None;   // đèn nền khối: trần hang kín sẽ chặn hết nếu bật bóng
            sun.transform.rotation = Quaternion.Euler(sunEuler);
        }
    }

    // Volume profile riêng cho chương (không sửa SampleSceneProfile dùng chung C1/C2).
    public static void ChapterVolume(string profileName, float bloom, float threshold, string tintHex, float saturation, float contrast, float vignette, float exposure = 1f)
    {
        Folder(SettingsDir);
        string path = $"{SettingsDir}/{profileName}.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (!profile)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }
        T Get<T>() where T : VolumeComponent
        {
            if (!profile.TryGet(out T c)) { c = profile.Add<T>(true); AssetDatabase.AddObjectToAsset(c, profile); }
            c.active = true;
            return c;
        }
        var tm = Get<Tonemapping>(); tm.mode.Override(TonemappingMode.Neutral);
        var b = Get<Bloom>(); b.intensity.Override(bloom); b.threshold.Override(threshold); b.scatter.Override(0.62f);
        var ca = Get<ColorAdjustments>(); ca.colorFilter.Override(Hex(tintHex)); ca.saturation.Override(saturation); ca.contrast.Override(contrast); ca.postExposure.Override(exposure);
        var v = Get<Vignette>(); v.intensity.Override(vignette); v.smoothness.Override(0.45f);
        EditorUtility.SetDirty(profile);
        var vol = GameObject.Find("Lighting/Global Volume");
        if (vol) vol.GetComponent<Volume>().sharedProfile = profile;
    }

    // ------------------------------------------------------------------ VFX
    static Texture2D softDot, beam;

    public static Texture2D SoftDot()
    {
        if (softDot) return softDot;
        string p = $"{TexDir}/T_C34_SoftDot.png";
        softDot = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        if (softDot) return softDot;
        Folder(TexDir);
        var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32, 32)) / 32f;
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (3 - 2 * a);
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        File.WriteAllBytes(p, t.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(p);
        var ti = (TextureImporter)AssetImporter.GetAtPath(p);
        ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp; ti.SaveAndReimport();
        return softDot = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    public static Texture2D Beam()
    {
        if (beam) return beam;
        string p = $"{TexDir}/T_C34_Beam.png";
        beam = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        if (beam) return beam;
        Folder(TexDir);
        var t = new Texture2D(64, 128, TextureFormat.RGBA32, false);
        for (int y = 0; y < 128; y++)
            for (int x = 0; x < 64; x++)
            {
                float u = Mathf.Abs((x + 0.5f) / 64f - 0.5f) * 2f;
                float v = (y + 0.5f) / 128f;
                float a = Mathf.Pow(Mathf.Clamp01(1 - u), 2.2f) * Mathf.SmoothStep(0, 1, v) * Mathf.SmoothStep(0, 1, (1 - v) * 4f);
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        File.WriteAllBytes(p, t.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(p);
        var ti = (TextureImporter)AssetImporter.GetAtPath(p);
        ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp; ti.SaveAndReimport();
        return beam = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    static void Transparent(Material m, bool additive)
    {
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", additive ? 2f : 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        m.SetFloat("_DstBlendAlpha", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;
        m.SetOverrideTag("RenderType", "Transparent");
    }

    public static Material ParticleMat(string name, string hex, bool additive, float alpha = 1f)
    {
        Folder(MatDir);
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.SetTexture("_BaseMap", SoftDot());
        Color c = Hex(hex); c.a = alpha;
        m.SetColor("_BaseColor", c);
        Transparent(m, additive);
        EditorUtility.SetDirty(m);
        return m;
    }

    public static Material BeamMat(string name, string hex, float alpha)
    {
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.SetTexture("_BaseMap", Beam());
        Color c = Hex(hex); c.a = alpha;
        m.SetColor("_BaseColor", c);
        Transparent(m, true);
        m.EnableKeyword("_ALPHATEST_OFF");
        EditorUtility.SetDirty(m);
        return m;
    }

    public static ParticleSystem Particles(string name, Transform parent, Vector3 pos, Material mat, float rate, float life, float speed, float size, Color c0, Color c1,
        ParticleSystemShapeType shape = ParticleSystemShapeType.Cone, float radius = 0.3f, float angle = 15f, float gravity = 0f, Vector3? euler = null, int max = 200,
        bool stretch = false, Vector3? box = null, float sizeEnd = 0.2f)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(euler ?? new Vector3(-90, 0, 0));
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.7f, life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.6f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.startColor = Color.white;   // màu nằm ở colorOverLifetime, tránh nhân hai lần
        main.maxParticles = max;
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        var em = ps.emission; em.rateOverTime = rate;
        var sh = ps.shape; sh.shapeType = shape; sh.radius = radius; sh.angle = angle;
        if (box.HasValue) sh.scale = box.Value;
        var col = ps.colorOverLifetime; col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(c0, 0f), new GradientColorKey(c1, 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(c0.a, 0.15f), new GradientAlphaKey(c1.a * 0.6f, 0.7f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        var sz = ps.sizeOverLifetime; sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, sizeEnd));
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.renderMode = stretch ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
        if (stretch) { r.lengthScale = 2.5f; r.velocityScale = 0.15f; }
        r.shadowCastingMode = ShadowCastingMode.Off;
        return ps;
    }

    public static void Fire(Transform parent, Vector3 pos, float scale = 1f, bool light = true)
    {
        var fire = ParticleMat("M34_FX_Fire", "#FF8A2A", true);
        var ember = ParticleMat("M34_FX_Ember", "#FFC060", true);
        var smoke = ParticleMat("M34_FX_Smoke", "#2B2E2C", false, 0.35f);
        var root = Group("VFX_Fire", parent).transform;
        root.position = pos;
        Particles("Flame", root, pos, fire, 34 * scale, 0.8f, 1.5f * scale, 0.8f * scale, new Color(1f, 0.75f, 0.3f, 0.9f), new Color(0.9f, 0.25f, 0.05f, 0.5f), radius: 0.18f * scale, angle: 6f, max: 60, sizeEnd: 0.45f);
        Particles("Embers", root, pos + Vector3.up * 0.2f, ember, 6 * scale, 1.8f, 1.6f, 0.06f, new Color(1f, 0.8f, 0.4f, 1f), new Color(1f, 0.4f, 0.1f, 0.6f), radius: 0.25f * scale, angle: 20f, max: 40);
        Particles("Smoke", root, pos + Vector3.up * 0.7f * scale, smoke, 3 * scale, 3.5f, 0.6f, 1.1f * scale, new Color(0.17f, 0.18f, 0.17f, 0.35f), new Color(0.17f, 0.18f, 0.17f, 0.0f), radius: 0.2f, angle: 10f, max: 20, sizeEnd: 2f);
        if (light) PointLight("Light_Fire", root, pos + Vector3.up * 0.6f * scale, "#F2A058", 9f * scale, 4.2f, false);
    }

    public static void LightShaft(Transform parent, Vector3 top, Vector3 bottom, float radius, string hex, float alpha)
    {
        var mat = BeamMat("M34_FX_Beam_" + hex.TrimStart('#'), hex, alpha);
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "VFX_LightShaft";
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        Vector3 d = top - bottom;
        go.transform.position = (top + bottom) * 0.5f;
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
        go.transform.localScale = new Vector3(radius * 2, d.magnitude * 0.5f, radius * 2);
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        var dust = ParticleMat("M34_FX_Dust", "#E8D8B0", true, 0.5f);
        Particles("DustMotes", go.transform.parent, (top + bottom) * 0.5f, dust, 8, 6f, 0.15f, 0.06f, new Color(1f, 0.95f, 0.8f, 0.6f), new Color(1f, 0.9f, 0.7f, 0.3f),
            ParticleSystemShapeType.Box, euler: Vector3.zero, box: new Vector3(radius * 1.6f, d.magnitude * 0.8f, radius * 1.6f), max: 60, sizeEnd: 1f);
    }

    // ------------------------------------------------------------------ actors (hình hiển thị, không AI)
    public static GameObject ActorModel(string fbx, string name, Transform parent, Vector3 pos, float yaw, float height, Material mat, string controllerPath)
    {
        var src = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(src, parent);
        go.name = name;
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        go.transform.localScale = Vector3.one;
        var b = Bounds(go);
        float s = height / Mathf.Max(0.01f, b.size.y);
        go.transform.localScale = Vector3.one * s;
        b = Bounds(go);
        go.transform.position += new Vector3(0, pos.y - b.min.y, 0);
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
        {
            r.sharedMaterials = r.sharedMaterials.Select(_ => mat).ToArray();
            if (r is SkinnedMeshRenderer sk) sk.updateWhenOffscreen = true;
        }
        var anim = go.GetComponentInChildren<Animator>(true) ?? go.AddComponent<Animator>();
        anim.applyRootMotion = false;
        var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath);
        if (ctrl)
        {
            anim.runtimeAnimatorController = ctrl;
            var idle = ctrl.animationClips.FirstOrDefault(c => c.name.Contains("Idle"));
            if (idle) idle.SampleAnimation(anim.gameObject, 0.3f);
        }
        // Đặt lại chân chạm sàn theo mesh đã vào dáng Idle (bounds của SkinnedMesh không cập nhật trong Edit Mode).
        float low = float.MaxValue;
        foreach (var sk in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var baked = new Mesh();
            sk.BakeMesh(baked, true);
            foreach (var v in baked.vertices) low = Mathf.Min(low, sk.transform.TransformPoint(v).y);
            UnityEngine.Object.DestroyImmediate(baked);
        }
        if (low < float.MaxValue) go.transform.position += Vector3.up * (pos.y - low);
        return go;
    }

    public static Bounds Bounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    public static Material ActorMat(string name, string src, string baseHex, float smooth, string emisHex, float emis)
    {
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        var s = AssetDatabase.LoadAssetAtPath<Material>(src);
        if (s && s.mainTexture) m.SetTexture("_BaseMap", s.mainTexture);
        m.SetColor("_BaseColor", Hex(baseHex));
        m.SetFloat("_Smoothness", smooth);
        if (emisHex != null)
        {
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;   // mặc định EmissiveIsBlack khiến Unity tắt _EMISSION khi lưu
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Hex(emisHex).linear * emis);
        }
        else { m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack; m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); }
        EditorUtility.SetDirty(m);
        return m;
    }

    // ------------------------------------------------------------------ An: tốc độ theo hồ sơ (override trong scene, không sửa prefab)
    public static void AnSpeedOverride(Vector3 spawn)
    {
        var an = GameObject.Find("PF_An_Prototype");
        if (!an) return;
        an.transform.SetPositionAndRotation(spawn, Quaternion.identity);
        var motor = an.GetComponent("PlayerMotor");
        if (motor)
        {
            var so = new SerializedObject(motor);
            so.FindProperty("walkSpeed").floatValue = 5f;
            so.FindProperty("sprintSpeed").floatValue = 7.5f;
            so.FindProperty("jumpHeight").floatValue = 1.2f;
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(motor);
        }
    }

    // Bỏ mọi script khỏi bản sao prefab dùng chung để làm đạo cụ chỉ-hình (chưa có gameplay C3/C4).
    public static GameObject VisualOnly(string prefabPath, Transform parent, Vector3 pos, float yaw, string name)
    {
        var pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, parent);
        PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        go.name = name;
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        StripScripts(go);
        return go;
    }

    public static void StripScripts(GameObject go)
    {
        for (int pass = 0; pass < 4; pass++)
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true).Reverse().ToArray())
                if (mb && !(mb is UnityEngine.UI.Graphic) && !(mb is TMPro.TMP_Text) && CanRemove(mb)) UnityEngine.Object.DestroyImmediate(mb);
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) if (c.isTrigger) UnityEngine.Object.DestroyImmediate(c);
    }

    static bool CanRemove(Component c)
    {
        foreach (var other in c.GetComponents<Component>())
        {
            if (other == c) continue;
            foreach (RequireComponent rc in other.GetType().GetCustomAttributes(typeof(RequireComponent), true))
                if ((rc.m_Type0 != null && rc.m_Type0.IsInstanceOfType(c)) || (rc.m_Type1 != null && rc.m_Type1.IsInstanceOfType(c)) || (rc.m_Type2 != null && rc.m_Type2.IsInstanceOfType(c)))
                    return false;
        }
        return true;
    }
}
