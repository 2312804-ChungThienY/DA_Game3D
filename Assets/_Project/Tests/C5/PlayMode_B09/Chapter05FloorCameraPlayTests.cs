using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class Chapter05FloorCameraPlayTests
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    string slot;bool background;
    static Type T(string n)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(n)).First(t=>t!=null);
    static Component Find(string n)=>UnityEngine.Object.FindObjectsByType(T(n),FindObjectsInactive.Include).Cast<Component>().Single();
    static object Call(object c,string n,params object[] args)=>c.GetType().GetMethod(n,Flags).Invoke(c,args);
    void Route(Scene scene,LoadSceneMode mode)
    {
        if(scene.name!="06_TrucLinhMach")return;
        Assert.That((bool)Call(Find("Chapter05AltarState"),"ConfigureEditorSaveSlot",Path.GetFileName(slot)),Is.True);
        var save=Find("SaveService");save.GetType().GetField("editorTestSavePath",Flags).SetValue(save,slot);T("SaveService").GetField("editorContinueTestPath",Flags).SetValue(null,slot);
    }
    [UnitySetUp] public IEnumerator Setup()
    {
        background=Application.runInBackground;Application.runInBackground=true;slot=Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/C5_Art_2026-12-07_B09/NUnitSaveSlots/"+Guid.NewGuid().ToString("N")+".json"));Directory.CreateDirectory(Path.GetDirectoryName(slot));SceneManager.sceneLoaded+=Route;
        yield return SceneManager.LoadSceneAsync("06_TrucLinhMach");SceneManager.sceneLoaded-=Route;Call(Find("Chapter05P5Progress"),"EnsureServices");yield return null;yield return null;
    }
    [UnityTearDown] public IEnumerator Teardown(){SceneManager.sceneLoaded-=Route;Application.runInBackground=background;yield return null;}
    [UnityTest] public IEnumerator StaticFloorSuppressionSurvivesCameraEndAndRestoresWhenOutside()
    {
        var guard=Find("C5CameraVisualPresentation");var camera=Camera.main;var position=camera.transform.position;var rotation=camera.transform.rotation;var surface=GameObject.Find("World_Geometry/P5_LoiHacSuong/Floor_P5_Annulus_R12_PoolR4/VisualRoot_Surface_B03").GetComponent<Renderer>();bool initial=surface.forceRenderingOff;
        try
        {
            camera.transform.SetPositionAndRotation(new Vector3(4.633f,5.87f,122.966f),Quaternion.identity);Call(guard,"LateUpdate");Assert.That(surface.forceRenderingOff,Is.True);
            Call(guard,"EndCamera",default(UnityEngine.Rendering.ScriptableRenderContext),camera);Assert.That(surface.forceRenderingOff,Is.True,"Static renderer must retain state for GPU batch synchronization");
            camera.transform.position=new Vector3(0,9,110);Call(guard,"LateUpdate");Assert.That(surface.forceRenderingOff,Is.EqualTo(initial));
        }
        finally{camera.transform.SetPositionAndRotation(position,rotation);Call(guard,"LateUpdate");surface.forceRenderingOff=initial;}
        yield return null;
    }
    [UnityTest] public IEnumerator DisablingC5GuardRestoresFloorWithoutChangingCollider()
    {
        var guard=(Behaviour)Find("C5CameraVisualPresentation");var camera=Camera.main;var position=camera.transform.position;var rotation=camera.transform.rotation;var floor=GameObject.Find("World_Geometry/P5_LoiHacSuong/Floor_P5_Annulus_R12_PoolR4");var collider=floor.GetComponent<MeshCollider>();var mesh=collider.sharedMesh;var surface=floor.transform.Find("VisualRoot_Surface_B03").GetComponent<Renderer>();bool initial=surface.forceRenderingOff;
        try
        {
            camera.transform.SetPositionAndRotation(new Vector3(4.633f,5.87f,122.966f),Quaternion.identity);Call(guard,"LateUpdate");Assert.That(surface.forceRenderingOff,Is.True);guard.enabled=false;Assert.That(surface.forceRenderingOff,Is.EqualTo(initial));Assert.That(collider.enabled&&!collider.isTrigger,Is.True);Assert.That(collider.sharedMesh,Is.SameAs(mesh));
        }
        finally{camera.transform.SetPositionAndRotation(position,rotation);guard.enabled=true;surface.forceRenderingOff=initial;}
        yield return null;
    }
}
