if (UnityEditor.EditorApplication.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Editor must be stopped in a clean scene outside Prefab Stage.");
UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.ForceSynchronousImport);
var sb = new System.Text.StringBuilder();
var folder = "Assets/_Project/Art/AnArchaeologist/Source/Quaternius/Models/";
foreach (var name in new[] { "Base_Female.fbx", "Base_Male.fbx", "Outfit_Female_Ranger.fbx", "Outfit_Male_Peasant.fbx", "Hair_SimpleParted.fbx", "Hair_Buns.fbx" })
{
    var path = folder + name;
    var model = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
    var imp = UnityEditor.AssetImporter.GetAtPath(path) as UnityEditor.ModelImporter;
    sb.AppendLine($"MODEL {name} loaded={model != null} rig={imp?.animationType} scale={imp?.globalScale}");
    if (model == null) continue;
    var avatar = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Avatar>().FirstOrDefault();
    sb.AppendLine($"  avatar={(avatar ? avatar.name : "null")} human={avatar?.isHuman} valid={avatar?.isValid}");
    var instance = UnityEngine.Object.Instantiate(model);
    try
    {
        foreach (var t in instance.GetComponentsInChildren<UnityEngine.Transform>(true))
        {
            var depth = 0;
            for (var p = t.parent; p != null; p = p.parent) depth++;
            if (depth > 4) continue;
            sb.AppendLine($"  {new string(' ', depth * 2)}{t.name} pos={t.localPosition} scale={t.localScale}");
        }
        foreach (var r in instance.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true))
        {
            sb.AppendLine($"  SMR {r.name} mesh={(r.sharedMesh ? r.sharedMesh.name : "null")} bones={r.bones.Length} root={(r.rootBone ? r.rootBone.name : "null")} bounds={r.bounds} mats={string.Join(",", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "null"))}");
            sb.AppendLine($"    bones={string.Join(",", System.Array.ConvertAll(r.bones, b => b ? b.name : "null"))}");
        }
    }
    finally { UnityEngine.Object.DestroyImmediate(instance); }
}
var report = "docs/reports/An_Quaternius_Model_Inspection_2026-11-12.txt";
System.IO.File.WriteAllText(report, sb.ToString());
return $"wrote {report} chars={sb.Length}";
