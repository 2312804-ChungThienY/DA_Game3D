using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Chapter05EntranceOcclusionTests
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    Scene scene;Component guard;Camera view;Transform player;BoxCollider boundary;Renderer surface;
    void Set(string name,object value)=>guard.GetType().GetField(name,Flags).SetValue(guard,value);
    [SetUp] public void Setup()
    {
        scene=EditorSceneManager.NewPreviewScene();
        Func<string,GameObject> make=n=>{var go=new GameObject(n);SceneManager.MoveGameObjectToScene(go,scene);return go;};
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("C5CameraVisualPresentation")).First(t=>t!=null);guard=make("GuardFixture").AddComponent(type);view=make("FixtureView").AddComponent<Camera>();player=make("FixturePlayer").transform;
        var stone=make("FixtureStele");stone.transform.position=new Vector3(0,8.3f,103.5f);boundary=stone.AddComponent<BoxCollider>();boundary.size=new Vector3(1.3f,1.5f,.18f);surface=stone.AddComponent<MeshRenderer>();
        Set("view",view);Set("player",player);Set("memoryBoundary",boundary);Set("memorySurface",surface);player.position=new Vector3(0,7.02f,105.5f);view.transform.position=new Vector3(.2f,8.395f,101.5f);Physics.SyncTransforms();
    }
    bool Blocked()=>(bool)guard.GetType().GetMethod("MemoryBlocksP5View",Flags).Invoke(guard,null);
    [TearDown] public void Cleanup(){EditorSceneManager.ClosePreviewScene(scene);}
    [Test] public void P5RetryLineCrossesExistingStele(){Assert.That(Blocked(),Is.True);}
    [Test] public void CameraNorthOfSteleDoesNotSuppress(){view.transform.position=new Vector3(0,8.4f,109.5f);Assert.That(Blocked(),Is.False);}
    [Test] public void OffAxisViewKeepsMemoryStone(){view.transform.position=new Vector3(4,8.4f,101.5f);Assert.That(Blocked(),Is.False);}
    [Test] public void P4InteractionSideKeepsMemoryStone(){player.position=new Vector3(0,7.02f,103);Assert.That(Blocked(),Is.False);}
    [Test] public void DisabledBoundaryCannotHideMemoryStone(){boundary.enabled=false;Assert.That(Blocked(),Is.False);}
    [Test] public void DisableRestoresBothOriginalRendererFlags()
    {
        var markerObject=new GameObject("FixtureMarker");SceneManager.MoveGameObjectToScene(markerObject,scene);var marker=markerObject.AddComponent<MeshRenderer>();
        Set("stagingMarker",marker);Set("stagingDefault",false);Set("stagingApplied",true);Set("memoryDefault",true);Set("memoryApplied",true);marker.forceRenderingOff=surface.forceRenderingOff=true;
        // Preview-scene EditMode does not run MonoBehaviour disable callbacks automatically.
        // Invoke this lifecycle method explicitly; the separate PlayMode case tests the real callback.
        guard.GetType().GetMethod("OnDisable",Flags).Invoke(guard,null);
        Assert.That(marker.forceRenderingOff,Is.False);Assert.That(surface.forceRenderingOff,Is.True);Assert.That(boundary.enabled&&!boundary.isTrigger,Is.True);
    }
}
