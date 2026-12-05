var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var cameras=UnityEngine.Object.FindObjectsByType<UnityEngine.Camera>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);
var canvases=UnityEngine.Object.FindObjectsByType<UnityEngine.Canvas>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);
return $"scene={scene.path} play={UnityEditor.EditorApplication.isPlaying} dirty={scene.isDirty} cameras={cameras.Length} canvases={canvases.Length} main={(UnityEngine.Camera.main?UnityEngine.Camera.main.name:"none")}";
