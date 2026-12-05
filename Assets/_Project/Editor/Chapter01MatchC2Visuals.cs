using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Chapter01MatchC2Visuals
{
    const string C1Path = "Assets/_Project/Scenes/02_HangLinhMach.unity";
    const string C2Path = "Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    const string Marker = "VIS_C1_MatchedC2_Nov11";
    static T[] All<T>(Scene scene) where T : Component => scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<T>(true)).ToArray();
    static string ItemId(ItemPickup p) => new SerializedObject(p).FindProperty("itemId").stringValue;
    static GameObject Holder(LanternController l) => (GameObject)new SerializedObject(l).FindProperty("lanternVisual").objectReferenceValue;

    public static string Apply()
    {
        var c1 = SceneManager.GetActiveScene();
        if (c1.path != C1Path || c1.isDirty || SceneManager.sceneCount != 1 || EditorApplication.isPlaying ||
            PrefabStageUtility.GetCurrentPrefabStage() != null)
            throw new InvalidOperationException("Clean stopped single C1 scene required.");
        if (All<Transform>(c1).Any(x => x.name == Marker)) throw new InvalidOperationException("C1 visual match already applied.");
        var c1Lamp = All<LanternController>(c1).Single();
        var c1Holder = Holder(c1Lamp);
        var oldHand = c1Holder.transform.Find("VIS_LotusLantern");
        var c1LanternPickup = All<LanternPickup>(c1).Single();
        var oldPickupArt = c1LanternPickup.transform.Find("VIS_LotusLantern");
        var handLight = c1Holder.transform.Find("LanternLight")?.GetComponent<Light>();
        if (!oldHand || !oldPickupArt || !handLight) throw new InvalidOperationException("C1 lantern anchors incomplete.");
        var leaves = All<ItemPickup>(c1).Where(x => ItemId(x) == InventoryService.LaCam).ToArray();
        var mushrooms = All<ItemPickup>(c1).Where(x => ItemId(x) == InventoryService.LinhChi).ToArray();
        if (leaves.Length != 3 || mushrooms.Length != 3 || leaves.Any(x => !x.GetComponentsInChildren<Transform>(true).Any(t => t.name == "Plant_2") || !x.transform.Find("VIS_C1_LaCam_PurpleLeaves")) ||
            mushrooms.Any(x => !x.transform.Find("VIS_MushroomStem") && !x.transform.Find("VIS_Item_FBX")))
            throw new InvalidOperationException("Expected three untouched C1 ingredient visuals of each type.");
        foreach (var p in leaves.Concat(mushrooms))
            if (p.GetComponentsInChildren<Transform>(true).Any(x => x.name.StartsWith("VIS_C1_C2_")))
                throw new InvalidOperationException("Ingredient already matched: " + p.name);

        var c2 = EditorSceneManager.OpenScene(C2Path, OpenSceneMode.Additive);
        try
        {
            if (c2.isDirty) throw new InvalidOperationException("C2 source scene is dirty.");
            var c2Lamp = All<LanternController>(c2).Single();
            var c2Holder = Holder(c2Lamp);
            var c2Hand = c2Holder.transform.Find("VIS_LotusLantern_C2");
            var sourceLight = c2Holder.transform.Find("LanternLight")?.GetComponent<Light>();
            var c2Leaf = All<ItemPickup>(c2).First(x => x.gameObject.activeInHierarchy && ItemId(x) == InventoryService.LaCam);
            var c2Mushroom = All<ItemPickup>(c2).First(x => x.gameObject.activeInHierarchy && ItemId(x) == InventoryService.LinhChi);
            var leafBase = c2Leaf.transform.Find("VIS_LaCam_BroadLeaf");
            var leafAccent = c2Leaf.transform.Find("VIS_LaCam_PurpleLeaves");
            var mushroomArt = c2Mushroom.transform.Find("VIS_C2_Art");
            if (!c2Hand || !sourceLight || !leafBase || !leafAccent || !mushroomArt ||
                mushroomArt.GetComponentsInChildren<Renderer>(true).Count(x => x.enabled) != 6 ||
                c2Hand.GetComponentsInChildren<Renderer>(true).All(x => !x.enabled))
                throw new InvalidOperationException("C2 visual source incomplete.");

            const string backup = "SourceAssets/SceneBackups/C1SonDoong/BeforeMatchC2Visuals_2026-11-11/02_HangLinhMach.unity";
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            if (!File.Exists(backup)) File.Copy(C1Path, backup);

            // Keep the original controller/hand socket and pickup interaction root.
            Undo.RecordObject(oldHand.gameObject, "Show C2 lantern on C1 hand"); oldHand.gameObject.SetActive(false);
            var newHand = Copy(c2Hand, c1Holder.transform, Vector3.zero, "VIS_C1_C2_LotusLantern_Hand");
            newHand.localPosition = c2Hand.localPosition;
            newHand.localRotation = c2Hand.localRotation;
            newHand.localScale = c2Hand.localScale;
            var follow = newHand.GetComponent<LotusLanternVisual>();
            if (!follow) throw new InvalidOperationException("C2 hand lantern follow component missing.");
            var actor = new SerializedObject(follow);
            actor.FindProperty("actor").objectReferenceValue = c1Lamp.transform;
            actor.ApplyModifiedPropertiesWithoutUndo();
            Undo.RecordObject(handLight, "Match C2 lotus light");
            handLight.color = sourceLight.color; handLight.intensity = sourceLight.intensity;
            handLight.range = sourceLight.range; handLight.shadows = sourceLight.shadows;

            // Match the model on the camp pedestal while preserving its pickup collider.
            var targetBounds = VisibleBounds(oldPickupArt.gameObject);
            Undo.RecordObject(oldPickupArt.gameObject, "Match C1 lantern pickup model"); oldPickupArt.gameObject.SetActive(false);
            var pickupVisual = Copy(c2Hand, c1LanternPickup.transform, Vector3.zero, "VIS_C1_C2_LotusLantern_Pickup");
            var pickupFollow = pickupVisual.GetComponent<LotusLanternVisual>();
            if (pickupFollow) UnityEngine.Object.DestroyImmediate(pickupFollow);
            pickupVisual.localScale *= 1.5f;
            pickupVisual.position += targetBounds.center - VisibleBounds(pickupVisual.gameObject).center;

            foreach (var pickup in leaves)
            {
                var oldPlant = pickup.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Plant_2");
                var oldAccent = pickup.transform.Find("VIS_C1_LaCam_PurpleLeaves");
                Undo.RecordObject(oldPlant.gameObject, "Match C2 broad leaf"); oldPlant.gameObject.SetActive(false);
                Undo.RecordObject(oldAccent.gameObject, "Match C2 purple leaf"); oldAccent.gameObject.SetActive(false);
                Vector3 delta = pickup.transform.position - c2Leaf.transform.position;
                Copy(leafBase, pickup.transform, delta, "VIS_C1_C2_LaCam_BroadLeaf");
                Copy(leafAccent, pickup.transform, delta, "VIS_C1_C2_LaCam_PurpleLeaves");
                var light = pickup.transform.Find("VIS_C1_LaCam_VioletLight")?.GetComponent<Light>();
                var c2Light = c2Leaf.GetComponentInChildren<Light>(true);
                if (!light || !c2Light) throw new InvalidOperationException("Leaf cue light missing.");
                Undo.RecordObject(light, "Match C2 leaf light"); light.color = c2Light.color;
                light.intensity = c2Light.intensity; light.range = c2Light.range;
            }
            foreach (var pickup in mushrooms)
            {
                var oldVisuals = new[] { "VIS_MushroomStem", "VIS_MushroomCap", "VIS_Item_FBX" };
                foreach (var oldVisual in oldVisuals.Select(pickup.transform.Find).Where(t => t))
                {
                    Undo.RecordObject(oldVisual.gameObject, "Match C2 Linh chi cluster");
                    oldVisual.gameObject.SetActive(false);
                }
                Vector3 delta = pickup.transform.position - c2Mushroom.transform.position;
                Copy(mushroomArt, pickup.transform, delta, "VIS_C1_C2_LinhChi_Triplet");
                var oldLight = pickup.transform.Find("VIS_C1_LinhChi_AmberLight")?.GetComponent<Light>();
                if (oldLight) { Undo.RecordObject(oldLight, "Match C2 Linh chi lighting"); oldLight.enabled = false; }
            }
            if (c2.isDirty) throw new InvalidOperationException("C2 source scene changed unexpectedly.");
        }
        finally
        {
            EditorSceneManager.CloseScene(c2, true);
            SceneManager.SetActiveScene(c1);
        }

        var marker = new GameObject(Marker); Undo.RegisterCreatedObjectUndo(marker, "Mark C1 C2 visual match");
        marker.transform.SetParent(c1.GetRootGameObjects().Single(x => x.name == "Gameplay").transform, false);
        if (All<ItemPickup>(c1).Count(x => ItemId(x) == InventoryService.LaCam) != 3 ||
            All<ItemPickup>(c1).Count(x => ItemId(x) == InventoryService.LinhChi) != 3 ||
            c1LanternPickup.GetComponent<BoxCollider>() == null)
            throw new InvalidOperationException("C1 pickup contract changed.");
        EditorSceneManager.MarkSceneDirty(c1);
        if (!EditorSceneManager.SaveScene(c1)) throw new InvalidOperationException("C1 visual match save failed.");
        return "C1 saved: A21 lotus on hand and pickup, 3 C2 broad-leaf Lá cẩm, 3 C2 Linh chi triplets; IDs/colliders/controller preserved.";
    }

    static Transform Copy(Transform source, Transform parent, Vector3 delta, string name)
    {
        var clone = UnityEngine.Object.Instantiate(source.gameObject);
        clone.name = name;
        clone.transform.SetParent(parent, true);
        clone.transform.position = source.position + delta;
        clone.transform.rotation = source.rotation;
        Undo.RegisterCreatedObjectUndo(clone, "Reuse C2 visual in C1");
        foreach (var c in clone.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        foreach (var t in clone.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
        return clone.transform;
    }

    static Bounds VisibleBounds(GameObject root)
    {
        var renderers = root.GetComponentsInChildren<Renderer>(true)
            .Where(x => x.enabled && x.gameObject.activeInHierarchy).ToArray();
        if (renderers.Length == 0) throw new InvalidOperationException("No visible renderer under " + root.name);
        var b = renderers[0].bounds;
        foreach (var renderer in renderers.Skip(1)) b.Encapsulate(renderer.bounds);
        return b;
    }
}
