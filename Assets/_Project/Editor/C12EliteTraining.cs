using System.Linq;
using Unity.InferenceEngine;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using Unity.MLAgents.Sensors;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// ML-Agents cho hai trùm cuối C1 và C2: gắn bộ não, dựng cảnh huấn luyện 94/95 (12 sân, lưới 4×3), bản build headless và cảnh đo.
// Cảnh huấn luyện dùng đúng lớp điều khiển của trùm trong game, không có phần hình của trùm; không nằm trong danh sách build.
public static class C12EliteTraining
{
    const string Scenes = "Assets/_Project/Scenes/", Policies = "Assets/_Project/Data/Policies/", Mats = "Assets/_Project/Materials/Chapter01_02/Train/";
    public const string PillarTag = "TruDa";
    const int Columns = 4, Rows = 3;

    public static string Path(bool chim) => Scenes + (chim ? "95_Train_ChimLac" : "94_Train_HoVeDa") + ".unity";
    public static string Policy(bool chim) => Policies + (chim ? "ChimLacElite" : "StoneGuardianElite") + ".onnx";

    static void Put(Object o, string prop, Object v) { var so = new SerializedObject(o); so.FindProperty(prop).objectReferenceValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }
    static void Flag(Object o, string prop, bool v) { var so = new SerializedObject(o); so.FindProperty(prop).boolValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }

