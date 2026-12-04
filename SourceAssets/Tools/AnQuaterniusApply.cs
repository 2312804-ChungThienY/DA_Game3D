var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (UnityEditor.EditorApplication.isPlaying || scene.isDirty || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Editor must be stopped in a clean scene outside Prefab Stage.");
var prefabPath = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
var modelPath = "Assets/_Project/Art/AnArchaeologist/Models/An_Archaeologist_Male.fbx";
var model = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(modelPath);
var avatar = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<UnityEngine.Avatar>().FirstOrDefault();
if (!model || !avatar || !avatar.isHuman || !avatar.isValid) throw new System.InvalidOperationException("Human model/Avatar invalid");
var matDir = "Assets/_Project/Materials/AnArchaeologist/";
UnityEngine.Material Mat(string name)
{
    var m = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(matDir + name + ".mat");
    if (!m) throw new System.InvalidOperationException("Material missing " + name);
    return m;
}
var skin = Mat("M_An_Skin"); var arms = Mat("M_An_Arms"); var clothes = Mat("M_An_FieldClothes"); var hair = Mat("M_An_Hair_Black"); var eyes = Mat("M_An_Eyes_Brown");
var root = UnityEditor.PrefabUtility.LoadPrefabContents(prefabPath);
try
{
    var skeleton = root.transform.Find("Skeleton");
    var geometry = root.transform.Find("Geometry");
    var grip = root.GetComponent<PlayerMeleeVisual>()?.KnifeGrip;
    if (!skeleton || !geometry || skeleton.childCount != 1 || !grip || !grip.Find("BladeTrail"))
        throw new System.InvalidOperationException("Existing player hierarchy/grip changed; refusing replacement");
    grip.SetParent(root.transform, true);
    UnityEngine.Object.DestroyImmediate(geometry.gameObject);
    UnityEngine.Object.DestroyImmediate(skeleton.GetChild(0).gameObject);
    var visual = UnityEngine.Object.Instantiate(model, skeleton);
    visual.name = "An_HumanVisual";
    visual.transform.localPosition = UnityEngine.Vector3.zero;
    visual.transform.localRotation = UnityEngine.Quaternion.Euler(0f, 180f, 0f);
    visual.transform.localScale = UnityEngine.Vector3.one;
    var childAnimator = visual.GetComponent<UnityEngine.Animator>();
    if (childAnimator) UnityEngine.Object.DestroyImmediate(childAnimator);
    foreach (var r in visual.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true))
    {
        switch (r.name)
        {
            case "An_Head": r.sharedMaterials = new[] { skin }; break;
            case "An_Eyes": r.sharedMaterials = new[] { eyes }; break;
            case "An_Eyebrows": case "An_Hair_SimpleParted": r.sharedMaterials = new[] { hair }; break;
            case "An_Male_Peasant_Arms": r.sharedMaterials = new[] { arms, clothes }; break;
            default: r.sharedMaterials = new[] { clothes }; break;
        }
    }
    var hand = visual.GetComponentsInChildren<UnityEngine.Transform>(true).FirstOrDefault(t => t.name == "hand_r");
    if (!hand) throw new System.InvalidOperationException("Right hand bone missing");
    grip.SetParent(hand, true);
    var animator = root.GetComponent<UnityEngine.Animator>();
    animator.avatar = avatar;
    animator.applyRootMotion = false;
    if (root.GetComponent<PlayerMeleeVisual>().KnifeGrip != grip || !grip.Find("BladeTrail"))
        throw new System.InvalidOperationException("Knife grip reference lost");
    if (!root.GetComponent<LanternController>() || !root.transform.Find("LanternSocket/LanternVisual"))
        throw new System.InvalidOperationException("Lantern lost");
    var result = UnityEditor.PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
    if (!result) throw new System.InvalidOperationException("Prefab save failed");
    return $"saved {prefabPath} avatar={avatar.name} visualRenderers={visual.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true).Length} knifeParent={grip.parent.name} lanternPreserved=true";
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
