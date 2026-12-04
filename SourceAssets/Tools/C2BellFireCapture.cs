var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Clean stopped C2 required.");
var cps=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<CheckpointAltar>(true)));
foreach(var cp in cps){var root=cp.transform.Find("VIS_C2_Checkpoint_BurningFire");foreach(var ps in root.GetComponentsInChildren<ParticleSystem>(true))ps.Simulate(.8f,false,true,true);}
var names=new[]{"start-west","start-east","mid-south","mid-north"};
var positions=new[]{new Vector3(-8,2.1f,2.7f),new Vector3(-2,2.1f,2.7f),new Vector3(38.95f,15.1f,8.7f),new Vector3(38.95f,15.1f,16.1f)};
var targets=new[]{new Vector3(-5,1.25f,5),new Vector3(-5,1.25f,5),new Vector3(38.95f,14.25f,12.4f),new Vector3(38.95f,14.25f,12.4f)};
var g=new GameObject("C2_BellFireCaptureCamera");g.hideFlags=HideFlags.HideAndDontSave;var camera=g.AddComponent<Camera>();camera.fieldOfView=50;camera.nearClipPlane=.03f;camera.farClipPlane=80;
var rt=new RenderTexture(1200,800,24);rt.Create();var prev=RenderTexture.active;
try{for(int i=0;i<names.Length;i++){camera.transform.position=positions[i];camera.transform.LookAt(targets[i]);UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;var tex=new Texture2D(1200,800,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1200,800),0,0);tex.Apply();System.IO.File.WriteAllBytes("docs/images/c2-checkpoint-fire-"+names[i]+"-2026-11-11.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}}
finally{foreach(var cp in cps){var root=cp.transform.Find("VIS_C2_Checkpoint_BurningFire");foreach(var ps in root.GetComponentsInChildren<ParticleSystem>(true))ps.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);}RenderTexture.active=prev;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(g);}
return "Four C2 checkpoint fire images captured; dirty="+scene.isDirty;
