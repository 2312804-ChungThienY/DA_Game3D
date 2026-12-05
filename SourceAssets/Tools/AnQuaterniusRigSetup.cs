if (UnityEditor.EditorApplication.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Editor must be stopped in a clean scene outside Prefab Stage.");
UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.ForceSynchronousImport);
var path = "Assets/_Project/Art/AnArchaeologist/Models/An_Archaeologist_Male.fbx";
var importer = UnityEditor.AssetImporter.GetAtPath(path) as UnityEditor.ModelImporter;
if (importer == null) throw new System.InvalidOperationException("Model importer missing");
importer.animationType = UnityEditor.ModelImporterAnimationType.Human;
importer.avatarSetup = UnityEditor.ModelImporterAvatarSetup.CreateFromThisModel;
importer.importAnimation = false;
importer.SaveAndReimport();
var avatar = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Avatar>().FirstOrDefault();
var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
var sb = new System.Text.StringBuilder();
sb.AppendLine($"path={path} avatar={(avatar ? avatar.name : "null")} isHuman={avatar?.isHuman} valid={avatar?.isValid}");
if (prefab)
{
    var i = UnityEngine.Object.Instantiate(prefab);
    try
    {
        foreach (var a in i.GetComponentsInChildren<UnityEngine.Animator>(true)) sb.AppendLine($"Animator {a.name} avatar={(a.avatar ? a.avatar.name : "null")}");
        foreach (var r in i.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true))
            sb.AppendLine($"SMR {r.name} verts={r.sharedMesh?.vertexCount} bones={r.bones.Length} bounds={r.bounds} mats={string.Join(",", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "null"))}");
    }
    finally { UnityEngine.Object.DestroyImmediate(i); }
}
System.IO.File.WriteAllText("docs/reports/An_Quaternius_Rig_2026-11-12.txt", sb.ToString());
return $"avatarHuman={avatar?.isHuman} avatarValid={avatar?.isValid}";
