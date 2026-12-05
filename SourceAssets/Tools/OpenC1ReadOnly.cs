var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.sceneCount!=1||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new System.InvalidOperationException("Expected clean stopped single C2 scene.");
var target=UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/02_HangLinhMach.unity",UnityEditor.SceneManagement.OpenSceneMode.Single);
return "Opened "+target.path+" dirty="+target.isDirty+" roots="+target.rootCount;
