var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/02_HangLinhMach.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Saved stopped C1 required.");
var targets=new[]{new Vector3(-.35f,1.12f,-4.75f),new Vector3(0,1.08f,2),new Vector3(12,.35f,66),new Vector3(-5.5f,.28f,5.94f)};
var offsets=new[]{new Vector3(-1.10f,.48f,-1.15f),new Vector3(1.15f,.72f,-1.70f),new Vector3(1.35f,.85f,-1.60f),new Vector3(1.20f,.80f,-1.50f)};
var names=new[]{"den-tay-an","den-tren-be","la-cam","linh-chi"};
var go=new GameObject("C1_C2_VisualEvidenceCamera");go.hideFlags=HideFlags.HideAndDontSave;
var cam=go.AddComponent<Camera>();cam.fieldOfView=48;cam.nearClipPlane=.02f;cam.farClipPlane=80;cam.clearFlags=CameraClearFlags.Skybox;
var rt=new RenderTexture(1280,800,24);rt.Create();var previous=RenderTexture.active;
try{for(int i=0;i<names.Length;i++){cam.transform.position=targets[i]+offsets[i];cam.transform.LookAt(targets[i]);
UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
RenderTexture.active=rt;var tex=new Texture2D(1280,800,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,800),0,0);tex.Apply();
System.IO.File.WriteAllBytes("docs/images/c1-c2-match-"+names[i]+"-2026-11-11.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}}
finally{RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
return "Captured four C1 C2 visual match views; scene dirty="+scene.isDirty;
