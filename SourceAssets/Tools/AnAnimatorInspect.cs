var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
var a = prefab.GetComponent<UnityEngine.Animator>();
var sb = new System.Text.StringBuilder();
sb.AppendLine($"Animator avatar human={a.avatar.isHuman} valid={a.avatar.isValid} rootMotion={a.applyRootMotion}");
var controller = a.runtimeAnimatorController;
sb.AppendLine($"controller={UnityEditor.AssetDatabase.GetAssetPath(controller)} clips={controller.animationClips.Length}");
foreach (var clip in controller.animationClips)
    sb.AppendLine($"clip={clip.name} path={UnityEditor.AssetDatabase.GetAssetPath(clip)} human={clip.humanMotion} legacy={clip.legacy} length={clip.length}");
var imp = UnityEditor.AssetImporter.GetAtPath(UnityEditor.AssetDatabase.GetAssetPath(a.avatar)) as UnityEditor.ModelImporter;
if (imp != null) sb.AppendLine($"Avatar importer animationType={imp.animationType} avatarSetup={imp.avatarSetup}");
System.IO.File.WriteAllText("docs/reports/An_Quaternius_Animator_Baseline_2026-11-12.txt", sb.ToString());
return $"human={a.avatar.isHuman} clips={controller.animationClips.Length}";
