using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.InferenceEngine;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static BuilderUtil;
using static Chapter03GameplaySetup;
using Lib = C34ArtLibrary;
using Object = UnityEngine.Object;

// Dựng scene 06_TrucLinhMach. Lần đầu chép 05 để giữ An, camera, HUD, dịch vụ; các lần sau chỉ xóa phần C5_* rồi dựng lại.
// Trục +Z. Cao độ: Khu 1 = 0, Khu 2 = 0/1,5/3, Đấu Trường = 3, Kết 1 = 7,5 (+4,5), Kết 2 = −3 (−6).
public static class Chapter05SceneBuilder
{
    public const string ScenePath = "Assets/_Project/Scenes/06_TrucLinhMach.unity";
    const string NavPath = "Assets/_Project/Scenes/06_TrucLinhMach_NavMesh.asset", Env5 = "Assets/_Project/Art/Chapter05/Env/Models/", Pf5 = Chapter05Assets.Pf;
    const int Env = 3, Interact = 8, IgnoreRay = 2;
    static Transform art, lamps;
    static readonly Vector3 Arena = new Vector3(0, 3, 131), Grotto = new Vector3(-13, 7.5f, 188.5f), Pit = new Vector3(13.2f, -3, 200), Rift = new Vector3(13f, .45f, 206.4f);

    [MenuItem("Tools/Son Doong/C5/2. Build scene 06")]
    public static void BuildScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Thoát Play Mode trước.");
        if (SceneManager.GetActiveScene().isDirty) throw new Exception("Scene đang mở có thay đổi chưa lưu.");
        if (!File.Exists(ScenePath) && !AssetDatabase.CopyAsset(C34SceneBuilder.C4Scene, ScenePath)) throw new Exception("Không chép được scene 05.");
        WindPrefab();
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (string n in new[] { "World_Geometry", "Gameplay", "Lighting" })
            foreach (Transform t in GO(n).transform.Cast<Transform>().Where(t => t.name.StartsWith("C34_") || t.name.StartsWith("C5_") || t.name == "HintSteles").ToArray()) Object.DestroyImmediate(t.gameObject);
        foreach (var old in FindAll<Chapter04Hud>().Cast<Component>().Concat(FindAll<Chapter05Hud>()).ToArray()) Object.DestroyImmediate(old);

