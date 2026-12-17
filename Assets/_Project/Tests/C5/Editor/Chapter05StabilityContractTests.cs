using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class Chapter05StabilityContractTests
{
    const string Scene = "Assets/_Project/Scenes/06_TrucLinhMach.unity";
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static Component Find(GameObject[] roots, string type) => roots.SelectMany(g => g.GetComponentsInChildren<Component>(true)).Single(c => c && c.GetType().Name == type);
    static void Call(object o, string method) => o.GetType().GetMethod(method, Private).Invoke(o, null);
    static void Set(object o, string field, object value) => o.GetType().GetField(field, Private).SetValue(o, value);

    [Test]
    public void P1MissedRestoreCancelsPendingRewardSaveOnReenable()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var roots = scene.GetRootGameObjects(); var p1 = Find(roots, "Chapter05P1Progress"); var world = Find(roots, "WorldStateStore");
            var snapshot = world.GetType().GetMethod("Export").Invoke(world, null);
            Set(p1, "<PendingSave>k__BackingField", true); Set(p1, "saveRequested", true);
            Call(p1, "OnDisable"); world.GetType().GetMethod("Restore").Invoke(world, new[] { snapshot }); Call(p1, "OnEnable");
            Assert.That(p1.GetType().GetProperty("PendingSave").GetValue(p1), Is.False);
            Assert.That(p1.GetType().GetField("saveRequested", Private).GetValue(p1), Is.False);
            Call(p1, "OnDisable");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void ArenaMissedRestoreReleasesOldEngagementAndBackGate()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var roots = scene.GetRootGameObjects(); var arena = Find(roots, "Chapter05P5Arena"); var world = Find(roots, "WorldStateStore");
            Set(arena, "<IsEngaged>k__BackingField", true);
            var gate = (GameObject)new SerializedObject(arena).FindProperty("gateBehind").objectReferenceValue; gate.SetActive(true);
            var snapshot = world.GetType().GetMethod("Export").Invoke(world, null);
            world.GetType().GetMethod("Restore").Invoke(world, new[] { snapshot }); Call(arena, "OnEnable");
            Assert.That(arena.GetType().GetProperty("IsEngaged").GetValue(arena), Is.False);
            Assert.That(gate.activeSelf, Is.False); Call(arena, "OnDisable");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void BossResetClearsPartialFocusBeforeAnyNewLateUpdate()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var roots = scene.GetRootGameObjects(); var boss = Find(roots, "BossHacSuongVuong"); var focus = Find(roots, "HacSuongFocusTarget");
            Set(focus, "progress", 1.9f); Set(focus, "lastFocus", Time.time);
            Call(boss, "OnReset");
            Assert.That(focus.GetType().GetProperty("Progress").GetValue(focus), Is.EqualTo(0f));
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void BossDisablePublishesDormantFlowBeforeReenable()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Scene);
        try
        {
            var boss = Find(scene.GetRootGameObjects(), "BossHacSuongVuong");
            var flow = boss.GetType().GetProperty("Flow").GetValue(boss);
            flow.GetType().GetMethod("Activate").Invoke(flow, null);
            Assert.That(flow.GetType().GetProperty("State").GetValue(flow).ToString(), Is.EqualTo("Active"));
            Call(boss, "OnDisable");
            Assert.That(flow.GetType().GetProperty("State").GetValue(flow).ToString(), Is.EqualTo("Dormant"));
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
}
