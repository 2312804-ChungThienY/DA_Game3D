using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static BuilderUtil;
using static Chapter03GameplaySetup;
using Lib = C34ArtLibrary;

// Gắn gameplay chương 4 lên scene 05 do C34SceneBuilderC4 dựng (hình, collider tĩnh, ánh sáng).
// BuildC4 xóa mọi gốc C34_* nên dựng lại từ đầu được. Trợ giúp dùng chung nằm ở Chapter03GameplaySetup.
public static class Chapter04GameplaySetup
{
    const string NavPath = "Assets/_Project/Scenes/05_SongNgamThuyTinh_NavMesh.asset";
    const int Env = 3, Enemy = 7, Interact = 8, Hurt = 9, LanternTarget = 10, IgnoreRay = 2;

    [MenuItem("Tools/Son Doong/C4 Gameplay/Rebuild scene 05 (art + gameplay)")]
    public static void Rebuild()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Thoát Play Mode trước.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        C34SceneBuilder.BuildC4();
        Build();
    }

    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != C34SceneBuilder.C4Scene) throw new Exception("Cần mở 05_SongNgamThuyTinh.");
        if (FindInScene("C34_C4_Gameplay")) throw new Exception("Gameplay đã gắn. Chạy BuildC4 trước khi gắn lại.");
        Chapter04Data.Build();

        Begin("C34_C4_Gameplay");
        Dictionary<string, GameObject> fromC2 = BorrowFromChapter2(scene);
        UnityEngine.Object.DestroyImmediate(fromC2["HacAnh_C2_1"]);
        CheckpointAltar[] altars =
        {
            Camp("CP_C4_Start", "c4_cp_start", new Vector3(-3.4f, 0.1f, -4.8f), 20),
            Camp("CP_C4_Mid", "c4_cp_mid", new Vector3(-3.6f, 0.1f, 32.9f), 40),
            Camp("CP_C4_Arena", "c4_cp_arena", new Vector3(3f, 0.1f, 73f), -60)
        };
        Set(save, "checkpoints", altars);

        WaterBody[] water = Waters(out WaterShrine tideShrine, out WaterShrine arenaShrine);
        Puzzles();
        Knowledge(fromC2["Text"]);
        UnityEngine.Object.DestroyImmediate(fromC2["Text"]);
        Pickups();
        Enemies();
        BossThuongLuong boss = Boss(arenaShrine, out ThuongLuongFocusReceiver focus);
        ArenaEntrance(boss);
        Ending();
        Hud(boss, focus, tideShrine, arenaShrine);
        Echoes();
        Quest();
        Camera();
        BakeNavMesh(NavPath);
        AddToBuild(C34SceneBuilder.C4Scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[C4] Đã gắn gameplay chương 4 ({water.Length} hồ nước).");
    }

    // ---------------------------------------------------------------- nước, bè, đền
    static WaterBody[] Waters(out WaterShrine tide, out WaterShrine arena)
    {
        Transform group = Empty("Water", root, Vector3.zero).transform;
        WaterBody p1 = Body(group, "c4_water_p1", true, 0, new[] { -2.3f, -1.2f, -0.1f }, new Vector2(-9, 9), new[] { "Water_P1" },
            new[] { Raft("Raft_P1", -2.35f) }, new Vector4(-8, 8, 0, 8));
        WaterBody p2 = Body(group, "c4_water_p2", true, 1, new[] { -1.9f, -0.5f, -0.1f }, new Vector2(9, 30), new[] { "Water_P2" },
            new[] { Raft("Raft_P2", -1.85f), Raft("Raft_P2_2", -1.85f) }, new Vector4(-7, 7, 14, 26));
        WaterBody p3 = Body(group, "c4_water_p3", true, 1, new[] { -2.9f, -1.6f, -0.1f }, new Vector2(30, 46.4f), new[] { "Water_P3", "Water_P3_Lower" },
            new[] { Raft("Raft_P3", -2.85f), Raft("Raft_P3_2", -2.85f) }, new Vector4(-7, 7, 34, 46), new Vector4(-12, -7, 38, 43));
        WaterBody p4 = Body(group, "c4_water_p4", false, 1, new[] { -0.6f, -0.6f, -0.6f }, new Vector2(46.4f, 76), new[] { "Water_P4_Canal" },
            new FloatingPlatform[0], new Vector4(-6, 6, 50, 68));
        WaterBody p5 = Body(group, "c4_water_arena", false, 1, new[] { -2.9f, -0.5f, -0.5f }, new Vector2(76, 97), new[] { "Water_P5" },
            new FloatingPlatform[0], new Vector4(-7, 7, 79, 93));

        Shrine("Shrine_P1", p1);
        Shrine("Shrine_P2", p2);
        WaterShrine timed = tide = Shrine("Shrine_P3", p3);
        Set(tide, "lowHoldTime", 10f);
        var petals = Enumerable.Range(1, 6).Select(i => FindDeep(timed.transform, "C4_WaterShrine_Petal_" + i).gameObject).ToArray();
        Set(tide, "petals", petals);
        arena = Shrine("Shrine_Arena", p5);
        var so = new SerializedObject(arena);
        so.FindProperty("mode").enumValueIndex = (int)WaterShrine.ShrineMode.DrainOnly;
        so.ApplyModifiedPropertiesWithoutUndo();
        Set(arena, "requiredBossTool", WorldIds.ToolNgocTrieu);

        var guard = Empty("DeepWaterGuard", root, Vector3.zero).AddComponent<DeepWaterGuard>();
        Set(guard, "worldState", world); Set(guard, "splash", Burst("VFX_DeepSplash", guard.transform, Vector3.zero, 40, 3.2f, .55f));
        return new[] { p1, p2, p3, p4, p5 };
    }

    static FloatingPlatform Raft(string name, float lowest)
    {
        GameObject go = GO(name);
        foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        var platform = go.AddComponent<FloatingPlatform>();
        // Một hộp đứng phẳng thay cho collider từng thân gỗ, để An không vấp mép gỗ.
        foreach (Collider c in go.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        go.layer = Env;
        BoxCollider deck = Box(go, new Vector3(0, 0.05f, 0), new Vector3(3f, 0.3f, 3f));
        Set(platform, "deck", deck); Set(platform, "lowestY", lowest);
        return platform;
    }

    static WaterBody Body(Transform group, string id, bool adjustable, int start, float[] levels, Vector2 room, string[] surfaces, FloatingPlatform[] rafts, params Vector4[] areas)
    {
        var body = Empty(id, group, Vector3.zero).AddComponent<WaterBody>();
        Set(body, "worldState", world); Set(body, "waterId", id); Set(body, "startLevel", start); Set(body, "saveLevel", adjustable); Set(body, "adjustable", adjustable);
        Vec2(body, "roomZ", room);
        var planes = surfaces.Select(s => GO(s).transform).ToArray();
        foreach (Transform p in planes) GameObjectUtility.SetStaticEditorFlags(p.gameObject, 0);
        Set(body, "surfaces", planes); Set(body, "rafts", rafts);
        var so = new SerializedObject(body);
        SerializedProperty l = so.FindProperty("levels"), a = so.FindProperty("areas");
        l.arraySize = 3;
        for (int i = 0; i < 3; i++) l.GetArrayElementAtIndex(i).floatValue = levels[i];
        a.arraySize = areas.Length;
        for (int i = 0; i < areas.Length; i++) a.GetArrayElementAtIndex(i).vector4Value = areas[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        foreach (Transform p in planes) p.position = new Vector3(p.position.x, levels[start], p.position.z);
        return body;
    }

    static WaterShrine Shrine(string name, WaterBody body)
    {
        var shrine = GO(name).AddComponent<WaterShrine>();
        Set(shrine, "worldState", world); Set(shrine, "target", body); Set(shrine, "glow", GO("Light_" + name).GetComponent<Light>());
        return shrine;
    }

    // Một chùm giọt nước phát một lần khi gọi Play().
    static ParticleSystem Burst(string name, Transform parent, Vector3 at, int count, float speed, float radius)
    {
        ParticleSystem p = Lib.Particles(name, parent, at, Lib.ParticleMat("M34_FX_WaterMote", "#BFF6F5", true, 1f), 0, .9f, speed, .14f,
            new Color(.8f, 1, 1, .95f), new Color(.35f, .85f, .95f, .2f), radius: radius, angle: 28, gravity: .9f, max: count + 10);
        Once(p, count);
        return p;
    }

    static void Once(ParticleSystem p, int count)
    {
        var main = p.main; main.playOnAwake = false; main.loop = false; main.duration = 1f;
        var emission = p.emission; emission.SetBursts(new[] { new ParticleSystem.Burst(0, (short)count) });
    }

    // ---------------------------------------------------------------- câu đố và cổng
    static void Puzzles()
    {
        Vector2 two = new Vector2(2, 2);
        Tile("Tile_P2_1", "c4_tile_p2_1", two);
        Tile("Tile_P3_1", "c4_tile_p3_1", two);
        Tile("Tile_P3_2", "c4_tile_p3_2", two);

        foreach (var (name, id) in new[] { ("Lever_A", WorldIds.LeverA), ("Lever_B", WorldIds.LeverB) })
        {
            GameObject go = GO(name);
            var lever = go.AddComponent<SluiceLever>();
            Set(lever, "worldState", world); Set(lever, "leverId", id); Set(lever, "handle", FindDeep(go.transform, "C4_Lever_Handle"));
            GameObject hit = Child("InteractArea", go.transform, go.transform.position, Interact);
            Box(hit, new Vector3(0, .8f, 0), new Vector3(.9f, 1.6f, .9f));
        }
        var sluice = Empty("Puzzle_C4_CuaVan", root, new Vector3(0, 0, 28)).AddComponent<SluiceGatePuzzle>();
        Set(sluice, "worldState", world);

        GameObject gate = GO("Gate_P2");
        Transform panel = FindDeep(gate.transform, "C4_SluiceGate_Panel");
        foreach (Transform t in gate.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        Gate(gate, panel, StateSet.Puzzles, WorldIds.PuzzleCuaVan, 4f);
        // Nước rỉ qua khe van tắt khi cửa đã kéo lên.
        var leaks = FindAll<ParticleSystem>().Where(p => p.name == "VFX_GateLeak").Select(p => p.gameObject).ToArray();
        Visual(gate, StateSet.Puzzles, WorldIds.PuzzleCuaVan, leaks, null);

        GameObject p3 = GO("Gate_P3");
        Gate(p3, Panel(panel, p3.transform, new Vector3(0, 0, 46.3f)), StateSet.Puzzles, WorldIds.PuzzleDenNgap, 3.6f);

        GameObject key = GO("Key_DenNgap");
        GameObject area = Child("InteractArea", key.transform, key.transform.position, Interact);
        BoxCollider keyBox = Box(area, Vector3.zero, Vector3.one);
        area.transform.localScale = Vector3.one / key.transform.localScale.x;
        var view = Empty("Visual", key.transform, key.transform.position);
        view.transform.rotation = key.transform.rotation;
        foreach (Transform t in key.transform.Cast<Transform>().Where(t => t != area.transform && t != view.transform).ToArray()) t.SetParent(view.transform, true);
        MoveRenderer(key, view.transform);
        var pick = key.AddComponent<TempleKey>();
        Set(pick, "worldState", world); Set(pick, "visual", view); Set(pick, "hitArea", keyBox);

        GameObject socketGo = GO("KeySocket_DenNgap");
        GameObject placed = Lib.Place("C4_Key", socketGo.transform, socketGo.transform.position + socketGo.transform.forward * .16f, socketGo.transform.eulerAngles.y, 1.1f, "PlacedKey", false);
        foreach (Collider c in placed.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        Lib.PointLight("Light_PlacedKey", placed.transform, placed.transform.position + socketGo.transform.forward * .4f, "#FFC36B", 3, 2);
        GameObject socketHit = Child("InteractArea", socketGo.transform, socketGo.transform.position, Interact);
        Box(socketHit, Vector3.zero, new Vector3(1.3f, 1.3f, .7f));
        var socket = socketGo.AddComponent<KeySocket>();
        Set(socket, "worldState", world); Set(socket, "placedKey", placed);

        // Phù điêu hai trạng thái của đền: đứng ở bờ nam phía tây rọi đèn là hiện.
        GameObject relief = GO("Relief_C4_Temple");
        GameObject point = Empty("RevealPoint", relief.transform, new Vector3(-4.4f, 1f, 36.8f));
        var reveal = relief.AddComponent<LanternRevealSurface>();
        Set(reveal, "revealContent", FindDeep(relief.transform, "C4_Relief_Temple_Glow").gameObject); Set(reveal, "revealPoint", point.transform);
    }

    // Model có thể để MeshRenderer ngay ở gốc: chuyển sang con để ẩn được hình mà giữ script.
    static void MoveRenderer(GameObject go, Transform into)
    {
        var mesh = go.GetComponent<MeshFilter>();
        if (!mesh) return;
        var r = go.GetComponent<MeshRenderer>();
        var copy = Empty("Mesh", into, go.transform.position);
        copy.transform.rotation = go.transform.rotation;
        copy.AddComponent<MeshFilter>().sharedMesh = mesh.sharedMesh;
        copy.AddComponent<MeshRenderer>().sharedMaterials = r.sharedMaterials;
        r.enabled = false;
    }

    static Transform Panel(Transform source, Transform parent, Vector3 at)
    {
        GameObject copy = UnityEngine.Object.Instantiate(source.gameObject);
        copy.name = "Panel";
        copy.transform.SetParent(parent, true);
        copy.transform.position = Vector3.zero;
        copy.transform.rotation = source.rotation;
        Bounds b = Lib.Bounds(copy);
        Vector3 s = copy.transform.localScale;
        copy.transform.localScale = new Vector3(s.x * 3.15f / b.size.x, s.y * 3.7f / b.size.y, s.z);
        b = Lib.Bounds(copy);
        copy.transform.position = new Vector3(at.x - b.center.x, at.y - b.min.y, at.z - b.center.z);
        foreach (Transform t in copy.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Env;
        if (!copy.GetComponentInChildren<Collider>()) throw new Exception("Cánh cửa van không có collider.");
        return copy.transform;
    }

    static void Gate(GameObject go, Transform panel, StateSet set, string id, float rise)
    {
        var gate = go.AddComponent<StateGate>();
        Set(gate, "worldState", world); EnumSet(gate, "set", set); Set(gate, "id", id); Set(gate, "panel", panel); Set(gate, "rise", rise);
    }

    static void Visual(GameObject go, StateSet set, string id, GameObject[] hide, GameObject[] show)
    {
        var v = go.AddComponent<StateVisual>();
        Set(v, "worldState", world); EnumSet(v, "set", set); Set(v, "id", id);
        Set(v, "hideWhenSet", hide ?? new GameObject[0]); Set(v, "showWhenSet", show ?? new GameObject[0]);
    }

    // ---------------------------------------------------------------- bia và bệ
    static void Knowledge(GameObject textTemplate)
    {
        for (int i = 1; i <= 5; i++)
        {
            GameObject go = GO("Lore_C4_P" + i);
            go.transform.Rotate(0, 180, 0, Space.World); // mặt chữ (−Z cục bộ) quay ra phòng
            Transform content = go.transform.Find("RevealContent");
            GameObject text = UnityEngine.Object.Instantiate(textTemplate, content, false);
            text.name = "Text";
            text.transform.localPosition = new Vector3(0, 1.15f, -0.17f);
            text.transform.localRotation = Quaternion.identity;
            var reveal = go.AddComponent<LanternRevealSurface>();
            Set(reveal, "revealContent", content.gameObject); Set(reveal, "revealPoint", go.transform.Find("RevealPoint"));
            var stele = go.AddComponent<LoreStele>();
            Set(stele, "worldState", world); Set(stele, "lore", Chapter04Data.Lore[i - 1]); Set(stele, "reveal", reveal);
            Set(stele, "text3D", text.GetComponent<TMP_Text>()); Set(stele, "readPanel", story);
        }

        for (int k = 1; k <= 3; k++)
        {
            GameObject show = GO($"Fragment_VanhSong_{k}_Display");
            for (int j = 1; j <= 3; j++)
            {
                Transform piece = FindDeep(show.transform, "C4_VanhSong_Frag_" + j);
                if (j != k) { piece.gameObject.SetActive(false); continue; }
                Bounds b = piece.GetComponent<Renderer>().bounds;   // đưa mảnh về giữa bệ
                piece.position += new Vector3(show.transform.position.x - b.center.x, 0, show.transform.position.z - b.center.z);
            }
            Pedestal(k, show, (RewardType.Fragment, "c4_frag_" + k, 1));
        }
        Pedestal(4, GO("Pickup_NgocTrieu"), (RewardType.BossTool, WorldIds.ToolNgocTrieu, 1), (RewardType.Item, InventoryService.ThuocMau, 2));
        GemProxy();

        JournalPanel journal = One<JournalPanel>();
        var so = new SerializedObject(journal);
        SerializedProperty all = so.FindProperty("allLore");
        var list = new List<UnityEngine.Object>();
        for (int i = 0; i < all.arraySize; i++) list.Add(all.GetArrayElementAtIndex(i).objectReferenceValue);
        // Bia chương 3 cũng phải có trong Nhật ký khi An đã sang chương 4.
        for (int i = 1; i <= 5; i++)
            foreach (string c in new[] { "c3", "c4" })
            {
                var lore = AssetDatabase.LoadAssetAtPath<LoreDefinition>($"Assets/_Project/Data/Knowledge/LR_{c}_lore_p{i}.asset");
                if (lore && !list.Contains(lore)) list.Add(lore);
            }
        Set(journal, "allLore", list.OrderBy(l => ((LoreDefinition)l).loreId.StartsWith("c4") ? 2 : ((LoreDefinition)l).loreId.StartsWith("c3") ? 1 : 0).ToArray());
    }

    internal static void GemProxy() => Chapter03GameplaySetup.DisplayProxy("Pickup_NgocTrieu", "QuizPedestal_C4_P4", "Nhận Ngọc Triều", 2.2f);

    static void Pedestal(int index, GameObject closed, params (RewardType, string, int)[] gives)
    {
        var p = GO("QuizPedestal_C4_P" + index).AddComponent<QuizPedestal>();
        Set(p, "worldState", world); Set(p, "inventory", inventory); Set(p, "rewardService", rewards); Set(p, "quizPanel", quiz);
        Set(p, "pedestalId", "c4_ped_p" + index); Set(p, "quiz", Chapter04Data.Quiz("p" + index)); Set(p, "closedVisual", closed);
        SetRewards(p, gives);
    }

    static void Pickups()
    {
        GameObject gem = GO("Pickup_NgocNuoc");
        gem.layer = Interact;
        Box(gem, Vector3.zero, new Vector3(0.75f, 0.75f, 0.75f));
        var ability = gem.AddComponent<AbilityPickup>();
        Set(ability, "worldState", world); Set(ability, "storyPanel", story); Set(ability, "abilityId", WorldIds.AbilityWater);
        Set(ability, "displayName", "Ngọc Nước"); Set(ability, "card", Chapter04Data.StoryCard("SC_C4_NgocNuoc"));
        Visual(gem, StateSet.Abilities, WorldIds.AbilityWater, new[] { FindDeep(gem.transform, "Light_C4_NgocNuoc").gameObject }, null);

        foreach (string kind in new[] { "la_cam", "linh_chi" })
            for (int i = 1; i <= 3; i++)
            {
                string id = $"c4_pickup_{kind}_0{i}";
                var item = GO($"Pickup_c4_{kind}_0{i}").AddComponent<ItemPickup>();
                Set(item, "worldState", world); Set(item, "inventory", inventory); Set(item, "pickupId", id);
                Set(item, "itemId", kind == "la_cam" ? InventoryService.LaCam : InventoryService.LinhChi);
            }
    }

    // ---------------------------------------------------------------- địch
    static void Enemies()
    {
        Transform group = Empty("Enemies", root, Vector3.zero).transform;
        Vector3[] land = { new Vector3(-3.1f, 0, 58.4f), new Vector3(-3f, 0, 61.2f), new Vector3(-3.1f, 0, 64.6f) };
        var wet = new GameObject[3]; var rise = new Transform[3]; var splash = new ParticleSystem[3];
        for (int i = 0; i < 3; i++)
        {
            wet[i] = Ghost(group, GO("VIS_HacAnhNuoc_" + (i + 1)), "HacAnhNuoc_C4_" + (i + 1), land[i], 180, Chapter04Data.Enemy("ED_HacAnhNuoc"), false);
            rise[i] = GO("RisePoint_" + (i + 1)).transform;
            splash[i] = rise[i].GetComponentInChildren<ParticleSystem>();
            var main = splash[i].main; main.playOnAwake = false;
        }
        var ambush = Empty("Spawn_Trigger_P4", root, new Vector3(-4, 1, 56)).AddComponent<WaterShadowAmbush>();
        Set(ambush, "enemies", wet); Set(ambush, "risePoints", rise); Set(ambush, "splashes", splash);
        var so = new SerializedObject(ambush);
        so.FindProperty("trigger").boundsValue = new Bounds(new Vector3(-4, 1.5f, 56f), new Vector3(4, 5, 4));
        so.ApplyModifiedPropertiesWithoutUndo();

        // Vỏ Đá đứng sau nhóm trồi để An gặp từng loại một.
        Vector3[][] routes =
        {
            new[] { new Vector3(-4.6f, 0, 64.4f), new Vector3(-3.4f, 0, 62.8f) },
            new[] { new Vector3(-3.4f, 0, 67.2f), new Vector3(-4.8f, 0, 65.8f) }
        };
        GameObject[] shells = FindAll<Animator>().Select(a => a.transform).Select(t => { while (t && t.name != "VIS_HacAnhVoDa") t = t.parent; return t; })
            .Where(t => t).Select(t => t.gameObject).Distinct().OrderBy(g => g.transform.position.z).ToArray();
        GameObject[] armors = FindAll<Transform>().Where(t => t.name == "ShellArmor_4Plates").Select(t => t.gameObject).OrderBy(g => g.transform.position.z).ToArray();
        if (shells.Length != 2 || armors.Length != 2) throw new Exception($"Vỏ Đá: {shells.Length} thân, {armors.Length} bộ giáp.");
        for (int i = 0; i < 2; i++)
        {
            GameObject go = Ghost(group, shells[i], "HacAnhVoDa_C4_" + (i + 1), routes[i][0], 180, Chapter04Data.Enemy("ED_HacAnhVoDa"), true, armors[i]);
            var points = routes[i].Select((p, k) => Empty($"Patrol_{i + 1}_{k + 1}", group, p).transform).ToArray();
            Set(go.GetComponent<EnemyBrain>(), "patrolPoints", points);
        }
    }

    static GameObject Ghost(Transform group, GameObject model, string name, Vector3 at, float yaw, EnemyDefinition definition, bool armored, GameObject armor = null)
    {
        foreach (Transform t in model.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        GameObject go = Empty(name, group, model.transform.position);
        go.layer = Enemy;
        go.transform.rotation = model.transform.rotation;
        if (armor) armor.transform.SetParent(go.transform, true);
        model.transform.SetParent(go.transform, true);
        model.transform.localPosition = Vector3.zero;

        var plates = new List<Transform>();
        if (armor)
        {
            // Giáp bám theo xương để đi cùng hoạt ảnh.
            if (PrefabUtility.IsPartOfPrefabInstance(armor)) PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(armor), PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (Transform plate in armor.transform.Cast<Transform>().Where(t => t.name.StartsWith("ShellArmor_")).ToArray())
            {
                string bone = plate.name.Contains("Mask") ? "Head" : plate.name.Contains("Chest") ? "Torso" : "UpperArm";
                Transform target = model.GetComponentsInChildren<Transform>(true).Where(t => t.name == bone || t.name.StartsWith(bone + "."))
                    .OrderBy(t => Vector3.Distance(t.position, plate.position)).First();
                foreach (Collider c in plate.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
                plate.SetParent(target, true);
                plates.Add(plate);
            }
            UnityEngine.Object.DestroyImmediate(armor);
            if (plates.Count != 4) throw new Exception($"{name}: cần 4 mảnh giáp, có {plates.Count}.");
        }
        go.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));

        var body = go.AddComponent<CapsuleCollider>();
        body.center = new Vector3(0, .95f, 0); body.height = 1.9f; body.radius = .4f;
        var agent = go.AddComponent<NavMeshAgent>();
        agent.radius = .4f; agent.height = 1.9f; agent.speed = definition.walkSpeed; agent.acceleration = 12; agent.angularSpeed = 360; agent.stoppingDistance = 1.1f;
        var health = go.AddComponent<EnemyHealth>(); Set(health, "definition", definition);
        GameObject aim = Child("AimPoint", go.transform, at + Vector3.up * 1.2f, 0);
        GameObject hit = Child("LanternHitbox", go.transform, at, LanternTarget);
        var cap = hit.AddComponent<CapsuleCollider>(); cap.center = new Vector3(0, .95f, 0); cap.height = 1.9f; cap.radius = .45f;
        if (armored)
        {
            var shell = go.AddComponent<ArmorShellReceiver>();
            Set(shell, "definition", definition); Set(shell, "aimPoint", aim.transform); Set(shell, "plates", plates.ToArray());
        }
        else
        {
            var lantern = go.AddComponent<EnemyLanternReceiver>(); Set(lantern, "definition", definition); Set(lantern, "aimPoint", aim.transform);
        }
        var brain = go.AddComponent<EnemyBrain>();
        Set(brain, "definition", definition); Set(brain, "telegraph", Warning(go.transform, new Vector3(0, 1.1f, .9f), 3f, 5f, .35f));
        var view = model.AddComponent<EnemyPresentation>();
        Set(view, "health", health); Set(view, "brain", brain); Set(view, "animator", model.GetComponentInChildren<Animator>(true));
        return go;
    }

    // ---------------------------------------------------------------- Thuồng Luồng
    static BossThuongLuong Boss(WaterShrine shrine, out ThuongLuongFocusReceiver focus)
    {
        Vector3 center = new Vector3(0, 0, 86);
        GameObject display = GO("Boss_ThuongLuong_Display");
        GameObject go = Empty("Boss_ThuongLuong", root, center + Vector3.down * 7);
        var health = go.AddComponent<EnemyHealth>(); Set(health, "definition", Chapter04Data.Enemy("ED_ThuongLuong"));
        Transform arena = Empty("Arena_ThuongLuong", root, center).transform;

        Transform head = FindDeep(display.transform, "ThuongLuong_Head"), fin = FindDeep(display.transform, "ThuongLuong_TailFin");
        Transform glow = FindDeep(display.transform, "Light_ThuongLuong");
        glow.SetParent(head, true); glow.position = head.position + head.forward * 1.2f + Vector3.up * .5f;
        var segments = Enumerable.Range(1, 10).Select(i => FindDeep(display.transform, "ThuongLuong_Segment_" + i)).ToArray();

        // Phần đuôi quất: thêm 15 đốt nhỏ dần và một vây, tách khỏi thân để quất vào lối vòng mà thân vẫn ở dưới nước.
        Transform tail = Empty("TailWhip", arena, center).transform;
        const int Links = 15;
        var whip = new Transform[Links];
        for (int i = 0; i < Links; i++)
        {
            whip[i] = UnityEngine.Object.Instantiate(segments[0].gameObject, tail).transform;
            whip[i].name = "Whip_" + (i + 1);
            float k = Mathf.Lerp(.72f, .3f, i / (Links - 1f));
            whip[i].localScale = new Vector3(k, k, .72f);
        }
        Transform whipFin = UnityEngine.Object.Instantiate(fin.gameObject, tail).transform;
        whipFin.name = "Whip_Fin"; whipFin.localScale = fin.localScale * .8f;

        foreach (Transform p in segments.Append(head).Append(fin)) p.SetParent(go.transform, true);
        UnityEngine.Object.DestroyImmediate(display);
        foreach (Transform p in go.GetComponentsInChildren<Transform>(true).Concat(tail.GetComponentsInChildren<Transform>(true))) GameObjectUtility.SetStaticEditorFlags(p.gameObject, 0);
        foreach (Collider c in go.GetComponentsInChildren<Collider>(true).Concat(tail.GetComponentsInChildren<Collider>(true)).ToArray()) UnityEngine.Object.DestroyImmediate(c);

        GameObject aim = Child("AimPoint", go.transform, go.transform.position + Vector3.up * .3f, 0);
        GameObject hurt = Child("HeadHurtbox", go.transform, go.transform.position, Hurt);
        var hurtCol = hurt.AddComponent<SphereCollider>(); hurtCol.radius = .95f;
        GameObject target = Child("HeadLanternTarget", go.transform, go.transform.position, LanternTarget);
        var lanternCol = target.AddComponent<SphereCollider>(); lanternCol.radius = .9f;
        hurtCol.enabled = lanternCol.enabled = false;

        float[] angles = { 55, 215, -42 }, radii = { 4.5f, 4.95f, 4.5f };
        var ripples = new ParticleSystem[3];
        for (int i = 0; i < 3; i++)
        {
            float a = angles[i] * Mathf.Deg2Rad;
            GameObject spot = GO("Surface_" + (i + 1));
            spot.transform.position = center + new Vector3(Mathf.Cos(a) * radii[i], -.45f, Mathf.Sin(a) * radii[i]);
            ripples[i] = spot.GetComponentInChildren<ParticleSystem>();
            var main = ripples[i].main; main.playOnAwake = false;
            var emission = ripples[i].emission; emission.rateOverTime = 26;
        }

        GameObject marks = LaneMarks(arena, center);
        ParticleSystem splash = Lib.Particles("VFX_TailSlam", arena, center, Lib.ParticleMat("M34_FX_WaterMote", "#BFF6F5", true, 1f), 0, .8f, 3.6f, .17f,
            new Color(.85f, 1, 1, .95f), new Color(.35f, .85f, .95f, .2f), ParticleSystemShapeType.Box, gravity: .9f, euler: new Vector3(-90, 0, 0),
            box: new Vector3(1.1f, 8.5f, .1f), max: 110);
        Once(splash, 80);

        var boss = go.AddComponent<BossThuongLuong>();
        focus = go.AddComponent<ThuongLuongFocusReceiver>();
        Set(focus, "boss", boss); Set(focus, "aimPoint", aim.transform);
        Set(boss, "worldState", world); Set(boss, "bossId", WorldIds.BossThuongLuong); Set(boss, "displayName", "Thuồng Luồng");
        Set(boss, "saveOnDefeat", save); Set(boss, "defeatCheckpointId", "c4_cp_arena");
        Set(boss, "shrine", shrine); Set(boss, "arenaCenter", arena); Set(boss, "ripples", ripples);
        Set(boss, "head", head); Set(boss, "segments", segments);
        Set(boss, "segmentLengths", Enumerable.Range(0, 10).Select(i => 1.15f * Mathf.Lerp(1f, .36f, i / 9f)).ToArray());
        Set(boss, "tailFin", fin); Set(boss, "headColliders", new Collider[] { hurtCol, lanternCol }); Set(boss, "focus", focus);
        Set(boss, "whip", whip); Set(boss, "whipFin", whipFin); Set(boss, "laneMarks", marks.transform); Set(boss, "slamSplash", splash);
        // Tắt đuôi dựng sẵn trong Editor; lúc chạy trùm tự bật.
        foreach (Transform p in whip.Append(whipFin)) { p.position = center + Vector3.down * 12; p.gameObject.SetActive(false); }
        foreach (Transform p in segments.Append(head).Append(fin)) p.gameObject.SetActive(false);
        return boss;
    }

    // Hai vạch nứt mảnh dài 10 m theo +Z, rộng 1,5 m. Trùm đặt lại vị trí và co theo chiều dài làn lúc chạy.
    static GameObject LaneMarks(Transform parent, Vector3 at)
    {
        GameObject group = Empty("LaneMarks_Tail", parent, at);
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh cubeMesh = cube.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(cube);
        var meshes = new List<CombineInstance>();
        int seed = 0;
        foreach (float side in new[] { -.75f, .75f })
            for (int i = 0; i < 25; i++)
            {
                seed++;
                float jag = ((seed * 7919) % 13 / 13f - .5f) * .16f;
                var p = new Vector3(side + jag, .14f, .4f * (i + .5f));
                meshes.Add(new CombineInstance { mesh = cubeMesh, transform = Matrix4x4.TRS(p, Quaternion.Euler(0, jag * 130, 0), new Vector3(.07f + Mathf.Abs(jag) * .3f, .03f, .41f)) });
            }
        var mesh = new Mesh { name = "LaneMarks_Tail" };
        mesh.CombineMeshes(meshes.ToArray(), true, true);
        group.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = group.AddComponent<MeshRenderer>();
        r.sharedMaterial = Lib.M("M34_Warning"); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        group.SetActive(false);
        return group;
    }

    // ---------------------------------------------------------------- cửa vào đấu trường
    static void ArenaEntrance(BossThuongLuong boss)
    {
        Transform source = FindDeep(GO("Gate_P2").transform, "C4_SluiceGate_Panel");
        GameObject door = Empty("DoorLogic_C4_Arena", root, new Vector3(0, 0, 74.4f));
        Transform panel = Panel(source, door.transform, new Vector3(0, 0, 74.35f));
        GameObject dummy = Empty("DoorState", door.transform, door.transform.position);   // RequirementDoor tắt/bật vật này; StateGate kéo cánh thật
        var req = door.AddComponent<RequirementDoor>();
        Set(req, "worldState", world); Set(req, "doorId", WorldIds.DoorArenaC4); Set(req, "doorName", "cổng Vực Thuồng Luồng"); Set(req, "door", dummy);
        Set(req, "saveService", save); Set(req, "saveCheckpointId", "c4_cp_arena");
        SetRequirements(req, "requirements", (StateSet.Fragments, "c4_frag_1", "mảnh Vành Sóng 1"), (StateSet.Fragments, "c4_frag_2", "mảnh Vành Sóng 2"),
            (StateSet.Fragments, "c4_frag_3", "mảnh Vành Sóng 3"), (StateSet.BossTools, WorldIds.ToolNgocTrieu, "Ngọc Triều"));
        Gate(door, panel, StateSet.Doors, WorldIds.DoorArenaC4, 3.6f);

        GameObject back = Empty("Gate_C4_Back", root, new Vector3(0, 0, 75.8f));
        Panel(source, back.transform, new Vector3(0, 0, 75.8f));

        GameObject enter = Empty("ArenaTrigger_C4", root, new Vector3(0, 1.5f, 77.5f));
        enter.layer = IgnoreRay;
        Box(enter, Vector3.zero, new Vector3(4, 3, 2), true);
        var body = enter.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
        var gate = enter.AddComponent<ArenaGate>();
        Set(gate, "worldState", world); Set(gate, "boss", boss); Set(gate, "gateBehind", back); Set(gate, "bossId", WorldIds.BossThuongLuong);
        Set(gate, "requiredDoorId", WorldIds.DoorArenaC4);
        back.SetActive(false);
    }

    // ---------------------------------------------------------------- bệ, Thủy Tinh, cổng ra
    static void Ending()
    {
        GameObject ring = GO("RelicAltar_C4");
        Vector3 foot = ring.transform.position;
        ring.name = "RestoredVisual";
        GameObject altarGo = Empty("RelicAltar_C4", root, foot);
        GameObject plinth = Lib.Place("C3_Column", altarGo.transform, foot, 0, 1, "Plinth", false);
        plinth.transform.localScale = new Vector3(1.45f, .11f, 1.45f);
        foreach (Collider c in plinth.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        float top = Lib.Bounds(plinth).max.y;
        ring.transform.SetParent(altarGo.transform, true);
        ring.transform.position = new Vector3(foot.x, top, foot.z);
        GameObject solid = Child("PlinthCollider", altarGo.transform, foot, Env);
        Box(solid, new Vector3(0, .22f, 0), new Vector3(1.4f, .44f, 1.4f));
        GameObject hit = Child("AltarInteractArea", altarGo.transform, foot, Interact);
        Box(hit, new Vector3(0, .65f, 0), new Vector3(1.3f, 1.3f, 1.3f));
        Lib.PointLight("Light_Restored", ring.transform, ring.transform.position + new Vector3(0, 1.1f, -1f), "#7FE8EA", 5, 2.5f);
        GameObject ready = Empty("ReadyGlow", altarGo.transform, foot + Vector3.up * 1.1f);
        Lib.PointLight("Light_Ready", ready.transform, ready.transform.position, "#3CE3E6", 4.5f, 2.2f);
        Lib.Particles("VFX_Ready", ready.transform, foot + Vector3.up * .5f, Lib.ParticleMat("M34_FX_WaterMote", "#BFF6F5", true, 1f), 12, 2f, .5f, .07f,
            new Color(.7f, 1, 1, 1), new Color(.3f, .85f, .95f, .3f), radius: .45f, angle: 4f, max: 40);
        ring.SetActive(false); ready.SetActive(false);

        var altar = altarGo.AddComponent<RelicAltar>();
        Set(altar, "worldState", world); Set(altar, "saveService", save); Set(altar, "storyPanel", story);
        Set(altar, "restoredVisual", ring); Set(altar, "readyGlow", ready); Set(altar, "fragmentIds", new[] { "c4_frag_1", "c4_frag_2", "c4_frag_3" });
        Set(altar, "bossId", WorldIds.BossThuongLuong); Set(altar, "bossName", "Thuồng Luồng"); Set(altar, "restoredId", WorldIds.RelicRestoredC4); Set(altar, "relicName", "Vành Sóng");
        Set(altar, "grantAbility", ""); Set(altar, "checkpointId", "c4_cp_arena"); Set(altar, "endsChapter", false);
        Set(altar, "restorationCard", Chapter04Data.StoryCard("SC_C4_RelicRestored"));

        GameObject god = GO("LinhThan_C4");
        GameObject spirit = Empty("SpiritGlow", god.transform, god.transform.position + Vector3.up * 1.6f);
        Lib.PointLight("Light_Spirit", spirit.transform, spirit.transform.position + Vector3.back * 1.1f, "#5CE6E8", 6, 4f);
        Lib.Particles("VFX_Spirit", spirit.transform, spirit.transform.position, Lib.ParticleMat("M34_FX_WaterMote", "#BFF6F5", true, 1f), 14, 2.6f, .35f, .08f,
            new Color(.7f, 1, 1, 1), new Color(.3f, .8f, .95f, .4f), ParticleSystemShapeType.Sphere, 1.1f, max: 60);
        spirit.SetActive(false);
        var talk = god.AddComponent<QuizSequence>();
        Set(talk, "worldState", world); Set(talk, "quizPanel", quiz); Set(talk, "storyPanel", story); Set(talk, "sequenceId", WorldIds.LinhThanDoneC4);
        Set(talk, "requiredPuzzleId", WorldIds.RelicRestoredC4); Set(talk, "speakerName", "Thủy Tinh");
        Set(talk, "quizzes", new[] { Chapter04Data.Quiz("lt1"), Chapter04Data.Quiz("lt2"), Chapter04Data.Quiz("lt3") });
        Set(talk, "completionCard", Chapter04Data.StoryCard("SC_C4_Awaken")); Set(talk, "visual", spirit);
        Set(talk, "saveService", save); Set(talk, "saveCheckpointId", "c4_cp_arena");
        // Luồng lửa và luồng nước nhập vào Vành Sóng sau khi hai vị hòa giải.
        Visual(altarGo, StateSet.Puzzles, WorldIds.LinhThanDoneC4, null, new[] { GO("VFX_Reconciliation") });

        GameObject exit = GO("ChapterExit_C4");
        GameObject portal = Empty("Portal", exit.transform, new Vector3(3.8f, 1.95f, 103.95f));
        portal.transform.rotation = Quaternion.identity;
        portal.layer = Interact;
        Box(portal, Vector3.zero, new Vector3(2.1f, 2.6f, .2f));
        Lib.PointLight("Light_Exit", portal.transform, portal.transform.position + Vector3.back * .8f, "#7A5BD9", 5, 3f);
        Lib.Particles("VFX_Exit", portal.transform, portal.transform.position + Vector3.back * .15f, Lib.ParticleMat("M34_FX_ExitMist", "#3CE3E6", true, .35f), 16, 2.4f, .3f, .8f,
            new Color(.55f, .45f, .95f, .35f), new Color(.2f, .25f, .6f, 0), ParticleSystemShapeType.Box, euler: Vector3.zero, box: new Vector3(1.8f, 2.2f, .1f), max: 60, sizeEnd: 1.6f);
        portal.SetActive(false);
        var leave = exit.AddComponent<ChapterExit>();
        Set(leave, "worldState", world); Set(leave, "requiredPuzzleId", WorldIds.LinhThanDoneC4); Set(leave, "revealPuzzleId", WorldIds.RelicRestoredC4);
        Set(leave, "nextScene", "06_TrucLinhMach"); Set(leave, "nextCheckpointId", "c5_cp_start");
        Set(leave, "label", "Đi xuống Trục Linh Mạch"); Set(leave, "guardianName", "Thủy Tinh"); Set(leave, "portalVisual", portal);
        Set(leave, "storyPanel", story); Set(leave, "endTitle", "Chương 4 hoàn thành — Sông Ngầm Thủy Tinh");
        Set(leave, "endBody", "Vành Sóng đã được phục dựng. Sơn Tinh và Thủy Tinh đã hòa giải và hẹn giúp An ở chặng cuối.\n\nPhía dưới là Trục Linh Mạch. Chương 5 chưa có trong bản này; tiến trình của An đã được lưu tại mốc trước Vực Thuồng Luồng.");
        Set(leave, "saveService", save); Set(leave, "exitCheckpointId", "c4_cp_arena");
    }

    // ---------------------------------------------------------------- HUD
    static void Hud(BossThuongLuong boss, ThuongLuongFocusReceiver focus, WaterShrine tide, WaterShrine arena)
    {
        GameObject hudRoot = GO("C34_UI_Hud");
        Transform bar = hudRoot.transform.Find("HUD_BossBar"), prompt = hudRoot.transform.Find("HUD_WaterShrinePrompt");
        Transform level = hudRoot.transform.Find("HUD_WaterLevel"), count = hudRoot.transform.Find("HUD_TideCountdown");
        // Ruột thanh máu: BossBase kéo anchorMax.x nên cần vùng cha cố định và neo co giãn.
        var fill = (RectTransform)bar.Find("Bar_Fill");
        RectTransform area = RT("Bar_Area", bar, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(804, 20));
        area.SetSiblingIndex(fill.GetSiblingIndex());
        fill.SetParent(area, false);
        Stretch(fill, Vector2.zero, Vector2.one);
        Stretch((RectTransform)fill.Find("Bar_Shine"), new Vector2(0, .7f), new Vector2(1, .9f));
        Set(boss, "bossBar", bar.gameObject); Set(boss, "bossBarFill", fill);
        // Đếm ngược nằm dưới dòng cảnh báo của thanh máu trùm.
        ((RectTransform)count).anchoredPosition = new Vector2(0, -226);

        Transform warning = bar.Find("Warning");
        var hud = hudRoot.AddComponent<Chapter04Hud>();
        Set(hud, "scanner", One<InteractionScanner>()); Set(hud, "worldState", world); Set(hud, "genericPrompt", GO("TXT_InteractionPrompt").GetComponent<TMP_Text>());
        Set(hud, "shrineGroup", prompt.gameObject); Set(hud, "shrinePrompt", prompt.Find("TXT_Prompt").GetComponent<TMP_Text>());
        var label = prompt.Find("TXT_Prompt").GetComponent<TMP_Text>();
        label.enableAutoSizing = true; label.fontSizeMax = label.fontSize; label.fontSizeMin = 14;
        Set(hud, "levelGroup", level.gameObject); Set(hud, "levelFill", level.Find("Gauge_Fill"));
        Set(hud, "levelLabels", Enumerable.Range(0, 3).Select(i => level.Find("TXT_Level_" + i).GetComponent<TMP_Text>()).ToArray());
        Set(hud, "tideGroup", count.gameObject); Set(hud, "tideText", count.Find("TXT_Tide").GetComponent<TMP_Text>()); Set(hud, "timedShrines", new[] { tide, arena });
        Set(hud, "boss", boss); Set(hud, "focus", focus); Set(hud, "arenaShrine", arena);
        Set(hud, "warningGroup", warning.gameObject); Set(hud, "warningText", warning.Find("TXT_Warning").GetComponent<TMP_Text>());
    }

    // ---------------------------------------------------------------- lời vọng, nhiệm vụ
    static void Echoes()
    {
        var echo = Empty("SpiritEcho_C4", root, Vector3.zero).AddComponent<SpiritEcho>();
        Set(echo, "worldState", world);
        var so = new SerializedObject(echo);
        SerializedProperty state = so.FindProperty("stateLines"), zone = so.FindProperty("zoneLines");
        void S(StateSet set, string id, string text, float seconds)
        {
            SerializedProperty e = state.GetArrayElementAtIndex(state.arraySize++);
            e.FindPropertyRelative("set").enumValueIndex = (int)set; e.FindPropertyRelative("id").stringValue = id;
            e.FindPropertyRelative("text").stringValue = text; e.FindPropertyRelative("seconds").floatValue = seconds;
        }
        void Z(Vector3 center, Vector3 size, string text, float seconds, StateSet skip, string skipId)
        {
            SerializedProperty e = zone.GetArrayElementAtIndex(zone.arraySize++);
            e.FindPropertyRelative("center").vector3Value = center; e.FindPropertyRelative("size").vector3Value = size;
            e.FindPropertyRelative("text").stringValue = text; e.FindPropertyRelative("seconds").floatValue = seconds;
            e.FindPropertyRelative("skipSet").enumValueIndex = (int)skip; e.FindPropertyRelative("skipId").stringValue = skipId;
        }
        state.arraySize = zone.arraySize = 0;
        Vector3 shore = new Vector3(0, 1, -4), shoreSize = new Vector3(16, 5, 8);
        Z(shore, shoreSize, "An: “Một dòng sông chảy dưới lòng hang...”", 4f, StateSet.Abilities, WorldIds.AbilityWater);
        Z(shore, shoreSize, "Thủy Tinh: “...Lại một kẻ núi sai xuống đây.”", 4f, StateSet.Abilities, WorldIds.AbilityWater);
        Z(new Vector3(0, 1, 33), new Vector3(14, 4, 2.4f), "An: “Nước rút mở cửa dưới... nước dâng nâng bè lên cao.”", 4.5f, StateSet.Puzzles, WorldIds.PuzzleDenNgap);
        S(StateSet.Puzzles, WorldIds.PuzzleCuaVan, "Thủy Tinh: “Người Văn Lang dựng cửa van để giữ nước cho đồng lúa. Họ không ghét nước. Họ học cách sống cùng nó.”", 6.5f);
        S(StateSet.Puzzles, WorldIds.PuzzleDenNgap, "Thủy Tinh: “Đền này từng thắp hương cho cả núi lẫn nước...”", 4f);
        S(StateSet.Puzzles, WorldIds.PuzzleDenNgap, "An: “Ngài đang ở đâu?”", 2.5f);
        S(StateSet.Puzzles, WorldIds.PuzzleDenNgap, "Thủy Tinh: “Dưới đáy vực. Thứ canh ngục ta từng là con của sông.”", 4.5f);
        S(StateSet.BossTools, WorldIds.ToolNgocTrieu, "Thủy Tinh: “Có Ngọc Triều, đền giữa vực sẽ nghe ngươi. Rút nước thì Thuồng Luồng mắc cạn. Nhưng nước luôn trở lại, đừng ở dưới đáy khi ta không giữ được nó nữa.”", 7.5f);
        S(StateSet.Bosses, WorldIds.BossThuongLuong, "Thủy Tinh: “Xích đứt rồi... Ta nghe được tiếng sông trở lại.”", 4.5f);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Quest()
    {
        var quest = One<ChapterQuestTracker>();
        var steps = new (string text, StateSet set, string id)[]
        {
            ("Nhận Ngọc Nước ở Bến Ngầm.", StateSet.Abilities, WorldIds.AbilityWater),
            ("Dâng nước cho bè nổi lên,\nsang đảo đá lấy mảnh 1.", StateSet.Fragments, "c4_frag_1"),
            ("Gạt hai cần mở cửa van:\nmột dưới đáy, một trên bệ cao.", StateSet.Puzzles, WorldIds.PuzzleCuaVan),
            ("Qua cửa van, lấy mảnh 2.", StateSet.Fragments, "c4_frag_2"),
            ("Dựng ô đất làm bậc, rút nước,\nlấy chìa ở gian dưới phía tây.", StateSet.Pickups, WorldIds.KeyDenNgap),
            ("Dâng nước, đi bè lên gian trên\nvà đặt chìa vào ổ.", StateSet.Puzzles, WorldIds.PuzzleDenNgap),
            ("Qua cổng đền, lấy mảnh 3.", StateSet.Fragments, "c4_frag_3"),
            ("Vượt Thác Ngược, nhận Ngọc Triều.\nGiáp đá chỉ vỡ khi rọi đèn.", StateSet.BossTools, WorldIds.ToolNgocTrieu),
            ("Đánh bại Thuồng Luồng: rút nước\ntại đền giữa vực cho nó mắc cạn.", StateSet.Bosses, WorldIds.BossThuongLuong),
            ("Phục dựng Vành Sóng tại bệ.", StateSet.Puzzles, WorldIds.RelicRestoredC4),
            ("Trả lời Thủy Tinh.", StateSet.Puzzles, WorldIds.LinhThanDoneC4)
        };
        var so = new SerializedObject(quest);
        so.FindProperty("doneText").stringValue = "Đi qua cổng xuống Trục Linh Mạch.";
        SerializedProperty list = so.FindProperty("steps");
        list.arraySize = steps.Length;
        for (int i = 0; i < steps.Length; i++)
        {
            SerializedProperty step = list.GetArrayElementAtIndex(i);
            step.FindPropertyRelative("text").stringValue = steps[i].text;
            SerializedProperty reqs = step.FindPropertyRelative("requirements");
            reqs.arraySize = 1;
            SerializedProperty r = reqs.GetArrayElementAtIndex(0);
            r.FindPropertyRelative("set").enumValueIndex = (int)steps[i].set;
            r.FindPropertyRelative("id").stringValue = steps[i].id;
            r.FindPropertyRelative("displayName").stringValue = steps[i].id;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
