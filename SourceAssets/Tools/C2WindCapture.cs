var wind=UnityEngine.Object.FindObjectsByType<WindColumn>(UnityEngine.FindObjectsInactive.Include).Single(w=>w.name=="WindColumn_P1_Tut");
var so=new UnityEditor.SerializedObject(wind);var visual=(GameObject)so.FindProperty("visual").objectReferenceValue;var fx=visual.transform.Find("VIS_Vefects_JadeUpdraft");
if(!fx)throw new System.InvalidOperationException("Approved wind is not installed.");
var cameraObject=new GameObject("Wind_Evidence_Camera");cameraObject.hideFlags=HideFlags.HideAndDontSave;var cam=cameraObject.AddComponent<Camera>();cam.fieldOfView=58;cam.nearClipPlane=.03f;cam.farClipPlane=120;cam.clearFlags=CameraClearFlags.Skybox;
cam.transform.position=wind.transform.position+new Vector3(-5,3.8f,4.5f);cam.transform.LookAt(wind.transform.position+Vector3.up*3.4f);
var rt=new RenderTexture(1280,900,24);rt.Create();var previous=RenderTexture.active;
try {
 for(int frame=0;frame<2;frame++) {
  foreach(var root in fx.GetComponentsInChildren<ParticleSystem>(true).Where(p=>p.transform.parent==fx))root.Simulate(3.2f+frame*.7f,true,true,false);
  UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;
  var tex=new Texture2D(1280,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,900),0,0);tex.Apply();System.IO.File.WriteAllBytes("docs/images/c2-wind-vefects-"+frame+"-2026-11-08.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);
 }
}finally{RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cameraObject);foreach(var ps in fx.GetComponentsInChildren<ParticleSystem>(true))ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
return "Two Editor camera captures at different particle simulation times; not a Play Mode assertion.";
