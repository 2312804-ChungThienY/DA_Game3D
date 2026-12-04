var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/02_HangLinhMach.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Saved stopped C1 required.");
var centers=new[]{new Vector3(18,7,70),new Vector3(-14,7,145),new Vector3(25,7,215),new Vector3(0,7,290),new Vector3(1.5f,.35f,276),new Vector3(12,.55f,66)};
var offsets=new[]{new Vector3(0,-3,-10),new Vector3(0,-3,-10),new Vector3(-3,-3,-10),new Vector3(0,-3,-10),new Vector3(1.7f,1.3f,-2.4f),new Vector3(1.4f,1.2f,-2.2f)};
var names=new[]{"vuon-reu","dien-trong","hanh-lang-quang","dan-kim-quy","tui-so-cuu","la-cam"};
var go=new GameObject("C1_SonDoong_EvidenceCamera");go.hideFlags=HideFlags.HideAndDontSave;
var cam=go.AddComponent<Camera>();cam.fieldOfView=67;cam.nearClipPlane=.02f;cam.farClipPlane=110;cam.clearFlags=CameraClearFlags.Skybox;
var rt=new RenderTexture(1280,800,24);rt.Create();var previous=RenderTexture.active;
try{for(int i=0;i<names.Length;i++){cam.transform.position=centers[i]+offsets[i];cam.transform.LookAt(centers[i]);
UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
RenderTexture.active=rt;var tex=new Texture2D(1280,800,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,800),0,0);tex.Apply();
System.IO.File.WriteAllBytes("docs/images/c1-son-doong-"+names[i]+"-2026-11-11.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}}
finally{RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
return "Captured six C1 Editor camera views.";
