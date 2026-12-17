using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static C34ArtLibrary;

// Dựng đồ họa scene 04_ThanhDaSonTinh (C3) và 05_SongNgamThuyTinh (C4) theo
// "Hồ Sơ Kỹ Thuật Sản Xuất Đồ Họa 3D – Chương 3 & 4" + spec/chapters/C3, C4.
// Phạm vi: hình, collider tĩnh, ánh sáng, VFX, HUD. Chưa gắn script cơ chế C3/C4.
public static class C34SceneBuilder
{
    public const string Template = "Assets/_Project/Scenes/Template_Chapter.unity";
    public const string C3Scene = "Assets/_Project/Scenes/04_ThanhDaSonTinh.unity";
    public const string C4Scene = "Assets/_Project/Scenes/05_SongNgamThuyTinh.unity";
    const string Shared = "Assets/_Project/Prefabs/Shared/";
    const string HerbMat = "Assets/_Project/Materials/Blockout/";

    static readonly List<string> log = new List<string>();
    internal static void Log(string s) { log.Add(s); Debug.Log("[C34] " + s); }

    [MenuItem("Tools/Son Doong/C3-C4 Graphics/1. Materials + Importers + Prefabs")]
    public static void SetupAssets()
    {
        log.Clear();
        SetupMaterials(Log);
        ConfigureImporters(Log);
        BuildPrefabs(Log);
        AssetDatabase.SaveAssets();
    }

    // Trích hình bia, lửa trại, lá cẩm, linh chi từ C1/C2 thành prefab chỉ-hình để 4 chương đồng nhất.
    // Mở C1/C2 dạng additive rồi đóng, không lưu.
    [MenuItem("Tools/Son Doong/C3-C4 Graphics/1b. Extract shared C1-C2 visuals")]
    public static void ExtractShared()
    {
        Folder(PrefabDir);
        Extract("Assets/_Project/Scenes/02_HangLinhMach.unity", new[] { "Campfire_Placeholder", "CP_KimQuy" }, new[] { "Campfire", "CheckpointPedestal" });
        Extract("Assets/_Project/Scenes/03_GiengTroiChimLac.unity", new[] { "Lore_C2_P1", "Pickup_c2_la_cam_02", "Pickup_c2_linh_chi_02" }, new[] { "Stele", "LaCam", "LinhChi" });
        AssetDatabase.SaveAssets();
    }

