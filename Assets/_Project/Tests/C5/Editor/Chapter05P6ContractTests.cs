using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class Chapter05P6ContractTests
{
    static Type Runtime(string n)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(n)).First(t=>t!=null);
    static object Flow()=>Activator.CreateInstance(Runtime("EscapeRunState"));
    static object Call(object o,string n,params object[] a)=>o.GetType().GetMethod(n).Invoke(o,a);
    static object Read(object o,string n)=>o.GetType().GetProperty(n).GetValue(o);
    [Test] public void BossGateStageOrderAndValidatedExitCannotBeSkipped()
    {
        var f=Flow();Assert.That(Call(f,"Start",false),Is.False);Assert.That(Call(f,"Complete",1,true),Is.False);
        Assert.That(Call(f,"Start",true),Is.True);Assert.That(Call(f,"Start",true),Is.False);
        Assert.That(Call(f,"Complete",2,true),Is.False);Assert.That(Call(f,"Complete",1,false),Is.False);
        for(int i=1;i<=4;i++){Assert.That(Call(f,"Exit",true),Is.False);Assert.That(Call(f,"Complete",i,true),Is.True);}
        Assert.That(Call(f,"Exit",false),Is.False);Assert.That(Call(f,"Exit",true),Is.True);Assert.That(Call(f,"Exit",true),Is.False);
        Call(f,"Reset",true);Assert.That(Read(f,"Remaining"),Is.EqualTo(90));Assert.That(Read(f,"Completed"),Is.EqualTo(0));
    }
    [TestCase(-1f)] [TestCase(0f)] [TestCase(float.NaN)] [TestCase(float.PositiveInfinity)]
    public void InvalidDeltaCannotAdvanceTimer(float delta)
    {var f=Flow();Call(f,"Start",true);Assert.That(Call(f,"Tick",delta,true),Is.False);Assert.That(Read(f,"Remaining"),Is.EqualTo(90));}
    [Test] public void PauseTimeoutAndResetPreserveFullAttemptContract()
    {
        var f=Flow();Call(f,"Start",true);Call(f,"Tick",89f,false);Assert.That(Read(f,"Remaining"),Is.EqualTo(90));
        Assert.That(Call(f,"Tick",89f,true),Is.False);Assert.That(Read(f,"Remaining"),Is.EqualTo(1));Assert.That(Call(f,"Tick",1f,true),Is.True);
        Assert.That(Call(f,"Complete",1,true),Is.False);Call(f,"Reset",true);Assert.That(Read(f,"Remaining"),Is.EqualTo(90));Assert.That(Call(f,"Start",true),Is.True);
        Assert.That(Runtime("SaveData").GetFields().Any(x=>x.Name.ToLowerInvariant().Contains("escape")||x.Name.ToLowerInvariant().Contains("remaining")),Is.False);
    }
    [Test] public void SavedP6HasRealWindMissingEarthWaterAndNonGameplayEarthMarker()
    {
        var scene=EditorSceneManager.OpenPreviewScene(ChapterPath);
        try
        {
            var p6=scene.GetRootGameObjects().Single(g=>g.name=="Gameplay").transform.Find("P6");
            var sequence=p6.GetComponentInChildren(Runtime("EscapeSequence"),true);var so=new SerializedObject(sequence);
            Assert.That(so.FindProperty("earthProof").objectReferenceValue,Is.Null);Assert.That(so.FindProperty("waterProof").objectReferenceValue,Is.Null);
            Assert.That(so.FindProperty("windProof").objectReferenceValue.GetType().Name,Is.EqualTo("EscapeWindProof"));
            var wind=p6.GetComponentInChildren(Runtime("WindColumn"),true);var ws=new SerializedObject(wind);
            Assert.That(ws.FindProperty("hoverTopY").floatValue,Is.EqualTo(18));Assert.That(ws.FindProperty("requiredAbility").stringValue,Is.EqualTo("ability_wind"));Assert.That(ws.FindProperty("columnId").stringValue,Is.Empty);
            Assert.That(wind.GetComponent<BoxCollider>().isTrigger,Is.True);Assert.That(p6.Find("EscapeTile_1/Static_Level1_NoEarthLogic").GetComponent<Collider>().enabled,Is.False);
            var start=p6.Find("EscapeStartTrigger/Volume").GetComponent<BoxCollider>();Vector3 spawnLocal=start.transform.InverseTransformPoint(new Vector3(0,8.1f,130.5f))-start.center;
            Assert.That(Mathf.Abs(spawnLocal.x),Is.LessThanOrEqualTo(start.size.x/2));Assert.That(Mathf.Abs(spawnLocal.y),Is.LessThanOrEqualTo(start.size.y/2));Assert.That(Mathf.Abs(spawnLocal.z),Is.LessThanOrEqualTo(start.size.z/2),"native escape respawn must be inside StartTrigger");
            var names=p6.GetComponentsInChildren<MonoBehaviour>(true).Where(x=>x).Select(x=>x.GetType().Name).ToArray();
            Assert.That(names.Intersect(new[]{"EarthTile","WaterBody","WaterShrine","Chapter05P6FixtureProof"}),Is.Empty);
            Assert.That(p6.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),Is.Zero);
        }
        finally{EditorSceneManager.ClosePreviewScene(scene);}
    }
    [Test] public void SavedEndingCardsHaveFourSixAndCompleteLoreCatalogReferences()
    {
        var scene=EditorSceneManager.OpenPreviewScene(ChapterPath);
        try
        {
            var p6=scene.GetRootGameObjects().Single(g=>g.name=="Gameplay").transform.Find("P6");var ending=p6.GetComponentInChildren(Runtime("EndingController"),true);var so=new SerializedObject(ending);
            foreach(string name in new[]{"worldState","progress","save","escape","panel","shrineRoot"})Assert.That(so.FindProperty(name).objectReferenceValue,Is.Not.Null,name);
            for(int e=1;e<=2;e++){var cards=so.FindProperty("ending"+e);Assert.That(cards.arraySize,Is.EqualTo(e==1?4:6));for(int i=0;i<cards.arraySize;i++){var card=cards.GetArrayElementAtIndex(i).objectReferenceValue;Assert.That(card,Is.Not.Null);Assert.That(new SerializedObject(card).FindProperty("body").stringValue,Is.Not.Empty);}}
            var lore=so.FindProperty("allLore");Assert.That(lore.arraySize,Is.EqualTo(AssetDatabase.FindAssets("t:LoreDefinition",new[]{"Assets/_Project/Data"}).Length));
            var spawner=p6.GetComponentInChildren(Runtime("FallingRockSpawner"),true);var rs=new SerializedObject(spawner);
            foreach(string name in new[]{"warningTemplate","rockTemplate"}){var go=(GameObject)rs.FindProperty(name).objectReferenceValue;Assert.That(go.activeSelf,Is.False);Assert.That(go.GetComponent<Collider>(),Is.Null);}
        }
        finally{EditorSceneManager.ClosePreviewScene(scene);}
    }
    const string ChapterPath="Assets/_Project/Scenes/06_TrucLinhMach.unity";
}
