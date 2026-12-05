var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||active.isDirty)throw new System.Exception("Stopped clean Editor required");
var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/02_HangLinhMach.unity",UnityEditor.SceneManagement.OpenSceneMode.Additive);
var cameraObject=new UnityEngine.GameObject("C1_MirrorEvidenceCamera");cameraObject.hideFlags=UnityEngine.HideFlags.HideAndDontSave;
var cam=cameraObject.AddComponent<UnityEngine.Camera>();cam.fieldOfView=62;cam.nearClipPlane=.02f;cam.farClipPlane=90;cam.clearFlags=UnityEngine.CameraClearFlags.Skybox;
var rt=new UnityEngine.RenderTexture(1280,800,24);rt.Create();var previous=UnityEngine.RenderTexture.active;
try{
 var positions=new[]{new UnityEngine.Vector3(23.3f,2.1f,208.8f),new UnityEngine.Vector3(23.3f,2.1f,208.8f)};
 var targets=new[]{new UnityEngine.Vector3(27f,1.5f,215f),new UnityEngine.Vector3(25.3f,1.35f,212.1f)};
 var names=new[]{"wide","detail"};
 for(int i=0;i<names.Length;i++){
  cam.fieldOfView=i==0?82:62;cam.transform.position=positions[i];cam.transform.LookAt(targets[i]);
  UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
  UnityEngine.RenderTexture.active=rt;var tex=new UnityEngine.Texture2D(1280,800,UnityEngine.TextureFormat.RGB24,false);tex.ReadPixels(new UnityEngine.Rect(0,0,1280,800),0,0);tex.Apply();
  System.IO.File.WriteAllBytes("docs/images/c1-mirror-grounded-lamp-"+names[i]+"-2026-11-12.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);
 }
}finally{UnityEngine.RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cameraObject);UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene,true);}
return "Captured two C1 grounded mirror lamp views; active="+active.path;
