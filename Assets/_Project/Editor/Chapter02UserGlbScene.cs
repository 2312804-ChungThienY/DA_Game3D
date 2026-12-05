using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Chapter02UserGlbScene
{
    private const string ScenePath = "Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    private const string Snapshot = "SourceAssets/SceneBackups/C2Approved/BeforeUserGLB_2026-11-11/03_GiengTroiChimLac_UnsavedSnapshot.unity";
    private const string Prefabs = "Assets/_Project/Prefabs/Environment/Chapter02/UserGLB/";
    private const string Marker = "ENV_C2_UserGLB_Nov11";

    private static T[] All<T>(Scene scene) where T : Component => scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
    private static bool SameBytes(string a, string b)
    {
        using var sha = SHA256.Create();
        using var first = File.OpenRead(a);
        using var second = File.OpenRead(b);
        return sha.ComputeHash(first).SequenceEqual(sha.ComputeHash(second));
    }
    private static GameObject Prefab(string name)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");
        if (!prefab) throw new InvalidOperationException("Missing prepared C2 GLB prefab: " + name);
        return prefab;
    }
    private static void HideRenderers(Transform parent)
    {
        foreach (var renderer in parent.GetComponentsInChildren<Renderer>(true)) renderer.enabled = false;
    }

    public static string Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || EditorApplication.isPlaying || SceneManager.sceneCount != 1 ||
            PrefabStageUtility.GetCurrentPrefabStage() != null) throw new InvalidOperationException("Expected the single dirty stopped C2 scene.");
        if (All<Transform>(scene).Any(t => t.name == Marker)) throw new InvalidOperationException("C2 user GLB scene pass already applied.");
        if (!File.Exists(Snapshot)) throw new InvalidOperationException("Missing preserved dirty scene snapshot.");
        // The Editor reloaded after a domain reload and lost one unsaved exit transform.
        // The captured snapshot differs from the current disk scene only in that transform.
        // Restore the captured gate position before changing its visual ring.
        var exit = All<ChapterExit>(scene).Single();
        if (Vector3.Distance(exit.transform.position, new Vector3(-6.42f, 18f, 20.29f)) > .05f)
            throw new InvalidOperationException("Exit gate changed since snapshot review; inspect before applying.");
        var halo = All<Transform>(scene).Single(t => t.name == "VIS_Exit_JadeHalo");
        var line = halo.GetComponent<LineRenderer>();
        if (!line || !line.useWorldSpace) throw new InvalidOperationException("Unexpected C2 exit halo state.");

        var marker = new GameObject(Marker);
        Undo.RegisterCreatedObjectUndo(marker, "C2 user GLB replacement marker");

        Undo.RecordObject(exit.transform, "Preserve approved exit gate position");
        exit.transform.position = new Vector3(-10f, 18f, 26f);
        exit.transform.rotation = new Quaternion(0f, -0.40107292f, 0f, 0.91604614f);
        Undo.RecordObject(halo, "Align exit circle to gate");
        Undo.RecordObject(line, "Align exit circle to gate");
        halo.position = exit.transform.position + exit.transform.up * 1.58f;
        halo.rotation = exit.transform.rotation;
        halo.localScale = new Vector3(1f / halo.parent.lossyScale.x, 1f / halo.parent.lossyScale.y, 1f / halo.parent.lossyScale.z);
        line.useWorldSpace = false;
        line.positionCount = 49;
        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = 2f * Mathf.PI * i / (line.positionCount - 1);
            line.SetPosition(i, new Vector3(1.02f * Mathf.Cos(angle), 1.33f * Mathf.Sin(angle), -.05f));
        }

        var cover = All<Transform>(scene).Single(t => t.name == "Bridge_Cover_Stone" && Vector3.Distance(t.position, new Vector3(15.25f, 18.95f, 30.10f)) < .15f);
        Undo.RecordObject(cover, "Clear square bridge gate");
        cover.position = new Vector3(17.35f, 18.95f, 28.10f);

        var bellPrefab = Prefab("PF_C2_User_BronzeBell");
        var bells = All<SequenceInputNode>(scene).Where(b => b.name.StartsWith("Bell_")).OrderBy(b => b.name).ToArray();
        if (bells.Length != 3) throw new InvalidOperationException("Expected exactly three C2 bells.");
        foreach (var bell in bells)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(bellPrefab, scene);
            Undo.RegisterCreatedObjectUndo(model, "Place user bronze bell");
            model.name = "VIS_User_BronzeBell";
            model.transform.SetParent(bell.transform, true);
            model.transform.position = bell.transform.position + Vector3.down * 1.44f;
            model.transform.rotation = bell.transform.rotation;
            model.transform.localScale = Vector3.one * .15f;
            foreach (var name in new[] { "Post", "Bell", "VIS_C2_BellFrame", "VIS_Bell_EngravedBronze" })
            {
                var old = bell.transform.Find(name);
                if (!old) throw new InvalidOperationException("Bell old visual missing: " + name);
                HideRenderers(old);
            }
            var glow = bell.transform.Find("VIS_WarmBellGlow")?.GetComponent<Light>();
            if (glow) { glow.intensity = 1.15f; glow.range = 3f; }
        }

        var featherPrefab = Prefab("PF_C2_User_AltarFeather");
        var altars = All<QuizPedestal>(scene).Where(p => p.name != "QuizPedestal_C2_P4").OrderBy(p => p.name).ToArray();
        if (altars.Length != 3) throw new InvalidOperationException("Expected three feather reward altars.");
        for (int i = 0; i < altars.Length; i++)
        {
            var closed = typeof(QuizPedestal).GetField("closedVisual", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(altars[i]) as GameObject;
            var preview = closed?.transform.Find("VIS_C2_RewardPreview");
            if (!preview) throw new InvalidOperationException("Reward preview missing: " + altars[i].name);
            foreach (var child in preview.GetComponentsInChildren<Transform>(true))
                if (child.name.StartsWith("Fragment_Feather_") || child.name.StartsWith("VIS_Feather_Fan")) HideRenderers(child);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(featherPrefab, scene);
            Undo.RegisterCreatedObjectUndo(model, "Place user altar feather");
            model.name = "VIS_User_PeacockFeather";
            model.transform.SetParent(preview, true);
            model.transform.position = preview.position + Vector3.down * .30f;
            model.transform.rotation = Quaternion.Euler(0, 15f * (i - 1), 0);
            model.transform.localScale = Vector3.one * .42f;
        }

        var floorPrefabs = new[] { Prefab("PF_C2_User_Floor_eagle"), Prefab("PF_C2_User_Floor_sparrow"), Prefab("PF_C2_User_Floor_fairy") };
        var inlays = All<Transform>(scene).Where(t => t.name == "Feather_Inlay" && t.parent && t.parent.name == "ART_C2_Environment" && t.gameObject.activeInHierarchy).OrderBy(t => t.position.y).ThenBy(t => t.position.x).ToArray();
        if (inlays.Length != 13) throw new InvalidOperationException("Expected thirteen C2 floor feather inlays, got " + inlays.Length);
        for (int i = 0; i < inlays.Length; i++)
        {
            var renderer = inlays[i].GetComponent<Renderer>();
            if (!renderer) throw new InvalidOperationException("Floor inlay renderer missing.");
            float length = Mathf.Clamp(Mathf.Max(renderer.bounds.size.x, renderer.bounds.size.z), .48f, 1.35f);
            renderer.enabled = false;
            var model = (GameObject)PrefabUtility.InstantiatePrefab(floorPrefabs[i % floorPrefabs.Length], scene);
            Undo.RegisterCreatedObjectUndo(model, "Place user floor feather");
            model.name = "VIS_User_FloorFeather_" + (i + 1).ToString("00");
            model.transform.SetParent(inlays[i].parent, true);
            model.transform.position = inlays[i].position + Vector3.up * .03f;
            model.transform.rotation = inlays[i].rotation;
            model.transform.localScale = Vector3.one * (length * 100f);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("C2 scene save failed.");
        if (scene.isDirty && !EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("C2 scene remained dirty after save.");
        return "C2 saved: west bridge cover moved aside; 3 user bronze bells, 3 user altar feathers, 13 user floor feathers; captured exit gate position restored and circle aligned locally.";
    }

    public static string FixPlacedScale()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || EditorApplication.isPlaying || scene.isDirty || SceneManager.sceneCount != 1 ||
            PrefabStageUtility.GetCurrentPrefabStage() != null) throw new InvalidOperationException("Expected clean stopped C2 scene.");
        if (All<Transform>(scene).Count(t => t.name == Marker) != 1) throw new InvalidOperationException("User GLB pass missing.");
        var exit = All<ChapterExit>(scene).Single();
        if (Vector3.Distance(exit.transform.position, new Vector3(-10f, 18f, 26f)) > .05f)
            throw new InvalidOperationException("Exit gate changed; preserve its current position.");
        var halo = All<Transform>(scene).Single(t => t.name == "VIS_Exit_JadeHalo");
        Undo.RecordObject(halo, "Keep exit circle inside arch");
        halo.localScale = new Vector3(1f / halo.parent.lossyScale.x, 1f / halo.parent.lossyScale.y, 1f / halo.parent.lossyScale.z);
        var floor = All<Transform>(scene).Where(t => t.name.StartsWith("VIS_User_FloorFeather_")).ToArray();
        if (floor.Length != 13) throw new InvalidOperationException("Expected thirteen user floor feathers.");
        foreach (var feather in floor)
        {
            Undo.RecordObject(feather, "Size floor feather to carved inlay");
            feather.localScale *= 100f;
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("C2 scale fix save failed.");
        return "Exit ring scale corrected inside arch; 13 floor feathers sized to their inlays; gate position unchanged.";
    }
}