    static void Extract(string scenePath, string[] names, string[] outs)
    {
        var sc = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
        try
        {
            var all = sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
            for (int i = 0; i < names.Length; i++)
            {
                var src = all.First(t => t.name == names[i]);
                var go = UnityEngine.Object.Instantiate(src.gameObject, src.parent);
                go.SetActive(true);
                foreach (var t in go.GetComponentsInChildren<Transform>(true).Where(t => t != go.transform).ToArray())
                    if (t && (!t.gameObject.activeSelf || t.GetComponent<TMPro.TMP_Text>() || t.GetComponent<Canvas>())) UnityEngine.Object.DestroyImmediate(t.gameObject);
                foreach (var r in go.GetComponentsInChildren<Renderer>(true).Where(r => !r.enabled).ToArray())
                { var mf = r.GetComponent<MeshFilter>(); UnityEngine.Object.DestroyImmediate(r); if (mf) UnityEngine.Object.DestroyImmediate(mf); }
                StripScripts(go);
                go.transform.SetParent(null, true);
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                go.name = "PF_C34_Shared_" + outs[i];
                PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{go.name}.prefab");
                var b = C34ArtLibrary.Bounds(go);
                Log($"{go.name}: {b.size:F2} đáy y={b.min.y:F2} renderers={go.GetComponentsInChildren<Renderer>().Length}");
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
        finally { EditorSceneManager.CloseScene(sc, true); }
    }

    [MenuItem("Tools/Son Doong/C3-C4 Graphics/2. Build 04_ThanhDaSonTinh")]
    public static void BuildC3Menu() => BuildC3();

    [MenuItem("Tools/Son Doong/C3-C4 Graphics/3. Build 05_SongNgamThuyTinh")]
    public static void BuildC4Menu() => BuildC4();

    // ------------------------------------------------------------------ scene shell
    internal static void OpenOrCreate(string path)
    {
        if (!System.IO.File.Exists(path))
        {
            if (!AssetDatabase.CopyAsset(Template, path)) throw new Exception("Không sao chép được Template_Chapter.");
        }
        EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        // Dọn phần do builder này tạo ở lần trước (chỉ các root C34_*), giữ nguyên phần template.
        foreach (string n in new[] { "World_Geometry", "Gameplay", "Lighting", "UI" })
        {
            var root = GameObject.Find(n);
            if (!root) continue;
            foreach (var t in root.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("C34_")).ToArray())
                if (t) UnityEngine.Object.DestroyImmediate(t.gameObject);
        }
    }

    internal static Transform Root(string parent, string name)
    {
        var p = GameObject.Find(parent);
        return Group(name, p.transform).transform;
    }

    internal static void KillZone(Vector3 center, Vector3 size)
    {
        var kz = BuilderUtil.FindInScene("KillZone");
        if (!kz)
        {
            kz = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Shared + "PF_KillZone.prefab"), GameObject.Find("Gameplay").transform);
            kz.name = "KillZone";
        }
        kz.transform.position = center;
        var box = kz.GetComponent<BoxCollider>();
        if (box) { box.size = size; box.center = Vector3.zero; }
        kz.transform.localScale = Vector3.one;
    }

    // pos.y của Herb tính theo tâm khối nhặt (sàn + 0,35).
    internal static GameObject Herb(Transform parent, Vector3 pos, bool linhChi, string name)
        => OnFloor(linhChi ? "Shared_LinhChi" : "Shared_LaCam", parent, pos + Vector3.down * 0.35f, 0f, name);

    internal static void Stele(Transform parent, Vector3 pos, float yaw, string name) => OnFloor("Shared_Stele", parent, pos, yaw, name);

    internal static void QuizPed(Transform parent, Vector3 pos, float yaw, string name)
    {
        var root = Group(name, parent).transform;
        root.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        var fbx = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Chapter01Revision/Models/Pedestal_A24.fbx"), root);
        var b = C34ArtLibrary.Bounds(fbx);
        fbx.transform.localScale *= 1.05f / b.size.y;
        b = C34ArtLibrary.Bounds(fbx);
        fbx.transform.position += pos - new Vector3(b.center.x, b.min.y, b.center.z);
        foreach (var r in fbx.GetComponentsInChildren<Renderer>()) r.sharedMaterials = r.sharedMaterials.Select(_ => M("M34_WeatheredLime")).ToArray();
        var box = root.gameObject.AddComponent<BoxCollider>(); box.center = new Vector3(0, 0.52f, 0); box.size = new Vector3(0.9f, 1.05f, 0.9f);
        root.gameObject.layer = LayerMask.NameToLayer("Environment");
    }

    static GameObject OnFloor(string model, Transform parent, Vector3 floor, float yaw, string name)
    {
        var go = Place(model, parent, floor, yaw, 1f, name, false);
        var rs = go.GetComponentsInChildren<Renderer>().Where(r => !(r is ParticleSystemRenderer)).ToArray();
        if (rs.Length > 0) go.transform.position += Vector3.up * (floor.y - rs.Min(r => r.bounds.min.y));
        return go;
    }

    internal static void Campfire(Transform parent, Vector3 pos, string name)
    {
        var go = OnFloor("Shared_Campfire", parent, pos, 0f, name);
        if (!go.GetComponentInChildren<ParticleSystem>(true)) Fire(go.transform, pos + Vector3.up * 0.3f, 0.9f);
    }

    internal static GameObject Relic(string model, Transform parent, Vector3 pos, float yaw, string glowHex, float scale = 1f)
    {
        var go = Place(model, parent, pos, yaw, scale, null, false);
        PointLight("Light_" + model, go.transform, pos + Vector3.up * 0.3f, glowHex, 4f, 1.6f);
        return go;
    }

    internal static void Pedestal(Transform parent, Vector3 pos, string mat = null)
    {
        var p = Place("C3_Column", parent, pos, 0f);
        p.transform.localScale = new Vector3(1.05f, 0.27f, 1.05f);
    }

    // ================================================================== CHƯƠNG 3
    public static void BuildC3()
    {
        log.Clear();
        OpenOrCreate(C3Scene);
        var world = Root("World_Geometry", "C34_C3_World");
        var props = Root("Gameplay", "C34_C3_Props");
        var lights = Root("Lighting", "C34_C3_Lights");
        KeepOut.Clear();
        Keep(-8, 0, -8, 8, 8, 8.6f); Keep(-6, -11, 8.6f, 6, 8, 28.6f); Keep(-2, -2, 28, 2, 6, 33);
        Keep(-7, -2, 32.6f, 7, 6, 46); Keep(1, -2, 46, 6, 3, 47); Keep(-5, -2, 46.6f, 5, 6, 72); Keep(1.8f, -12, 57, 5, 0, 66);
        Keep(-5.2f, -4, 72, -1.8f, 5, 77); Keep(-9, -4, 76, 9, 6, 94);
        string[] rocks = { "CaveRock_A", "CaveRock_B", "CaveRock_A" };

        // ---------------- P1 Cổng Thành Đá: X −8..8, Z −8..8, y 0, tường 8 m
        var p1 = Group("Room_P1_CongThanhDa", world).transform;
        Solid("Floor_P1", p1, new Vector3(-8, -1, -8), new Vector3(8, 0, 8.6f));
        Block("Slab_P1", p1, new Vector3(-8.45f, -0.35f, -8), new Vector3(8.45f, -0.02f, 8.6f), "M34_C3_Floor", false);
        FloorTiles(p1, -8, 8, -8, 8, 0, 31, (i, j) => (i == 5 && (j == 5 || j == 6)) || (i >= 5 && i <= 6 && j == 7));
        WallLine(p1, "C3_Wall_2x4", new Vector3(-8, 0, -8.3f), new Vector3(8, 0, -8.3f), 2, 0);
        WallLine(p1, "C3_Wall_2x4", new Vector3(-8.3f, 0, -8), new Vector3(-8.3f, 0, 8), 2, 90);
        WallLine(p1, "C3_Wall_2x4", new Vector3(8.3f, 0, -8), new Vector3(8.3f, 0, 8), 2, -90);
        WallLine(p1, "C3_Wall_2x4", new Vector3(-8, 0, 8.3f), new Vector3(-3.4f, 0, 8.3f), 2, 180);
        WallLine(p1, "C3_Wall_2x4", new Vector3(3.4f, 0, 8.3f), new Vector3(8, 0, 8.3f), 2, 180);
        foreach (var c in new[] { new Vector3(-8.3f, 0, -8.3f), new Vector3(8.3f, 0, -8.3f), new Vector3(-8.3f, 0, 8.3f), new Vector3(8.3f, 0, 8.3f) })
            for (int r = 0; r < 2; r++) Place("C3_Wall_Corner", p1, c + Vector3.up * 4 * r);
        Solid("Wall_P1_S", p1, new Vector3(-8.6f, 0, -8.6f), new Vector3(8.6f, 9, -8));
        Solid("Wall_P1_W", p1, new Vector3(-8.6f, 0, -8.6f), new Vector3(-8, 9, 8.6f));
        Solid("Wall_P1_E", p1, new Vector3(8, 0, -8.6f), new Vector3(8.6f, 9, 8.6f));
        Solid("Wall_P1_NW", p1, new Vector3(-8.6f, 0, 8), new Vector3(-2.1f, 9, 8.6f));
        Solid("Wall_P1_NE", p1, new Vector3(2.1f, 0, 8), new Vector3(8.6f, 9, 8.6f));
        Place("C3_Arch_Gateway_4m", p1, new Vector3(0, 0, 8.3f), 180, 1.4f, "Gate_P1_SunArch");
        Place("C3_SunEmblem", p1, new Vector3(0, 7.75f, 7.55f), 180, 1.3f, "Emblem_P1_Sun");
        // Gờ 2 m (X 2..6, Z 6..8) — 2 ô đất (3,·,3) và (3,·,5) dựng bậc lên gờ
        Solid("Ledge_P1", p1, new Vector3(2, 0, 6), new Vector3(6, 2, 8));
        WallLine(p1, "C3_Wall_2x4", new Vector3(2, 0, 5.9f), new Vector3(6, 0, 5.9f), 1, 180);
        foreach (Transform t in p1) if (t.name.StartsWith("PF_C34_C3_Wall_") && Mathf.Abs(t.position.z - 5.9f) < 0.01f) t.localScale = new Vector3(1, 0.5f, 1);
        FloorTiles(p1, 2, 6, 6, 8, 2, 32, null, "C3_FloorTile_2x2", null);
        Place("C3_RuneTile_2x2", props, new Vector3(3, 0, 3), 0, 1, "Tile_P1_1", false);
        Place("C3_RuneTile_2x2", props, new Vector3(3, 0, 5), 0, 1, "Tile_P1_2", false);
        Pedestal(props, new Vector3(0, 0, -2));
        Relic("C3_AnNui", props, new Vector3(0, 1.62f, -2), 180, "#F28C28").name = "Pickup_AnNui";
        Campfire(props, new Vector3(-5, 0, -5), "CP_C3_Start");
        Stele(props, new Vector3(-7.2f, 0, 2), 90, "Lore_C3_P1");
        QuizPed(props, new Vector3(5f, 2, 7f), 180, "QuizPedestal_C3_P1");
        Relic("C3_VanhNui_Frags", props, new Vector3(5f, 3.45f, 7f), 0, "#F28C28").name = "Fragment_VanhNui_Display";
        Herb(props, new Vector3(-6, 0.35f, 5.5f), false, "Pickup_c3_la_cam_01");
        Scatter(p1, "C3_MossTuft", 9, -7.6f, 7.6f, -7.6f, 7.6f, 0.01f, 101, 0.6f, 1.2f, p => Mathf.Abs(p.x) < 6.5f && Mathf.Abs(p.z) < 6.5f);
        Scatter(p1, "Rubble", 3, -7.5f, 7.5f, -7.5f, 7.5f, 0f, 102, 0.6f, 1f, p => Mathf.Abs(p.x) < 6.8f && Mathf.Abs(p.z) < 6.8f);
        CaveShell(p1, -8.5f, 8.5f, -8.5f, 8.6f, 0, 8, 12.5f, rocks, 11, true, -1.5f, 2.5f);
        LightShaft(lights, new Vector3(-1.6f, 15f, 1.2f), new Vector3(0.6f, 0f, -1.2f), 1.1f, "#FFE2B0", 0.22f);
        SpotLight("Light_P1_Crack", lights, new Vector3(-1.6f, 15f, 1.2f), new Vector3(0.6f, 0, -1.2f), "#FFE2B0", 26, 34, 9f);

        // ---------------- P2 Mỏ Cột Núi: X −6..6, Z 8.6..30, vực Z 17..23
        var p2 = Group("Room_P2_MoCotNui", world).transform;
        Solid("Floor_P2_South", p2, new Vector3(-6, -1, 8.6f), new Vector3(6, 0, 17));
        Solid("Floor_P2_North", p2, new Vector3(-6, -1, 23), new Vector3(6, 0, 28.6f));
        Block("Slab_P2_S", p2, new Vector3(-6.45f, -0.35f, 8.6f), new Vector3(6.45f, -0.02f, 17), "M34_C3_Floor", false);
        Block("Slab_P2_N", p2, new Vector3(-6.45f, -0.35f, 23), new Vector3(6.45f, -0.02f, 28.6f), "M34_C3_Floor", false);
        FloorTiles(p2, -6, 6, 9, 17, 0, 33);
        FloorTiles(p2, -6, 6, 23, 27, 0, 34);
        Block("Cliff_P2_S", p2, new Vector3(-6, -11, 16.6f), new Vector3(6, -0.3f, 17), "M34_Limestone");
        Block("Cliff_P2_N", p2, new Vector3(-6, -11, 23), new Vector3(6, -0.3f, 23.4f), "M34_Limestone");
        Block("ChasmBed_P2", p2, new Vector3(-6, -12, 17), new Vector3(6, -11, 23), "M34_Void");
        WallLine(p2, "C3_Wall_2x4", new Vector3(-6.3f, 0, 8.6f), new Vector3(-6.3f, 0, 28.6f), 2, 90);
        WallLine(p2, "C3_Wall_2x4", new Vector3(6.3f, 0, 8.6f), new Vector3(6.3f, 0, 28.6f), 2, -90);
        WallLine(p2, "C3_Wall_2x4", new Vector3(-6.3f, -10, 17), new Vector3(-6.3f, -10, 23), 3, 90);
        WallLine(p2, "C3_Wall_2x4", new Vector3(6.3f, -10, 17), new Vector3(6.3f, -10, 23), 3, -90);
        WallLine(p2, "C3_Wall_2x4", new Vector3(-6, 0, 28.9f), new Vector3(-2, 0, 28.9f), 2, 180);
        WallLine(p2, "C3_Wall_2x4", new Vector3(2, 0, 28.9f), new Vector3(6, 0, 28.9f), 2, 180);
        Solid("Wall_P2_W", p2, new Vector3(-6.6f, -12, 8.6f), new Vector3(-6, 9, 28.6f));
        Solid("Wall_P2_E", p2, new Vector3(6, -12, 8.6f), new Vector3(6.6f, 9, 28.6f));
        Solid("Wall_P2_NW", p2, new Vector3(-6.6f, -2, 28.6f), new Vector3(-2, 9, 29.2f));
        Solid("Wall_P2_NE", p2, new Vector3(2, -2, 28.6f), new Vector3(6.6f, 9, 29.2f));
        for (int k = 0; k < 3; k++)
        {
            float z = 18 + 2 * k;
            Place("C3_RuneTile_2x2", props, new Vector3(0, -2, z), 0, 1, "Tile_P2_" + (k + 1), false);
            Block("TileStem_P2_" + (k + 1), p2, new Vector3(-0.85f, -11, z - 0.85f), new Vector3(0.85f, -2.6f, z + 0.85f), "M34_Limestone");
            Place("CaveRock_B", p2, new Vector3(0, -9.5f, z), k * 70, 1.4f);
        }
        foreach (var b in new[] { new Vector3(-4.6f, 0, 16), new Vector3(4.6f, 0, 16), new Vector3(-4.6f, 0, 24), new Vector3(4.6f, 0, 24) })
        {
            Place("C3_FireBasin", p2, b, 0);
            Fire(lights, b + Vector3.up * 0.9f, 0.8f);
        }
        foreach (var c in new[] { new Vector3(-5, 0, 11.5f), new Vector3(5, 0, 13), new Vector3(-5, 0, 26.5f), new Vector3(5.1f, 0, 25.8f) })
        {
            var col = Place("C3_Column", p2, c, UnityEngine.Random.Range(0, 4) * 90f, 1.2f);
            col.transform.localScale = new Vector3(1.25f, c.z > 20 ? 1.6f : 1.9f, 1.25f);
            Place("CaveRock_A", p2, c + new Vector3(Mathf.Sign(c.x) * 0.6f, 0.2f, 0.3f), 40, 0.9f);
        }
        Stele(props, new Vector3(-5.3f, 0, 25.6f), 90, "Lore_C3_P2");
        QuizPed(props, new Vector3(4.3f, 0, 25.6f), -90, "QuizPedestal_C3_P2");
        Relic("C3_VanhNui_Frags", props, new Vector3(4.3f, 1.45f, 25.6f), 0, "#F28C28").name = "Fragment_VanhNui_2_Display";
        Herb(props, new Vector3(-4.4f, 0.35f, 11.8f), true, "Pickup_c3_linh_chi_01");
        var fog = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Vendor/Imported/Fog Particles/Prefabs/Whitish Fog.prefab"), p2);
        fog.name = "VFX_ChasmFog_P2";
        fog.transform.position = new Vector3(0, -5.5f, 20);
        foreach (var ps in fog.GetComponentsInChildren<ParticleSystem>(true)) { var m = ps.main; m.startColor = new Color(0.17f, 0.18f, 0.17f, 0.55f); }
        CaveShell(p2, -6.5f, 6.5f, 8.6f, 28.6f, -10, 8, 13f, rocks, 12);
        PointLight("Light_P2_ChasmGlow", lights, new Vector3(0, -6, 20), "#3A2A1E", 10, 1.2f);
        // bậc hạ P2 → P3 (y 0 → −2), Z 28.6 → 32.6
        var st = Place("C3_Stairs_2m", p2, new Vector3(0, -2, 32.6f), 180, 1f, "Stairs_P2_P3");
        st.transform.localScale = new Vector3(1, 1, 1.25f);
        Ramp("Ramp_P2_P3", p2, new Vector3(0, -2, 32.6f), new Vector3(0, 0, 28.6f), 3f);
        Block("StairWall_W", p2, new Vector3(-2.6f, -2, 28.6f), new Vector3(-2, 8, 32.6f), "M34_Limestone");
        Block("StairWall_E", p2, new Vector3(2, -2, 28.6f), new Vector3(2.6f, 8, 32.6f), "M34_Limestone");

        // ---------------- P3 Sân Dáng Núi: X −7..7, Z 32.6..46, y −2
        var p3 = Group("Room_P3_SanDangNui", world).transform;
        Solid("Floor_P3", p3, new Vector3(-7, -3, 32.6f), new Vector3(7, -2, 46.6f));
        Block("Slab_P3", p3, new Vector3(-7.45f, -2.35f, 32.6f), new Vector3(7.45f, -2.02f, 46.6f), "M34_C3_Floor", false);
        FloorTiles(p3, -7, 7, 32.6f, 38.6f, -2, 35);
        FloorTiles(p3, -7, 7, 41.6f, 45.6f, -2, 36);
        WallLine(p3, "C3_Wall_2x4", new Vector3(-7, -2, 32.3f), new Vector3(-2.6f, -2, 32.3f), 2, 0);
        WallLine(p3, "C3_Wall_2x4", new Vector3(2.6f, -2, 32.3f), new Vector3(7, -2, 32.3f), 2, 0);
        WallLine(p3, "C3_Wall_2x4", new Vector3(-7.3f, -2, 32.6f), new Vector3(-7.3f, -2, 46), 2, 90);
        WallLine(p3, "C3_Wall_2x4", new Vector3(7.3f, -2, 32.6f), new Vector3(7.3f, -2, 46), 2, -90);
        WallLine(p3, "C3_Wall_2x4", new Vector3(-7, -2, 46.3f), new Vector3(0.6f, -2, 46.3f), 2, 180);
        WallLine(p3, "C3_Wall_2x4", new Vector3(0.6f, 2.8f, 46.3f), new Vector3(6.4f, 2.8f, 46.3f), 1, 180);
        Solid("Wall_P3_S", p3, new Vector3(-7.6f, -2, 32), new Vector3(7.6f, 8, 32.6f));
        Solid("Wall_P3_W", p3, new Vector3(-7.6f, -2, 32), new Vector3(-7, 8, 46.6f));
        Solid("Wall_P3_E", p3, new Vector3(7, -2, 32), new Vector3(7.6f, 8, 46.6f));
        Solid("Wall_P3_N", p3, new Vector3(-7.6f, -2, 46), new Vector3(0.6f, 8, 46.6f));
        Solid("Wall_P3_NE", p3, new Vector3(6.4f, -2, 46), new Vector3(7.6f, 8, 46.6f));
        // Ghi chú: Solid "Wall_P3_S" có lỗ cửa bậc — thay bằng 2 khối
        UnityEngine.Object.DestroyImmediate(p3.Find("Wall_P3_S").gameObject);
        Solid("Wall_P3_SW", p3, new Vector3(-7.6f, -2, 32), new Vector3(-2, 8, 32.6f));
        Solid("Wall_P3_SE", p3, new Vector3(2, -2, 32), new Vector3(7.6f, 8, 32.6f));
        var relief = Place("C3_Relief_Mountain", props, new Vector3(-3.2f, 0.4f, 46.0f), 180, 1f, "Relief_C3_Shape", false);
        var glow = relief.GetComponentsInChildren<Transform>(true).First(t => t.name == "C3_Relief_Mountain_Glow").gameObject;
        glow.SetActive(false);   // trạng thái thường: đá mờ; bật khi rọi Đèn Sen 5 m
        Place("C3_Gate_P3", props, new Vector3(3.5f, -2, 46.3f), 180, 1f, "Gate_P3", false);
        float[] sx = { -4.5f, -1.5f, 1.5f, 4.5f };
        for (int k = 0; k < 4; k++) Place("C3_RuneTile_2x2", props, new Vector3(sx[k], -2, 40), 0, 1, "Tile_P3_S" + (k + 1), false);
        Campfire(props, new Vector3(-5.5f, -2, 35), "CP_C3_Mid");
        Stele(props, new Vector3(6.4f, -2, 36), -90, "Lore_C3_P3");
        Herb(props, new Vector3(-5.6f, -1.65f, 44.6f), false, "Pickup_c3_la_cam_02");
        Herb(props, new Vector3(6f, -1.65f, 33.6f), true, "Pickup_c3_linh_chi_02");
        foreach (var b in new[] { new Vector3(-6.3f, -2, 45.2f), new Vector3(0.0f, -2, 45.3f), new Vector3(6.4f, -2, 44.6f) })
        {
            Place("C3_FireBasin", p3, b, 0);
            Fire(lights, b + Vector3.up * 0.9f, 0.8f);
        }
        Scatter(p3, "C3_MossTuft", 6, -6.8f, 6.8f, 33, 45.6f, -1.99f, 103, 0.5f, 1f, p => Mathf.Abs(p.x) < 6f && p.z > 34 && p.z < 45);
        CaveShell(p3, -7.5f, 7.5f, 32.3f, 46.5f, -2, 6, 11f, rocks, 13);
        SpotLight("Light_P3_Relief", lights, new Vector3(-3.2f, 7.5f, 40f), new Vector3(-3.2f, 0.5f, 46f), "#FFD9A0", 14, 50, 2.5f);

        // ---------------- P4 Hầm Hộ Vệ + Hành Lang Đá Lăn: X −5..5, Z 46.6..72, y −2
        var p4 = Group("Room_P4_HamHoVe", world).transform;
        Solid("Floor_P4_Hall", p4, new Vector3(-5, -3, 46.6f), new Vector3(5, -2, 57));
        Block("Slab_P4_Hall", p4, new Vector3(-5.45f, -2.35f, 46.6f), new Vector3(5.45f, -2.02f, 57.45f), "M34_C3_Floor", false);
        FloorTiles(p4, -5, 5, 47, 57, -2, 37, (i, j) => (i == 0 && (j == 1 || j == 4)) || (i == 4 && j == 2));
        WallLine(p4, "C3_Wall_2x4", new Vector3(-5.3f, -2, 47.6f), new Vector3(-5.3f, -2, 57), 2, 90);
        WallLine(p4, "C3_Wall_2x4", new Vector3(5.3f, -2, 47.6f), new Vector3(5.3f, -2, 57), 2, -90);
        WallLine(p4, "C3_Wall_2x4", new Vector3(-5, -2, 47.3f), new Vector3(1.4f, -2, 47.3f), 2, 0);
        WallLine(p4, "C3_Wall_2x4", new Vector3(-5, -2, 57.3f), new Vector3(-1.8f, -2, 57.3f), 2, 180);
        WallLine(p4, "C3_Wall_2x4", new Vector3(1.8f, -2, 57.3f), new Vector3(5, -2, 57.3f), 2, 180);
        Solid("Wall_P4_W", p4, new Vector3(-5.6f, -2, 46.6f), new Vector3(-5, 8, 57.6f));
        Solid("Wall_P4_E", p4, new Vector3(5, -2, 46.6f), new Vector3(5.6f, 8, 57.6f));
        Solid("Wall_P4_SW", p4, new Vector3(-5.6f, -2, 46.6f), new Vector3(1.5f, 8, 47.6f));
        Solid("Wall_P4_NW", p4, new Vector3(-5.6f, -2, 57), new Vector3(-1.5f, 8, 57.6f));
        Solid("Wall_P4_NE", p4, new Vector3(1.5f, -2, 57), new Vector3(5.6f, 8, 57.6f));
        Place("C3_RuneTile_2x2", props, new Vector3(-4, -2, 49), 0, 1, "Tile_P4_W1", false);
        Place("C3_RuneTile_2x2", props, new Vector3(4, -2, 51), 0, 1, "Tile_P4_W2", false);
        Place("C3_RuneTile_2x2", props, new Vector3(-4, -2, 55), 0, 1, "Tile_P4_W3", false);
        QuizPed(props, new Vector3(4.2f, -2, 48.3f), -90, "QuizPedestal_C3_P3");
        Relic("C3_VanhNui_Frags", props, new Vector3(4.2f, -0.55f, 48.3f), 0, "#F28C28").name = "Fragment_VanhNui_3_Display";
        foreach (var b in new[] { new Vector3(-4.3f, -2, 47.9f), new Vector3(4.3f, -2, 56.3f) })
        {
            Place("C3_FireBasin", p4, b, 0);
            Fire(lights, b + Vector3.up * 0.9f, 0.8f);
        }
        Herb(props, new Vector3(-4.2f, -1.65f, 56.3f), true, "Pickup_c3_linh_chi_03");
        // Hành Lang Đá Lăn Z 57..66, rộng 3 m; vực bên đông, tường đá + hốc tránh bên tây
        Solid("Floor_P4_Lane", p4, new Vector3(-1.5f, -3, 57), new Vector3(1.5f, -2, 66));
        Block("Slab_P4_Lane", p4, new Vector3(-1.5f, -2.35f, 57), new Vector3(1.5f, -2.02f, 66), "M34_C3_Floor", false);
        WallLine(p4, "C3_Wall_2x4", new Vector3(-1.8f, -2, 57), new Vector3(-1.8f, -2, 60.4f), 1, 90);
        WallLine(p4, "C3_Wall_2x4", new Vector3(-1.8f, -2, 62.6f), new Vector3(-1.8f, -2, 63.5f), 1, 90);
        Solid("Wall_Lane_W1", p4, new Vector3(-2.1f, -2, 57), new Vector3(-1.5f, 2, 60.4f));
        Solid("Wall_Lane_W2", p4, new Vector3(-2.1f, -2, 62.6f), new Vector3(-1.5f, 2, 63.5f));
        Solid("Floor_Alcove_P4", p4, new Vector3(-3.3f, -3, 60.4f), new Vector3(-1.5f, -2, 62.6f));
        Block("Slab_Alcove_P4", p4, new Vector3(-3.3f, -2.35f, 60.4f), new Vector3(-1.5f, -2.02f, 62.6f), "M34_C3_Floor", false);
        Block("Alcove_P4_Back", p4, new Vector3(-3.9f, -2, 60.1f), new Vector3(-3.3f, 2, 62.9f), "M34_Limestone");
        Block("Alcove_P4_S", p4, new Vector3(-3.9f, -2, 60.1f), new Vector3(-1.8f, 2, 60.4f), "M34_Limestone");
        Block("Alcove_P4_N", p4, new Vector3(-3.9f, -2, 62.6f), new Vector3(-1.8f, 2, 62.9f), "M34_Limestone");
        Block("Alcove_P4_Roof", p4, new Vector3(-3.9f, 1.2f, 60.1f), new Vector3(-1.5f, 1.6f, 62.9f), "M34_Limestone");
        Group("Alcove_P4", props).transform.position = new Vector3(-2.4f, -2, 61.5f);
        Place("C3_FireBasin", p4, new Vector3(-2.9f, -2, 62.1f), 0, 0.7f);
        Fire(lights, new Vector3(-2.9f, -1.35f, 62.1f), 0.55f);
        Block("Cliff_Lane_E", p4, new Vector3(1.5f, -12, 57), new Vector3(1.8f, -2.3f, 66), "M34_Limestone");
        for (float z = 57.5f; z < 66; z += 2.2f) Block("Parapet_Lane_E", p4, new Vector3(1.55f, -2, z), new Vector3(1.85f, -1.55f + (z % 3 < 1 ? -0.2f : 0), z + 1.4f), "M34_WeatheredLime");
        Block("Cliff_Court_S", p4, new Vector3(1.5f, -12, 66), new Vector3(5.3f, -2.3f, 66.4f), "M34_Limestone");
        Block("ChasmBed_P4", p4, new Vector3(1.8f, -13, 57), new Vector3(5.5f, -12, 66), "M34_Void");
        WallLine(p4, "C3_Wall_2x4", new Vector3(5.3f, -12, 57.6f), new Vector3(5.3f, -12, 66), 4, -90);
        Solid("Wall_Lane_E", p4, new Vector3(5, -13, 57), new Vector3(5.6f, 8, 66));
        for (int k = 0; k < 3; k++) Place("C3_RuneTile_3x2", props, new Vector3(0, -2, 58.5f + 3 * k), 0, 1, "Tile_P4_L" + (k + 1), false);
        var chute = Place("C3_BoulderChute", props, new Vector3(0, -2, 66.5f), 0, 1f, "BoulderChute_P4", false);
        Place("C3_Boulder", props, new Vector3(0, -0.8f, 66.4f), 0, 1, "Boulder_P4_Display", false);
        var shatter = Place("C3_Boulder_Fracture", props, new Vector3(0, -0.8f, 60f), 0, 1, "Boulder_P4_ShatterTemplate", false);
        shatter.SetActive(false);
        PointLight("Light_Chute_Warning", chute.transform, new Vector3(0, -0.6f, 65.6f), "#D94A26", 6, 1.4f);
        Particles("VFX_ChuteDust", chute.transform, new Vector3(0, 1.2f, 65.9f), ParticleMat("M34_FX_RockDust", "#8C8577", false, 0.5f), 6, 2.2f, 0.2f, 0.35f,
            new Color(0.55f, 0.52f, 0.47f, 0.5f), new Color(0.4f, 0.38f, 0.34f, 0f), UnityEngine.ParticleSystemShapeType.Box, gravity: 0.35f, euler: Vector3.zero, box: new Vector3(2.4f, 0.2f, 0.8f), max: 40, sizeEnd: 1.6f);
        Group("Trap_P4_Zone", props).transform.position = new Vector3(0, -1, 61.5f);
        // lối ra tây Z 63.5..65.5 → sân cuối Z 66..72
        Solid("Floor_P4_SidePass", p4, new Vector3(-5, -3, 63.5f), new Vector3(-1.5f, -2, 66));
        Block("Slab_P4_SidePass", p4, new Vector3(-5, -2.35f, 63.5f), new Vector3(-1.5f, -2.02f, 66), "M34_C3_Floor", false);
        WallLine(p4, "C3_Wall_2x4", new Vector3(-5, -2, 63.2f), new Vector3(-2.1f, -2, 63.2f), 2, 0);
        Solid("Wall_SidePass_S", p4, new Vector3(-5.6f, -2, 62.9f), new Vector3(-2.1f, 8, 63.5f));
        Solid("Floor_P4_Court", p4, new Vector3(-5, -3, 66), new Vector3(5, -2, 72));
        Block("Slab_P4_Court", p4, new Vector3(-5.45f, -2.35f, 66), new Vector3(5.45f, -2.02f, 72), "M34_C3_Floor", false);
        FloorTiles(p4, -5, 5, 68, 72, -2, 38);
        WallLine(p4, "C3_Wall_2x4", new Vector3(-5.3f, -2, 57.6f), new Vector3(-5.3f, -2, 72), 2, 90);
        WallLine(p4, "C3_Wall_2x4", new Vector3(5.3f, -2, 66), new Vector3(5.3f, -2, 72), 2, -90);
        WallLine(p4, "C3_Wall_2x4", new Vector3(-2, -2, 72.3f), new Vector3(5, -2, 72.3f), 2, 180);
        Solid("Wall_P4_W2", p4, new Vector3(-5.6f, -2, 57.6f), new Vector3(-5, 8, 72.6f));
        Solid("Wall_P4_E2", p4, new Vector3(5, -2, 66), new Vector3(5.6f, 8, 72.6f));
        Solid("Wall_P4_N", p4, new Vector3(-2, -2, 72), new Vector3(5.6f, 8, 72.6f));
        Pedestal(props, new Vector3(1.2f, -2, 69.6f));
        Relic("C3_AnNuiLon", props, new Vector3(1.2f, -0.25f, 69.6f), 180, "#F28C28").name = "Pickup_AnNuiLon";
        Campfire(props, new Vector3(3.6f, -2, 70.8f), "CP_C3_Arena");
        Stele(props, new Vector3(4.6f, -2, 67.6f), -90, "Lore_C3_P4");
        QuizPed(props, new Vector3(-1.2f, -2, 71.2f), 180, "QuizPedestal_C3_P4");
        Herb(props, new Vector3(-4.2f, -1.65f, 67.2f), false, "Pickup_c3_la_cam_03");
        CaveShell(p4, -5.5f, 5.5f, 47f, 72.6f, -2, 6, 10.5f, rocks, 14);

        // ---------------- P5 Điện Sơn Tinh: X −9..9, Z 76..94, y −4 (bát giác, sàn trống đồng R 6)
        var p5 = Group("Room_P5_DienSonTinh", world).transform;
        var st2 = Place("C3_Stairs_2m", p5, new Vector3(-3.5f, -4, 76.6f), 180, 1f, "Stairs_P4_P5");
        st2.transform.localScale = new Vector3(1, 1, 1.4f);
        Ramp("Ramp_P4_P5", p5, new Vector3(-3.5f, -4, 76.6f), new Vector3(-3.5f, -2, 72.1f), 3f);
        Block("StairWall_P5_W", p5, new Vector3(-5.6f, -4, 72.3f), new Vector3(-5.1f, 6, 76.2f), "M34_Limestone");
        Block("StairWall_P5_E", p5, new Vector3(-1.9f, -4, 72.3f), new Vector3(-1.4f, 6, 76.2f), "M34_Limestone");
        Solid("Floor_P5", p5, new Vector3(-9, -5, 76), new Vector3(9, -4, 94));
        Block("Slab_P5", p5, new Vector3(-9, -4.35f, 76), new Vector3(9, -4.02f, 94), "M34_C3_Floor", false);
        FloorTiles(p5, -9, 9, 76, 94, -4, 39, (i, j) => ((i <= 1 || i >= 7) && (j == 2 || j == 3 || j == 5 || j == 6)) || (j >= 6 && i >= 1 && i <= 7), "C3_FloorTile_2x2", null);
        Block("Corner_P5_SW", p5, new Vector3(-6.2f, -4, 75.4f), new Vector3(-5.1f, 6, 76.3f), "M34_Limestone");
        Place("C3_DrumCircle_R6", p5, new Vector3(0, -4f, 82.5f), 0, 1f, "Floor_DrumCircle_R6");
        // tường bát giác: 4 cạnh thẳng + 4 góc vát 3 m
        float[] holes = { 81.5f, 88.5f };
        void SideWall(float x, float yaw)
        {
            float[] cuts = { 79, 80, 83, 87, 90, 91 };
            for (int s = 0; s < cuts.Length; s += 2) WallLine(p5, "C3_Wall_2x4", new Vector3(x, -4, cuts[s]), new Vector3(x, -4, cuts[s + 1]), 2, yaw, 1f);
            foreach (float hz in holes) WallLine(p5, "C3_Wall_2x4", new Vector3(x, -2, hz - 1.5f), new Vector3(x, -2, hz + 1.5f), 2, yaw);
            Solid("Wall_P5_" + (x < 0 ? "W" : "E"), p5, new Vector3(x < 0 ? x - 0.3f : x - 0.3f, -4, 79), new Vector3(x + 0.3f, 6, 91));
        }
        SideWall(-9.3f, 90); SideWall(9.3f, -90);
        foreach (Collider c in p5.GetComponentsInChildren<Collider>().Where(c => c.name.StartsWith("Wall_P5_")).ToArray())
        {   // khoét lỗ hang: tách collider tường thành 3 đoạn quanh 2 miệng hang
            float x = c.transform.position.x; UnityEngine.Object.DestroyImmediate(c.gameObject);
            float[] seg = { 79, 80, 83, 87, 90, 91 };
            for (int s = 0; s < seg.Length; s += 2) Solid("Wall_P5_Seg", p5, new Vector3(x - 0.3f, -4, seg[s]), new Vector3(x + 0.3f, 6, seg[s + 1]));
            foreach (float hz in holes) Solid("Wall_P5_OverHole", p5, new Vector3(x - 0.3f, -2, hz - 1.5f), new Vector3(x + 0.3f, 6, hz + 1.5f));
        }
        WallLine(p5, "C3_Wall_2x4", new Vector3(-1.4f, -4, 75.7f), new Vector3(6, -4, 75.7f), 2, 0);
        WallLine(p5, "C3_Wall_2x4", new Vector3(-6, -4, 94.3f), new Vector3(0.8f, -4, 94.3f), 2, 180);
        WallLine(p5, "C3_Wall_2x4", new Vector3(4.6f, -4, 94.3f), new Vector3(6, -4, 94.3f), 2, 180, 1.4f);
        WallLine(p5, "C3_Wall_2x4", new Vector3(0.8f, 1.6f, 94.3f), new Vector3(4.6f, 1.6f, 94.3f), 1, 180);
        Solid("Wall_P5_S", p5, new Vector3(-1.4f, -4, 75.4f), new Vector3(6, 6, 76));
        Solid("Wall_P5_N", p5, new Vector3(-6, -4, 94), new Vector3(0.8f, 6, 94.6f));
        Solid("Wall_P5_N2", p5, new Vector3(4.6f, -4, 94), new Vector3(6f, 6, 94.6f));
        Solid("Wall_P5_N3", p5, new Vector3(0.8f, 1.2f, 94), new Vector3(4.6f, 6, 94.6f));
        Vector3[,] diag = { { new Vector3(-9, -4, 79), new Vector3(-6, -4, 76) }, { new Vector3(6, -4, 76), new Vector3(9, -4, 79) }, { new Vector3(9, -4, 91), new Vector3(6, -4, 94) }, { new Vector3(-6, -4, 94), new Vector3(-9, -4, 91) } };
        float[] dyaw = { 45, -45, -135, 135 };
        for (int k = 0; k < 4; k++)
        {
            WallLine(p5, "C3_Wall_2x4", diag[k, 0], diag[k, 1], 2, dyaw[k], 2.12f);
            var mid = (diag[k, 0] + diag[k, 1]) * 0.5f;
            var w = Solid("Wall_P5_Diag", p5, mid - new Vector3(0.3f, 0, 2.2f), mid + new Vector3(0.3f, 10, 2.2f));
            w.transform.position = mid + Vector3.up * 5;
            w.transform.rotation = Quaternion.Euler(0, dyaw[k] + 90, 0);
        }
        // 4 miệng hang Rết Đá (Đông 2, Tây 2) + ô đất 2,5 × 2 cách miệng 1,5 m
        int hi = 0;
        foreach (float side in new[] { -1f, 1f })
            foreach (float hz in holes)
            {
                hi++;
                string id = (side < 0 ? "W" : "E") + hi;
                float mx = side * 9.3f;
                Block("Hole_" + id + "_Void", p5, new Vector3(side < 0 ? -12.5f : 9.6f, -4, hz - 1.5f), new Vector3(side < 0 ? -9.6f : 12.5f, -2, hz + 1.5f), "M34_Void", false);
                Block("Hole_" + id + "_Floor", p5, new Vector3(side < 0 ? -12.5f : 9f, -4.4f, hz - 1.5f), new Vector3(side < 0 ? -9f : 12.5f, -4f, hz + 1.5f), "M34_EarthOld");
                for (int r = 0; r < 5; r++)
                {
                    float a = Mathf.PI * r / 4f;
                    Place("CaveRock_B", p5, new Vector3(mx + side * 0.2f, -4 + Mathf.Sin(a) * 2.3f, hz - Mathf.Cos(a) * 1.9f), r * 47, 0.75f);
                }
                Block("Hole_" + id + "_Glow", p5, new Vector3(mx + side * 0.6f, -2.15f, hz - 1.4f), new Vector3(mx + side * 0.75f, -2.05f, hz + 1.4f), "M34_Warning", false);
                PointLight("Light_Hole_" + id, lights, new Vector3(mx + side * 1.2f, -3, hz), "#D94A26", 5, 0.9f);
                Place("C3_RuneTile_2p5x2", props, new Vector3(side * 6.5f, -4, hz), 90, 1, "ArenaTile_" + id, false);
            }
        var dais = Place("C3_Dais_SonTinh", p5, new Vector3(0, -4, 87.4f), 0, 1f, "Dais_SonTinh");
        dais.transform.localScale = new Vector3(1.25f, 1f, 1f);
        Solid("Dais_Top", p5, new Vector3(-5, -4, 89), new Vector3(5, -2.8f, 94));
        Ramp("Dais_Steps", p5, new Vector3(0, -4, 87.4f), new Vector3(0, -2.8f, 89.05f), 3.2f);
        // hốc thờ tối để tượng đồng nổi khối
        Block("Niche_Back", p5, new Vector3(-3.1f, -2.8f, 93.75f), new Vector3(0.3f, 2.6f, 94f), "M34_CaveDark", false);
        Block("Niche_Lintel", p5, new Vector3(-3.5f, 2.3f, 93.2f), new Vector3(0.7f, 2.9f, 94f), "M34_WeatheredLime", false);
        foreach (float nx in new[] { -3.2f, 0.4f }) Place("C3_Column", p5, new Vector3(nx, -2.8f, 93.5f), 0).transform.localScale = new Vector3(0.75f, 1.28f, 0.75f);
        SpotLight("Light_P5_StatueKey", lights, new Vector3(0.8f, 1.6f, 88.8f), new Vector3(-1.4f, -0.6f, 92.4f), "#FFE9C8", 8, 38, 14f, false);
        Place("Statue_SonTinh", props, new Vector3(-1.4f, -2.8f, 92.4f), 180, 1f, "LinhThan_C3", false);
        Place("C3_VanhNui_Restored", props, new Vector3(1.1f, -2.8f, 90.6f), 180, 1f, "RelicAltar_C3", false);
        Stele(props, new Vector3(-4.1f, -2.8f, 91.6f), 160, "Lore_C3_P5");
        foreach (var b in new[] { new Vector3(-4.3f, -2.8f, 89.6f), new Vector3(4.3f, -2.8f, 89.6f), new Vector3(-6.8f, -4, 77.6f), new Vector3(6.8f, -4, 77.6f) })
        {
            Place("C3_FireBasin", p5, b, 0);
            Fire(lights, b + Vector3.up * 0.9f, 0.85f);
        }
        Place("C3_Arch_Gateway_4m", props, new Vector3(2.7f, -2.8f, 94.3f), 180, 0.8f, "ChapterExit_C3");
        Block("ExitVoid_C3", p5, new Vector3(1.2f, -2.8f, 94.6f), new Vector3(4.2f, 1f, 96f), "M34_Void", false);
        PointLight("Light_ExitC4", lights, new Vector3(2.7f, -1.5f, 95.2f), "#3CE3E6", 5, 1.6f);
        LightShaft(lights, new Vector3(-0.6f, 13f, 91.5f), new Vector3(-1.4f, -2.8f, 91.6f), 1.3f, "#FFE2B0", 0.18f);
        SpotLight("Light_P5_Statue", lights, new Vector3(-0.6f, 13f, 89.5f), new Vector3(-1.4f, -1, 92.2f), "#FFE2B0", 22, 30, 7f);
        CaveShell(p5, -9.5f, 9.5f, 75.5f, 94.6f, -4, 4, 9.5f, rocks, 15, true, 88, 95);
        // Trùm Rết Đá: đầu trồi ra từ miệng hang Tây (Z 88.5), thân uốn trên sàn trống đồng
        RetDaDisplay(props);
        Block("CaveBackdrop_N", p5, new Vector3(-15, -6, 99), new Vector3(15, 15, 100), "M34_CaveDark", false);
        Block("CaveBackdrop_S", p1, new Vector3(-14, 0, -15), new Vector3(14, 18, -14), "M34_CaveDark", false);
        // quái thường (hình hiển thị, chưa AI): 2 Hộ Vệ Đá Nhỏ + 2 Hắc Ảnh trong Sảnh Hộ Vệ
        var golemMat = ActorMat("M34_HoVeDaNho", "Assets/_Project/Materials/Chapter01Completion/Golem_Lit.mat", "#8C897C", 0.2f, null, 0f);
        var shadowMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter01Completion/Shadow_Atlas.mat");
        ActorModel(GolemFbx, "VIS_HoVeDaNho_1", props, new Vector3(-2f, -2, 53.2f), 160, 2.96f * 0.6f, golemMat, "Assets/_Project/Animations/Chapter01Completion/AC_Guardian.controller");
        ActorModel(GolemFbx, "VIS_HoVeDaNho_2", props, new Vector3(2.4f, -2, 54.6f), 205, 2.96f * 0.6f, golemMat, "Assets/_Project/Animations/Chapter01Completion/AC_Guardian.controller");
        ActorModel(GhostFbx, "VIS_HacAnh_1", props, new Vector3(-3.2f, -1.9f, 50.8f), 150, 1.9f, shadowMat, "Assets/_Project/Animations/Chapter01Completion/AC_HacAnh.controller");
        ActorModel(GhostFbx, "VIS_HacAnh_2", props, new Vector3(3.3f, -1.9f, 49.6f), 210, 1.9f, shadowMat, "Assets/_Project/Animations/Chapter01Completion/AC_HacAnh.controller");
        foreach (var g in new[] { new Vector3(-2f, -2, 53.2f), new Vector3(2.4f, -2, 54.6f) })
            PointLight("Light_HoVe_Crack", lights, g + Vector3.up * 0.4f, "#F28C28", 2.5f, 0.8f);

        // đèn nền mỗi phòng: đọc được đường đi mà vẫn giữ Ambient #383A36 của hồ sơ
        foreach (var f in new[] { new Vector3(0, 5.5f, 1), new Vector3(0, 5.5f, 13), new Vector3(0, 5.5f, 25), new Vector3(0, 3.5f, 37), new Vector3(0, 3.5f, 43), new Vector3(0, 3.2f, 52), new Vector3(0.5f, 2.5f, 61), new Vector3(0, 3f, 69), new Vector3(-4, 2.5f, 80), new Vector3(4, 2.5f, 80), new Vector3(0, 3f, 87) })
            PointLight("Light_RoomFill", lights, f, "#D8D6CC", 14, 4.6f);
        // ---------------- toàn cục
        KillZone(new Vector3(0, -16, 50), new Vector3(40, 4, 130));
        var spawn = BuilderUtil.FindInScene("Spawn_Default").transform;
        spawn.position = new Vector3(0, 0.2f, -6f);
        AnSpeedOverride(spawn.position);
        ApplyLighting("#383A36", true, "#2B2E2C", 22, 70, 0.02f, "#FFD8A8", 0.55f, new Vector3(62, 205, 0));
        ChapterVolume("VP_C3_ThanhDa", 0.9f, 0.95f, "#FFF1E0", -4f, 10f, 0.26f, 1.15f);
        C34Hud.Install(3);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Log("C3 built: " + C3Scene);
    }

    static void RetDaDisplay(Transform props)
    {
        var root = Group("Boss_RetDa_Display", props).transform;
        // đường cong Bezier từ đầu (giữa sân) về miệng hang Tây Z 88.5
        Vector3 head = new Vector3(-2.2f, -3.2f, 84.6f), c = new Vector3(-6.5f, -3.2f, 83.2f), tail = new Vector3(-11.2f, -3.2f, 88.5f);
        Vector3 B(float t) => (1 - t) * (1 - t) * head + 2 * (1 - t) * t * c + t * t * tail;
        var pts = new List<Vector3>();
        float acc = 0; Vector3 prev = head; pts.Add(head);
        for (float t = 0.002f; t <= 1f && pts.Count < 11; t += 0.002f)
        {
            var p = B(t); acc += Vector3.Distance(p, prev); prev = p;
            if (acc >= (pts.Count == 1 ? 0.52f : pts.Count == 9 ? 0.5f : 1.0f)) { pts.Add(p); acc = 0; }
        }
        for (int i = 0; i < pts.Count; i++)
        {
            Vector3 fwd = i == 0 ? (head - pts[1]).normalized : (pts[i - 1] - pts[i]).normalized;
            if (i == 0)
            {
                var h = Place("RetDa", root, pts[0], 0, 1, "RetDa_Assembled_Source", false);
                PrefabUtility.UnpackPrefabInstance(h, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                // tách 3 mesh của FBX thành từng đốt
                var headT = h.transform.Find("RetDa_Head");
                var seg = h.transform.Find("RetDa_BodySegment");
                var tl = h.transform.Find("RetDa_Tail");
                headT.SetParent(root, true); headT.position = pts[0]; headT.rotation = Quaternion.LookRotation(fwd + Vector3.up * 0.25f);
                headT.name = "RetDa_Head";
                for (int k = 1; k <= 8 && k < pts.Count; k++)
                {
                    var s = UnityEngine.Object.Instantiate(seg.gameObject, root).transform;
                    s.name = "RetDa_Segment_" + k;
                    s.position = pts[k];
                    s.rotation = Quaternion.LookRotation((pts[k - 1] - pts[k]).normalized);
                }
                if (pts.Count > 9) { tl.SetParent(root, true); tl.position = pts[9]; tl.rotation = Quaternion.LookRotation((pts[8] - pts[9]).normalized); }
                UnityEngine.Object.DestroyImmediate(h);
            }
        }
        PointLight("Light_RetDa_Glow", root, pts[0] + Vector3.up * 0.6f + Vector3.forward * 0.4f, "#FF7A1A", 4, 1.6f);
        var dust = ParticleMat("M34_FX_RockDust", "#8C8577", false, 0.5f);
        Particles("VFX_RetDa_Dust", root, pts[0] + Vector3.down * 0.7f, dust, 5, 2.5f, 0.4f, 0.6f, new Color(0.55f, 0.52f, 0.47f, 0.45f), new Color(0.4f, 0.38f, 0.34f, 0f), radius: 1.2f, angle: 60f, max: 30, sizeEnd: 2f);
    }

    // ================================================================== CHƯƠNG 4
    public static void BuildC4() => C34SceneBuilderC4.Build();
}
