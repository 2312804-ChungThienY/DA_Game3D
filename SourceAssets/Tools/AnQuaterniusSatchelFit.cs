var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.path != "Assets/_Project/Scenes/00_Boot.unity" || scene.isDirty || UnityEditor.EditorApplication.isPlaying)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var path = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
var root = UnityEditor.PrefabUtility.LoadPrefabContents(path);
try
{
    var bag = root.GetComponentsInChildren<UnityEngine.Transform>(true).FirstOrDefault(t => t.name == "An_FieldSatchel");
    if (!bag || bag.parent.name != "pelvis") throw new System.InvalidOperationException("Satchel missing or reparented");
    bag.position = root.transform.TransformPoint(new UnityEngine.Vector3(-.34f, .91f, -.24f));
    bag.localScale = UnityEngine.Vector3.one * .2f;
    var bounds = bag.GetComponentInChildren<UnityEngine.Renderer>().bounds;
    UnityEditor.PrefabUtility.SaveAsPrefabAsset(root,path);
    return $"satchel pos={bag.position.ToString("F3")} scale={bag.lossyScale.ToString("F3")} bounds={bounds.size.ToString("F3")}";
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
