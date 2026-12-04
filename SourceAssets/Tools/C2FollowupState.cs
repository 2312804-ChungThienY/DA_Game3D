var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
return "scene="+scene.path+" dirty="+scene.isDirty+" count="+UnityEngine.SceneManagement.SceneManager.sceneCount+" playing="+UnityEditor.EditorApplication.isPlaying+" stage="+(UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null);
