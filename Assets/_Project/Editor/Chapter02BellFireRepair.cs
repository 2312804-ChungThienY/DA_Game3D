using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public static class Chapter02BellFireRepair
{
    const string ScenePath = "Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    const string Marker = "ENV_C2_BellFireRepair_Nov11";
    static T[] All<T>(Scene scene) where T : Component => scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<T>(true)).ToArray();

    public static string Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || scene.isDirty || EditorApplication.isPlaying || SceneManager.sceneCount != 1 ||
            PrefabStageUtility.GetCurrentPrefabStage() != null)
            throw new InvalidOperationException("A clean, stopped, single C2 scene is required.");
        if (All<Transform>(scene).Any(t => t.name == Marker)) throw new InvalidOperationException("Bell/fire repair already applied.");
        var bells = All<SequenceInputNode>(scene).Where(x => x.name.StartsWith("Bell_")).OrderBy(x => x.name).ToArray();
        var checkpoints = All<CheckpointAltar>(scene).OrderBy(x => x.CheckpointId).ToArray();
        if (bells.Length != 3 || checkpoints.Length != 2 || checkpoints.Any(x => !x.transform.Find("VIS_Checkpoint_Lotus")))
            throw new InvalidOperationException("Unexpected C2 bell/checkpoint layout.");
        var fireMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter01Revision/Particle_Fire.mat");
        var woodMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter01Revision/Fire_Wood.mat");
        var ashMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter01Revision/Fire_Ash.mat");
        var wood = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Vendor/Imported/A16 - Survival Pack/FBX/WoodLog.fbx");
        if (!fireMaterial || !woodMaterial || !ashMaterial || !wood)
            throw new InvalidOperationException("Missing existing C1 fire materials or A16 WoodLog.");
        const string backup = "SourceAssets/SceneBackups/C2Approved/BeforeBellFire_2026-11-11/03_GiengTroiChimLac.unity";
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(backup));
        if (!EditorSceneManager.SaveScene(scene, backup, true)) throw new InvalidOperationException("C2 backup failed.");

        foreach (var bell in bells)
        {
            var collider = bell.GetComponentInChildren<SphereCollider>(true);
            var model = bell.transform.Find("VIS_User_BronzeBell");
            if (!collider || !model || collider.transform.name != "Bell" || collider.gameObject.layer != 8 ||
                Mathf.Abs(collider.transform.localPosition.y - 1.35f) > .03f)
                throw new InvalidOperationException("Unexpected C2 bell collider: " + bell.name);
            // The former collider sits near the frame top, above the bronze bell body.
            Undo.RecordObject(collider.transform, "Align C2 bell interaction collider");
            Undo.RecordObject(collider, "Size C2 bell interaction collider");
            collider.transform.localPosition = new Vector3(0f, -1.2f, 0f);
            collider.radius = .72f;
            collider.center = Vector3.zero;
        }

        foreach (var checkpoint in checkpoints)
        {
            var lotus = checkpoint.transform.Find("VIS_Checkpoint_Lotus");
            Undo.RecordObject(lotus.gameObject, "Replace C2 checkpoint lotus with fire");
            lotus.gameObject.SetActive(false);
            CreateFire(scene, checkpoint, wood, woodMaterial, ashMaterial, fireMaterial);
        }
        var marker = new GameObject(Marker);
        Undo.RegisterCreatedObjectUndo(marker, "Mark C2 bell and checkpoint fire repair");
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("C2 scene save failed.");
        return "Aligned 3 bell sphere colliders with the bronze bodies and replaced 2 checkpoint lotus visuals with animated C1-style fires; IDs, spawn points and puzzle controller retained.";
    }

    static void CreateFire(Scene scene, CheckpointAltar checkpoint, GameObject wood, Material woodMaterial, Material ashMaterial, Material fireMaterial)
    {
        var root = new GameObject("VIS_C2_Checkpoint_BurningFire");
        Undo.RegisterCreatedObjectUndo(root, "Create C2 checkpoint fire");
        root.transform.SetParent(checkpoint.transform, false);
        root.transform.localPosition = Vector3.up * .92f;
        root.layer = 2;

        var ash = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Undo.RegisterCreatedObjectUndo(ash, "Create C2 fire ash bed");
        ash.name = "Fire_AshBed"; ash.layer = 2;
        ash.transform.SetParent(root.transform, false);
        ash.transform.localPosition = Vector3.zero;
        ash.transform.localScale = new Vector3(.30f, .013f, .30f);
        ash.GetComponent<Renderer>().sharedMaterial = ashMaterial;
        UnityEngine.Object.DestroyImmediate(ash.GetComponent<Collider>());

        for (int i = 0; i < 3; i++)
        {
            var log = (GameObject)PrefabUtility.InstantiatePrefab(wood, scene);
            Undo.RegisterCreatedObjectUndo(log, "Place C2 checkpoint hearth log");
            log.name = "Hearth_Log_" + i;
            log.transform.SetParent(root.transform, false);
            log.transform.localPosition = new Vector3(0f, .035f + i * .012f, 0f);
            log.transform.localRotation = Quaternion.Euler(0f, i * 60f, 0f);
            log.transform.localScale = Vector3.one * .10f;
            foreach (var r in log.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = woodMaterial;
            foreach (var c in log.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            foreach (var t in log.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
        }

        var flames = Particle(root.transform, "Fire_Flames", new Vector3(0f, .12f, 0f), fireMaterial);
        var main = flames.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.55f, .90f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(.40f, .78f);
        main.startSize = new ParticleSystem.MinMaxCurve(.12f, .23f);
        main.startColor = new Color(1f, .66f, .25f, .88f);
        main.maxParticles = 60;
        main.gravityModifier = -.07f;
        var emission = flames.emission; emission.rateOverTime = 34f;
        var shape = flames.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.radius = .13f; shape.angle = 8f; shape.rotation = new Vector3(-90f, 0f, 0f);
        var renderer = flames.GetComponent<ParticleSystemRenderer>(); renderer.renderMode = ParticleSystemRenderMode.Stretch; renderer.lengthScale = 1.8f; renderer.velocityScale = .25f;

        var embers = Particle(root.transform, "Fire_Embers", new Vector3(0f, .16f, 0f), fireMaterial);
        main = embers.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.38f, .72f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(.35f, .90f);
        main.startSize = new ParticleSystem.MinMaxCurve(.025f, .055f);
        main.startColor = new Color(1f, .52f, .13f, .92f);
        main.maxParticles = 20;
        emission = embers.emission; emission.rateOverTime = 5f;
        shape = embers.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.radius = .15f; shape.angle = 12f; shape.rotation = new Vector3(-90f, 0f, 0f);

        var prior = checkpoint.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Checkpoint_Flame");
        if (prior)
        {
            var oldParticles = prior.GetComponent<ParticleSystem>();
            if (oldParticles) { Undo.RecordObject(oldParticles, "Retire old C2 checkpoint flame"); oldParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); oldParticles.GetComponent<ParticleSystemRenderer>().enabled = false; }
            var light = prior.GetComponent<Light>();
            if (light) { Undo.RecordObject(light, "Retune checkpoint fire light"); light.color = new Color(1f, .52f, .18f); light.intensity = 2.2f; light.range = 3.5f; }
        }
        else
        {
            var light = root.AddComponent<Light>();
            light.type = LightType.Point; light.color = new Color(1f, .52f, .18f); light.intensity = 2.2f; light.range = 3.5f; light.shadows = LightShadows.None;
        }
    }

    static ParticleSystem Particle(Transform parent, string name, Vector3 localPosition, Material material)
    {
        var go = new GameObject(name); Undo.RegisterCreatedObjectUndo(go, "Create C2 checkpoint particle");
        go.transform.SetParent(parent, false); go.transform.localPosition = localPosition; go.layer = 2;
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main; main.loop = true; main.playOnAwake = true; main.simulationSpace = ParticleSystemSimulationSpace.Local;
        var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = material; renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
        return ps;
    }
}
