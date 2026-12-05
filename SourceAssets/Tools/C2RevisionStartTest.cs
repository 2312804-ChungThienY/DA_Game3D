var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected clean stopped C2.");
UnityEditor.SessionState.SetBool("SonDoong.C2UserRevisionProbe",true);
UnityEditor.EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();UnityEditor.EditorApplication.isPaused=false;UnityEditor.EditorApplication.EnterPlaymode();
return "Armed scoped Play Mode regression with personal-save preservation.";
