using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Chapter01SonDoongGameplayArt
{
    const string ScenePath = "Assets/_Project/Scenes/02_HangLinhMach.unity";
    static T[] All<T>(Scene scene) where T : Component => scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<T>(true)).ToArray();

    public static string Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || scene.isDirty || EditorApplication.isPlaying || SceneManager.sceneCount != 1 ||
            PrefabStageUtility.GetCurrentPrefabStage() != null) throw new InvalidOperationException("Clean stopped single C1 scene required.");
        if (All<Transform>(scene).Any(t => t.name == "ENV_C1_SonDoong_GameplayArt_Nov11"))
            throw new InvalidOperationException("C1 gameplay art pass already applied.");
        var pickups = All<ItemPickup>(scene);
        if (pickups.Length != 7) throw new InvalidOperationException("Unexpected C1 pickup count.");
        var medicine = pickups.Single(p => p.name == "Pickup_thuoc_mau_01");
        var leaves = pickups.Where(p => new SerializedObject(p).FindProperty("itemId").stringValue == InventoryService.LaCam).ToArray();
        var mushrooms = pickups.Where(p => new SerializedObject(p).FindProperty("itemId").stringValue == InventoryService.LinhChi).ToArray();
        if (leaves.Length != 3 || mushrooms.Length != 3) throw new InvalidOperationException("Expected three C1 pickups of each ingredient.");
        var kit = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Vendor/Imported/A16 - Survival Pack/FBX/FirstAidKit.fbx");
        var c2Clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/_Project/Animations/Chapter02Approved/Feedback/C2_Ghost_StunSway.anim");
        var c2Purple = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter02Approved/Feedback/C2_LaCam_Violet.mat");
        if (!kit || !c2Clip || !c2Purple) throw new InvalidOperationException("Missing existing FirstAidKit, C2 sway clip or Lá cẩm material.");
        const string backup = "SourceAssets/SceneBackups/C1SonDoong/BeforeGameplayArt_2026-11-11/02_HangLinhMach.unity";
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(backup));
        if (!EditorSceneManager.SaveScene(scene, backup, true)) throw new InvalidOperationException("C1 scene backup failed.");

        var bottle = medicine.GetComponentsInChildren<Renderer>(true).Single(r => r.name == "Potion1_Filled");
        Undo.RecordObject(bottle, "Replace C1 potion visual with FirstAidKit"); bottle.enabled = false;
        var aid = (GameObject)PrefabUtility.InstantiatePrefab(kit, scene);
        Undo.RegisterCreatedObjectUndo(aid, "Place C1 FirstAidKit");
        aid.name = "VIS_C1_FirstAidKit"; aid.transform.SetParent(medicine.transform, true);
        aid.transform.position = medicine.transform.position + Vector3.down * .20f;
        aid.transform.rotation = Quaternion.Euler(0, 22, 0);
        aid.transform.localScale = kit.transform.localScale * (.36f / medicine.transform.lossyScale.x);
        foreach (var c in aid.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        foreach (var t in aid.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;

        var purple = new Material(c2Purple) { name = "C1_LaCam_Violet" };
        AssetDatabase.CreateAsset(purple, "Assets/_Project/Materials/Chapter01Revision/C1_LaCam_Violet.mat");
        foreach (var pickup in leaves)
        {
            var plant = pickup.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Plant_2");
            var accent = UnityEngine.Object.Instantiate(plant.gameObject, pickup.transform, true);
            Undo.RegisterCreatedObjectUndo(accent, "Highlight C1 Lá cẩm");
            accent.name = "VIS_C1_LaCam_PurpleLeaves";
            accent.transform.position += new Vector3(.16f, .02f, .08f);
            accent.transform.rotation *= Quaternion.Euler(0, 112, 0);
            accent.transform.localScale *= .72f;
            foreach (var r in accent.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = purple;
            foreach (var c in accent.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            foreach (var t in accent.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
            AddLight(pickup.transform, "VIS_C1_LaCam_VioletLight", new Color(.64f, .49f, .91f), .4f);
        }
        foreach (var pickup in mushrooms)
        {
            if (!pickup.transform.Find("VIS_MushroomStem") && !pickup.transform.Find("VIS_C1_C2_LinhChi_Triplet"))
                throw new InvalidOperationException("C1 Linh chi model missing: " + pickup.name);
            AddLight(pickup.transform, "VIS_C1_LinhChi_AmberLight", new Color(1f, .68f, .35f), .28f);
        }

        var ghosts = All<EnemyPresentation>(scene).Where(x => x.GetComponentInChildren<Animator>(true)?.runtimeAnimatorController?.name == "AC_HacAnh").ToArray();
        if (ghosts.Length != 2) throw new InvalidOperationException("Expected two C1 Hắc Ảnh.");
        var clip = UnityEngine.Object.Instantiate(c2Clip); clip.name = "C1_Ghost_StunSway";
        AssetDatabase.CreateAsset(clip, "Assets/_Project/Animations/Chapter01Revision/C1_Ghost_StunSway.anim");
        var baseController = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/_Project/Animations/Chapter01Completion/AC_HacAnh.controller");
        if (!baseController) baseController = ghosts[0].GetComponentInChildren<Animator>(true).runtimeAnimatorController as AnimatorController;
        if (!baseController) throw new InvalidOperationException("C1 ghost animator controller not found.");
        var overrideController = new AnimatorOverrideController(baseController) { name = "AC_C1_HacAnh_Sway" };
        overrideController["Shadow_Stunned"] = clip;
        AssetDatabase.CreateAsset(overrideController, "Assets/_Project/Animations/Chapter01Revision/AC_C1_HacAnh_Sway.overrideController");
        foreach (var ghost in ghosts)
        {
            var animator = ghost.GetComponentInChildren<Animator>(true);
            Undo.RecordObject(animator, "Use gentle C1 Hắc Ảnh stun sway");
            animator.runtimeAnimatorController = overrideController;
            PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
        }
        var marker = new GameObject("ENV_C1_SonDoong_GameplayArt_Nov11");
        Undo.RegisterCreatedObjectUndo(marker, "Mark C1 gameplay art pass");
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("C1 gameplay art save failed.");
        return "C1 saved: FirstAidKit replaces final-zone potion visual; 3 Lá cẩm and 3 Linh chi highlighted; 2 Hắc Ảnh use C1-scoped ±7° stun sway; all pickup/actor IDs retained.";
    }

    static void AddLight(Transform pickup, string name, Color color, float intensity)
    {
        var go = new GameObject(name); Undo.RegisterCreatedObjectUndo(go, "Add C1 ingredient cue");
        go.transform.SetParent(pickup, false); go.transform.position = pickup.position + Vector3.up * .7f; go.layer = 2;
        var light = go.AddComponent<Light>(); light.type = LightType.Point; light.color = color; light.intensity = intensity; light.range = 1.8f; light.shadows = LightShadows.None;
    }
}
