var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.path != "Assets/_Project/Scenes/00_Boot.unity" || scene.isDirty || UnityEditor.EditorApplication.isPlaying)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var path = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
var root = UnityEditor.PrefabUtility.LoadPrefabContents(path);
try
{
    var grip = root.GetComponent<PlayerMeleeVisual>().KnifeGrip;
    if (!grip || grip.parent.name != "hand_r" || !grip.Find("BladeTrail")) throw new System.InvalidOperationException("Grip hierarchy changed");
    var before = grip.position;
    grip.localPosition = UnityEngine.Vector3.zero;
    UnityEditor.PrefabUtility.SaveAsPrefabAsset(root,path);
    return $"knife grip moved from {before} to {grip.position} hand={grip.parent.position}";
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
