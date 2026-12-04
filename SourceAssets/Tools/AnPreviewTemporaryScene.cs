var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (current.path != "Assets/_Project/Scenes/00_Boot.unity" || current.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
var source = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
var player = UnityEngine.Object.Instantiate(source);
player.transform.SetPositionAndRotation(UnityEngine.Vector3.zero, UnityEngine.Quaternion.identity);
var lightGo = new UnityEngine.GameObject("Preview Light");
var light = lightGo.AddComponent<UnityEngine.Light>(); light.type = UnityEngine.LightType.Directional; light.intensity = 2f;
lightGo.transform.rotation = UnityEngine.Quaternion.Euler(35f,-35f,0f);
var view = UnityEditor.SceneView.lastActiveSceneView;
if (view != null)
{
    view.pivot = new UnityEngine.Vector3(0f,.95f,0f);
    view.rotation = UnityEngine.Quaternion.Euler(9f,150f,0f);
    view.size = 2.5f;
    view.drawGizmos = false;
    view.Repaint();
}
return $"temporary scene unsaved player={player.name} renderers={player.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true).Length}";
