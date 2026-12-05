using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class Chapter05CheckpointContractTests
{
    [TestCase("c5_cp_start")]
    [TestCase("c5_cp_bridge")]
    [TestCase("c5_cp_altar")]
    [TestCase("c5_cp_boss")]
    [TestCase("c5_cp_escape")]
    public void EverySpecifiedCheckpointBelongsToC5(string id)
    {
        var type = AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("WorldIds")).First(t=>t!=null);
        Assert.That(type.GetMethod("SceneOfCheckpoint").Invoke(null,new object[]{id}),Is.EqualTo("06_TrucLinhMach"));
    }

    [Test]
    public void SceneRegistersExactlyFiveUniqueCheckpointsWithOneSaveService()
    {
        var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/06_TrucLinhMach.unity");
        try
        {
            var components=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).Where(c=>c).ToArray();
            Assert.That(components.Count(c=>c.GetType().Name=="SaveService"),Is.EqualTo(1));
            var checkpointType=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("ICheckpoint")).First(t=>t!=null);
            var checkpoints=components.Where(c=>checkpointType.IsInstanceOfType(c)).ToArray();
            var ids=checkpoints.Select(c=>(string)checkpointType.GetProperty("CheckpointId").GetValue(c)).ToArray();
            CollectionAssert.AreEquivalent(new[]{"c5_cp_start","c5_cp_bridge","c5_cp_altar","c5_cp_boss","c5_cp_escape"},ids);
            foreach(var checkpoint in checkpoints)Assert.That(checkpointType.GetProperty("SpawnPoint").GetValue(checkpoint),Is.Not.Null);
            Assert.That(components.Any(c=>c.GetType().Name.Contains("Probe")||c.GetType().Name.Contains("Fixture")),Is.False);
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void BridgeUsesTriggerAtRealExitWithoutAProgressGrant()
    {
        var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/06_TrucLinhMach.unity");
        try
        {
            var checkpoint=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).Single(c=>c&&c.GetType().Name=="Chapter05BridgeCheckpoint");
            var serialized=new SerializedObject(checkpoint);
            var spawn=(Transform)serialized.FindProperty("spawnPoint").objectReferenceValue;
            Assert.That(Vector3.Distance(spawn.position,new Vector3(0,7.2f,68.8f)),Is.LessThan(.001f));
            Assert.That(checkpoint.GetComponent<BoxCollider>().isTrigger,Is.True);
            Assert.That(checkpoint.GetComponent<BoxCollider>().size,Is.EqualTo(new Vector3(4,3,3)));
            Assert.That(serialized.FindProperty("saveService").objectReferenceValue,Is.Not.Null);
            Assert.That(serialized.FindProperty("progress").objectReferenceValue,Is.Not.Null);
            Assert.That(checkpoint.GetComponents<MonoBehaviour>().Length,Is.EqualTo(1));
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
}
