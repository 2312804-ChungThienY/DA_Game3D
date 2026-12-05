var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var stage = UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage();
var sb = new System.Text.StringBuilder();
sb.AppendLine($"Editor scene={scene.path} dirty={scene.isDirty} play={UnityEditor.EditorApplication.isPlaying} prefabStage={(stage == null ? "none" : stage.assetPath)}");
var path = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
var root = UnityEditor.PrefabUtility.LoadPrefabContents(path);
try
{
    sb.AppendLine($"PREFAB {path}");
    foreach (var t in root.GetComponentsInChildren<UnityEngine.Transform>(true))
    {
        var depth = 0;
        for (var p = t.parent; p != null; p = p.parent) depth++;
        if (depth > 7) continue;
        sb.Append(new string(' ', depth * 2)).Append(t.name).Append(" active=").Append(t.gameObject.activeSelf);
        foreach (var c in t.GetComponents<UnityEngine.Component>())
            if (c != null && !(c is UnityEngine.Transform)) sb.Append(" [").Append(c.GetType().Name).Append(']');
        sb.AppendLine();
    }
    foreach (var a in root.GetComponentsInChildren<UnityEngine.Animator>(true))
        sb.AppendLine($"Animator {a.name} avatar={(a.avatar ? a.avatar.name : "null")} controller={(a.runtimeAnimatorController ? a.runtimeAnimatorController.name : "null")} applyRootMotion={a.applyRootMotion}");
    foreach (var r in root.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true))
        sb.AppendLine($"SMR {r.name} mesh={(r.sharedMesh ? r.sharedMesh.name : "null")} bones={r.bones.Length} rootBone={(r.rootBone ? r.rootBone.name : "null")} mats={string.Join(",", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "null"))}");
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
var report = "docs/reports/An_Quaternius_Prefab_Baseline_2026-11-12.txt";
System.IO.File.WriteAllText(report, sb.ToString());
return $"wrote {report} chars={sb.Length}";
