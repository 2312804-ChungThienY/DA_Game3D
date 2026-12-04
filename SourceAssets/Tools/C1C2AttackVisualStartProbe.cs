var s=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||s.isDirty||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new System.Exception("Clean stopped editor required");
UnityEditor.SessionState.SetBool("SonDoong.C1C2AttackVisualProbe",true);
return "probe armed scene="+s.path;
