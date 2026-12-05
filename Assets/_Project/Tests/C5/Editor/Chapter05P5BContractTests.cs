using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Chapter05P5BContractTests
{
    Scene scene;
    Transform p5;
    static Type Runtime(string name)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(name)).First(t=>t!=null);
    Component Component(string name)=>p5.GetComponentInChildren(Runtime(name),true);
    static SerializedProperty Field(UnityEngine.Object o,string name)=>new SerializedObject(o).FindProperty(name);
    [SetUp] public void Open()
    {
        scene=EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/06_TrucLinhMach.unity");
        p5=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Single(t=>t.name=="P5");
    }
    [TearDown] public void Close(){EditorSceneManager.ClosePreviewScene(scene);}
    [Test] public void DomeHasThreeMetreTriggerAndNativeLanternReferences()
    {
        var dome=Component("HacSuongLightDome");var volume=dome.GetComponent<SphereCollider>();
        Assert.That(volume.isTrigger,Is.True);Assert.That(volume.radius*volume.transform.lossyScale.x,Is.EqualTo(3));
        Assert.That(volume.transform.position,Is.EqualTo(new Vector3(0,7,109.5f)));
        Assert.That(Field(dome,"energyPerSecond").floatValue,Is.EqualTo(30));
        Assert.That(Field(dome,"lantern").objectReferenceValue.GetType().Name,Is.EqualTo("LanternController"));
        Assert.That(Field(dome,"player").objectReferenceValue.GetType().Name,Is.EqualTo("PlayerVitals"));
    }
    [Test] public void DomeSweepsCrossingsTangenciesMissesAndDisabledState()
    {
        var dome=Component("HacSuongLightDome");var volume=dome.GetComponent<SphereCollider>();
        dome.GetType().GetField("volume",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(dome,volume);dome.gameObject.SetActive(true);
        var method=dome.GetType().GetMethod("BlocksSegment");Vector3 c=volume.transform.position;
        Func<Vector3,Vector3,float,bool> blocks=(a,b,r)=>(bool)method.Invoke(dome,new object[]{c+a,c+b,r});
        Assert.That(blocks(Vector3.back*8,Vector3.forward*8,.3f),Is.True,"cross whole dome in one frame");
        Assert.That(blocks(new Vector3(-5,3.2f,0),new Vector3(5,3.2f,0),.3f),Is.True,"projectile radius included");
        Assert.That(blocks(new Vector3(-5,3.5f,0),new Vector3(5,3.5f,0),.3f),Is.False);
        Assert.That(blocks(Vector3.zero,Vector3.zero,0),Is.True,"zero-length inside");
        Assert.That(blocks(Vector3.one*8,Vector3.one*8,0),Is.False,"zero-length outside");
        dome.gameObject.SetActive(false);Assert.That(blocks(Vector3.back*8,Vector3.forward*8,.3f),Is.False);
    }
    [Test] public void WindUsesUnmodifiedColumnAndRequiresEarnedWind()
    {
        var wind=Component("WindColumn");var box=wind.GetComponent<BoxCollider>();
        Assert.That(box.isTrigger,Is.True);Assert.That(wind.transform.position,Is.EqualTo(new Vector3(4.2f,7,122.2f)));
        Assert.That(Field(wind,"requiredAbility").stringValue,Is.EqualTo("ability_wind"));
        Assert.That(Field(wind,"requiredBossTool").stringValue,Is.Empty);Assert.That(Field(wind,"columnId").stringValue,Is.Empty);
        Assert.That(Field(wind,"startsActive").boolValue,Is.True);Assert.That(Field(wind,"hoverTopY").floatValue,Is.EqualTo(15.5f));
        Assert.That(box.center.y-box.size.y/2,Is.Zero);Assert.That(box.center.y+box.size.y/2,Is.GreaterThan(10));
        var arena=Component("Chapter05P5Arena");var markers=Field(arena,"supportMarkers");
        Assert.That(markers.GetArrayElementAtIndex(0).objectReferenceValue,Is.EqualTo(Component("HacSuongLightDome").gameObject));
        Assert.That(markers.GetArrayElementAtIndex(1).objectReferenceValue,Is.EqualTo(wind.gameObject));
    }
    [Test] public void ProjectileReusesEnemyProjectileAndWarningsHaveNoColliders()
    {
        var shield=Component("HacSuongShieldPhase");var template=(Component)Field(shield,"orbTemplate").objectReferenceValue;
        Assert.That(template.GetComponent(Runtime("EnemyProjectile")),Is.Not.Null);Assert.That(template.gameObject.activeSelf,Is.False);
        Assert.That(template.GetComponents<Collider>(),Is.Empty);
        var zone=Component("HacSuongAttackZone");foreach(string field in new[]{"boxTelegraph","circleTelegraph"})
        {
            var visual=(GameObject)Field(zone,field).objectReferenceValue;
            Assert.That(visual.GetComponentsInChildren<Collider>(true),Is.Empty);Assert.That(visual.activeSelf,Is.False);
        }
    }
    [Test] public void FlyingBossAndWindCannotEscapeThroughRoofOrGates()
    {
        var geo=scene.GetRootGameObjects().Single(g=>g.name=="World_Geometry").transform.Find("P5_LoiHacSuong");
        var roof=geo.Find("Ceiling_Y19").GetComponent<MeshCollider>();var local=roof.sharedMesh.bounds;
        Assert.That(roof.transform.TransformPoint(local.min).y,Is.GreaterThanOrEqualTo(21));
        foreach(var wall in geo.GetComponentsInChildren<BoxCollider>(true).Where(c=>c.name=="BoundaryCollider_NoRenderer"))
            Assert.That(wall.transform.TransformPoint(wall.center+Vector3.up*wall.size.y/2).y,Is.GreaterThanOrEqualTo(21));
        foreach(string gate in new[]{"Gate_C5_Back/Barrier_P5_Back","Gate_C5_North/Barrier_P5_North"})
        {
            var box=p5.Find(gate).GetComponent<BoxCollider>();
            Assert.That(box.transform.TransformPoint(box.center+Vector3.up*box.size.y/2).y,Is.GreaterThanOrEqualTo(21));
        }
    }
    [Test] public void AllCombatReferencesAreScopedAndNoEarthWaterReplacementExists()
    {
        foreach(string type in new[]{"HacSuongShieldPhase","HacSuongAirPhase","HacSuongFocusTarget","HacSuongAttackZone"})
        {
            var c=Component(type);Assert.That(c.transform.IsChildOf(p5),Is.True);
            var so=new SerializedObject(c);var property=so.GetIterator();
            while(property.NextVisible(true))if(property.propertyType==SerializedPropertyType.ObjectReference&&property.name!="m_Script")
                Assert.That(property.objectReferenceValue,Is.Not.Null,type+"."+property.name);
        }
        var types=p5.GetComponentsInChildren<MonoBehaviour>(true).Where(m=>m).Select(m=>m.GetType().Name).ToArray();
        Assert.That(types.Intersect(new[]{"EarthTile","WaterBody","WaterShrine","Chapter05P5FixtureMechanic"}),Is.Empty);
    }
}
