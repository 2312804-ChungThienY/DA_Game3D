var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.isDirty||UnityEditor.EditorApplication.isPlaying||scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity")throw new System.InvalidOperationException("Clean stopped C2 only.");
var cameraObject=new GameObject("C2_ExitEvidenceCamera");cameraObject.hideFlags=HideFlags.HideAndDontSave;
var cam=cameraObject.AddComponent<Camera>();cam.fieldOfView=55;cam.nearClipPlane=.03f;cam.farClipPlane=100;
cam.transform.position=new Vector3(-13.5f,20.7f,29.5f);cam.transform.LookAt(new Vector3(-10,19.5f,26));
var rt=new RenderTexture(1280,900,24);rt.Create();var prev=RenderTexture.active;
try{UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;var t=new Texture2D(1280,900,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1280,900),0,0);t.Apply();System.IO.File.WriteAllBytes("docs/images/c2-followup-final-exit-2026-11-10.png",t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}
finally{RenderTexture.active=prev;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cameraObject);}
return "Final exit sightline screenshot captured from altar approach.";
