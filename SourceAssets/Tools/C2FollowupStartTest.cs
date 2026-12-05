var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new System.InvalidOperationException("Clean stopped C2 required.");
UnityEditor.SessionState.SetBool("SonDoong.C2FollowupProbe",true);
UnityEditor.EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();UnityEditor.EditorApplication.isPaused=false;UnityEditor.EditorApplication.EnterPlaymode();
return "Armed C2 follow-up Play Mode probe with save preservation.";
