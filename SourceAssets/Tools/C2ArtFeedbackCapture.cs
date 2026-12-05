var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity")throw new System.InvalidOperationException("Stopped C2 required for Editor captures.");
var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
var lamp=all.Single(t=>t.name=="VIS_LotusLantern_C2");var leaf=all.Single(t=>t.name=="Pickup_c2_la_cam_01");
var exit=UnityEngine.Object.FindAnyObjectByType<ChapterExit>();var p4=all.Single(t=>t.name=="QuizPedestal_C2_P4");
var targets=new[]{lamp.position+Vector3.up*.03f,leaf.position,new Vector3(3.75f,20,29),exit.transform.position+Vector3.up*1.5f,p4.position+Vector3.up*.75f,new Vector3(-2.4f,.7f,-1.6f),new Vector3(-13.25f,18.8f,29)};
var offsets=new[]{new Vector3(.6f,.16f,.6f),new Vector3(-1,.55f,-1.1f),new Vector3(7,1.5f,3.5f),new Vector3(0,1.2f,5),new Vector3(2,1.6f,2.2f),new Vector3(-2,1.5f,-2),new Vector3(3,1.7f,2.5f)};
var names=new[]{"lotus","leaf","entry-closed","exit","p4-altar","ability-altar","final-altar"};
var cg=new GameObject("ArtFeedback_EvidenceCamera");cg.hideFlags=HideFlags.HideAndDontSave;var cam=cg.AddComponent<Camera>();cam.fieldOfView=52;cam.nearClipPlane=.02f;cam.farClipPlane=100;cam.clearFlags=CameraClearFlags.Skybox;
var rt=new RenderTexture(1280,900,24);rt.Create();var previous=RenderTexture.active;
try{for(int i=0;i<targets.Length;i++){cam.transform.position=targets[i]+offsets[i];cam.transform.LookAt(targets[i]);UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;var tex=new Texture2D(1280,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,900),0,0);tex.Apply();System.IO.File.WriteAllBytes("docs/images/c2-feedback-"+names[i]+"-2026-11-08.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}}
finally{RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cg);}
return "Seven Editor art feedback evidence images captured.";
