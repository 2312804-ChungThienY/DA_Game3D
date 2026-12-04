var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (current.path != "Assets/_Project/Scenes/00_Boot.unity" || current.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var path = "Assets/_Project/Scenes/02_HangLinhMach.unity";
var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Single);
var player = UnityEngine.Object.FindFirstObjectByType<PlayerMotor>(UnityEngine.FindObjectsInactive.Include);
if (!player || UnityEditor.PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(player.gameObject) != "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab")
    throw new System.InvalidOperationException("Expected An prefab instance missing");
var grip = player.GetComponent<PlayerMeleeVisual>()?.KnifeGrip;
if (!grip || grip.parent.name != "hand_r") throw new System.InvalidOperationException("Unexpected grip parent");
var before = grip.localPosition;
var property = new UnityEditor.SerializedObject(grip).FindProperty("m_LocalPosition");
UnityEditor.PrefabUtility.RevertPropertyOverride(property,UnityEditor.InteractionMode.AutomatedAction);
if (grip.localPosition.sqrMagnitude > 0.00000001f) throw new System.InvalidOperationException("Grip override not reverted: " + grip.localPosition);
if (!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene)) throw new System.InvalidOperationException("C1 save failed");
var saved = grip.localPosition;
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/00_Boot.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
return $"saved C1 only; grip {before.ToString("F6")} -> {saved.ToString("F6")}; Boot restored";
