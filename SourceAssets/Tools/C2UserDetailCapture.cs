var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var names=new[]{"bell-north","bell-east","altar-south","altar-east"};
var positions=new[]{new Vector3(33.25f,15.6f,19),new Vector3(36,15.6f,16),new Vector3(7,7.3f,-3.8f),new Vector3(10,7.3f,-6)};
var targets=new[]{new Vector3(33.25f,14.5f,16),new Vector3(33.25f,14.5f,16),new Vector3(7,6.5f,-6),new Vector3(7,6.5f,-6)};
var cameraObject=new GameObject("C2_UserGLB_DetailCamera");cameraObject.hideFlags=HideFlags.HideAndDontSave;
var cam=cameraObject.AddComponent<Camera>();cam.fieldOfView=55;cam.nearClipPlane=.03f;cam.farClipPlane=75;
var rt=new RenderTexture(1200,800,24);rt.Create();var prev=RenderTexture.active;
try{for(int i=0;i<names.Length;i++){cam.transform.position=positions[i];cam.transform.LookAt(targets[i]);UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;var t=new Texture2D(1200,800,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1200,800),0,0);t.Apply();System.IO.File.WriteAllBytes("docs/images/c2-user-glb-detail-"+names[i]+"-2026-11-11.png",t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}}
finally{RenderTexture.active=prev;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cameraObject);}
return "Four C2 detail images captured; scene dirty="+scene.isDirty;
