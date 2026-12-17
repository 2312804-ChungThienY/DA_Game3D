using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static BuilderUtil;

// Cảnh huấn luyện PPO 96_Train_HacSuongVuong (10 sân không hình) và bản build headless.
public static class Chapter05Training
{
    public const string ScenePath = "Assets/_Project/Scenes/96_Train_HacSuongVuong.unity";

    [MenuItem("Tools/Son Doong/C5/3. Build training scene")]
    public static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        var world = new GameObject("WorldState").AddComponent<WorldStateStore>();
        for (int i = 0; i < 10; i++)
        {
            Transform root = Make("San_" + (i + 1), null, new Vector3(i % 5 * 45, 0, i / 5 * 45)), center = Make("Tam", root, Vector3.zero);
            var cols = new Object[4]; for (int c = 0; c < 4; c++) cols[c] = Make("CotGio_" + c, root, Quaternion.Euler(0, 45 + c * 90, 0) * Vector3.forward * 8f);
            var block = Make("KhoiChan", root, Vector3.zero).gameObject.AddComponent<BoxCollider>(); block.gameObject.layer = 3; block.size = new Vector3(2, 2.2f, .6f); block.enabled = false;

            var g = Make("Boss", root, new Vector3(0, 0, 4)).gameObject;
            var health = g.AddComponent<EnemyHealth>(); Set(health, "definition", AssetDatabase.LoadAssetAtPath<EnemyDefinition>("Assets/_Project/Data/Enemies/ED_HacSuongVuong.asset"));
            var boss = g.AddComponent<BossHacSuongVuong>(); Set(boss, "worldState", world); Set(boss, "arenaCenter", center); Set(boss, "bossId", WorldIds.BossHacSuong); Set(boss, "training", true);
            var f = g.AddComponent<HacSuongFocusReceiver>(); Set(f, "boss", boss); Set(f, "aimPoint", Make("Loi", g.transform, new Vector3(0, 2.9f, .5f))); Set(boss, "focus", f);
            Chapter05SceneBuilder.Brain(boss, true);

            var b = Make("Bot_An", root, new Vector3(0, 0, -6)).gameObject; b.layer = 6;
            var col = b.AddComponent<CapsuleCollider>(); col.height = 1.8f; col.radius = .3f; col.center = Vector3.up * .9f; b.AddComponent<Rigidbody>().isKinematic = true; b.AddComponent<PlayerVitals>();
            var bot = b.AddComponent<HacSuongTrainingBot>(); Set(bot, "boss", boss); Set(bot, "focus", f); Set(bot, "center", center); Set(bot, "columns", cols); Set(bot, "block", block);
            var a = root.gameObject.AddComponent<HacSuongTrainingArena>(); Set(a, "boss", boss); Set(a, "bot", bot);
        }
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    static Transform Make(string name, Transform parent, Vector3 at) { var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = at; return t; }

    public static string BuildPlayer(string folder)
    {
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = folder + "/Train.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.None });
        return r.summary.result + " " + r.summary.totalErrors;
    }
}
