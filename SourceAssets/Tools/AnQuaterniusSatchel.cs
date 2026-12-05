var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.path != "Assets/_Project/Scenes/00_Boot.unity" || scene.isDirty || UnityEditor.EditorApplication.isPlaying)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var path = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
var source = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Art/Vendor/Imported/A17 - Ultimate RPG Pack/FBX/Bag.fbx");
if (!source) throw new System.InvalidOperationException("Existing A17 bag missing");
var root = UnityEditor.PrefabUtility.LoadPrefabContents(path);
try
{
    if (root.GetComponentsInChildren<UnityEngine.Transform>(true).Any(t => t.name == "An_FieldSatchel")) return "satchel already present";
    var pelvis = root.GetComponentsInChildren<UnityEngine.Transform>(true).FirstOrDefault(t => t.name == "pelvis");
    if (!pelvis) throw new System.InvalidOperationException("Human pelvis missing");
    var bag = UnityEngine.Object.Instantiate(source);
    bag.name = "An_FieldSatchel";
    bag.transform.position = root.transform.TransformPoint(new UnityEngine.Vector3(-.31f, 1.06f, .18f));
    bag.transform.rotation = root.transform.rotation * UnityEngine.Quaternion.Euler(0f, 135f, 10f);
    bag.transform.localScale = UnityEngine.Vector3.one * .38f;
    bag.transform.SetParent(pelvis, true);
    foreach (var c in bag.GetComponentsInChildren<UnityEngine.Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
    UnityEditor.PrefabUtility.SaveAsPrefabAsset(root,path);
    return $"added existing A17 satchel at {bag.transform.position} renderers={bag.GetComponentsInChildren<UnityEngine.Renderer>(true).Length}";
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
