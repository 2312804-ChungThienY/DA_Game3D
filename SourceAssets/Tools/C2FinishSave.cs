var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2 scene.");
if(!scene.isDirty)return "C2 already clean.";
var tree=UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None).FirstOrDefault(t=>t.name=="Skylight_Tree"&&UnityEngine.Vector3.Distance(t.position,new UnityEngine.Vector3(-17,18,30.25f))<.1f);
if(!tree)throw new System.InvalidOperationException("Expected saved tree position missing; inspect scene before saving.");
var ok=UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
return "C2 saved="+ok+" dirty="+scene.isDirty;
