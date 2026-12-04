var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (current.path != "Assets/_Project/Scenes/00_Boot.unity" || current.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/02_HangLinhMach.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
var player = UnityEngine.Object.FindFirstObjectByType<PlayerMotor>(UnityEngine.FindObjectsInactive.Include);
if (!player) throw new System.InvalidOperationException("C1 player missing");
var view = UnityEditor.SceneView.lastActiveSceneView;
if (view != null)
{
    view.pivot = player.transform.position + new UnityEngine.Vector3(0f, 1.1f, 0f);
    view.rotation = UnityEngine.Quaternion.Euler(8f, 170f, 0f);
    view.size = 2.6f;
    view.Repaint();
}
return $"opened {scene.path} dirty={scene.isDirty} player={player.name} pos={player.transform.position} avatarHuman={player.GetComponent<UnityEngine.Animator>()?.avatar?.isHuman}";
