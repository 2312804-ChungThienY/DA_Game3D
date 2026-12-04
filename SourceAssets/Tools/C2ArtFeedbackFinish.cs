var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Clean stopped C2 required.");
var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
var flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
var lotusMethod=typeof(Chapter02ArtFeedbackSetup).GetMethod("Lotus",flags);var modelMethod=typeof(Chapter02ArtFeedbackSetup).GetMethod("Model",flags);
foreach(var root in all.Where(t=>t.name=="VIS_LotusLantern_C2"||t.name=="VIS_Checkpoint_Lotus")) {
 bool held=root.name=="VIS_LotusLantern_C2";var actor=held?UnityEngine.Object.FindAnyObjectByType<LanternController>().transform:null;
 var parent=root.parent;var center=root.position;root.name+="_C1Trial";root.gameObject.SetActive(false);
 lotusMethod.Invoke(null,new object[]{parent,center,held?.22f:.3f,actor});
}
var exit=UnityEngine.Object.FindAnyObjectByType<ChapterExit>();var portal=(GameObject)new UnityEditor.SerializedObject(exit).FindProperty("portalVisual").objectReferenceValue;
var old=portal.transform.Find("VIS_ExitGate_Aligned");old.name="VIS_ExitGate_A22_Trial";old.gameObject.SetActive(false);
var stone=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter02Approved/Environment/Limestone_Pale.mat");
modelMethod.Invoke(null,new object[]{"Assets/_Project/Art/Vendor/Imported/A10 - Ultimate Modular Ruins Pack/FBX/Arch_Round_RoundColumn.fbx","VIS_ExitGate_Aligned",portal.transform,exit.transform.position+Vector3.up*.025f,new Vector3(2.8f,3,.5f),stone,0f});
var p4=all.Single(t=>t.name=="QuizPedestal_C2_P4");var closed=(GameObject)new UnityEditor.SerializedObject(p4.GetComponent<QuizPedestal>()).FindProperty("closedVisual").objectReferenceValue;
var kit=closed.transform.Find("VIS_FirstAidKit_RewardPreview");
if(kit){var foot=p4.position+new Vector3(0,.025f,.8f);modelMethod.Invoke(null,new object[]{"Assets/_Project/Art/Vendor/Imported/A10 - Ultimate Modular Ruins Pack/FBX/Floor_Standard_Half.fbx","VIS_Reward_SideTray",closed.transform,foot,new Vector3(.52f,.1f,.42f),stone,0f});kit.position=foot+Vector3.up*.10f;}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);UnityEditor.AssetDatabase.SaveAssets();
return "Final A21 lantern, symmetric A10 exit frame and separate FirstAidKit side tray saved in C2.";
