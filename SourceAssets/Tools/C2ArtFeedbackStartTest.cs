var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Clean stopped C2 required.");
UnityEditor.SessionState.SetBool("SonDoong.C2ArtFeedbackProbe",true);
UnityEditor.EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();UnityEditor.EditorApplication.isPaused=false;UnityEditor.EditorApplication.EnterPlaymode();
return "Armed scoped lantern/leaf/altar/exit/hinge/arena regression.";
