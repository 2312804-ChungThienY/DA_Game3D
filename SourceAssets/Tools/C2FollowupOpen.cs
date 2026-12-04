var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||scene.isDirty||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null||UnityEngine.SceneManagement.SceneManager.sceneCount!=1)throw new System.InvalidOperationException("Stop play mode and preserve dirty scene before opening C2.");
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/03_GiengTroiChimLac.unity",UnityEditor.SceneManagement.OpenSceneMode.Single);
return "Opened clean C2 for scoped repair.";
