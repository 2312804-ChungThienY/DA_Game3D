using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Lối đi mở rộng + phiến mũi tên khắc đá cho C3/C4. Chạy lại được nhiều lần.
// Thứ tự dựng: 1) SourceAssets/C3C4/Arrow/run.sh arrow.py  2) SourceAssets/C3C4/Rework: patch_passages.py rồi run.sh build_rooms.py c3|c4
// 3) BuildAssets  4) mở scene 04/05: Widen, C34CaveRework.Apply, PlaceArrows, BakeProbes, lưu.
public static class C34PassageArrows
{
    const string Art = "Assets/_Project/Art/Chapter03_04/Arrow/", Pf = "Assets/_Project/Prefabs/Chapter03_04/Arrow/", Plan = "SourceAssets/C3C4/Arrow/placement.json", RootName = "C34_ArrowSlabs";
    static bool C3 => EditorSceneManager.GetActiveScene().name.StartsWith("04_");
    static bool Valid { get { string n = EditorSceneManager.GetActiveScene().name; return n.StartsWith("04_") || n.StartsWith("05_"); } }
    static T Load<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out Color c); return c; }

    // ------------------------------------------------------------------ asset
    [MenuItem("Tools/Son Doong/C3-C4/Mui ten: 1. Dung prefab")]
    public static void BuildMenu() => Debug.Log(BuildAssets());

    public static string BuildAssets()
    {
        foreach (string d in new[] { Art + "Materials", Pf }) Directory.CreateDirectory(d);
        AssetDatabase.Refresh();
        foreach (string p in Directory.GetFiles(Art + "Textures", "*.png").Select(s => s.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p); bool n = p.EndsWith("_N.png"), m = p.EndsWith("_M.png"), sed = p.Contains("Sediment");
            ti.textureType = n ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = !n && !m; ti.maxTextureSize = 1024; ti.anisoLevel = 4; ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.alphaSource = m ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None; ti.wrapMode = sed ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.SaveAndReimport();
        }
        // đáy rãnh: URP Lit bật Emission, vẫn đọc được khi tắt Bloom
        Glow("M_Arrow_Glow_C3", "#F28C28", 1.7f); Glow("M_Arrow_Glow_C3_Subtle", "#F28C28", .18f); Glow("M_Arrow_Glow_C4", "#3CE3E6", 1.5f); Glow("M_Arrow_Glow_C4_Reveal", "#3CE3E6", .12f);
        int count = 0;
        foreach (string p in Directory.GetFiles(Art + "Models", "*.fbx").Select(s => s.Replace('\\', '/')))
        {
            string n = Path.GetFileNameWithoutExtension(p), kind = n.EndsWith("_L") ? n.Substring(0, n.Length - 2) : n; bool c4 = n.Contains("_C4_");
            var mi = (ModelImporter)AssetImporter.GetAtPath(p); mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.animationType = ModelImporterAnimationType.None; mi.importAnimation = mi.importCameras = mi.importLights = false;
            mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk; mi.isReadable = false; mi.addCollider = false; mi.SaveAndReimport();
            var mats = new[] { Stone(kind), Load<Material>(Art + "Materials/M_Arrow_Glow_" + (c4 ? "C4" : "C3") + (kind.EndsWith("Subtle") ? "_Subtle" : kind.EndsWith("LanternReveal") ? "_Reveal" : "") + ".mat"), Load<Material>("Assets/_Project/Materials/Chapter03_04/M34R_Moss.mat") };
            var root = new GameObject("PF_" + n); var lods = new Renderer[2];
            foreach (var mf in Load<GameObject>(p).GetComponentsInChildren<MeshFilter>())
            {
                int l = mf.name.EndsWith("_LOD1") ? 1 : 0; var go = new GameObject(n + "_LOD" + l); go.transform.SetParent(root.transform, false); go.transform.localRotation = mf.transform.rotation; go.transform.localScale = mf.transform.lossyScale;
                go.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = mats.Take(mf.sharedMesh.subMeshCount).ToArray(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lods[l] = r;
            }
            var lg = root.AddComponent<LODGroup>(); lg.SetLODs(new[] { new LOD(.09f, new[] { lods[0] }), new LOD(.008f, new[] { lods[1] }) }); lg.RecalculateBounds();
            if (kind.EndsWith("LanternReveal"))
            {
                var so = new SerializedObject(root.AddComponent<LanternGlowSlab>()); C34FolkSetup.Arr(so, "glowRenderers", lods);
                so.FindProperty("idle").colorValue = Hex("#3CE3E6").linear * .12f; so.FindProperty("lit").colorValue = Hex("#3CE3E6").linear * 2.4f; so.ApplyModifiedPropertiesWithoutUndo();
            }
            PrefabUtility.SaveAsPrefabAsset(root, Pf + root.name + ".prefab"); Object.DestroyImmediate(root); count++;
        }
        AssetDatabase.SaveAssets();
        return count + " prefab mũi tên";
    }

    static Material Lit(string name)
    {
        string p = Art + "Materials/" + name + ".mat"; var m = Load<Material>(p);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, p); }
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; m.EnableKeyword("_EMISSION"); /* để None thì URP tự tắt _EMISSION */ EditorUtility.SetDirty(m); return m;
    }

    static void Glow(string name, string hex, float k)
    {
        var m = Lit(name); var t = Load<Texture2D>(Art + "Textures/T_Arrow_Sediment.png"); bool dim = k < .5f; Color c = Hex(hex);
        m.SetColor("_BaseColor", dim ? Color.Lerp(Hex("#3A3631"), c, .22f) : Color.Lerp(Color.black, c, .75f)); m.SetTexture("_BaseMap", t); m.SetTexture("_EmissionMap", t); m.SetColor("_EmissionColor", c.linear * k); m.SetFloat("_Smoothness", .15f);
    }

    static Material Stone(string kind)
    {
        var m = Lit("M_" + kind); string t = Art + "Textures/T_" + kind; m.SetColor("_BaseColor", kind.Contains("_C4_") ? new Color(.52f, .56f, .60f) : new Color(.82f, .80f, .78f)); m.SetTexture("_BaseMap", Load<Texture2D>(t + "_D.png")); m.SetTexture("_BumpMap", Load<Texture2D>(t + "_N.png")); m.EnableKeyword("_NORMALMAP");
        m.SetTexture("_MetallicGlossMap", Load<Texture2D>(t + "_M.png")); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1f); m.SetTexture("_EmissionMap", Load<Texture2D>(t + "_E.png")); m.SetColor("_EmissionColor", kind.EndsWith("LanternReveal") ? Color.white * .3f : Color.white * 1.2f); return m;
    }

    // ------------------------------------------------------------------ mở rộng lối đi (collider + khối gốc; hình hang do build_rooms.py dựng theo cùng số đo)
    static Transform Find(string path) { var g = GameObject.Find("World_Geometry").transform.Find(path); if (!g) throw new System.Exception("Thiếu " + path); return g; }

    static void SpanX(string path, float x0, float x1)
    {
        var t = Find(path); var p = t.position; p.x = (x0 + x1) / 2; t.position = p; var box = t.GetComponent<BoxCollider>(); bool cube = t.GetComponent<MeshFilter>();
        if (cube) { var s = t.localScale; s.x = x1 - x0; t.localScale = s; } else { var s = box.size; s.x = x1 - x0; box.size = s; }
        EditorUtility.SetDirty(t.gameObject);
    }

    static void Cube(string room, string name, Vector3 a, Vector3 b, string mat, bool collider)
    {
        var r = Find(room); var old = r.Find(name); if (old) Object.DestroyImmediate(old.gameObject);
        C34ArtLibrary.Block(name, r, a, b, mat, collider).GetComponent<MeshRenderer>().enabled = false;
    }

    static void Lamp(string name, Vector3 at, string hex, float range, float k)
    {
        var root = GameObject.Find("Lighting").transform.Find(C3 ? "C34_C3_Lights" : "C34_C4_Lights"); var old = root.Find(name); if (old) Object.DestroyImmediate(old.gameObject);
        C34ArtLibrary.PointLight(name, root, at, hex, range, k);
    }

    public static string Widen()
    {
        if (!Valid) return "Chỉ dùng cho scene 04/05.";
        if (C3)
        {   // cầu thang P2 → P3: 4,0 → 5,4 m
            const string P2 = "C34_C3_World/Room_P2_MoCotNui/", P3 = "C34_C3_World/Room_P3_SanDangNui/";
            SpanX(P2 + "StairWall_W", -3.3f, -2.7f); SpanX(P2 + "StairWall_E", 2.7f, 3.3f); SpanX(P2 + "Wall_P2_NW", -6.6f, -2.7f); SpanX(P2 + "Wall_P2_NE", 2.7f, 6.6f); SpanX(P3 + "Wall_P3_SW", -7.6f, -2.7f); SpanX(P3 + "Wall_P3_SE", 2.7f, 7.6f); SpanX(P2 + "Ramp_P2_P3", -2.35f, 2.35f);
            var st = Find(P2 + "Stairs_P2_P3"); st.localScale = new Vector3(1.42f, 1, 1.25f);
            Lamp("Light_Passage_P2P3", new Vector3(0, 1.9f, 30.4f), "#F2A05E", 7.5f, 3.2f);
        }
        else
        {   // bến P1 → hồ P2: khe lọt 1,5 → 3,8 m; lối men vách 2,5 → 3,6 m, cuối lối 4,8 m
            const string P1 = "C34_C4_World/Room_P1_BenNgam", P2 = "C34_C4_World/Room_P2_HoCuaVan";
            SpanX(P1 + "/Wall_N", -3.2f, 8.6f); SpanX(P2 + "/Wall_S", -3.2f, 7.6f); SpanX(P1 + "/Ledge_West", -8f, -4.4f);
            Cube(P1, "Ledge_West_Landing", new Vector3(-4.4f, -3.5f, 6.9f), new Vector3(-3.2f, -.02f, 10f), "M34_DarkLime", true);
            // cụm pha lê tím từng chắn ngay miệng lối
            foreach (Transform t in Find(P2)) if (t.name.Contains("CrystalCluster") && (t.position - new Vector3(-6.6f, 0, 10.6f)).sqrMagnitude < .04f) t.position = new Vector3(4.4f, 0, 10.5f);
            foreach (Transform t in GameObject.Find("Lighting").transform.Find("C34_C4_Lights")) if (t.name == "Light_Crystal" && (t.position - new Vector3(-6.6f, .8f, 10.6f)).sqrMagnitude < .04f) t.position = new Vector3(4.4f, .8f, 10.5f);
            Lamp("Light_Passage_P1P2", new Vector3(-5.1f, 2.9f, 8.6f), "#62D2EA", 7f, 9f);
        }
        Physics.SyncTransforms(); EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        return "đã mở rộng lối đi " + (C3 ? "C3" : "C4");
    }

    // ------------------------------------------------------------------ đặt phiến
    [System.Serializable] class Slab { public string k = "", n = ""; public float x = 0, y = 0, z = 0, yaw = 0, lift = 0; }
    [System.Serializable] class Plans { public Slab[] c3 = null, c4 = null; }

    [MenuItem("Tools/Son Doong/C3-C4/Mui ten: 2. Dat vao scene dang mo")]
    public static void PlaceMenu() => Debug.Log(PlaceArrows());

    public static string PlaceArrows()
    {
        if (!Valid) return "Chỉ dùng cho scene 04/05.";
        var world = GameObject.Find("World_Geometry").transform; var old = world.Find(RootName); if (old) Object.DestroyImmediate(old.gameObject);
        var root = new GameObject(RootName).transform; root.SetParent(world, false); var plan = JsonUtility.FromJson<Plans>(File.ReadAllText(Plan)); string id = C3 ? "C3" : "C4"; var list = C3 ? plan.c3 : plan.c4;
        foreach (var s in list)
        {
            var src = Load<GameObject>($"{Pf}PF_ArrowSlab_{id}_{s.k}.prefab"); if (!src) throw new System.Exception("Thiếu prefab " + s.k);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(src, root); go.name = $"ArrowSlab_{id}_{s.n}"; go.transform.SetPositionAndRotation(new Vector3(s.x, s.y + s.lift, s.z), Quaternion.Euler(0, s.yaw, 0));
        }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        return list.Length + " phiến mũi tên " + id;
    }
}
