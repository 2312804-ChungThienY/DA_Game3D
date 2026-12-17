using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Chỉ dẫn đường và gợi ý cho C1–C4: phiến mũi tên (C1, C2), bia gợi ý ở từng chỗ chơi, linh quang quanh vật thu thập.
// Số liệu đặt: SourceAssets/C1C2/Arrow/placement.json và SourceAssets/C1C2/Hints/hints.json. Chạy lại được nhiều lần.
public static class C12Guides
{
    const string Pf = "Assets/_Project/Prefabs/Chapter01_02/", Arrow = "Assets/_Project/Prefabs/Chapter03_04/Arrow/PF_ArrowSlab_", Models = "Assets/_Project/Art/Chapter01_02/Env/Models/";
    const string ArrowRoot = "C12_ArrowSlabs", HintRoot = "HintSteles", GlowName = "LinhQuang";
    static int Chapter { get { string n = EditorSceneManager.GetActiveScene().name; return n.StartsWith("02_") ? 1 : n.StartsWith("03_") ? 2 : n.StartsWith("04_") ? 3 : n.StartsWith("05_") ? 4 : 0; } }
    static T Load<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out Color c); return c; }
    static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;
    static Transform Fresh(Transform parent, string name) { var o = parent.Find(name); if (o) Object.DestroyImmediate(o.gameObject); var g = new GameObject(name).transform; g.SetParent(parent, false); return g; }
    static void Edit(Object o, System.Action<SerializedObject> f) { var s = new SerializedObject(o); f(s); s.ApplyModifiedPropertiesWithoutUndo(); }
    static bool Floor(float x, float y, float z, out float h) { h = y; foreach (var k in Physics.RaycastAll(new Vector3(x, y + 1.4f, z), Vector3.down, 2.6f, 1 << 3 | 1, QueryTriggerInteraction.Ignore).OrderBy(k => k.distance)) { h = k.point.y; return true; } return false; }

    // ------------------------------------------------------------------ prefab
    [MenuItem("Tools/Chapter 1-2/Guides/1. Build prefabs")]
    public static string BuildPrefabs()
    {
        Directory.CreateDirectory(Pf); Stele(); foreach (var q in Kinds) Glow(q); AssetDatabase.SaveAssets(); return "đã dựng prefab bia gợi ý và " + Kinds.Length + " linh quang";
    }

    static void Stele()
    {
        var root = new GameObject("PF_BiaGoiY") { layer = 8 }; var model = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Models + "K_HintStele.fbx"), root.transform); model.name = "VIS_Stele";
        foreach (var r in model.GetComponentsInChildren<MeshRenderer>()) r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        var box = root.AddComponent<BoxCollider>(); box.center = new Vector3(0, 1.02f, 0); box.size = new Vector3(1.42f, 2.04f, .52f);
        // camera tránh lớp Default, còn bia ở lớp Interactable
        var cam = new GameObject("Col_Camera"); cam.transform.SetParent(root.transform, false); var cb = cam.AddComponent<BoxCollider>(); cb.center = box.center; cb.size = box.size * .9f;
        var g = new GameObject("Text3D"); g.transform.SetParent(root.transform, false); g.transform.localPosition = new Vector3(0, 1.10f, -.175f);
        var t = g.AddComponent<TextMeshPro>(); t.font = Load<TMP_FontAsset>("Assets/_Project/UI/Vendor/A31 - Noto Sans/NotoSans-VariableFont_wdth,wght SDF.asset"); t.rectTransform.sizeDelta = new Vector2(.94f, 1.06f);
        t.enableAutoSizing = true; t.fontSizeMin = .4f; t.fontSizeMax = 1f; t.alignment = TextAlignmentOptions.Center; t.textWrappingMode = TextWrappingModes.NoWrap; t.lineSpacing = 6; t.color = Hex("#FFE2A0"); t.fontStyle = FontStyles.Bold; t.text = "Lời đá";
        C34ArtLibrary.PointLight("Light_LoiDa", root.transform, new Vector3(0, 1.75f, -1.05f), "#FFC870", 3.6f, 2.6f);
        var h = root.AddComponent<HintStele>(); Edit(h, s => s.FindProperty("text3D").objectReferenceValue = t);
        PrefabUtility.SaveAsPrefabAsset(root, Pf + root.name + ".prefab"); Object.DestroyImmediate(root);
    }

    struct Kind { public string name, hex; public float halo, light, range, rate, radius; }
    static readonly Kind[] Kinds =
    {
        new Kind { name = "Vang", hex = "#FFC24A", halo = 1.7f, light = 7f, range = 6.5f, rate = 16, radius = .42f },     // mảnh trống, lông chim, cổ vật
        new Kind { name = "SonTinh", hex = "#FF9A3C", halo = 1.6f, light = 7f, range = 6.5f, rate = 16, radius = .42f },  // dấu ấn Sơn Tinh
        new Kind { name = "ThuyTinh", hex = "#4FE2FF", halo = 1.6f, light = 7f, range = 6.5f, rate = 16, radius = .42f }, // dấu ấn Thủy Tinh
        new Kind { name = "ThaoDuoc", hex = "#9CF07A", halo = .85f, light = 0, range = 0, rate = 5, radius = .24f },      // lá cẩm, linh chi, thuốc: chỉ lấp lánh nhẹ
    };

    static void Glow(Kind k)
    {
        Color c = Hex(k.hex); var root = new GameObject("PF_LinhQuang_" + k.name); var mat = C34ArtLibrary.ParticleMat("M12_FX_LinhQuang_" + k.name, k.hex, true, .34f); var spark = C34ArtLibrary.ParticleMat("M12_FX_LapLanh_" + k.name, "#FFF6DC", true, 1f);
        mat.SetColor("_BaseColor", new Color(c.r, c.g, c.b, .34f)); spark.SetTexture("_BaseMap", Star()); spark.SetColor("_BaseColor", Color.Lerp(c, Color.white, .45f) * 1.8f); EditorUtility.SetDirty(mat); EditorUtility.SetDirty(spark);
        var halo = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(halo.GetComponent<Collider>()); halo.name = "Halo"; halo.transform.SetParent(root.transform, false); halo.transform.localScale = Vector3.one * k.halo;
        var hr = halo.GetComponent<MeshRenderer>(); hr.sharedMaterial = mat; hr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; hr.receiveShadows = false; hr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        Color a = c, b = Color.white; a.a = 1; b.a = .9f; var ps = C34ArtLibrary.Particles("LapLanh", root.transform, Vector3.zero, spark, k.rate, 1.5f, .16f, k.light > 0 ? .17f : .10f, b, a, ParticleSystemShapeType.Sphere, k.radius, 0, -.03f, Vector3.zero, 40, sizeEnd: .1f);
        var sz = ps.sizeOverLifetime; sz.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 0), new Keyframe(.25f, 1), new Keyframe(.5f, .35f), new Keyframe(.7f, .9f), new Keyframe(1, 0)));
        var ro = ps.main; ro.startRotation = new ParticleSystem.MinMaxCurve(0, .8f); Light l = k.light > 0 ? C34ArtLibrary.PointLight("Light", root.transform, Vector3.up * .25f, k.hex, k.range, k.light) : null;
        Edit(root.AddComponent<CollectibleGlow>(), s => { s.FindProperty("glow").objectReferenceValue = l; s.FindProperty("sparkle").objectReferenceValue = ps; s.FindProperty("halo").objectReferenceValue = halo.transform; });
        PrefabUtility.SaveAsPrefabAsset(root, Pf + root.name + ".prefab"); Object.DestroyImmediate(root);
    }

    // Hạt lấp lánh bốn cánh.
    static Texture2D Star()
    {
        const string p = "Assets/_Project/Art/Chapter01_02/Env/Textures/T_C12_LapLanh.png"; var old = Load<Texture2D>(p); if (old) return old; const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, false);
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = Mathf.Abs((x + .5f) / N * 2 - 1), v = Mathf.Abs((y + .5f) / N * 2 - 1), r = Mathf.Sqrt(u * u + v * v), fade = Mathf.Clamp01(1 - r);
                float a = Mathf.Clamp01(Mathf.Exp(-r * r * 22) + (Mathf.Exp(-v * 26) * (1 - u) + Mathf.Exp(-u * 26) * (1 - v)) * fade); t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        File.WriteAllBytes(p, t.EncodeToPNG()); Object.DestroyImmediate(t); AssetDatabase.ImportAsset(p); var ti = (TextureImporter)AssetImporter.GetAtPath(p); ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp; ti.SaveAndReimport(); return Load<Texture2D>(p);
    }

    // ------------------------------------------------------------------ đặt vào scene đang mở
    [System.Serializable] class Slab { public string k = "", n = ""; public float x = 0, y = 0, z = 0, yaw = 0; }
    [System.Serializable] class Plans { public Slab[] c1 = null, c2 = null; }
    [System.Serializable] class Hint { public string n = "", title = "", verse = ""; public float x = 0, y = 0, z = 0, lx = 0, lz = 0; }
    [System.Serializable] class Hints { public Hint[] c1 = null, c2 = null, c3 = null, c4 = null; }

    [MenuItem("Tools/Chapter 1-2/Guides/2. Place in open scene (C1-C4)")]
    public static void PlaceMenu() => Debug.Log(Place());

    public static string Place()
    {
        int ch = Chapter; if (ch == 0 || Application.isPlaying) return "Chỉ dùng ở scene C1–C4, ngoài Play Mode."; Physics.SyncTransforms(); var log = new List<string>();
        if (ch < 3) log.Add(Arrows(ch)); log.Add(Steles(ch, log)); log.Add(Glows()); EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); return string.Join("; ", log);
    }

    static string Arrows(int ch)
    {
        var plan = JsonUtility.FromJson<Plans>(File.ReadAllText("SourceAssets/C1C2/Arrow/placement.json")); var list = ch == 1 ? plan.c1 : plan.c2; var root = Fresh(GameObject.Find("World_Geometry").transform, ArrowRoot); string id = ch == 1 ? "C3" : "C4", miss = "";
        foreach (var s in list)
        {
            var src = Load<GameObject>(Arrow + id + "_" + s.k + ".prefab"); if (!src) throw new System.Exception("Thiếu prefab mũi tên " + s.k); if (!Floor(s.x, s.y, s.z, out float h)) miss += " " + s.n;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(src, root); go.name = "ArrowSlab_C" + ch + "_" + s.n; go.transform.SetPositionAndRotation(new Vector3(s.x, h + .015f, s.z), Quaternion.Euler(0, s.yaw, 0));
        }
        return list.Length + " mũi tên" + (miss != "" ? " (không thấy sàn:" + miss + ")" : "");
    }

    static string Steles(int ch, List<string> log)
    {
        var all = JsonUtility.FromJson<Hints>(File.ReadAllText("SourceAssets/C1C2/Hints/hints.json")); var list = ch == 1 ? all.c1 : ch == 2 ? all.c2 : ch == 3 ? all.c3 : all.c4; var root = Fresh(GameObject.Find("Gameplay").transform, HintRoot); var src = Load<GameObject>(Pf + "PF_BiaGoiY.prefab");
        var panel = Object.FindObjectsByType<StoryCardPanel>(FindObjectsInactive.Include).First(); Physics.SyncTransforms();
        foreach (var s in list)
        {
            if (!Floor(s.x, s.y, s.z, out float h)) log.Add("bia " + s.n + " không có sàn"); Vector3 at = new Vector3(s.x, h - .02f, s.z), to = new Vector3(s.x - s.lx, 0, s.z - s.lz); var rot = Quaternion.LookRotation(to);   // mặt khắc ở −Z
            foreach (var c in Physics.OverlapBox(at + Vector3.up * 1.15f, new Vector3(.72f, .9f, .28f), rot, ~0, QueryTriggerInteraction.Ignore)) log.Add("bia " + s.n + " chạm " + PathOf(c.transform));
            var go = (GameObject)PrefabUtility.InstantiatePrefab(src, root); go.name = "BiaGoiY_C" + ch + "_" + s.n; go.transform.SetPositionAndRotation(at, rot);
            Edit(go.GetComponent<HintStele>(), o => { o.FindProperty("title").stringValue = s.title; o.FindProperty("verse").stringValue = s.verse; o.FindProperty("readPanel").objectReferenceValue = panel; });
            var t = go.GetComponentInChildren<TMP_Text>(); t.text = s.verse; EditorUtility.SetDirty(t);
        }
        return list.Length + " bia gợi ý";
    }

    static string Glows()
    {
        foreach (var g in Object.FindObjectsByType<CollectibleGlow>(FindObjectsInactive.Include)) Object.DestroyImmediate(g.gameObject); int n = 0, ch = Chapter; string main = ch == 3 ? "SonTinh" : ch == 4 ? "ThuyTinh" : "Vang"; var bad = new List<string>();
        System.Action<Transform, string> Add = (t, kind) =>
        {
            var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !(r is ParticleSystemRenderer) && !(r is LineRenderer) && !r.GetComponent<TMP_Text>() && r.bounds.size.sqrMagnitude > 1e-5f).OrderBy(r => r.name.EndsWith("_LOD1") ? 1 : 0).ThenByDescending(r => r.bounds.size.sqrMagnitude).ToArray();
            if (rs.Length == 0) { bad.Add(t.name); return; } var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Pf + "PF_LinhQuang_" + kind + ".prefab"), t); go.name = GlowName; go.transform.SetPositionAndRotation(b.center, Quaternion.identity); Vector3 l = t.lossyScale; go.transform.localScale = new Vector3(1 / l.x, 1 / l.y, 1 / l.z);
            Edit(go.GetComponent<CollectibleGlow>(), s => s.FindProperty("probe").objectReferenceValue = rs[0]); n++;
        };
        foreach (var p in Object.FindObjectsByType<RelicPickup>(FindObjectsInactive.Include)) Add(p.transform, "Vang");
        foreach (var p in Object.FindObjectsByType<LanternPickup>(FindObjectsInactive.Include)) Add(p.transform, "Vang");
        foreach (var p in Object.FindObjectsByType<AbilityPickup>(FindObjectsInactive.Include)) Add(p.transform, main);
        foreach (var p in Object.FindObjectsByType<TempleKey>(FindObjectsInactive.Include)) Add(p.transform, main);
        foreach (var p in Object.FindObjectsByType<InteractionProxy>(FindObjectsInactive.Include)) Add(p.transform, main);
        foreach (var p in Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include)) Add(p.transform, "ThaoDuoc");
        foreach (var p in Object.FindObjectsByType<QuizPedestal>(FindObjectsInactive.Include))
        {   // mảnh thưởng đặt trên bệ, ẩn khi đã trả lời đúng
            var so = new SerializedObject(p); var closed = (GameObject)so.FindProperty("closedVisual").objectReferenceValue; if (closed) Add(closed.transform, main); else bad.Add(p.name);
        }
        return n + " linh quang" + (bad.Count > 0 ? " (không có hình: " + string.Join(",", bad) + ")" : "");
    }
}
