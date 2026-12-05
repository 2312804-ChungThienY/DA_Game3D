// Editor pose evidence only. The Play Mode report separately checks the actual arena trigger.
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||scene.isDirty||scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity")throw new System.InvalidOperationException("Clean stopped C2 required.");
var gate=UnityEngine.Object.FindAnyObjectByType<DoubleLeafGate>();var serialized=new UnityEditor.SerializedObject(gate);
var left=(Transform)serialized.FindProperty("leftLeaf").objectReferenceValue;var right=(Transform)serialized.FindProperty("rightLeaf").objectReferenceValue;
var lr=left.localRotation;var rr=right.localRotation;
var cg=new GameObject("C2_GatePoseEvidenceCamera");cg.hideFlags=HideFlags.HideAndDontSave;var cam=cg.AddComponent<Camera>();cam.fieldOfView=52;cam.nearClipPlane=.03f;cam.farClipPlane=100;cam.clearFlags=CameraClearFlags.Skybox;
cam.transform.position=new Vector3(10.75f,21.5f,32.5f);cam.transform.LookAt(new Vector3(3.75f,20,29));
var rt=new RenderTexture(1280,900,24);rt.Create();var previous=RenderTexture.active;
try
{
    left.localRotation=lr*Quaternion.Euler(0,-95,0);right.localRotation=rr*Quaternion.Euler(0,95,0);
    UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
    RenderTexture.active=rt;var tex=new Texture2D(1280,900,TextureFormat.RGB24,false);
    try{tex.ReadPixels(new Rect(0,0,1280,900),0,0);tex.Apply();System.IO.File.WriteAllBytes("docs/images/c2-feedback-entry-open-editor-pose-2026-11-09.png",tex.EncodeToPNG());}
    finally{UnityEngine.Object.DestroyImmediate(tex);}
}
finally{left.localRotation=lr;right.localRotation=rr;RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(cg);}
return "Editor open-door pose captured; original leaf rotations restored; scene dirty="+scene.isDirty;
