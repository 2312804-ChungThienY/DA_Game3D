using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class EndingStatueArt
{
    private const string Art = "Assets/_Project/Art/EndingStatues/";

    [MenuItem("Tools/Son Doong/Refresh Ending Statue Materials")]
    public static void RefreshFinishes()
    {
        foreach (string name in new[] { "Bronze", "Gold", "Jade", "JadePale", "Oxide", "Limestone", "StoneEdge", "Eye" })
            Finish(name);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Son Doong/Apply Ending Statues to Current Chapter")]
    public static void Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.isDirty ||
            PrefabStageUtility.GetCurrentPrefabStage() != null)
            throw new InvalidOperationException("Open the saved chapter in Edit Mode before replacing its ending visuals.");

        if (scene.name == "02_HangLinhMach") ApplyKimQuy(scene);
        else if (scene.name == "03_GiengTroiChimLac") ApplyChimLac(scene);
        else throw new InvalidOperationException("Open chapter 1 or chapter 2.");

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Unable to save " + scene.path);
        AssetDatabase.SaveAssets();
    }

    private static void ApplyKimQuy(Scene scene)
    {
        var altar = Find<RelicAltar>(scene);
        var old = altar.transform.Find("VIS_C1_KimQuy_Statue");
        if (!old) throw new InvalidOperationException("Kim Quy visual root missing.");
        if (altar.transform.parent.Find("ART_KimQuy_Ending")) return;

        // The old sculpture occupied the relic interaction volume. Leave the altar where it was.
        var stage = Group("ART_KimQuy_Ending", altar.transform.parent);
        var position = old.position + Vector3.forward * 3.95f;
        stage.SetPositionAndRotation(position, Quaternion.identity); // Imported turtle faces -Z.
        stage.localScale = Vector3.one * 1.33f;
        var near = Model("KimQuy_Statue", stage);
        var far = Model("KimQuy_Statue_LOD1", stage);
        ConfigureLod(stage, near, far);
        var stand = stage.gameObject.AddComponent<BoxCollider>();
        stand.center = new Vector3(0, .34f, 0);
        stand.size = new Vector3(2.9f, .68f, 3.06f);
        stage.gameObject.layer = old.Find("Statue_Plinth").gameObject.layer;
        old.gameObject.SetActive(false);

        AddFill("KimQuy_Statue_Fill", stage, new Vector3(-2.5f, 3.2f, -2.1f),
            new Color(1f, .87f, .65f), 2.25f, 6.6f);
        var relic = Reference<GameObject>(altar, "restoredVisual");
        var awakening = AddFill("KimQuy_Awakening", relic.transform, Vector3.zero,
            new Color(1f, .64f, .26f), 4f, 4.0f);
        awakening.position = position + new Vector3(.45f, 3.05f, -.82f);
    }

    private static void ApplyChimLac(Scene scene)
    {
        var spirit = Find<QuizSequence>(scene);
        var altar = Find<RelicAltar>(scene);
        var visual = Reference<GameObject>(spirit, "visual").transform;
        if (!visual.Find("ART_ChimLac_Spirit"))
        {
            var old = visual.Find("VIS_C2_Spirit");
            if (!old) throw new InvalidOperationException("Former Spirit visual missing.");
            // The old spirit overlapped the relic. Place it beside the altar on the arena floor.
            var position = altar.transform.position + new Vector3(.04f, 0f, 2.60f);
            spirit.transform.position = position + Vector3.up * .24f;
            var stage = new GameObject("ART_ChimLac_Spirit").transform;
            // The model faces -Z. The open arena and approach are east of the statue.
            stage.SetPositionAndRotation(position, Quaternion.LookRotation(Vector3.left));
            stage.localScale = Vector3.one * .80f;
            stage.SetParent(visual, true);
            var near = Model("ChimLac_Statue", stage);
            var far = Model("ChimLac_Statue_LOD1", stage);
            ConfigureLod(stage, near, far);
            old.gameObject.SetActive(false);
            AddFill("ChimLac_Spirit_Fill", stage, new Vector3(-1.5f, 2.5f, 1.4f),
                new Color(.69f, .91f, .84f), 1.8f, 5f);
        }

        var boss = Find<BossChimLac>(scene);
        var rig = boss.transform.Find("VIS_ChimLac_Combat");
        var installed = rig.Find("ART_ChimLac_Boss");
        if (installed) UnityEngine.Object.DestroyImmediate(installed.gameObject);
        var presentation = rig.GetComponent<ChimLacPresentation>();
        var stunStars = Reference<Transform>(presentation, "stars");
        foreach (var renderer in rig.GetComponentsInChildren<Renderer>(true))
            if (renderer.transform != stunStars && !renderer.transform.IsChildOf(stunStars))
                renderer.enabled = false;

        var bird = Group("ART_ChimLac_Boss", rig);
        bird.localScale = Vector3.one * .91f;
        var nearMesh = Model("ChimLac_Boss", bird);
        var farMesh = Model("ChimLac_Boss_LOD1", bird);
        // FBX points along -Z. BossChimLac turns the +Z axis toward the player.
        var faceForward = Quaternion.Euler(0f, 180f, 0f);
        nearMesh.transform.localRotation = faceForward * nearMesh.transform.localRotation;
        farMesh.transform.localRotation = faceForward * farMesh.transform.localRotation;
        var lod = ConfigureLod(bird, nearMesh, farMesh);
        var properties = new SerializedObject(presentation);
        LinkPivot("leftWing", "Bird_Wing_L", new Vector3(-.46f, 1.62f, .11f));
        LinkPivot("rightWing", "Bird_Wing_R", new Vector3(.46f, 1.62f, .11f));
        LinkPivot("neck", "Bird_Neck", new Vector3(0f, 1.72f, .31f));
        LinkPivot("tail", "Bird_Tail", new Vector3(0f, 1.44f, -.72f));
        properties.ApplyModifiedPropertiesWithoutUndo();
        lod.RecalculateBounds();
        stunStars.localPosition = new Vector3(0f, 2.04f, .82f);

        void LinkPivot(string field, string part, Vector3 joint)
        {
            var axis = Group(part + "_Pivot", bird);
            axis.localPosition = joint;
            FindPart(nearMesh, part).SetParent(axis, true);
            FindPart(farMesh, part).SetParent(axis, true);
            properties.FindProperty(field).objectReferenceValue = axis;
        }
    }

    private static T Find<T>(Scene scene) where T : Component =>
        scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).Single();

    private static T Reference<T>(Component component, string field) where T : UnityEngine.Object
    {
        var value = new SerializedObject(component).FindProperty(field).objectReferenceValue as T;
        return value ? value : throw new InvalidOperationException(component.name + " missing " + field);
    }

    private static Transform FindPart(GameObject model, string part) =>
        model.GetComponentsInChildren<MeshRenderer>(true).Single(renderer => renderer.name == part).transform;

    private static Transform Group(string name, Transform parent)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    private static GameObject Model(string name, Transform parent)
    {
        var source = AssetDatabase.LoadAssetAtPath<GameObject>(Art + name + ".fbx");
        if (!source) throw new InvalidOperationException("Missing FBX " + name);
        var model = UnityEngine.Object.Instantiate(source, parent, false);
        model.name = name;
        foreach (var renderer in model.GetComponentsInChildren<MeshRenderer>(true))
            renderer.sharedMaterials = renderer.sharedMaterials.Select(material => Finish(material.name)).ToArray();
        return model;
    }

    private static LODGroup ConfigureLod(Transform parent, GameObject near, GameObject far)
    {
        var lod = parent.gameObject.AddComponent<LODGroup>();
        lod.SetLODs(new[]
        {
            new LOD(.13f, near.GetComponentsInChildren<Renderer>(true)),
            new LOD(.006f, far.GetComponentsInChildren<Renderer>(true))
        });
        lod.RecalculateBounds();
        return lod;
    }

    private static Material Finish(string name)
    {
        string path = "Assets/_Project/Materials/EndingStatues/M_Ending_" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        (Color tint, float metal, float gloss) = name switch
        {
            "Bronze" => (new Color(.65f, .47f, .28f), .42f, .31f),
            "Gold" => (new Color(.84f, .65f, .37f), .50f, .44f),
            "Jade" => (new Color(.25f, .45f, .37f), .25f, .28f),
            "JadePale" => (new Color(.35f, .56f, .42f), .24f, .32f),
            "Oxide" => (new Color(.20f, .16f, .10f), .15f, .26f),
            "Limestone" => (new Color(.46f, .425f, .35f), 0f, .19f),
            "StoneEdge" => (new Color(.58f, .52f, .42f), 0f, .23f),
            "Eye" => (new Color(.095f, .075f, .052f), .22f, .58f),
            _ => throw new InvalidOperationException("Unexpected material " + name)
        };
        if (!material)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            material = new Material(shader) { name = "M_Ending_" + name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", tint);
        material.SetFloat("_Metallic", metal);
        material.SetFloat("_Smoothness", gloss);
        if (name != "Eye") material.SetTexture("_BaseMap", WeatheringTexture());
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Texture2D WeatheringTexture()
    {
        string path = Art + "T_Ending_Patina_1K.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing) return existing;
        const int size = 1024;
        var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
        var pixels = new Color32[size * size];
        float TileNoise(float u, float v, float cell, float seed)
        {
            float a = Mathf.Lerp(Mathf.PerlinNoise(seed + u*cell, v*cell),
                Mathf.PerlinNoise(seed + (u-1f)*cell, v*cell), u);
            float b = Mathf.Lerp(Mathf.PerlinNoise(seed + u*cell, (v-1f)*cell),
                Mathf.PerlinNoise(seed + (u-1f)*cell, (v-1f)*cell), u);
            return Mathf.Lerp(a, b, v);
        }
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = x / (float)size, v = y / (float)size;
            float streak = TileNoise(u, v, 8f, 13.7f);
            float pores = TileNoise(u, v, 62f, 31.6f);
            float pitting = Mathf.SmoothStep(0f, .09f, Mathf.InverseLerp(.38f, .06f, pores));
            float value = .74f + (streak - .2f) * .36f + (pores - .5f) * .17f - pitting;
            byte shade = (byte)Mathf.RoundToInt(Mathf.Clamp01(value) * 255f);
            pixels[y*size+x] = new Color32(shade, shade, shade, 255);
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.mipmapEnabled = true;
        importer.maxTextureSize = size;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static Transform AddFill(string name, Transform parent, Vector3 position, Color color, float intensity, float range)
    {
        var tr = Group(name, parent);
        tr.localPosition = position;
        var light = tr.gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;
        return tr;
    }
}
