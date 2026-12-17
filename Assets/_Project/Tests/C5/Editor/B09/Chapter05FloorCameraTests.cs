#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class Chapter05FloorCameraTests
{
    [TestCase(4.633f,5.87f,122.966f,true)]
    [TestCase(4.633f,8.5f,122.966f,false)]
    [TestCase(0f,5.87f,118f,false)]
    [TestCase(4.633f,3f,122.966f,false)]
    [TestCase(20f,5.87f,118f,false)]
    public void FloorGuardUsesSolidSurfaceAndPreservesOpenPool(float x,float y,float z,bool expected)
    {
        var scene=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();GameObject owner=null;
        try
        {
            owner=new GameObject("B09_ReadOnlyFloorProbe");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(owner,scene);
            // B03 is an exact topology copy of the native procedural collider mesh.
            // Use an isolated preview collider: TestRunner intentionally closes the user's scene.
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Project/Art/Chapter05/Environment_B03/DerivedMeshes/SM_C5_P5_Floor_P5_Annulus_R12_PoolR4_Surface_B03.asset");Assert.That(mesh,Is.Not.Null);
            owner.transform.position=new Vector3(0,7,118);var boundary=owner.AddComponent<MeshCollider>();boundary.sharedMesh=mesh;var surface=owner.AddComponent<MeshRenderer>();var before=EditorJsonUtility.ToJson(boundary);
            var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("C5CameraVisualPresentation")).First(t=>t!=null);var c=owner.AddComponent(type);var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            type.GetField("floorBoundary",flags).SetValue(c,boundary);type.GetField("floorSurface",flags).SetValue(c,surface);
            Physics.SyncTransforms();var actual=(bool)type.GetMethod("ContainsFloorSurface",flags).Invoke(c,new object[]{new Vector3(x,y,z)});Assert.That(actual,Is.EqualTo(expected));Assert.That(EditorJsonUtility.ToJson(boundary),Is.EqualTo(before));
        }
        finally{if(owner)UnityEngine.Object.DestroyImmediate(owner);UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);}
    }
}
#endif