        art = Empty("C5_World", GO("World_Geometry").transform, Vector3.zero).transform; lamps = Empty("C5_Lights", GO("Lighting").transform, Vector3.zero).transform;
        Begin("C5_Gameplay");
        World(); Props();
        Set(save, "checkpoints", Camps()); Set(save, "campSpawn", GO("Spawn_Default").transform);
        Winds(); Runes(); Shrines(); Herbs(); Enemies();
        BossHacSuongVuong boss = Boss(); Gates(boss);
        Chapter05Atmosphere air = Air(); Endings(air); Lights(); Hud(boss); Echoes(); Quest(); Camera();
        GO("MainCamera").GetComponent<Camera>().backgroundColor = Hex("#150D1E");
        foreach (Collider c in FindAll<Collider>()) if (!c.isTrigger && c.gameObject.layer == Env) c.gameObject.isStatic = !c.GetComponentInParent<EarthTile>() && !c.GetComponentInParent<DropLeaf>() && !c.GetComponentInParent<StateGate>();
        BakeNavMesh(NavPath); AddToBuild(ScenePath);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); EditorSceneManager.OpenScene(ScenePath); Debug.Log("[C5] Đã dựng " + ScenePath);   // mở lại: URP còn giữ probe phản chiếu của scene 05 vừa xóa
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out Color c); return c; }
    static T Load<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);
    static GameObject Pre(string name, Transform parent, Vector3 at, float yaw = 0, string rename = null)
    {
        var src = Load<GameObject>(Pf5 + name + ".prefab"); if (!src) throw new Exception("Thiếu prefab " + name);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(src, parent); g.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0)); if (rename != null) g.name = rename; return g;
    }
    static GameObject Prop(string name, Vector3 at, float yaw = 0, bool solid = true, float scale = 1, Transform parent = null)
    {
        GameObject g = Pre("Props/PF_C5_" + name, parent ? parent : art, at, yaw); g.transform.localScale = Vector3.one * scale;
        if (solid) foreach (MeshFilter f in g.GetComponentsInChildren<MeshFilter>()) if (!f.name.EndsWith("_LOD1")) { f.gameObject.layer = Env; f.gameObject.AddComponent<MeshCollider>().sharedMesh = f.sharedMesh; }
        return g;
    }
    static void Arr(Object o, string field, Object[] v) => Set(o, field, v);
    static void Num(Object o, string field, float v) { var so = new SerializedObject(o); so.FindProperty(field).floatValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }

    // ---------------------------------------------------------------- hang và đạo cụ
    static void World()
    {
        foreach (string id in new[] { "K1", "K2", "K3", "K4A", "K4B" })
        {
            var room = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Env5 + "E_C5_" + id + ".fbx"), art); room.name = "Phong_" + id;
            foreach (MeshRenderer r in room.GetComponentsInChildren<MeshRenderer>())
            {
                string n = r.name; bool cave = n.StartsWith("Cave"), solid = cave || n.StartsWith("Boulders");
                r.shadowCastingMode = cave ? ShadowCastingMode.TwoSided : solid || n.StartsWith("Stalactites") || n.StartsWith("Roots") || n.StartsWith("Trees") || n.StartsWith("Leaves") ? ShadowCastingMode.On : ShadowCastingMode.Off;
                r.lightProbeUsage = LightProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; r.gameObject.layer = solid ? Env : 0;
                if (n.StartsWith("Water")) r.sharedMaterials = r.sharedMaterials.Select(m => m.name == "M12_Water" ? Water() : m).ToArray();
                if (solid) r.gameObject.AddComponent<MeshCollider>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh;
                GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.OccludeeStatic | (solid ? StaticEditorFlags.OccluderStatic : 0));
            }
        }
        var floor = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Env5 + "E_C5_Col.fbx"), art); floor.name = "VaCham_San";
        foreach (MeshRenderer r in floor.GetComponentsInChildren<MeshRenderer>()) { r.enabled = false; r.gameObject.layer = Env; r.gameObject.AddComponent<MeshCollider>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh; }
        // Đáy vực và cửa hầm vào: khối tối, không va chạm.
        Lib.Block("VoidChasm", art, new Vector3(-22, -10, 48), new Vector3(22, -9.4f, 72), "M34_Void", false); Lib.Block("VoidRift", art, new Vector3(-2, -10, 170), new Vector3(30, -9.4f, 216), "M34_Void", false);
        Lib.Block("VoidDoor", art, new Vector3(-4, -1, -10.4f), new Vector3(4, 6, -9.2f), "M34_Void", false); Lib.Solid("ChanCuaVao", art, new Vector3(-4, 0, -8.6f), new Vector3(4, 5, -8f));
        C34SceneBuilder.KillZone(new Vector3(0, -8.4f, 100), new Vector3(90, 1.4f, 260));
        GameObject kill = Object.Instantiate(GO("KillZone"), root); kill.name = "KillZone_Suoi"; kill.transform.position = new Vector3(0, -1.75f, 86.6f); kill.GetComponent<BoxCollider>().size = new Vector3(34, .9f, 6);
        Lib.Ramp("DocBac_Ket1", art, new Vector3(-8, 6.28f, 171), new Vector3(-8, 7.56f, 172.96f), 3.5f); Lib.Solid("GoBoSuoi_B", art, new Vector3(-2, .9f, 83.2f), new Vector3(2, 1.5f, 84.17f)); Lib.Solid("GoBoSuoi_C", art, new Vector3(-2, 2.4f, 88.75f), new Vector3(2, 3, 90));
        // Sương tím cuộn dưới vực và quanh vết nứt.
        Mist("Suong_Vuc", new Vector3(0, -4.2f, 59.5f), new Vector3(24, 2, 11), 26); Mist("Suong_VetNut", new Vector3(12, -5.4f, 190), new Vector3(16, 1.5f, 28), 24); Mist("Suong_TienSanh", new Vector3(0, .5f, 18), new Vector3(20, .6f, 26), 12);
    }

    // Nước ngọc sẫm của trục linh mạch: hang tím không phản chiếu trời nên nền cần tối và có ánh ngọc riêng.
    static Material Water()
    {
        string p = "Assets/_Project/Materials/Chapter05/M5_Water.mat"; var m = Load<Material>(p); if (m) return m;
        m = new Material(AssetDatabase.FindAssets("M12_Water t:Material").Select(AssetDatabase.GUIDToAssetPath).Where(q => q.EndsWith("/M12_Water.mat")).Select(Load<Material>).First()); AssetDatabase.CreateAsset(m, p);
        m.SetColor("_BaseColor", new Color(.035f, .15f, .15f, .9f)); m.SetColor("_EmissionColor", Hex("#0E5A55") * .35f); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; m.SetFloat("_BumpScale", 1.6f); EditorUtility.SetDirty(m); return m;
    }

    static void Mist(string name, Vector3 at, Vector3 box, int max) =>
        Lib.Particles(name, art, at, Lib.ParticleMat("M5_FX_SuongTim", "#8E6BC4", false, .30f), max / 9f, 10, .22f, 6f, new Color(.62f, .5f, .85f, .30f), new Color(.3f, .2f, .45f, .12f), ParticleSystemShapeType.Box, euler: Vector3.zero, box: box, max: max, sizeEnd: 1.3f);

    static void Props()
    {
        // Khu 1: bệ trống giữa sảnh, bốn trụ cổ vật, tượng thần giữ cửa.
        Prop("Platform", new Vector3(0, 0, 16));
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { var at = new Vector3(x * 5.6f, 0, 16 + z * 5.4f); Prop("RelicPillar", at); Lamp("Tru", at + Vector3.up * 1.8f, "#F2B84B", 7, 14); }
        Prop("TuongDa", new Vector3(-9.2f, 0, 17.5f), 90, true, 1.5f);
        Prop("GateHall", new Vector3(0, 0, 33.2f));
        // Khu 2
        Prop("BrokenArch", new Vector3(9, 1.5f, 78), -62); Prop("SingleArch", new Vector3(-9.2f, 3, 99.5f), 48);
        int k = 0;
        foreach (var (x, y, z) in new[] { (-3.6f, .6f, 55f), (3.9f, 2.2f, 56.6f), (-4.4f, 3.6f, 59.4f), (4.8f, 4.6f, 61.4f), (-3.2f, 2.4f, 63.6f), (2.9f, -1.6f, 58.8f), (-6.6f, 5.4f, 62f), (6.8f, 1.2f, 63.4f) })
            Prop("FloatRock_" + "ABC"[k % 3], new Vector3(x, y, z), k++ * 67, true, 1.5f);
        // Khu 3: trụ đèn soi quanh vành sân.
        foreach (float a in new[] { 68f, 112f, 248f, 292f }) { Vector3 at = Around(16.4f, a); Prop("RelicPillar", at); Lamp("TruDen", at + Vector3.up * 1.9f, "#F2B84B", 8, 16); }
        // Khu 4
        Prop("SingleArch", new Vector3(-8, 3, 164.6f), 0); Prop("SingleArch", new Vector3(8, 3, 164.6f), 180);
        Prop("DawnDais", Grotto); GameObject drum = Prop("BigDrum", Grotto + Vector3.up * .9f, 0, false); drum.name = "TrongDong_PhucDung"; drum.layer = Env;
        var c = drum.AddComponent<CapsuleCollider>(); c.center = new Vector3(0, .5f, 0); c.height = 2.2f; c.radius = 1.05f;
        Lib.Ramp("DocBeTrong", art, Grotto + new Vector3(0, -.02f, -6.1f), Grotto + new Vector3(0, .9f, -3.9f), 2.6f);
        GameObject disc = Prop("RiftDisc", Rift, 0, false); disc.name = "VetNut"; GameObject arms = Prop("RiftTendrils", Rift + Vector3.forward * .4f, 0, false); arms.name = "VetNut_Nhanh";
    }

    static Vector3 Around(float r, float degrees, float y = 3) => new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad) * r, y, 131 + Mathf.Sin(degrees * Mathf.Deg2Rad) * r);

    // ---------------------------------------------------------------- mốc lưu, dược liệu
    static CheckpointAltar[] Camps()
    {
        GO("Spawn_Default").transform.SetPositionAndRotation(new Vector3(0, .1f, -5), Quaternion.identity);
        GO("PF_An_Prototype").transform.SetPositionAndRotation(new Vector3(0, .1f, -5), Quaternion.identity);
        CheckpointAltar C(string name, string id, Vector3 at, Vector3 spawn, float yaw) { C34SceneBuilder.Campfire(root, at, name); return Camp(name, id, spawn, yaw); }
        return new[]
        {
            C("CP_C5_Start", "c5_cp_start", new Vector3(-7, 0, 6), new Vector3(-5.2f, .1f, 6), 40), C("CP_C5_Mid", "c5_cp_mid", new Vector3(-8, 1.5f, 69.5f), new Vector3(-6.2f, 1.6f, 69.5f), 30),
            C("CP_C5_Arena", "c5_cp_arena", new Vector3(6.6f, 3, 100.5f), new Vector3(4.9f, 3.1f, 100.5f), -20), C("CP_C5_Fork", "c5_cp_fork", new Vector3(0, 3, 164.2f), new Vector3(0, 3.1f, 161.6f), 0)
        };
    }

    static void Herbs()
    {
        foreach (var (kind, i, at) in new[] { ("la_cam", 1, new Vector3(8.6f, 0, 9)), ("la_cam", 2, new Vector3(-10.5f, 1.5f, 79)), ("la_cam", 3, new Vector3(10, 3, 93.5f)), ("linh_chi", 1, new Vector3(8.8f, 0, 26)), ("linh_chi", 2, new Vector3(-9.6f, 0, 47.5f)), ("linh_chi", 3, new Vector3(-8.5f, 3, 159.5f)) })
        {
            var item = C34SceneBuilder.Herb(root, at + Vector3.up * .35f, kind == "linh_chi", $"Pickup_c5_{kind}_0{i}").AddComponent<ItemPickup>();
            Set(item, "worldState", world); Set(item, "inventory", inventory); Set(item, "pickupId", $"c5_pickup_{kind}_0{i}"); Set(item, "itemId", kind == "la_cam" ? InventoryService.LaCam : InventoryService.LinhChi);
        }
    }

    // ---------------------------------------------------------------- bốn khả năng: gió, đất, nước
    // Lấy hình cột gió của C2 một lần, cất thành prefab C5 để không đụng scene 03 nữa.
    static void WindPrefab()
    {
        string path = Pf5 + "PF_C5_CotGio.prefab"; if (Load<GameObject>(path)) return;
        Scene home = EditorSceneManager.OpenScene("Assets/_Project/Scenes/03_GiengTroiChimLac.unity", OpenSceneMode.Single);
        GameObject copy = Object.Instantiate(GO("WindColumn_P2_1")); copy.name = "PF_C5_CotGio"; copy.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        PrefabUtility.SaveAsPrefabAsset(copy, path); Object.DestroyImmediate(copy);
    }

    static WindColumn Wind(string name, Vector3 foot, float bottom, float top, float radius)
    {
        GameObject g = Pre("PF_C5_CotGio", root, foot, 0, name); var cap = g.GetComponent<CapsuleCollider>(); cap.isTrigger = true; cap.radius = radius; cap.height = top - bottom + 1.2f; cap.center = new Vector3(0, (top + bottom) / 2 - foot.y, 0); cap.direction = 1;
        Transform v = g.transform.Find("Visual"); float half = (top - bottom) / 2; v.localPosition = new Vector3(0, (top + bottom) / 2 - foot.y, 0); v.localScale = new Vector3(radius * 2, half, radius * 2); v.gameObject.SetActive(true);
        var w = g.GetComponent<WindColumn>(); Set(w, "worldState", world); Set(w, "columnId", ""); Set(w, "startsActive", true); Set(w, "requiredAbility", WorldIds.AbilityWind); Set(w, "requiredBossTool", ""); Num(w, "hoverTopY", top); Num(w, "liftSpeed", 7); Set(w, "visual", v.gameObject);
        Lamp("Gio", new Vector3(foot.x, top - 2.2f, foot.z), "#59D8D0", 8, 12); return w;
    }

    static void Winds()
    {
        Wind("WindColumn_Vuc_1", new Vector3(0, 0, 55.8f), -7, 5, 1.5f); Wind("WindColumn_Vuc_2", new Vector3(0, 0, 61.5f), -7, 5, 1.5f);
        foreach (var (n, a) in new[] { ("N", 90f), ("E", 0f), ("S", 270f), ("W", 180f) }) { Vector3 at = Around(10, a); Prop("WindBase", at, a, false); Wind("WindColumn_Arena_" + n, at, 3, 8, 1.35f); }
    }

    static EarthTile Rune(string name, string id, Vector3 top, float yaw, bool remote)
    {
        GameObject g = Empty(name, root, top); g.layer = Env; g.transform.rotation = Quaternion.Euler(0, yaw, 0); Box(g, new Vector3(0, -1, 0), new Vector3(2, 2, 2));
        EarthTile tile = Tile(name, id, new Vector2(2, 2), null, !remote, remote); Set(tile, "arenaBossId", WorldIds.BossHacSuong); if (remote) Num(tile, "autoLowerAfter", 9f);
        GameObject v = Pre("Props/PF_C5_RuneBlock", g.transform, top, yaw, "Visual_KhoiRune"); var rs = v.GetComponentsInChildren<MeshRenderer>(); var look = v.AddComponent<EarthTileVisual>();
        Set(look, "tile", tile); Num(look, "baseY", top.y); Arr(look, "runes", rs); Set(look, "runeMaterialIndex", Array.FindIndex(rs[0].sharedMaterials, m => m.name == "M5_Rune")); return tile;
    }

    static void Runes()
    {
        Rune("Tile_C5_P2_1", "c5_tile_p2_1", new Vector3(0, .5f, 85.2f), 0, false); Rune("Tile_C5_P2_2", "c5_tile_p2_2", new Vector3(0, .5f, 87.6f), 0, false);
        foreach (var (n, a) in new[] { ("NE", 45f), ("NW", 135f), ("SW", 225f), ("SE", 315f) }) { Vector3 at = Around(8.2f, a); Prop("RuneSocket", at, 90 - a, false); Rune("ArenaTile_C5_" + n, "c5_arena_" + n.ToLowerInvariant(), at + Vector3.up * .045f, 90 - a, true); }
    }

    static CleansingShrine Shrine(string name, Vector3 at, float yaw, Vector3 wash, float radius, string puzzle)
    {
        GameObject g = Empty(name, root, at); g.layer = Interact; g.transform.rotation = Quaternion.Euler(0, yaw, 0); Pre("Props/PF_C5_WaterShrine5", g.transform, at, yaw, "Hinh"); Box(g, new Vector3(0, .9f, 0), new Vector3(1.3f, 1.8f, 1.3f));
        Box(Child("ChanBe", g.transform, at, Env), new Vector3(0, .8f, 0), new Vector3(1.05f, 1.6f, 1.05f));
        var s = g.AddComponent<CleansingShrine>(); Light glow = Lib.PointLight("Den_Nuoc", g.transform, at + Vector3.up * 2.1f, "#5CE6E8", 7, 14); GameObject flow = Pre("FX5_ShrineFlow", g.transform, at + Vector3.up * 1.5f), wave = Pre("FX5_WashWave", root, wash, 0, name + "_Song"); Quiet(flow);
        Set(s, "worldState", world); Set(s, "puzzleId", puzzle ?? ""); Set(s, "washCenter", Empty("TamRua", g.transform, wash).transform); Num(s, "washRadius", radius); Set(s, "glow", glow); Arr(s, "flow", new Object[] { flow.GetComponentInChildren<ParticleSystem>() }); Set(s, "wave", wave.transform); wave.SetActive(false); return s;
    }
    static void Quiet(GameObject g) { foreach (ParticleSystem p in g.GetComponentsInChildren<ParticleSystem>(true)) { var m = p.main; m.playOnAwake = false; m.stopAction = ParticleSystemStopAction.None; } }

    static void Shrines()
    {
        Shrine("Shrine_C5_Suoi", new Vector3(-5, 3, 91.5f), 90, new Vector3(0, 3, 97), 14, WorldIds.PuzzleThanhTay);
        Shrine("Shrine_C5_Arena_E", Around(15, 14), -90, Arena, 18, null); Shrine("Shrine_C5_Arena_W", Around(15, 194), 90, Arena, 18, null);
        // Sương tím bít hầm vào Đấu Trường tới khi suối Thủy Tinh rửa sạch.
        GameObject wall = Empty("SuongChanLoi", root, new Vector3(0, 3, 105.5f)); GameObject block = Child("Chan", wall.transform, wall.transform.position, Env); Box(block, new Vector3(0, 2.5f, 0), new Vector3(7, 5, .7f));
        GameObject fog = Pre("FX5_SuongChanLoi", wall.transform, wall.transform.position); var v = wall.AddComponent<StateVisual>(); Set(v, "worldState", world); EnumSet(v, "set", StateSet.Puzzles); Set(v, "id", WorldIds.PuzzleThanhTay); Arr(v, "hideWhenSet", new Object[] { block, fog }); Arr(v, "showWhenSet", new Object[0]);
    }

    // ---------------------------------------------------------------- quái FSM
    static void Enemies()
    {
        Transform group = Empty("Enemies", root, Vector3.zero).transform;
        void E(string prefab, string name, float yaw, params Vector3[] route)
        {
            GameObject g = Pre(prefab, group, route[0], yaw, name); var brain = g.GetComponent<C5EnemyBrain>();
            Arr(brain, "patrolPoints", route.Select((p, i) => (Object)Empty($"Tuan_{name}_{i + 1}", group, p).transform).ToArray());
        }
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        E("PF_VuAnhLinhMach", "VuAnh_1", 180, V(-3, 0, 24), V(4, 0, 24.5f)); E("PF_VuAnhLinhMach", "VuAnh_2", 180, V(7.4f, 0, 19), V(7.6f, 0, 26)); E("PF_VuAnhLinhMach", "VuAnh_3", 180, V(0, 0, 28), V(-6.5f, 0, 25));
        E("PF_TanAnhKhacCo", "TanAnh_1", 180, V(6.2f, 1.5f, 80.5f), V(3.4f, 1.5f, 80.8f)); E("PF_HacAnhHoTruc", "HoTruc_1", 180, V(-1.5f, 1.5f, 76.5f), V(3.5f, 1.5f, 74.5f));
        E("PF_TanAnhKhacCo", "TanAnh_2", 180, V(-5.5f, 3, 99.5f), V(-8, 3, 97)); E("PF_HacAnhHoTruc", "HoTruc_2", 180, V(0, 3, 101.5f), V(3, 3, 98.5f));
    }

    // ---------------------------------------------------------------- Hắc Sương Vương
    static BossHacSuongVuong Boss()
    {
        GameObject center = Empty("TamDauTruong", root, Arena), g = Pre("PF_HacSuongVuong", root, Arena + Vector3.forward * 6.5f, 180); var boss = g.GetComponent<BossHacSuongVuong>();
        var ghosts = Enumerable.Range(1, 2).Select(i => (Object)Pre("PF_HacSuong_AoAnh", root, Arena, 0, "AoAnh_" + i).GetComponent<HacSuongIllusion>()).ToArray(); GameObject ring = Pre("PF_HSV_VongBay", root, Arena);
        Set(boss, "worldState", world); Set(boss, "saveOnDefeat", save); Set(boss, "arenaCenter", center.transform); Arr(boss, "illusions", ghosts); Arr(boss, "ringPieces", ring.transform.Cast<Transform>().Cast<Object>().ToArray()); Brain(boss, false); return boss;
    }

    // Bộ não lai chỉ có ở Hắc Sương Vương: PPO nếu đã có ONNX, nếu không thì FSM dự phòng.
    internal static BossHybridBrain Brain(BossHacSuongVuong boss, bool training)
    {
        Transform old = boss.transform.Find("BoNao"); if (old) Object.DestroyImmediate(old.gameObject);
        var go = new GameObject("BoNao"); go.transform.SetParent(boss.transform, false); var mind = new GameObject("PPO"); mind.transform.SetParent(go.transform, false); mind.SetActive(false);
        var bp = mind.AddComponent<BehaviorParameters>(); bp.BehaviorName = "BossHacSuongVuong"; bp.BrainParameters.VectorObservationSize = 20; bp.BrainParameters.NumStackedVectorObservations = 1; bp.BrainParameters.ActionSpec = ActionSpec.MakeDiscrete(6, 4);
        bp.BehaviorType = training ? BehaviorType.Default : BehaviorType.InferenceOnly; bp.InferenceDevice = InferenceDevice.Burst; bp.UseChildSensors = false; bp.Model = training ? null : Load<ModelAsset>("Assets/_Project/Data/Policies/HacSuongVuongPolicy.onnx");
        var agent = mind.AddComponent<BossHacSuongMLAgent>(); agent.MaxStep = 0; Set(agent, "boss", boss); agent.enabled = training; mind.SetActive(true);
        var fsm = go.AddComponent<BossHacSuongFSM>(); Set(fsm, "boss", boss); var brain = go.AddComponent<BossHybridBrain>(); Set(brain, "agent", agent); Set(brain, "behavior", bp); Set(brain, "fallbackTactics", fsm); Set(brain, "training", training); Set(boss, "brain", brain); return brain;
    }

    static GameObject Leaf(Transform parent, Vector3 at)
    {
        GameObject leaf = Pre("Props/PF_C5_ArenaGateLeaf", parent, at, 0, "CanhCong"); Box(Child("Chan", leaf.transform, at, Env), new Vector3(0, 2.3f, 0), new Vector3(4.6f, 4.6f, .45f)); return leaf;
    }

    static void Gates(BossHacSuongVuong boss)
    {
        Prop("ArenaGate", new Vector3(0, 3, 111.6f)); Prop("ArenaGate", new Vector3(0, 3, 150.4f), 180);
        GameObject back = Empty("CongKhoa_Truoc", root, new Vector3(0, 3, 111.6f)); Transform leaf = Leaf(back.transform, back.transform.position).transform; Set(back.AddComponent<DropLeaf>(), "leaf", leaf);
        GameObject enter = Empty("ArenaGate_C5", root, new Vector3(0, 4.5f, 116.2f)); enter.layer = IgnoreRay; Box(enter, Vector3.zero, new Vector3(9, 3, 1.6f), true); var body = enter.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
        var gate = enter.AddComponent<ArenaGate>(); Set(gate, "worldState", world); Set(gate, "boss", boss); Set(gate, "gateBehind", back); Set(gate, "bossId", WorldIds.BossHacSuong); back.SetActive(false);
        GameObject exit = Empty("CongRa_NgaRe", root, new Vector3(0, 3, 150.4f)); leaf = Leaf(exit.transform, exit.transform.position).transform;
        var g = exit.AddComponent<StateGate>(); Set(g, "worldState", world); EnumSet(g, "set", StateSet.Bosses); Set(g, "id", WorldIds.BossHacSuong); Set(g, "panel", leaf); Num(g, "rise", 4.6f);
    }

    // ---------------------------------------------------------------- không khí và ánh sáng
    static Chapter05Atmosphere Air()
    {
        var a = Empty("KhongKhi_C5", root, Vector3.zero).AddComponent<Chapter05Atmosphere>(); Set(a, "player", GO("PF_An_Prototype").transform); Set(a, "worldState", world); var so = new SerializedObject(a); var z = so.FindProperty("zones"); z.arraySize = 0;
        void Z(string title, Vector3 min, Vector3 max, string fog, float density, string ambient)
        {
            var e = z.GetArrayElementAtIndex(z.arraySize++); var b = new Bounds(); b.SetMinMax(min, max); e.FindPropertyRelative("title").stringValue = title; e.FindPropertyRelative("area").boundsValue = b;
            e.FindPropertyRelative("fog").colorValue = Hex(fog); e.FindPropertyRelative("density").floatValue = density; e.FindPropertyRelative("ambient").colorValue = Hex(ambient);
        }
        Z("Tiền Sảnh", new Vector3(-30, -20, -30), new Vector3(30, 40, 40), "#1E122A", .017f, "#5A4E6E"); Z("Hành Lang Tứ Linh", new Vector3(-30, -20, 38), new Vector3(30, 40, 110), "#1E1A30", .014f, "#56566F");
        Z("Đấu Trường", new Vector3(-30, -20, 109), new Vector3(30, 40, 153), "#1E122A", .012f, "#584A6C"); Z("Ngã Rẽ", new Vector3(-30, -20, 153), new Vector3(30, 40, 240), "#1E122A", .014f, "#5C5468");
        Z("Thiên Quang", new Vector3(-30, 5.2f, 168), new Vector3(0, 40, 240), "#6C6A48", .011f, "#8E8460"); Z("Vết Nứt", new Vector3(0, -30, 168), new Vector3(40, 1.6f, 240), "#170B22", .017f, "#574A60"); so.ApplyModifiedPropertiesWithoutUndo();
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Hex("#5A4E6E"); RenderSettings.ambientEquatorColor = Hex("#5A4E6E") * .8f; RenderSettings.ambientGroundColor = Hex("#5A4E6E") * .55f;
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = Hex("#1E122A"); RenderSettings.fogDensity = .017f; RenderSettings.skybox = null; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = null; RenderSettings.reflectionIntensity = .3f;
        Light sun = GO("Directional Light").GetComponent<Light>(); sun.color = Hex("#9A8FC4"); sun.intensity = .32f; sun.shadows = LightShadows.None; sun.transform.rotation = Quaternion.Euler(62, 20, 0);
        Lib.ChapterVolume("VP_C5_TrucLinhMach", .55f, 1.05f, "#FBF6FF", 6, 8, .24f, .85f); return a;
    }

    static Light Lamp(string name, Vector3 at, string hex, float range, float k) { Light l = Lib.PointLight("Den_" + name, lamps, at, hex, range, k); return l; }

    static void Lights()
    {
        string purple = "#8A6BE0", gold = "#F2B84B", jade = "#4FB8A6", moon = "#9FB4E8";
        Lamp("K1_Vom", new Vector3(0, 7.5f, 16), purple, 20, 70); Lamp("K1_Vao", new Vector3(0, 3.6f, -2), moon, 10, 16); Lamp("K1_Sau", new Vector3(5.5f, 5, 28), moon, 14, 30); Lamp("K1_Truoc", new Vector3(5, 5.5f, 5), moon, 14, 30);
        Lamp("K2_BoA", new Vector3(5, 5.6f, 47), moon, 16, 42); Lamp("K2_Vuc", new Vector3(0, -4.5f, 59), purple, 18, 60); Lamp("K2_B", new Vector3(-3, 8, 74), moon, 20, 78); Lamp("K2_B2", new Vector3(8, 5.4f, 80), gold, 11, 16);
        Lamp("K2_Suoi", new Vector3(-8, 3.2f, 87), jade, 13, 30); Lamp("K2_C", new Vector3(3, 8.5f, 96), moon, 20, 78); Lamp("K2_Ham", new Vector3(0, 6, 108.5f), purple, 9, 14);
        for (int i = 0; i < 4; i++) { Vector3 p = Around(12.5f, 45 + i * 90, 9.2f); Lamp("K3_" + i, p, i % 2 == 0 ? moon : purple, 22, 95); }
        Light key = Lib.SpotLight("Den_K3_Troi", lamps, new Vector3(0, 14.5f, 131), Arena, "#C9B6FF", 24, 118, 260, true); key.shadowStrength = .75f;
        Lamp("K4", new Vector3(0, 7.4f, 161), moon, 16, 40); Lamp("K4_Trai", new Vector3(-8, 8, 169), "#FFE2A0", 12, 24); Lamp("K4_Phai", new Vector3(8, 4.5f, 170), purple, 12, 24);
        Lamp("K4B_1", new Vector3(8, 1.6f, 180), "#A98BE0", 14, 34); Lamp("K4B_2", new Vector3(10, 1.8f, 191), "#A98BE0", 14, 34);
    }

    // ---------------------------------------------------------------- hai kết cục
    static ParticleSystem Burst(string name, Transform parent, Vector3 at, string hex, int count, float speed, float radius, float size, float life)
    {
        Color a = Hex(hex), b = a; b.a = .2f; ParticleSystem p = Lib.Particles(name, parent, at, Lib.ParticleMat("M34_FX_Ember", "#FFC060", true), 0, life, speed, size, a, b, ParticleSystemShapeType.Cone, radius, 16, -.05f, max: count * 4); var m = p.main; m.playOnAwake = false; m.loop = false; m.duration = 2.4f;
        var e = p.emission; e.SetBursts(new[] { new ParticleSystem.Burst(0, (short)count), new ParticleSystem.Burst(.7f, (short)count), new ParticleSystem.Burst(1.4f, (short)count) }); return p;
    }

    static EndingController Ending(string name, EndingController.EndingKind kind, Vector3 at, Vector3 box, Vector3 mark, Vector3 camA, Vector3 lookA, Vector3 camB, Vector3 lookB, float fov, Chapter05Atmosphere air, string body)
    {
        GameObject g = Empty(name, root, at); g.layer = Interact; Box(g, Vector3.zero, box); var e = g.AddComponent<EndingController>(); EnumInt(e, "kind", (int)kind);
        Transform Spot(string n, Vector3 p, Vector3 look) { var t = Empty(n, g.transform, p).transform; t.rotation = Quaternion.LookRotation(look - p); return t; }
        Transform m = Empty("ChoDung", g.transform, mark).transform; var cam = Empty("CineCamera", g.transform, camA).AddComponent<Camera>(); cam.fieldOfView = fov; cam.nearClipPlane = .1f; cam.farClipPlane = 250; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Hex("#150D1E"); cam.depth = 2; cam.enabled = false;
        var data = cam.gameObject.AddComponent<UniversalAdditionalCameraData>(); data.renderPostProcessing = true; data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        Set(e, "worldState", world); Set(e, "saveService", save); Set(e, "storyPanel", story); Set(e, "cineCamera", cam); Set(e, "camFrom", Spot("MayQuay_Dau", camA, lookA)); Set(e, "camTo", Spot("MayQuay_Cuoi", camB, lookB)); Set(e, "actorMark", m);
        Set(e, "handLantern", Hand()); Arr(e, "hudCanvases", new Object[] { GO("Canvas_Gameplay").GetComponent<Canvas>() }); Set(e, "atmosphere", air); Set(e, "endBody", body); return e;
    }
    static GameObject Hand() => FindDeep(GO("PF_An_Prototype").transform, "LanternVisual").gameObject;
    static void EnumInt(Object o, string field, int v) { var so = new SerializedObject(o); so.FindProperty(field).enumValueIndex = v; so.ApplyModifiedPropertiesWithoutUndo(); }

    static void Endings(Chapter05Atmosphere air)
    {
        // Kết 1: giếng trời +4,5 m, đặt Đèn Sen lên Trống Đồng.
        Vector3 top = Grotto + Vector3.up * .9f, drum = top + Vector3.up * 1.62f;
        var e = Ending("Ket1_BinhMinhLinhMach", EndingController.EndingKind.BinhMinh, top + Vector3.up * .95f, new Vector3(2.5f, 1.9f, 2.5f), top + new Vector3(0, .02f, -1.75f), Grotto + new Vector3(-4.6f, 2.5f, -7.2f), Grotto + new Vector3(0, 2.1f, 0), Grotto + new Vector3(4.2f, 1.7f, -8.6f), Grotto + new Vector3(0, 5.6f, 1.5f), 54, air,
            "An đặt Lồng Đèn Sen lên mặt Trống Đồng. Nắng giếng trời rọi xuống, tiếng trống ngân qua mọi mạch hang. Rùa Vàng, Chim Lạc, Sơn Tinh và Thủy Tinh bay lên trong ánh bình minh; Hắc Sương tan khỏi Sơn Đoòng.");
        Set(e, "lightGain", 1.6f); Light sky = Lib.SpotLight("Den_GiengTroi", lamps, Grotto + new Vector3(1.5f, 21, 1), Grotto, "#FFECA0", 34, 50, 2600, true), fill = Lamp("Ket1_Bu", Grotto + new Vector3(0, 6.2f, -2.5f), "#FFE7A8", 18, 95); Lib.LightShaft(lamps, Grotto + new Vector3(1.2f, 20, .8f), Grotto + Vector3.up * .2f, 3.2f, "#FFECA0", .10f);
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(disc.GetComponent<Collider>()); disc.name = "BauTroi"; disc.transform.SetParent(art, false); disc.transform.SetPositionAndRotation(new Vector3(-13, 34, 188.5f), Quaternion.Euler(-90, 0, 0)); disc.transform.localScale = new Vector3(26, 26, 1);
        Material skyMat = AssetDatabase.FindAssets("M12_SkyWarm t:Material").Select(AssetDatabase.GUIDToAssetPath).Select(Load<Material>).First(); disc.GetComponent<Renderer>().sharedMaterial = skyMat; disc.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        GameObject lantern = Object.Instantiate(Hand(), e.transform); lantern.name = "DenSen_TrenTrong"; lantern.SetActive(true);
        foreach (MonoBehaviour mb in lantern.GetComponentsInChildren<MonoBehaviour>(true)) if (!(mb is UniversalAdditionalLightData)) Object.DestroyImmediate(mb);
        foreach (Light l in lantern.GetComponentsInChildren<Light>(true)) if (l.type == LightType.Spot) l.enabled = false;
        lantern.transform.rotation = Quaternion.identity; Bounds b = Lib.Bounds(lantern); lantern.transform.position += drum - new Vector3(b.center.x, b.min.y, b.center.z); Lib.PointLight("Den_Sen", lantern.transform, drum + Vector3.up * .5f, "#FFC46A", 7, 10);
        Set(e, "placedLantern", lantern); Set(e, "swirlCenter", Empty("TamXoay", e.transform, Grotto).transform); Arr(e, "lights", new Object[] { sky, fill });
        Arr(e, "startFx", new Object[] { Burst("BuiVang", e.transform, drum, "#FFD98A", 14, 1.1f, .9f, .07f, 2.4f) }); Arr(e, "climaxFx", new Object[] { Burst("BungSang", e.transform, drum, "#FFE9B0", 70, 4.4f, 1.1f, .11f, 2.8f), Burst("LanSang", e.transform, Grotto + Vector3.up * .3f, "#FFD070", 60, 2.2f, 5.5f, .09f, 3f) });
        var so = new SerializedObject(e); var list = so.FindProperty("spirits"); list.arraySize = 4; int i = 0;
        foreach (var (id, dx, dy, dz, scale, tx, ty, tz, swirl) in new[] { ("KimQuy", -3.9f, 0f, 2.2f, .85f, -1.2f, 10f, .6f, 200f), ("ChimLac", 3.6f, .9f, 3.4f, .8f, 1.4f, 13f, -.6f, 250f), ("SonTinh", -1.9f, .1f, 4.9f, 1.05f, -.7f, 8.4f, 1.2f, 150f), ("ThuyTinh", 1.8f, .1f, 5.1f, 1.05f, 1f, 7.4f, .4f, 160f) })
        {
            GameObject s = Prop(id, Grotto + new Vector3(dx, dy, dz), 180 - dx * 6, false, scale, root); s.name = "LinhThan_" + id; foreach (Transform t in s.GetComponentsInChildren<Transform>(true)) t.gameObject.isStatic = false;
            Color c = Hex(id == "ThuyTinh" ? "#7FE8EA" : "#FFD98A"), c1 = c; c1.a = .3f; Lib.Particles("Vet", s.transform, s.transform.position + Vector3.up * .8f, Lib.ParticleMat("M34_FX_Ember", "#FFC060", true), 10, 2, .25f, .07f, c, c1, ParticleSystemShapeType.Sphere, .8f, max: 40);
            var r = list.GetArrayElementAtIndex(i); r.FindPropertyRelative("body").objectReferenceValue = s.transform; r.FindPropertyRelative("to").vector3Value = Grotto + new Vector3(tx, ty, tz); r.FindPropertyRelative("from").floatValue = 38 + i * 4; r.FindPropertyRelative("swirl").floatValue = swirl; i++;
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        // Kết 2: hang sâu −6 m, xích ấn khóa Vết Nứt Thời Gian.
        Transform disc2 = GO("VetNut").transform; Vector3 face = Rift + Vector3.back * .55f;
        e = Ending("Ket2_PhongAnVinhHang", EndingController.EndingKind.PhongAn, Pit + new Vector3(-.1f, 1.1f, 2.6f), new Vector3(3.4f, 2.2f, 1.2f), Pit + new Vector3(-.1f, .02f, 1.3f), Pit + new Vector3(-2.6f, 1.5f, -3.6f), Pit + new Vector3(-.1f, 2.1f, 4), Pit + new Vector3(1.7f, 1.2f, -4.4f), Pit + new Vector3(-.2f, 2.9f, 5), 58, air,
            "An nâng Lồng Đèn Sen trước Vết Nứt Thời Gian. Xích vàng từ hoa văn Trống Đồng khóa chặt xoáy tối. Hắc Sương không còn lối về, và ánh đèn của người giữ ấn ở lại dưới lòng hang, mãi mãi.");
        Set(e, "lightGain", 2.6f); Light gold = Lamp("Ket2_An", Rift + new Vector3(0, .4f, -2.4f), "#F2B84B", 12, 10), violet = Lamp("Ket2_Xoay", Rift + new Vector3(0, 0, -1.6f), "#8A4FFF", 15, 40);
        GameObject seal = Empty("AnPhong", e.transform, face); Pre("Props/PF_C5_SealRing", seal.transform, face); Pre("Props/PF_C5_SealMedal", seal.transform, face + Vector3.back * .12f);
        var chains = new Object[6]; for (int k = 0; k < 6; k++) { Vector3 d = Quaternion.Euler(0, 0, 18 + k * 60) * Vector3.up; GameObject c = Pre("Props/PF_C5_SealChain", e.transform, face + Vector3.back * .08f + d * .85f, 0, "Xich_" + (k + 1)); c.transform.rotation = Quaternion.FromToRotation(Vector3.up, d); chains[k] = c.transform; }
        Arr(e, "chains", chains); Set(e, "seal", seal.transform); Set(e, "rift", disc2); Set(e, "riftRenderer", disc2.GetComponentInChildren<MeshRenderer>()); Arr(e, "lights", new Object[] { gold, violet });
        Arr(e, "startFx", new Object[] { Burst("BuiAn", e.transform, Pit + new Vector3(0, .1f, 1.3f), "#F2C66A", 16, 1.2f, 1.3f, .06f, 2.2f) }); Arr(e, "climaxFx", new Object[] { Burst("KhoaAn", e.transform, face + Vector3.back * .3f, "#FFD98A", 60, 3.4f, 2.4f, .1f, 2.2f) });
        foreach (GameObject h in new[] { seal }.Concat(chains.Select(c => ((Transform)c).gameObject))) h.SetActive(true);
    }

    // ---------------------------------------------------------------- HUD, lời vọng, nhiệm vụ
    static void Hud(BossHacSuongVuong boss)
    {
        Transform hud = GO("HUD_VietNam").transform, bar = hud.Find("BossBar_Root");
        foreach (string n in new[] { "HUD_WaterShrinePrompt", "C4_WaterGauge", "C4_TideWarning", "HUD_EarthTilePrompt" }) { Transform t = hud.Find(n); if (t) t.gameObject.SetActive(false); }
        void Text(string path, string s) { Transform t = hud.Find(path); if (t) Set(t.GetComponent<TMP_Text>(), "m_text", s); else Debug.LogWarning("[C5] thiếu HUD " + path); }
        Text("QuestCluster/ChapterRibbon/TXT_Chapter", "CHƯƠNG 5 · TRỤC LINH MẠCH"); Text("BossBar_Root/TXT_BossName", "HẮC SƯƠNG VƯƠNG"); Text("BossBar_Root/TXT_BossPlace", "TRÙM CUỐI · TRỤC LINH MẠCH");
        Set(boss, "bossBar", bar.gameObject); Set(boss, "bossBarFill", bar.Find("Value")); Set(boss, "bossBarLabel", bar.Find("TXT_BossName").GetComponent<TMP_Text>());
        var h = GO("C34_UI_Hud").AddComponent<Chapter05Hud>(); Set(h, "boss", boss); Set(h, "warningGroup", bar.Find("Warning").gameObject); Set(h, "warningText", bar.Find("Warning/TXT_Warning").GetComponent<TMP_Text>());
    }

    static void Echoes()
    {
        var echo = Empty("SpiritEcho_C5", root, Vector3.zero).AddComponent<SpiritEcho>(); Set(echo, "worldState", world); var so = new SerializedObject(echo); SerializedProperty state = so.FindProperty("stateLines"), zone = so.FindProperty("zoneLines"); state.arraySize = zone.arraySize = 0;
        void Line(SerializedProperty e, string text, float seconds) { e.FindPropertyRelative("text").stringValue = text; e.FindPropertyRelative("seconds").floatValue = seconds; }
        void S(StateSet set, string id, string text, float seconds) { var e = state.GetArrayElementAtIndex(state.arraySize++); e.FindPropertyRelative("set").enumValueIndex = (int)set; e.FindPropertyRelative("id").stringValue = id; Line(e, text, seconds); }
        void Z(Vector3 c, Vector3 size, string text, float seconds, StateSet skip, string id) { var e = zone.GetArrayElementAtIndex(zone.arraySize++); e.FindPropertyRelative("center").vector3Value = c; e.FindPropertyRelative("size").vector3Value = size; e.FindPropertyRelative("skipSet").enumValueIndex = (int)skip; e.FindPropertyRelative("skipId").stringValue = id; Line(e, text, seconds); }
        string done = WorldIds.PuzzleThanhTay, king = WorldIds.BossHacSuong;
        Z(new Vector3(0, 2, 7), new Vector3(22, 6, 12), "Rùa Vàng: “Đây là Trục Linh Mạch. Mọi dòng linh khí của hang đều đổ về chỗ này.”", 5, StateSet.Puzzles, done);
        Z(new Vector3(0, 2, 49), new Vector3(20, 6, 7), "Chim Lạc: “Gió ta gửi còn ở giữa vực. Bước vào cột gió rồi lướt sang.”", 4.5f, StateSet.Puzzles, done);
        Z(new Vector3(0, 3, 81), new Vector3(8, 5, 4), "Sơn Tinh: “Hai khối rune dưới suối. Nâng khối gần một mức, khối xa hai mức.”", 5, StateSet.Puzzles, done);
        Z(new Vector3(0, 4, 93), new Vector3(16, 5, 6), "Thủy Tinh: “Sương tím bít hầm. Xả mạch nước ở bệ bên trái.”", 4.5f, StateSet.Puzzles, done);
        S(StateSet.Puzzles, done, "Thủy Tinh: “Lối vào sạch rồi. Nó đang chờ ngươi trên mặt trống.”", 4.5f); S(StateSet.Bosses, king, "Hắc Sương Vương: “Sương... sẽ còn trở lại... nếu vết nứt còn mở...”", 5);
        Z(new Vector3(0, 4.5f, 160), new Vector3(20, 5, 6), "Rùa Vàng: “Bên trái là ánh trời, bên phải là vết nứt. Con hãy tự chọn.”", 5.5f, StateSet.Flags, WorldIds.Ending1); so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Quest()
    {
        var so = new SerializedObject(One<ChapterQuestTracker>()); so.FindProperty("doneText").stringValue = "Chọn kết cục: lối trái lên giếng trời,\nlối phải xuống Vết Nứt Thời Gian."; var list = so.FindProperty("steps"); list.arraySize = 2;
        var steps = new[] { ("Cưỡi gió qua vực, nâng khối rune,\nxả suối rửa sương tím.", StateSet.Puzzles, WorldIds.PuzzleThanhTay), ("Vào Đấu Trường Mặt Trống,\nđánh bại Hắc Sương Vương.", StateSet.Bosses, WorldIds.BossHacSuong) };
        for (int i = 0; i < 2; i++)
        {
            var step = list.GetArrayElementAtIndex(i); step.FindPropertyRelative("text").stringValue = steps[i].Item1; var reqs = step.FindPropertyRelative("requirements"); reqs.arraySize = 1; var r = reqs.GetArrayElementAtIndex(0);
            r.FindPropertyRelative("set").enumValueIndex = (int)steps[i].Item2; r.FindPropertyRelative("id").stringValue = steps[i].Item3; r.FindPropertyRelative("displayName").stringValue = steps[i].Item3;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