    public static void EnsureTag()
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++) if (tags.GetArrayElementAtIndex(i).stringValue == PillarTag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize); tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = PillarTag; tm.ApplyModifiedPropertiesWithoutUndo();
    }

    // Gắn hoặc dựng lại bộ não cho một trùm đang có trong cảnh.
    public static BossHybridBrain Brain(BossBase boss, bool training)
    {
        bool chim = boss is BossChimLac; Transform old = boss.transform.Find("BoNao"); if (old) Object.DestroyImmediate(old.gameObject);
        var go = new GameObject("BoNao"); go.transform.SetParent(boss.transform, false);
        var mind = new GameObject("PPO"); mind.transform.SetParent(go.transform, false); mind.SetActive(false);
        var bp = mind.AddComponent<BehaviorParameters>(); bp.BehaviorName = chim ? "ChimLacElite" : "StoneGuardianElite";
        bp.BrainParameters.VectorObservationSize = chim ? 15 : 12; bp.BrainParameters.NumStackedVectorObservations = 1;
        bp.BrainParameters.ActionSpec = chim ? ActionSpec.MakeDiscrete(5) : new ActionSpec(2, new[] { 3 });
        bp.BehaviorType = training ? BehaviorType.Default : BehaviorType.InferenceOnly; bp.InferenceDevice = InferenceDevice.Burst; bp.UseChildSensors = !chim;
        bp.Model = training ? null : AssetDatabase.LoadAssetAtPath<ModelAsset>(Policy(chim));
        BossPolicyAgent agent;
        if (chim) agent = mind.AddComponent<ChimLacMLAgent>();
        else
        {
            agent = mind.AddComponent<StoneGuardianMLAgent>();
            // 7 tia, 140°, 15 m, ngang ngực trùm: thấy An, trụ đá và vách.
            var ray = mind.AddComponent<RayPerceptionSensorComponent3D>(); ray.SensorName = "TiaQuet"; ray.DetectableTags = new System.Collections.Generic.List<string> { "Player", PillarTag };
            ray.RaysPerDirection = 3; ray.MaxRayDegrees = 70f; ray.RayLength = 15f; ray.SphereCastRadius = .3f; ray.StartVerticalOffset = 1.2f; ray.EndVerticalOffset = 1.2f; ray.ObservationStacks = 1; ray.RayLayerMask = (1 << 3) | (1 << 6);
        }
        agent.MaxStep = 0; Put(agent, "boss", boss); agent.enabled = training; mind.SetActive(true);
        var fsm = chim ? (MonoBehaviour)go.AddComponent<ChimLacFSM>() : go.AddComponent<StoneGuardianFSM>(); Put(fsm, chim ? "boss" : "guardian", boss);
        var brain = go.AddComponent<BossHybridBrain>(); Put(brain, "agent", agent); Put(brain, "behavior", bp); Put(brain, "fallbackTactics", fsm); Flag(brain, "training", training); Put(boss, "brain", brain); return brain;
    }

    [MenuItem("Tools/Chapter 1-2/Boss ML/1. Build training scenes")]
    public static void BuildScenes() { BuildScene(false); BuildScene(true); }

    // matches > 0: cảnh đo PPO hoặc FSM (không huấn luyện).
    public static void BuildScene(bool chim, int matches = 0, bool ml = true, string report = "", string path = null)
    {
        EnsureTag(); System.IO.Directory.CreateDirectory(Mats);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var sun = new GameObject("Den").AddComponent<Light>(); sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(55, -30, 0);
        var cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.transform.SetPositionAndRotation(new Vector3(90, 110, -60), Quaternion.Euler(50, 0, 0));
        var world = new GameObject("WorldState").AddComponent<WorldStateStore>();
        for (int i = 0; i < Columns * Rows; i++)
        {
            var root = new GameObject("San_" + (i + 1).ToString("00")).transform; root.position = new Vector3(i % Columns * 60, 0, i / Columns * 60);
            if (chim) Chim(root, world, matches, ml, report); else Guardian(root, world, matches, ml, report);
        }
        EditorSceneManager.SaveScene(scene, path ?? Path(chim));
    }

    static GameObject Block(string name, Transform parent, PrimitiveType type, Vector3 at, Vector3 size, string color, bool solid = false, string tag = null)
    {
        var g = GameObject.CreatePrimitive(type); g.name = name; if (!solid) Object.DestroyImmediate(g.GetComponent<Collider>()); else g.layer = 3; if (tag != null) g.tag = tag;
        g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = size; string p = Mats + "M_Train_" + color + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); ColorUtility.TryParseHtmlString("#" + color, out var c); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", .1f); AssetDatabase.CreateAsset(m, p); }
        g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
    }

    static EliteTrainingBot Bot(Transform root, Transform center)
    {
        var g = new GameObject("Bot_An") { layer = 6, tag = "Player" }; g.transform.SetParent(root, false); g.transform.localPosition = new Vector3(0, 0, -6);
        var c = g.AddComponent<CapsuleCollider>(); c.height = 1.8f; c.radius = .3f; c.center = Vector3.up * .9f; g.AddComponent<Rigidbody>().isKinematic = true; g.AddComponent<PlayerVitals>();
        Block("Hinh", g.transform, PrimitiveType.Capsule, Vector3.up * .9f, new Vector3(.6f, .9f, .6f), "C8A060"); var bot = g.AddComponent<EliteTrainingBot>(); Put(bot, "center", center); return bot;
    }

    static T Boss<T>(Transform root, WorldStateStore world, string id, string name, string def, Vector3 at) where T : BossBase
    {
        var g = new GameObject("Boss_" + typeof(T).Name) { layer = 7 }; g.SetActive(false); g.transform.SetParent(root, false); g.transform.localPosition = at;
        var h = g.AddComponent<EnemyHealth>(); Put(h, "definition", AssetDatabase.LoadAssetAtPath<EnemyDefinition>(def));
        var b = g.AddComponent<T>(); var so = new SerializedObject(b); so.FindProperty("worldState").objectReferenceValue = world; so.FindProperty("bossId").stringValue = id; so.FindProperty("displayName").stringValue = name; so.FindProperty("training").boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); return b;
    }

    static void Arena(Transform root, WorldStateStore world, BossBase boss, EliteTrainingBot bot, int matches, bool ml, string report)
    {
        string slot = boss is BossChimLac ? "chim" : "guardian"; Put(bot, slot, boss); var a = root.gameObject.AddComponent<EliteTrainingArena>(); Put(a, "worldState", world); Put(a, slot, boss); Put(a, "bot", bot);
        var so = new SerializedObject(a); so.FindProperty("evaluateMatches").intValue = matches; so.FindProperty("reportPath").stringValue = report; so.ApplyModifiedPropertiesWithoutUndo();
        var brain = Brain(boss, matches == 0); if (matches > 0) { Flag(brain, "useMachineLearning", ml); Flag(brain, "headless", true); } boss.gameObject.SetActive(true);
    }

    // Sáu trụ đá của đấu trường C1, tọa độ tương đối với tâm vòng trống Ø22 (dùng chung với cảnh chơi).
    public static readonly Vector3[] Pillars = { new Vector3(-8.5f, 0, -8f), new Vector3(8.5f, 0, -8f), new Vector3(-12.5f, 0, 2f), new Vector3(12.5f, 0, 2f), new Vector3(-6f, 0, 11.7f), new Vector3(6f, 0, 11.7f) };

    static void Guardian(Transform root, WorldStateStore world, int matches, bool ml, string report)
    {
        var center = new GameObject("Tam").transform; center.SetParent(root, false); Block("San", root, PrimitiveType.Cube, new Vector3(0, -.15f, 0), new Vector3(38, .3f, 27), "6E745C", true);
        foreach (float s in new[] { -1f, 1f }) { Block("Vach", root, PrimitiveType.Cube, new Vector3(s * 18.3f, 1.5f, 0), new Vector3(.6f, 3, 27), "5C5A50", true); Block("Vach", root, PrimitiveType.Cube, new Vector3(0, 1.5f, s * 13.6f), new Vector3(38, 3, .6f), "5C5A50", true); }
        foreach (var p in Pillars) Block("Tru", root, PrimitiveType.Cylinder, p + Vector3.up * 2.2f, new Vector3(1.9f, 2.2f, 1.9f), "7C8068", true, PillarTag);
        var boss = Boss<StoneGuardian>(root, world, WorldIds.GuardianBoss, "Hộ vệ Đá", "Assets/_Project/Data/Enemies/ED_HoVeDa.asset", new Vector3(0, 0, 3.5f)); var g = boss.gameObject;
        var aim = new GameObject("AimPoint").transform; aim.SetParent(g.transform, false); aim.localPosition = new Vector3(0, 1.8f, 0);
        var light = g.AddComponent<EnemyLanternReceiver>(); var lo = new SerializedObject(light); lo.FindProperty("definition").objectReferenceValue = AssetDatabase.LoadAssetAtPath<EnemyDefinition>("Assets/_Project/Data/Enemies/ED_HoVeDa.asset"); lo.FindProperty("aimPoint").objectReferenceValue = aim; lo.FindProperty("enableStun").boolValue = true; lo.FindProperty("stunDuration").floatValue = 2; lo.FindProperty("stunRecoveryImmunity").floatValue = 3; lo.ApplyModifiedPropertiesWithoutUndo();
        var c = g.AddComponent<CapsuleCollider>(); c.height = 3.2f; c.radius = .9f; c.center = Vector3.up * 1.6f; Block("Hinh", g.transform, PrimitiveType.Cube, new Vector3(0, 1.4f, 0), new Vector3(2.2f, 2.6f, 1.5f), "A07838");
        var so = new SerializedObject(boss); so.FindProperty("arenaMin").vector3Value = root.position + new Vector3(-17, 0, -12.3f); so.FindProperty("arenaMax").vector3Value = root.position + new Vector3(17, 0, 12.3f); so.ApplyModifiedPropertiesWithoutUndo();
        Arena(root, world, boss, Bot(root, center), matches, ml, report);
    }

    static void Chim(Transform root, WorldStateStore world, int matches, bool ml, string report)
    {
        var center = new GameObject("Tam").transform; center.SetParent(root, false); Block("San", root, PrimitiveType.Cylinder, new Vector3(0, -.15f, 0), new Vector3(18, .15f, 18), "6E745C"); Block("CotGio", root, PrimitiveType.Cylinder, new Vector3(0, .02f, 0), new Vector3(5, .02f, 5), "3FB8A0");
        var fl = new GameObject("SanVaCham") { layer = 3 }; fl.transform.SetParent(root, false); var fb = fl.AddComponent<BoxCollider>(); fb.center = new Vector3(0, -.2f, 0); fb.size = new Vector3(22, .4f, 22);
        var tops = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = Quaternion.Euler(0, i * 120, 0) * Vector3.forward * 7.5f; Block("Cot_" + i, root, PrimitiveType.Cylinder, p + Vector3.up * 2.1f, new Vector3(1.4f, 2.1f, 1.4f), "7C8068", true, PillarTag);
            tops[i] = new GameObject("DinhCot_" + i).transform; tops[i].SetParent(root, false); tops[i].localPosition = p + Vector3.up * 4.2f;
        }
        var boss = Boss<BossChimLac>(root, world, "c2_boss_chim_lac", "Chim Lạc", DefChim(), tops[0].localPosition + Vector3.up * .6f); var g = boss.gameObject;
        var c = g.AddComponent<CapsuleCollider>(); c.height = 2.4f; c.radius = .9f; c.center = Vector3.up * 1.2f; Block("Hinh", g.transform, PrimitiveType.Cube, new Vector3(0, .9f, 0), new Vector3(2.6f, .8f, 1.6f), "3E6C60");
        var aim = new GameObject("AimPoint").transform; aim.SetParent(g.transform, false); aim.localPosition = Vector3.up * .7f;
        var f = new GameObject("FocusHitbox") { layer = 10 }; f.transform.SetParent(g.transform, false); f.transform.localPosition = Vector3.up * .7f; f.AddComponent<SphereCollider>().radius = 1.3f; var focus = f.AddComponent<ChimLacFocusReceiver>(); Put(focus, "boss", boss); Put(focus, "aimPoint", aim);
        // Lưỡi gió chỉ có phần va chạm: cùng bán kính và thời hạn với PF_LuoiGio.
        var w = new GameObject("LuoiGio_Mau"); w.transform.SetParent(root, false); w.SetActive(false); var shot = w.AddComponent<EnemyProjectile>(); var ws = new SerializedObject(shot); ws.FindProperty("radius").floatValue = .65f; ws.FindProperty("lifetime").floatValue = 2.2f; ws.ApplyModifiedPropertiesWithoutUndo();
        var so = new SerializedObject(boss); so.FindProperty("arenaCenter").objectReferenceValue = center; so.FindProperty("floorY").floatValue = 0; so.FindProperty("focus").objectReferenceValue = focus; so.FindProperty("windCrescent").objectReferenceValue = shot; var pt = so.FindProperty("perchTops"); pt.arraySize = 3; for (int i = 0; i < 3; i++) pt.GetArrayElementAtIndex(i).objectReferenceValue = tops[i]; so.ApplyModifiedPropertiesWithoutUndo();
        Arena(root, world, boss, Bot(root, center), matches, ml, report);
    }

    // Chim Lạc 200 máu theo hồ sơ.
    public static string DefChim()
    {
        string p = AssetDatabase.FindAssets("ED_ChimLac_C2 t:EnemyDefinition").Select(AssetDatabase.GUIDToAssetPath).First(); var d = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(p);
        if (d.maxHealth != 200) { d.maxHealth = 200; EditorUtility.SetDirty(d); AssetDatabase.SaveAssetIfDirty(d); } return p;
    }

    public static string BuildPlayer(string folder)
    {
        string result = "";
        foreach (bool chim in new[] { false, true })
        {
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Path(chim) }, locationPathName = folder + (chim ? "/ChimLacElite/Train.exe" : "/StoneGuardianElite/Train.exe"), target = BuildTarget.StandaloneWindows64, options = BuildOptions.None });
            result += (chim ? "Chim " : "HoVe ") + r.summary.result + " " + r.summary.totalErrors + " loi; ";
        }
        return result;
    }
}
