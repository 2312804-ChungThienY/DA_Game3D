var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.path != "Assets/_Project/Scenes/00_Boot.unity" || scene.isDirty || UnityEditor.EditorApplication.isPlaying)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var path = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
var root = UnityEditor.PrefabUtility.LoadPrefabContents(path);
try
{
    var bag = root.GetComponentsInChildren<UnityEngine.Transform>(true).FirstOrDefault(t => t.name == "An_FieldSatchel");
    if (!bag || bag.parent.name != "pelvis") throw new System.InvalidOperationException("Satchel missing or reparented");
    var before = bag.lossyScale;
    bag.localScale = UnityEngine.Vector3.one * .4f;
    var renderer = bag.GetComponentInChildren<UnityEngine.Renderer>();
    UnityEditor.PrefabUtility.SaveAsPrefabAsset(root,path);
    return $"satchel scale {before.ToString("F3")} -> {bag.lossyScale.ToString("F3")} bounds={renderer.bounds.size}";
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
