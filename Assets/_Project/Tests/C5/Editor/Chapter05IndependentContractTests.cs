using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class Chapter05IndependentContractTests
{
    const string Scene = "Assets/_Project/Scenes/06_TrucLinhMach.unity";
    static Type Runtime(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    static Component Find(GameObject root, string type) => root.GetComponentsInChildren<Component>(true).Single(c => c && c.GetType().Name == type);

    [TestCase(2)] [TestCase(5)]
    public void IndependentLoreUsesVerifiedC5ContentAndNativeInteraction(int room)
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var root = scene.GetRootGameObjects().Single(g => g.name == "Gameplay").transform.Find("P" + room + "/Lore_C5_P" + room + "_Runtime").gameObject;
            var stele = new SerializedObject(Find(root, "LoreStele"));
            var lore = new SerializedObject(stele.FindProperty("lore").objectReferenceValue);
            Assert.That(lore.FindProperty("loreId").stringValue, Is.EqualTo("c5_lore_p" + room));
            Assert.That(lore.FindProperty("verified").boolValue, Is.True);
            Assert.That(lore.FindProperty("sourceRef").stringValue, Is.Not.Empty);
            Assert.That(stele.FindProperty("reveal").objectReferenceValue.GetType().Name, Is.EqualTo("LanternRevealSurface"));
            var interaction = new SerializedObject(Find(root, "Chapter05P1Interaction"));
            Assert.That(interaction.FindProperty("lore").objectReferenceValue, Is.EqualTo(stele.targetObject));
            Assert.That(interaction.FindProperty("progress").objectReferenceValue, Is.Not.Null);
            Assert.That(root.GetComponentsInChildren<Collider>(true).Single().gameObject.layer, Is.EqualTo(8));
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void P3ContentUsesNativeAtomicRewardAndRetainsMissingArmor()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var p3 = scene.GetRootGameObjects().Single(g => g.name == "Gameplay").transform.Find("P3").gameObject;
            var progress = new SerializedObject(Find(p3, "Chapter05P3Progress"));
            foreach (var field in new[] { "worldState", "services", "saveService", "quizPanel", "player", "contentRoot", "objectiveRoot" })
                Assert.That(progress.FindProperty(field).objectReferenceValue, Is.Not.Null, field);
            Assert.That(((GameObject)progress.FindProperty("contentRoot").objectReferenceValue).activeSelf, Is.False);
            var pedestal = new SerializedObject(Find(p3, "QuizPedestal"));
            Assert.That(pedestal.FindProperty("pedestalId").stringValue, Is.EqualTo("c5_ped_p3"));
            Assert.That(pedestal.FindProperty("requiredPuzzleId").stringValue, Is.EqualTo("c5_pz_chien_luy"));
            Assert.That(pedestal.FindProperty("rewardService").objectReferenceValue.GetType().Name, Is.EqualTo("RewardService"));
            var reward = pedestal.FindProperty("rewards"); Assert.That(reward.arraySize, Is.EqualTo(1));
            Assert.That(reward.GetArrayElementAtIndex(0).FindPropertyRelative("id").stringValue, Is.EqualTo("item_thuoc_mau"));
            Assert.That(reward.GetArrayElementAtIndex(0).FindPropertyRelative("quantity").intValue, Is.EqualTo(3));
            Assert.That(new SerializedObject(Find(p3, "Chapter05WaveArena")).FindProperty("waveOne").GetArrayElementAtIndex(2).FindPropertyRelative("template").objectReferenceValue, Is.Null);
            var quiz = new SerializedObject(pedestal.FindProperty("quiz").objectReferenceValue);
            Assert.That(quiz.FindProperty("quizId").stringValue, Is.EqualTo("c5_qz_p3"));
            Assert.That(quiz.FindProperty("verified").boolValue, Is.True);
            var lore = new SerializedObject(quiz.FindProperty("relatedLore").objectReferenceValue);
            Assert.That(lore.FindProperty("loreId").stringValue, Is.EqualTo("c5_lore_p3"));
            Assert.That(lore.FindProperty("verified").boolValue, Is.True);
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void QuestFromP3UsesRealProgressAndDoesNotRequireSecretRing()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var p3 = scene.GetRootGameObjects().Single(g => g.name == "Gameplay").transform.Find("P3").gameObject;
            var tracker = new SerializedObject(Find(p3, "ChapterQuestTracker"));
            var steps = tracker.FindProperty("steps");
            string[] ids = { "c5_pz_chien_luy", "c5_relics_placed", "c5_dai_van_dap", "c5_pz_trong_bon_vanh", "c5_boss_hac_suong" };
            Assert.That(steps.arraySize, Is.EqualTo(ids.Length));
            for (int i = 0; i < ids.Length; i++)
                Assert.That(steps.GetArrayElementAtIndex(i).FindPropertyRelative("requirements").GetArrayElementAtIndex(0).FindPropertyRelative("id").stringValue, Is.EqualTo(ids[i]));
            Assert.That(tracker.FindProperty("doneText").stringValue, Is.EqualTo("Thoát lên mặt đất."));
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void P3RestoreProjectsClearAndOlderSnapshotBackToReady()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var p3 = scene.GetRootGameObjects().Single(g => g.name == "Gameplay").transform.Find("P3").gameObject;
            var arena = Find(p3, "Chapter05WaveArena");
            var so = new SerializedObject(arena); var world = so.FindProperty("worldState").objectReferenceValue;
            var type = world.GetType(); var set = Enum.Parse(Runtime("StateSet"), "Puzzles");
            Assert.That(type.GetMethod("TryAdd").Invoke(world, new[] { set, "c5_pz_chien_luy" }), Is.True);
            var restore = arena.GetType().GetMethod("RestoreProgress", BindingFlags.Instance | BindingFlags.NonPublic);
            restore.Invoke(arena, null);
            Assert.That(arena.GetType().GetProperty("State").GetValue(arena).ToString(), Is.EqualTo("Completed"));
            Assert.That(arena.GetType().GetProperty("ProgressRegistered").GetValue(arena), Is.True);
            Assert.That(arena.GetType().GetProperty("GatesLocked").GetValue(arena), Is.False);
            type.GetMethod("Restore").Invoke(world, new[] { Activator.CreateInstance(Runtime("WorldSnapshot")) });
            restore.Invoke(arena, null);
            Assert.That(arena.GetType().GetProperty("State").GetValue(arena).ToString(), Is.EqualTo("Ready"));
            Assert.That(arena.GetType().GetProperty("ProgressRegistered").GetValue(arena), Is.False);
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
}
