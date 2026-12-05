var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||!scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected dirty stopped C2 scene.");
var path="SourceAssets/SceneBackups/C2Approved/BeforeUserGLB_2026-11-11/03_GiengTroiChimLac_UnsavedSnapshot.unity";
System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
if(System.IO.File.Exists(path))throw new System.InvalidOperationException("Snapshot already exists.");
var ok=UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene,path,true);
return "Saved read-only copy="+ok+"; active="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().path+"; stillDirty="+scene.isDirty+"; bytes="+new System.IO.FileInfo(path).Length;
