if (UnityEditor.EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play Mode first");
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var sb = new System.Text.StringBuilder();
sb.AppendLine($"scene={scene.path} dirty={scene.isDirty}");
var player = UnityEngine.Object.FindFirstObjectByType<PlayerMotor>(UnityEngine.FindObjectsInactive.Include);
if (player)
{
    var grip = player.GetComponent<PlayerMeleeVisual>()?.KnifeGrip;
    sb.AppendLine($"playerPrefab={UnityEditor.PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(player.gameObject)} grip={(grip ? grip.name : "null")} local={(grip ? grip.localPosition.ToString("F6") : "null")} parent={(grip ? grip.parent.name : "null")}");
    foreach (var mod in UnityEditor.PrefabUtility.GetPropertyModifications(player.gameObject) ?? System.Array.Empty<UnityEditor.PropertyModification>())
        if (mod.target && (mod.target.name.Contains("Knife") || mod.target.name.Contains("Hand") || mod.propertyPath.Contains("avatar")))
            sb.AppendLine($"mod target={mod.target.name} path={mod.propertyPath} value={mod.value}");
}
var root = UnityEditor.PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
try
{
    var grip = root.GetComponent<PlayerMeleeVisual>()?.KnifeGrip;
    sb.AppendLine($"sourceGripLocal={(grip ? grip.localPosition.ToString("F6") : "null")} parent={(grip ? grip.parent.name : "null")}");
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
return sb.ToString();
