using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Chapter01SonDoongCavePass
{
    const string ScenePath = "Assets/_Project/Scenes/02_HangLinhMach.unity";
    const string ArtPath = "Assets/_Project/Art/Chapter01GiengTroi/";
    static readonly Vector2[] ZonePattern = {
        new Vector2(-.55f,-.55f), new Vector2(-.63f,.18f), new Vector2(-.28f,.65f),
        new Vector2(.37f,.60f), new Vector2(.66f,.20f), new Vector2(.58f,-.48f),
        new Vector2(.08f,-.67f), new Vector2(-.72f,-.19f), new Vector2(-.25f,-.25f),
        new Vector2(.30f,-.30f), new Vector2(.72f,.50f), new Vector2(-.45f,.42f)
    };

    public static string Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || scene.isDirty || EditorApplication.isPlaying || SceneManager.sceneCount != 1 ||
            PrefabStageUtility.GetCurrentPrefabStage() != null)
            throw new InvalidOperationException("Clean stopped single C1 scene required.");
        var expanded = scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<Transform>(true))
            .Single(x => x.name == "ENV_C1_ExpandedWorld");
        if (expanded.GetComponentsInChildren<Transform>(true).Any(x => x.name == "VIS_SonDoong_Dripstone"))
            throw new InvalidOperationException("C1 cave pass already applied.");
        var roofs = expanded.GetComponentsInChildren<MeshCollider>(true)
            .Where(x => x.gameObject.activeInHierarchy &&
                (x.name.StartsWith("CaveVault_Skylight_") || x.name.StartsWith("Winding_CaveShell_")))
            .ToDictionary(x => x.name, x => x);
        var high = AssetDatabase.LoadAssetAtPath<Mesh>(ArtPath + "Stalactite_High.asset");
        var low = AssetDatabase.LoadAssetAtPath<Mesh>(ArtPath + "Stalactite_Low.asset");
        var light = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter01GiengTroi/M_GT_Limestone_Light.mat");
        var shadow = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter01GiengTroi/M_GT_Limestone_Shadow.mat");
        if (!high || !low || !light || !shadow) throw new InvalidOperationException("Existing C1 dripstone art missing.");
        var zoneNames = new[] { "ENV_02_VuonReu", "ENV_03_DienTrong", "ENV_04_HanhLangQuang", "ENV_05_DanKimQuy" };
        var linkNames = new[] { "LINK_2", "LINK_3", "LINK_4" };
        var counts = new int[7];
        for (int i = 0; i < 4; i++)
        {
            var roof = roofs["CaveVault_Skylight_" + (i + 1)];
            var parent = expanded.GetComponentsInChildren<Transform>(true).Single(x => x.name == zoneNames[i]);
            var group = Group(parent);
            foreach (var q in ZonePattern)
            {
                if (counts[i] == 8) break;
                var b = roof.bounds;
                float x = b.center.x + q.x * b.extents.x, z = b.center.z + q.y * b.extents.z;
                if (!roof.Raycast(new Ray(new Vector3(x, 2, z), Vector3.up), out var hit, 35)) continue;
                float height = 3.3f + (counts[i] * 7 % 6) * .43f;
                Place(group, hit.point, height, .82f + (counts[i] * 3 % 5) * .13f,
                    i * 10 + counts[i], high, low, (counts[i] % 3 == 0) ? shadow : light);
                counts[i]++;
            }
            if (counts[i] != 8) throw new InvalidOperationException("Insufficient ceiling hits in " + zoneNames[i]);
        }
        var linkPoints = new[] {
            new[] { new Vector2(21.7f,115.2f), new Vector2(19.8f,101.8f), new Vector2(-4.4f,119.6f) },
            new[] { new Vector2(-13.4f,170f), new Vector2(-15.5f,183.6f), new Vector2(20.8f,189.6f) },
            new[] { new Vector2(29.2f,243.7f), new Vector2(8.0f,261.5f) }
        };
        for (int i = 0; i < 3; i++)
        {
            var roof = roofs["Winding_CaveShell_" + (i + 1)];
            var parent = expanded.GetComponentsInChildren<Transform>(true).Single(x => x.name.StartsWith(linkNames[i]));
            var group = Group(parent);
            for (int j = 0; j < linkPoints[i].Length; j++)
            {
                var p = linkPoints[i][j];
                if (!roof.Raycast(new Ray(new Vector3(p.x, 2, p.y), Vector3.up), out var hit, 35))
                    throw new InvalidOperationException("No link ceiling at " + p);
                float height = Mathf.Min(2.6f + .22f * j, hit.point.y - 5.2f);
                Place(group, hit.point, height, .64f + .1f * j, 40 + i * 4 + j,
                    high, low, j == 1 ? shadow : light);
                counts[4 + i]++;
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("C1 cave pass save failed.");
        return "C1 saved: " + string.Join(",", counts) + " new LOD dripstones across four zones and three links; no new colliders.";
    }

    static Transform Group(Transform parent)
    {
        var go = new GameObject("VIS_SonDoong_Dripstone");
        Undo.RegisterCreatedObjectUndo(go, "Add C1 cave dripstones");
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static void Place(Transform parent, Vector3 ceiling, float height, float width, int seed,
        Mesh high, Mesh low, Material material)
    {
        if (height < 1.8f || ceiling.y - height < 4.8f)
            throw new InvalidOperationException("Camera clearance failed at " + ceiling);
        var root = new GameObject("Stalactite_" + seed.ToString("00"));
        Undo.RegisterCreatedObjectUndo(root, "Add C1 dripstone");
        root.transform.SetParent(parent, true);
        root.transform.position = ceiling + Vector3.up * .14f;
        root.transform.rotation = Quaternion.Euler(0, seed * 47, 0);
        root.transform.localScale = new Vector3(width, height, width);
        root.layer = LayerMask.NameToLayer("Environment");
        var a = new GameObject("LOD0"); a.transform.SetParent(root.transform, false);
        var b = new GameObject("LOD1"); b.transform.SetParent(root.transform, false);
        a.layer = b.layer = root.layer;
        a.AddComponent<MeshFilter>().sharedMesh = high;
        b.AddComponent<MeshFilter>().sharedMesh = low;
        var ar = a.AddComponent<MeshRenderer>(); ar.sharedMaterial = material;
        var br = b.AddComponent<MeshRenderer>(); br.sharedMaterial = material;
        var lod = root.AddComponent<LODGroup>(); lod.fadeMode = LODFadeMode.CrossFade;
        lod.SetLODs(new[] { new LOD(.22f, new Renderer[] { ar }), new LOD(.045f, new Renderer[] { br }) });
        lod.RecalculateBounds();
    }
}
