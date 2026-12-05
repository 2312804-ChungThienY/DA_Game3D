using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class Chapter05P5SceneContractTests
{
    static Type Runtime(string name)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(name)).First(t=>t!=null);
    [Test]
    public void SavedP5Has120HPTwoRealMechanicsTwoMissingAndNativeReferences()
    {
        var s=EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/06_TrucLinhMach.unity");
        try
        {
            var objects=s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();var p5=objects.Single(t=>t.name=="P5");
            var boss=p5.GetComponentInChildren(Runtime("BossHacSuongVuong"),true);Assert.That(boss,Is.Not.Null);Assert.That(boss.gameObject.activeSelf,Is.False);
            var so=new SerializedObject(boss);var slots=so.FindProperty("phaseMechanics");Assert.That(slots.arraySize,Is.EqualTo(4));
            Assert.That(slots.GetArrayElementAtIndex(0).objectReferenceValue.GetType().Name,Is.EqualTo("HacSuongShieldPhase"));Assert.That(slots.GetArrayElementAtIndex(1).objectReferenceValue.GetType().Name,Is.EqualTo("HacSuongAirPhase"));
            Assert.That(slots.GetArrayElementAtIndex(2).objectReferenceValue,Is.Null);Assert.That(slots.GetArrayElementAtIndex(3).objectReferenceValue,Is.Null);
            var hp=boss.GetComponent(Runtime("EnemyHealth"));var def=new SerializedObject(hp).FindProperty("definition").objectReferenceValue;Assert.That(new SerializedObject(def).FindProperty("maxHealth").floatValue,Is.EqualTo(120));
            var progress=p5.GetComponentInChildren(Runtime("Chapter05P5Progress"),true);var ps=new SerializedObject(progress);
            foreach(string field in new[]{"worldState","saveService","p4Services","boss"})Assert.That(ps.FindProperty(field).objectReferenceValue,Is.Not.Null,field);
            Assert.That(p5.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),Is.Zero);
            Assert.That(objects.Any(t=>t.GetComponents<MonoBehaviour>().Any(m=>m&&m.GetType().Name.Contains("FixtureMechanic"))),Is.False);
            var types=p5.GetComponentsInChildren<MonoBehaviour>(true).Select(m=>m.GetType().Name).ToArray();
            Assert.That(types.Any(n=>n=="EarthTile"||n=="WaterBody"||n=="WaterShrine"),Is.False);
        }
        finally{EditorSceneManager.ClosePreviewScene(s);}
    }
    [Test]
    public void P5TriggerAndAnchorsMatchSpecWithoutAnExtraMotor()
    {
        var s=EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/06_TrucLinhMach.unity");
        try
        {
            var p5=s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Single(t=>t.name=="P5");
            var box=p5.Find("ArenaGate_C5/Volume").GetComponent<BoxCollider>();Assert.That(box.isTrigger,Is.True);Assert.That(box.size,Is.EqualTo(new Vector3(4,3,2)));Assert.That(box.transform.position,Is.EqualTo(new Vector3(0,8.5f,108)));
            Assert.That(p5.Find("PhaseAnchors/Phase2_Air").position,Is.EqualTo(new Vector3(0,15,118)));
            Assert.That(p5.Find("CP_C5_Boss/Spawn_Boss").position,Is.EqualTo(new Vector3(0,7.2f,105.5f)));
            Assert.That(p5.GetComponentInChildren<UnityEngine.AI.NavMeshAgent>(true),Is.Null);
            Assert.That(p5.GetComponentsInChildren<MonoBehaviour>(true).Any(m=>m.GetType().Name=="PlayerMotor"),Is.False);
        }
        finally{EditorSceneManager.ClosePreviewScene(s);}
    }
}
