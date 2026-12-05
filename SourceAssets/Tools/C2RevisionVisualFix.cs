var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var gate=UnityEngine.Object.FindAnyObjectByType<DoubleLeafGate>();
foreach(var renderer in gate.GetComponentsInChildren<Renderer>(true).Where(rr=>rr.transform.parent && rr.name.StartsWith("Gate_Leaf"))) {
 var g=renderer.transform;float height=renderer.bounds.size.y;g.localScale*=4f/height;
}
var material=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter02Approved/Revision/ChuaHien_ScannedStone.mat");material.SetFloat("_Cull",0);UnityEditor.EditorUtility.SetDirty(material);
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);UnityEditor.AssetDatabase.SaveAssets();
return "Corrected gate model unit scale; stele two-sided scan material.";
