var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
return scene.path + "|dirty=" + scene.isDirty + "|play=" + UnityEditor.EditorApplication.isPlaying + "|prefabStage=" + (UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null);
