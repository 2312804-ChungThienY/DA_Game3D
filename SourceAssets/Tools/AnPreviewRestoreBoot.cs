var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (!string.IsNullOrEmpty(scene.path) || UnityEditor.EditorApplication.isPlaying)
    throw new System.InvalidOperationException("Expected stopped unsaved preview scene");
var restored = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/00_Boot.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
return $"restored {restored.path} dirty={restored.isDirty}";
