using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class Chapter05P4ContractTests
{
    static Type RuntimeType(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(name)).First(t=>t!=null);
    [TestCase(0,0)] [TestCase(4,0)] [TestCase(5,1)] [TestCase(9,1)] [TestCase(10,2)] [TestCase(14,2)] [TestCase(15,3)] [TestCase(19,3)] [TestCase(20,4)] [TestCase(100,4)]
    public void JournalCluesRespectExactThresholds(int points,int count)
    {
        string text=(string)RuntimeType("MemoryClueList").GetMethod("BuildClues").Invoke(null,new object[]{points});
        Assert.That(text.Split('\n').Count(l=>l.Length>0&&!l.StartsWith("<b>")),Is.EqualTo(count));
    }
    [Test]
    public void RelicRequirementsAreExactlyFourRestoredChapters()
    {
        var ids=(string[])RuntimeType("RelicPlacementAltar").GetField("RequiredRelics").GetValue(null);
        CollectionAssert.AreEqual(new[]{"c1_relic_restored","c2_relic_restored","c3_relic_restored","c4_relic_restored"},ids);
    }
    [Test]
    public void SceneHasAllP4ReferencesWithoutMissingScriptsOrProductionFixture()
    {
        var scene=EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/06_TrucLinhMach.unity");
        try
        {
            var objects=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
            var p4=objects.Single(t=>t.name=="P4"); var state=p4.GetComponentInChildren(RuntimeType("Chapter05AltarState"),true);
            Assert.That(state,Is.Not.Null); var so=new SerializedObject(state);
            foreach(string field in new[]{"worldState","altar","grandQuizRoot","ringControllerRoot","bossGate","memoryRingVisual","services"}) Assert.That(so.FindProperty(field).objectReferenceValue,Is.Not.Null,field);
            foreach(string field in new[]{"ringInputs","placedSymbols","beams"}) { var list=so.FindProperty(field); Assert.That(list.arraySize,Is.EqualTo(4)); for(int i=0;i<4;i++) Assert.That(list.GetArrayElementAtIndex(i).objectReferenceValue,Is.Not.Null); }
            Assert.That(((GameObject)so.FindProperty("services").objectReferenceValue).activeSelf,Is.False);
            Assert.That(objects.Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),Is.EqualTo(0));
            Assert.That(objects.Any(t=>t.GetComponent(RuntimeType("Chapter05P4Probe"))),Is.False);
            var mem=p4.GetComponentInChildren(RuntimeType("MemoryStele"),true); var ms=new SerializedObject(mem);
            Assert.That(ms.FindProperty("standRadius").floatValue,Is.EqualTo(.8f)); Assert.That(ms.FindProperty("requiredFocusTime").floatValue,Is.EqualTo(3)); Assert.That(ms.FindProperty("graceTime").floatValue,Is.EqualTo(.25f));
            Assert.That(mem.GetComponent(RuntimeType("RelicPlacementAltar")),Is.Null);
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
}
