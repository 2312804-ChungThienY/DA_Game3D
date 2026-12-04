var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.path != "Assets/_Project/Scenes/00_Boot.unity" || scene.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var c2 = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/03_GiengTroiChimLac.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
var player = UnityEngine.Object.FindFirstObjectByType<PlayerMotor>(UnityEngine.FindObjectsInactive.Include);
if (!player) throw new System.InvalidOperationException("C2 player missing");
var grip = player.GetComponent<PlayerMeleeVisual>()?.KnifeGrip;
return $"opened {c2.path} dirty={c2.isDirty} player={player.name} avatarHuman={player.GetComponent<UnityEngine.Animator>()?.avatar?.isHuman} gripLocal={grip?.localPosition.ToString("F6")}";
