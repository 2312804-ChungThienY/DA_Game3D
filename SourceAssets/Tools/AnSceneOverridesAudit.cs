var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (current.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean stopped scene outside Prefab Stage");
var sb = new System.Text.StringBuilder();
foreach (var path in new[] { "Assets/_Project/Scenes/02_HangLinhMach.unity", "Assets/_Project/Scenes/03_GiengTroiChimLac.unity" })
{
    var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Single);
    var player = UnityEngine.Object.FindFirstObjectByType<PlayerMotor>(UnityEngine.FindObjectsInactive.Include);
    sb.AppendLine($"SCENE {scene.path} dirty={scene.isDirty} roots={scene.rootCount} player={(player ? player.name : "null")}");
    if (!player) continue;
    var root = player.transform;
    sb.AppendLine($"  playerPos={root.position} colliders={player.GetComponentsInChildren<UnityEngine.Collider>(true).Length} prefab={UnityEditor.PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(player.gameObject)}");
    var grip = player.GetComponent<PlayerMeleeVisual>()?.KnifeGrip;
    sb.AppendLine($"  grip={(grip ? grip.name : "null")} local={(grip ? grip.localPosition.ToString("F6") : "null")} parent={(grip ? grip.parent.name : "null")}");
    var mods = UnityEditor.PrefabUtility.GetPropertyModifications(player.gameObject) ?? System.Array.Empty<UnityEditor.PropertyModification>();
    sb.AppendLine($"  overrides={mods.Length}");
    foreach (var m in mods)
        if (m.target && (m.target.name.Contains("Knife") || m.target.name.Contains("Grip"))) sb.AppendLine($"  mod {m.target.name} {m.propertyPath}={m.value}");
    var components = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<UnityEngine.Component>(true)).Where(c => c != null).ToArray();
    sb.AppendLine($"  checkpoints={components.Count(c => c.GetType().Name.Contains("Checkpoint"))} navSurfaces={components.Count(c => c.GetType().Name.Contains("NavMeshSurface"))}");
}
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/00_Boot.unity", UnityEditor.SceneManagement.OpenSceneMode.Single);
var report = "docs/reports/An_Quaternius_Scene_Overrides_Baseline_2026-11-13.txt";
System.IO.File.WriteAllText(report,sb.ToString());
return $"wrote {report} chars={sb.Length}";
