var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var names=new[]{"west-east","east-west","overhead"};
var positions=new[]{new Vector3(8,20.0f,29),new Vector3(20,20.0f,29),new Vector3(13,25,35)};
var targets=new[]{new Vector3(15,19.4f,29),new Vector3(13,19.4f,29),new Vector3(13,18.6f,29)};
var cameraObject=new GameObject("C2_BridgeWestReadOnlyCamera");cameraObject.hideFlags=HideFlags.HideAndDontSave;
var cam=cameraObject.AddComponent<Camera>();cam.fieldOfView=60;cam.nearClipPlane=.03f;cam.farClipPlane=100;
var rt=new RenderTexture(1200,800,24);rt.Create();var prev=RenderTexture.active;
try{for(int i=0;i<names.Length;i++){cam.transform.position=positions[i];cam.transform.LookAt(targets[i]);UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;var t=new Texture2D(1200,800,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1200,800),0,0);t.Apply();System.IO.File.WriteAllBytes("docs/images/c2-square-gate-before-"+names[i]+"-2026-11-11.png",t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}}
finally{RenderTexture.active=prev;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cameraObject);}
return "Three read-only C2 west-bridge images captured; scene dirty="+scene.isDirty;
