var sb = new System.Text.StringBuilder();
foreach (var path in new[] { "Assets/_Project/Art/Vendor/Imported/A16 - Survival Pack/FBX/Backpack.fbx", "Assets/_Project/Art/Vendor/Imported/A17 - Ultimate RPG Pack/FBX/Bag.fbx", "Assets/_Project/Art/Vendor/Imported/A17 - Ultimate RPG Pack/FBX/Backpack.fbx" })
{
    var model = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
    sb.AppendLine($"{path} loaded={model != null}");
    if (!model) continue;
    var instance = UnityEngine.Object.Instantiate(model);
    try
    {
        foreach (var r in instance.GetComponentsInChildren<UnityEngine.Renderer>(true)) sb.AppendLine($"  {r.name} bounds={r.bounds.size} mats={string.Join(",", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "null"))}");
    }
    finally { UnityEngine.Object.DestroyImmediate(instance); }
}
return sb.ToString();
