var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var lore=UnityEngine.Object.FindObjectsByType<LoreStele>(UnityEngine.FindObjectsInactive.Include).Single(t=>t.name=="Lore_C2_P1");
var altar=UnityEngine.Object.FindAnyObjectByType<RelicAltar>();
var targets=new[]{lore.transform.position+Vector3.up*1.15f,lore.transform.position+Vector3.up*1.15f,new Vector3(3.75f,20,29),altar.transform.position+Vector3.up*.9f};
var offsets=new[]{-lore.transform.forward*3+lore.transform.right+Vector3.up*.5f,-lore.transform.forward*4+Vector3.up*.5f,new Vector3(7,1.5f,3.5f),new Vector3(4,2.2f,4)};
var names=new[]{"stele-front","stele-back","gate-closed","altar"};
var cg=new GameObject("Revision_EvidenceCamera");var cam=cg.AddComponent<Camera>();cam.fieldOfView=52;cam.nearClipPlane=.03f;cam.farClipPlane=100;cam.clearFlags=CameraClearFlags.Skybox;
var lods=UnityEngine.Object.FindObjectsByType<LODGroup>(UnityEngine.FindObjectsInactive.Include).Where(g=>g.name=="VIS_ChuaHienStele").ToArray();foreach(var l in lods)l.ForceLOD(0);
var rt=new RenderTexture(1280,900,24);rt.Create();var previous=RenderTexture.active;
try {
 for(int i=0;i<targets.Length;i++){
 cam.transform.position=targets[i]+offsets[i];cam.transform.LookAt(targets[i]);
 UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});RenderTexture.active=rt;
 var tex=new Texture2D(1280,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,900),0,0);tex.Apply();System.IO.File.WriteAllBytes("docs/images/c2-revision-"+names[i]+"-2026-11-08.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);
 }
}finally{foreach(var l in lods)l.ForceLOD(-1);RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cg);}
return "Four Editor camera evidence images captured; no scene save.";
