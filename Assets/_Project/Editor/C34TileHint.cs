using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Dấu báo ô đất nâng được cho các ô nằm dưới đáy hồ C4. Chạy lại được nhiều lần.
public static class C34TileHint
{
    const string Art = "Assets/_Project/Art/Chapter03_04/Arrow/", Pf = "Assets/_Project/Prefabs/Chapter03_04/Arrow/PF_DauHieu_NangDat.prefab", Child = "DauHieu_NangDat";
    static T Load<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);

    static string BuildPrefab()
    {
        string fbx = Art + "Models/TileHint_AnNui.fbx"; var mi = (ModelImporter)AssetImporter.GetAtPath(fbx);
        mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.animationType = ModelImporterAnimationType.None; mi.importAnimation = false; mi.isReadable = false; mi.addCollider = false; mi.SaveAndReimport();
        ColorUtility.TryParseHtmlString("#F28C28", out Color amber);

        // viền vuông mảnh, hai mặt, trong suốt
        string rp = Art + "Models/M_TileHint_Ring.asset"; var mesh = Load<Mesh>(rp); if (!mesh) { mesh = new Mesh { name = "TileHint_Ring" }; AssetDatabase.CreateAsset(mesh, rp); }
        Vector2[] o = { new(-.98f, -.98f), new(-.98f, .98f), new(.98f, .98f), new(.98f, -.98f) }; var v = new Vector3[16]; var t = new int[48];
        for (int i = 0; i < 4; i++)
        {
            v[i] = new Vector3(o[i].x, 0, o[i].y); v[i + 4] = new Vector3(o[i].x * .965f, 0, o[i].y * .965f); v[i + 8] = v[i]; v[i + 12] = v[i] + Vector3.up * .035f; int j = (i + 1) % 4, k = i * 12;
            new[] { i, j, j + 4, i, j + 4, i + 4, i + 8, j + 8, j + 12, i + 8, j + 12, i + 12 }.CopyTo(t, k);
        }
        mesh.Clear(); mesh.vertices = v; mesh.triangles = t; mesh.RecalculateNormals(); mesh.RecalculateBounds(); EditorUtility.SetDirty(mesh);
        string mp = Art + "Materials/M_TileHint_Ring.mat"; var ringMat = Load<Material>(mp); if (!ringMat) { ringMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(ringMat, mp); }
        ringMat.SetFloat("_Surface", 1); ringMat.SetFloat("_Blend", 0); ringMat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); ringMat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); ringMat.SetFloat("_ZWrite", 0); ringMat.SetFloat("_Cull", 0);
        ringMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); ringMat.SetOverrideTag("RenderType", "Transparent"); ringMat.renderQueue = 3100; ringMat.SetColor("_BaseColor", amber); EditorUtility.SetDirty(ringMat);

        var root = new GameObject("PF_DauHieu_NangDat"); var src = Load<GameObject>(fbx).GetComponentInChildren<MeshFilter>();
        var marker = new GameObject("ChomNui"); marker.transform.SetParent(root.transform, false);
        var body = new GameObject("Mesh"); body.transform.SetParent(marker.transform, false); body.transform.localRotation = src.transform.rotation; body.transform.localScale = src.transform.lossyScale;
        body.AddComponent<MeshFilter>().sharedMesh = src.sharedMesh; var mr = body.AddComponent<MeshRenderer>(); mr.sharedMaterials = new[] { Load<Material>("Assets/_Project/Materials/Chapter03_04/M34R_KarstWet.mat"), Load<Material>(Art + "Materials/M_Arrow_Glow_C3.mat") }; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var rg = new GameObject("VienSang"); rg.transform.SetParent(root.transform, false); rg.transform.localPosition = new Vector3(0, .14f, 0); rg.AddComponent<MeshFilter>().sharedMesh = mesh; var rr = rg.AddComponent<MeshRenderer>(); rr.sharedMaterial = ringMat; rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; rr.enabled = false;
        var so = new SerializedObject(root.AddComponent<EarthTileHint>()); so.FindProperty("marker").objectReferenceValue = mr; so.FindProperty("ring").objectReferenceValue = rr; so.FindProperty("glow").colorValue = amber.linear * 2.2f; so.FindProperty("ringColor").colorValue = new Color(amber.r * 1.6f, amber.g * 1.6f, amber.b * 1.6f, .95f); so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, Pf); Object.DestroyImmediate(root); AssetDatabase.SaveAssets(); return "prefab";
    }

    [MenuItem("Tools/Son Doong/C3-C4/Dau hieu o dat duoi nuoc (scene 05)")]
    public static string Install()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (Application.isPlaying || !scene.name.StartsWith("05_")) return "Chỉ dùng cho scene 05, ngoài Play Mode.";
        BuildPrefab(); int n = 0;
        foreach (var tile in Object.FindObjectsByType<EarthTile>(FindObjectsInactive.Include).Where(x => x.name.StartsWith("Tile_P")))
        {
            var old = tile.transform.Find(Child); if (old) Object.DestroyImmediate(old.gameObject);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Pf), tile.transform); go.name = Child; go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity; go.transform.localScale = new Vector3(tile.Footprint.x / 2f, 1, tile.Footprint.y / 2f);
            var so = new SerializedObject(go.GetComponent<EarthTileHint>()); so.FindProperty("tile").objectReferenceValue = tile; so.ApplyModifiedPropertiesWithoutUndo(); n++;
        }
        EditorSceneManager.MarkSceneDirty(scene); return n + " dấu hiệu";
    }
}
