using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using static C34BossSetup;

// Dựng cảnh huấn luyện PPO 92_Train_BossRetDa và 93_Train_BossThuongLuong (10 sân mỗi cảnh), bản build headless và cảnh đo KPI.
// Sân dùng đúng lớp điều khiển của trùm trong game, không có phần hình; hình khối chỉ để quan sát.
public static class C34BossTraining
{
    const string Scenes = "Assets/_Project/Scenes/";
    const int Count = 10;

    public static string Path(bool tl) => Scenes + (tl ? "93_Train_BossThuongLuong" : "92_Train_BossRetDa") + ".unity";

    [MenuItem("Tools/Chapter 3-4/Boss/3. Build training scenes")]
    public static void BuildScenes() { BuildScene(false); BuildScene(true); }

    // matches > 0: cảnh đo KPI tạm (không huấn luyện), lưu ở đường dẫn khác.
    public static void BuildScene(bool tl, int matches = 0, bool ml = true, string report = "", string path = null)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var sun = new GameObject("Den").AddComponent<Light>(); sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(55, -30, 0);
        var cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.transform.SetPositionAndRotation(new Vector3(60, 75, -45), Quaternion.Euler(50, 0, 0));
        var world = new GameObject("WorldState").AddComponent<WorldStateStore>();
        for (int i = 0; i < Count; i++)
        {
            var root = new GameObject("San_" + (i + 1)).transform; root.position = new Vector3(i % 5 * 30, 0, i / 5 * 30);
            if (tl) ThuongLuong(root, world, matches, ml, report); else RetDa(root, world, matches, ml, report);
        }
        EditorSceneManager.SaveScene(scene, path ?? Path(tl));
    }

    static GameObject Block(string name, Transform parent, PrimitiveType type, Vector3 at, Vector3 size, string color)
    {
        var g = GameObject.CreatePrimitive(type); g.name = name; Object.DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = size;
        string p = MatDir + "M_Train_" + color + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", C34FolkSetup.Hex("#" + color)); m.SetFloat("_Smoothness", .1f); AssetDatabase.CreateAsset(m, p); }
        g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
    }

    static BossTrainingBot Bot(Transform root, float y)
    {
        var g = new GameObject("Bot_An") { layer = 6 }; g.transform.SetParent(root, false); g.transform.localPosition = new Vector3(0, y, -6);
        var c = g.AddComponent<CapsuleCollider>(); c.height = 1.8f; c.radius = .3f; c.center = Vector3.up * .9f; g.AddComponent<Rigidbody>().isKinematic = true; g.AddComponent<PlayerVitals>();
        Block("Hinh", g.transform, PrimitiveType.Capsule, Vector3.up * .9f, new Vector3(.6f, .9f, .6f), "C8A060"); return g.AddComponent<BossTrainingBot>();
    }

    static T Boss<T>(Transform root, WorldStateStore world, string id, string name, string def, Vector3 at, bool training) where T : BossBase
    {
        var g = new GameObject("Boss_" + def); g.transform.SetParent(root, false); g.transform.localPosition = at;
        var h = g.AddComponent<EnemyHealth>(); Put(h, "definition", AssetDatabase.LoadAssetAtPath<EnemyDefinition>("Assets/_Project/Data/Enemies/" + def + ".asset"));
        var b = g.AddComponent<T>(); var so = new SerializedObject(b); so.FindProperty("worldState").objectReferenceValue = world; so.FindProperty("bossId").stringValue = id; so.FindProperty("displayName").stringValue = name; so.FindProperty("training").boolValue = true; so.ApplyModifiedPropertiesWithoutUndo();
        Brain(b, training); Block("Hinh", g.transform, PrimitiveType.Cube, new Vector3(0, .6f, .3f), new Vector3(1.2f, 1.2f, 1.6f), "A04020"); return b;
    }

    static void Arena(Transform root, WorldStateStore world, BossBase boss, BossTrainingBot bot, Transform center, TrainingTide tide, int matches, bool ml, string report)
    {
        Put(bot, boss is BossRetDa ? "retDa" : "thuongLuong", boss); Put(bot, "center", center); if (tide) Put(bot, "tide", tide);
        var a = root.gameObject.AddComponent<BossTrainingArena>(); Put(a, "worldState", world); Put(a, boss is BossRetDa ? "retDa" : "thuongLuong", boss); Put(a, "bot", bot); if (tide) Put(a, "tide", tide);
        var so = new SerializedObject(a); so.FindProperty("evaluateMatches").intValue = matches; so.FindProperty("reportPath").stringValue = report; so.ApplyModifiedPropertiesWithoutUndo();
        // Cảnh đo chạy lớp điều khiển không hình như cảnh huấn luyện, nhưng bộ não ở chế độ chơi thật.
        var brain = boss.GetComponentInChildren<BossHybridBrain>(); if (matches > 0) { Flag(brain, "useMachineLearning", ml); Flag(brain, "headless", true); }
    }

    static void RetDa(Transform root, WorldStateStore world, int matches, bool ml, string report)
    {
        Transform center = new GameObject("Tam").transform; center.SetParent(root, false); center.localPosition = new Vector3(0, -4, 0);
        Block("San", root, PrimitiveType.Cube, new Vector3(0, -4.1f, 0), new Vector3(18, .2f, 18), "7C8068");
        foreach (float s in new[] { -1f, 1f }) { Block("Tuong", root, PrimitiveType.Cube, new Vector3(s * 9.3f, -3, 0), new Vector3(.4f, 2, 18), "8E8A78"); Block("Tuong", root, PrimitiveType.Cube, new Vector3(0, -3, s * 9.3f), new Vector3(18, 2, .4f), "8E8A78"); }
        var holes = new Object[4]; var tiles = new Object[4];
        for (int i = 0; i < 4; i++)
        {
            float side = i < 2 ? -1 : 1, z = i % 2 == 0 ? -3.5f : 3.5f;
            var hole = new GameObject("Hang_" + (i + 1)).transform; hole.SetParent(root, false); hole.localPosition = new Vector3(side * 9, -4, z); hole.localRotation = Quaternion.LookRotation(new Vector3(-side, 0, 0)); holes[i] = hole;
            Block("Cua", hole, PrimitiveType.Cube, new Vector3(0, 1.1f, -.2f), new Vector3(2.6f, 2.2f, .3f), "2A2622");
            var t = new GameObject("O_AnNui_" + (i + 1)).transform; t.SetParent(root, false); t.localPosition = new Vector3(side * 6.5f, -4, z); Block("Khoi", t, PrimitiveType.Cube, Vector3.down * .99f, new Vector3(2.5f, 2, 2), "C09040");
            var tile = t.gameObject.AddComponent<EarthTile>(); var so = new SerializedObject(tile); so.FindProperty("worldState").objectReferenceValue = world; so.FindProperty("tileId").stringValue = "train_" + i; so.FindProperty("baseY").floatValue = -4;
            so.FindProperty("footprint").vector2Value = new Vector2(2.5f, 2); so.FindProperty("remote").boolValue = true; so.FindProperty("autoLowerAfter").floatValue = 3; so.ApplyModifiedPropertiesWithoutUndo(); tiles[i] = tile;
        }
        var boss = Boss<BossRetDa>(root, world, WorldIds.BossRetDa, "Rết Đá", "ED_RetDa", new Vector3(0, -7, 0), matches == 0); var b = new SerializedObject(boss);
        C34FolkSetup.Arr(b, "holes", holes); C34FolkSetup.Arr(b, "holeTiles", tiles); foreach (string n in new[] { "holeLights", "holeDust", "laneMarks" }) C34FolkSetup.Arr(b, n, new Object[4]);
        var op = b.FindProperty("oppositeHole"); op.arraySize = 4; for (int i = 0; i < 4; i++) op.GetArrayElementAtIndex(i).intValue = new[] { 2, 3, 0, 1 }[i]; b.ApplyModifiedPropertiesWithoutUndo();
        Arena(root, world, boss, Bot(root, -4), center, null, matches, ml, report);
    }

    static void ThuongLuong(Transform root, WorldStateStore world, int matches, bool ml, string report)
    {
        Transform center = new GameObject("Tam").transform; center.SetParent(root, false);
        Block("LoiVong", root, PrimitiveType.Cylinder, new Vector3(0, -.6f, 0), new Vector3(20, .5f, 20), "8E8A78"); Block("Ho", root, PrimitiveType.Cylinder, new Vector3(0, -.58f, 0), new Vector3(14, .51f, 14), "1F6C78");
        Block("Dao", root, PrimitiveType.Cylinder, new Vector3(0, -.5f, 0), new Vector3(3.4f, .5f, 3.4f), "7C8068"); Block("DenNuoc", root, PrimitiveType.Cube, new Vector3(0, 1, 0), new Vector3(1.2f, 2, 1.2f), "60C8D8"); Block("DuongGo", root, PrimitiveType.Cube, new Vector3(-4.4f, -.2f, 0), new Vector3(5.7f, .2f, 1.5f), "8E8A78");
        var tide = root.gameObject.AddComponent<TrainingTide>();
        var boss = Boss<BossThuongLuong>(root, world, WorldIds.BossThuongLuong, "Thuồng Luồng", "ED_ThuongLuong", Vector3.down * 7, matches == 0);
        var b = new SerializedObject(boss); b.FindProperty("trainingTide").objectReferenceValue = tide; b.FindProperty("arenaCenter").objectReferenceValue = center; C34FolkSetup.Arr(b, "ripples", new Object[3]); b.ApplyModifiedPropertiesWithoutUndo();
        Arena(root, world, boss, Bot(root, 0), center, tide, matches, ml, report);
    }

    public static string BuildPlayer(string folder)
    {
        string result = "";
        foreach (bool tl in new[] { false, true })
        {
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Path(tl) }, locationPathName = folder + (tl ? "/ThuongLuong/Train.exe" : "/RetDa/Train.exe"), target = BuildTarget.StandaloneWindows64, options = BuildOptions.None });
            result += (tl ? "TL " : "RD ") + r.summary.result + " " + r.summary.totalErrors + " loi; ";
        }
        return result;
    }
}
