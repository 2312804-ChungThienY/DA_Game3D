var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity")throw new System.InvalidOperationException("Expected stopped C2 scene.");
foreach(var cp in UnityEngine.Object.FindObjectsByType<CheckpointAltar>(UnityEngine.FindObjectsInactive.Include)) {
 var so=new UnityEditor.SerializedObject(cp);so.FindProperty("craftingPanel").objectReferenceValue=null;so.ApplyModifiedPropertiesWithoutUndo();
}
foreach(var t in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TMPro.TMP_Text>(true))) {
 t.text=t.text.Replace("Bình máu","Túi sơ cứu").Replace("bình máu","túi sơ cứu").Replace("Thuốc máu","Túi sơ cứu").Replace("thuốc máu","túi sơ cứu");
 if(t.text.Contains("Chế từ 1 Lá cẩm và 1 Linh chi tại lửa trại"))t.text=t.text.Replace("tại lửa trại","trong túi I");
}
var altar=UnityEngine.Object.FindAnyObjectByType<RelicAltar>();
var root=new GameObject("VIS_FirstAidKit_Sample");root.transform.SetParent(altar.transform,false);root.transform.localPosition=new Vector3(.95f,.08f,.15f);
var source=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Vendor/Imported/A16 - Survival Pack/FBX/FirstAidKit.fbx");var kit=(GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(source);kit.transform.SetParent(root.transform,false);
var renderers=kit.GetComponentsInChildren<Renderer>(true);var bounds=renderers[0].bounds;foreach(var rr in renderers.Skip(1))bounds.Encapsulate(rr.bounds);
kit.transform.localScale*=.32f/bounds.size.y;
bounds=renderers[0].bounds;foreach(var rr in renderers.Skip(1))bounds.Encapsulate(rr.bounds);kit.transform.position+=root.transform.position-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
foreach(var tr in kit.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=2;
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);UnityEditor.AssetDatabase.SaveAssets();
return "C2 checkpoints save only; inventory crafting remains unsaved until an explicit checkpoint. FirstAidKit decorative sample added beside final altar (not a pickup).";
