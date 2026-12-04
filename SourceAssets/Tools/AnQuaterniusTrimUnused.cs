var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.path != "Assets/_Project/Scenes/00_Boot.unity" || scene.isDirty || UnityEditor.EditorApplication.isPlaying)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var dir = "Assets/_Project/Art/AnArchaeologist/Source/Quaternius/";
var files = new[]
{
    "Models/Base_Female.fbx", "Models/Outfit_Female_Ranger.fbx", "Models/Hair_Buns.fbx",
    "Models/Eyebrows_Female.fbx", "Models/Eyebrows_Regular.fbx",
    "Textures/T_Hair_2_BaseColor.png", "Textures/T_Hair_2_Normal.png",
    "Textures/T_Superhero_Female_Dark_BaseColor.png", "Textures/T_Superhero_Female_Normal.png",
    "Textures/T_Regular_Female_Dark_BaseColor.png", "Textures/T_Ranger_BaseColor.png", "Textures/T_Ranger_Normal.png"
};
var prefab = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
var deps = new System.Collections.Generic.HashSet<string>(UnityEditor.AssetDatabase.GetDependencies(prefab,true));
foreach (var f in files) if (deps.Contains(dir + f)) throw new System.InvalidOperationException("Prefab uses " + f);
var deleted = 0;
foreach (var f in files)
    if (UnityEditor.AssetDatabase.LoadMainAssetAtPath(dir + f) && UnityEditor.AssetDatabase.DeleteAsset(dir + f)) deleted++;
UnityEditor.AssetDatabase.SaveAssets();
return $"removed {deleted} unused newly imported Quaternius assets; prefab dependencies intact";
