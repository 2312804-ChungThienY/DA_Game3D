var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var names=new[]{"bridge-west","bell","altar","floor","exit"};
var positions=new[]{new Vector3(8,20,29),new Vector3(36,15.8f,10),new Vector3(9,7.5f,-10),new Vector3(7.1f,6.5f,-4.3f),new Vector3(-7,20.3f,22)};
var targets=new[]{new Vector3(15,19.4f,29),new Vector3(33.25f,14.5f,16),new Vector3(7,6.7f,-6),new Vector3(6.2f,5.05f,-5),new Vector3(-10,19.5f,26)};
var exit=System.Linq.Enumerable.Single(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<ChapterExit>(true)));
var portal=typeof(ChapterExit).GetField("portalVisual",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(exit) as GameObject;
var prior=portal.activeSelf;
var cameraObject=new GameObject("C2_UserGLB_CaptureCamera");cameraObject.hideFlags=HideFlags.HideAndDontSave;
var cam=cameraObject.AddComponent<Camera>();cam.fieldOfView=55;cam.nearClipPlane=.03f;cam.farClipPlane=150;
var rt=new RenderTexture(1200,800,24);rt.Create();var prev=RenderTexture.active;
try{for(int i=0;i<names.Length;i++){if(i==4)portal.SetActive(true);cam.transform.position=positions[i];cam.transform.LookAt(targets[i]);UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;var t=new Texture2D(1200,800,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1200,800),0,0);t.Apply();System.IO.File.WriteAllBytes("docs/images/c2-user-glb-after-"+names[i]+"-2026-11-11.png",t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}}
finally{portal.SetActive(prior);RenderTexture.active=prev;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cameraObject);if(scene.isDirty)UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);}
return "Five C2 after images captured; scene dirty="+scene.isDirty+" portalRestored="+(portal.activeSelf==prior);
