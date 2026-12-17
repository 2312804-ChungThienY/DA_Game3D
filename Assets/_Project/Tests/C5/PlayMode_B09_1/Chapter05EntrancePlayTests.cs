using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class Chapter05EntrancePlayTests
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
        background=Application.runInBackground;Application.runInBackground=true;slot=Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/C5_Art_2026-12-07_B09_1/NUnitSaveSlots/"+Guid.NewGuid().ToString("N")+".json"));Directory.CreateDirectory(Path.GetDirectoryName(slot));SceneManager.sceneLoaded+=Route;
        yield return SceneManager.LoadSceneAsync("06_TrucLinhMach");SceneManager.sceneLoaded-=Route;Call(Find("Chapter05P5Progress"),"EnsureServices");yield return null;yield return null;
    }
    [UnityTearDown] public IEnumerator Teardown(){SceneManager.sceneLoaded-=Route;Application.runInBackground=background;yield return null;}
    [UnityTest] public IEnumerator P5RetryOcclusionRestoresForP4AndPreservesCollider()
    {
        var guard=Find("C5CameraVisualPresentation");var actor=Find("PlayerMotor");var cam=Camera.main;var camPos=cam.transform.position;var camRot=cam.transform.rotation;var actorPos=actor.transform.position;var actorRot=actor.transform.rotation;
        var root=GameObject.Find("Gameplay/P4/MemoryStele");var collider=root.GetComponent<BoxCollider>();var size=collider.size;var center=collider.center;var stone=root.transform.Find("VisualRoot_B02/UnmarkedMemoryStone/VisualMesh/SM_C5_P4_BlankStele_LOD0").GetComponent<Renderer>();bool initial=stone.forceRenderingOff;
        try
        {
            Call(actor,"Teleport",new Vector3(0,7.02f,105.5f),Quaternion.identity);cam.transform.SetPositionAndRotation(new Vector3(.2f,8.395f,101.5f),Quaternion.identity);Call(guard,"LateUpdate");Assert.That(stone.forceRenderingOff,Is.True);
            Call(actor,"Teleport",new Vector3(0,7.02f,102),Quaternion.identity);Call(guard,"LateUpdate");Assert.That(stone.forceRenderingOff,Is.EqualTo(initial),"P4 interaction visual must restore");Assert.That(collider.enabled&&!collider.isTrigger,Is.True);Assert.That(collider.size,Is.EqualTo(size));Assert.That(collider.center,Is.EqualTo(center));
        }
        finally{Call(actor,"Teleport",actorPos,actorRot);cam.transform.SetPositionAndRotation(camPos,camRot);Call(guard,"LateUpdate");stone.forceRenderingOff=initial;}
        yield return null;
    }
    [UnityTest] public IEnumerator PositionOnlyMarkerSuppressedAndRestoredWithoutMovingCamera()
    {
        var guard=(Behaviour)Find("C5CameraVisualPresentation");var marker=GameObject.Find("Gameplay/P5/EndingShrine_PositionOnly/Marker").GetComponent<Renderer>();var cam=Camera.main;var position=cam.transform.position;var rotation=cam.transform.rotation;
        Call(guard,"LateUpdate");Assert.That(marker.forceRenderingOff,Is.True);Assert.That(cam.transform.position,Is.EqualTo(position));Assert.That(cam.transform.rotation,Is.EqualTo(rotation));guard.enabled=false;Assert.That(marker.forceRenderingOff,Is.False);guard.enabled=true;
        yield return null;
    }
}
