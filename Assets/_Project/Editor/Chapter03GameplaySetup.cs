using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static BuilderUtil;
using Lib = C34ArtLibrary;

// Gắn gameplay chương 3 lên scene 04 do C34SceneBuilder dựng (hình, collider tĩnh, ánh sáng).
// Chạy: C34SceneBuilder.BuildC3() rồi Chapter03GameplaySetup.Build(). BuildC3 xóa mọi gốc C34_* nên dựng lại từ đầu được.
public static class Chapter03GameplaySetup
{
    const string Scene3 = "Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    const string NavPath = "Assets/_Project/Scenes/04_ThanhDaSonTinh_NavMesh.asset";
    const int Env = 3, Enemy = 7, Interact = 8, Hurt = 9, LanternTarget = 10, IgnoreRay = 2;

    internal static WorldStateStore world;
    internal static SaveService save;
    internal static InventoryService inventory;
    internal static RewardService rewards;
    internal static StoryCardPanel story;
    internal static QuizPanel quiz;
    internal static Transform root;

    [MenuItem("Tools/Son Doong/C3 Gameplay/Rebuild scene 04 (art + gameplay)")]
    public static void Rebuild()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Thoát Play Mode trước.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        C34SceneBuilder.BuildC3();
        Build();
    }

    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != C34SceneBuilder.C3Scene) throw new Exception("Cần mở 04_ThanhDaSonTinh.");
        if (FindInScene("C34_C3_Gameplay")) throw new Exception("Gameplay đã gắn. Chạy BuildC3 trước khi gắn lại.");
        Chapter03Data.Build();

        Begin("C34_C3_Gameplay");

        Dictionary<string, GameObject> fromC2 = BorrowFromChapter2(scene);
        CheckpointAltar[] altars =
        {
            Camp("CP_C3_Start", "c3_cp_start", new Vector3(-3.4f, 0.1f, -4f), 0),
            Camp("CP_C3_Mid", "c3_cp_mid", new Vector3(-4f, -1.9f, 35.6f), 0),
            Camp("CP_C3_Arena", "c3_cp_arena", new Vector3(2.6f, -1.9f, 69f), -60)
        };
        Set(save, "checkpoints", altars);
        // Đáy vực chỉ là hình: bỏ collider để An rơi tới KillZone, không đứng kẹt dưới đáy.
        foreach (string bed in new[] { "ChasmBed_P2", "ChasmBed_P4" }) UnityEngine.Object.DestroyImmediate(GO(bed).GetComponent<Collider>());
        Tiles();
        Knowledge(fromC2["Text"]);
        Pickups();
        Enemies(fromC2["HacAnh_C2_1"]);
        UnityEngine.Object.DestroyImmediate(fromC2["Text"]);
        BossRetDa boss = Boss(out RetDaFocusReceiver focus);
        BoulderTrap();
        ArenaEntrance(boss);
        Ending();
        Hud(boss, focus);
        Echoes();
        Quest();
        Camera();
        BakeNavMesh(NavPath);
        AddToBuild(C34SceneBuilder.C3Scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[C3] Đã gắn gameplay chương 3.");
    }

    // ---------------------------------------------------------------- trợ giúp
    // Dùng chung với Chapter04GameplaySetup: gán các dịch vụ của scene đang mở và tạo gốc chứa gameplay.
    internal static void Begin(string rootName)
    {
        world = One<WorldStateStore>(); save = One<SaveService>(); inventory = One<InventoryService>(); rewards = One<RewardService>();
        story = One<StoryCardPanel>(); quiz = One<QuizPanel>();
        root = Empty(rootName, GO("Gameplay").transform, Vector3.zero).transform;
        Physics.SyncTransforms();
    }

    internal static T One<T>() where T : Component => FindAll<T>().First();

    internal static GameObject GO(string name)
    {
        GameObject go = FindInScene(name);
        if (!go) throw new Exception("Thiếu trong scene: " + name);
        return go;
    }

    internal static BoxCollider Box(GameObject go, Vector3 center, Vector3 size, bool trigger = false)
    {
        var b = go.AddComponent<BoxCollider>();
        b.center = center; b.size = size; b.isTrigger = trigger;
        return b;
    }

    internal static GameObject Child(string name, Transform parent, Vector3 world, int layer)
    {
        GameObject go = Empty(name, parent, world);
        go.transform.rotation = parent.rotation;
        go.layer = layer;
        return go;
    }

    internal static void Vec2(UnityEngine.Object o, string field, Vector2 v)
    {
        var so = new SerializedObject(o);
        so.FindProperty(field).vector2Value = v;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void EnumSet(UnityEngine.Object o, string field, StateSet set)
    {
        var so = new SerializedObject(o);
        so.FindProperty(field).enumValueIndex = (int)set;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Chép Hắc Ảnh và chữ bia từ chương 2 để hai chương cùng hành vi, cùng kiểu chữ. Không lưu scene 03.
    internal static Dictionary<string, GameObject> BorrowFromChapter2(Scene target)
    {
        var result = new Dictionary<string, GameObject>();
        Scene source = EditorSceneManager.OpenScene(Scene3, OpenSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(target);
            foreach (GameObject r in source.GetRootGameObjects())
            {
                Transform ghost = FindDeep(r.transform, "HacAnh_C2_1");
                if (ghost) Take(ghost, "HacAnh_C2_1");
                Transform stele = FindDeep(r.transform, "Lore_C2_P1");
                if (stele) Take(FindDeep(stele, "Text"), "Text");
            }
        }
        finally { EditorSceneManager.CloseScene(source, true); }
        return result;

        void Take(Transform t, string key)
        {
            GameObject copy = UnityEngine.Object.Instantiate(t.gameObject);
            SceneManager.MoveGameObjectToScene(copy, target);
            copy.name = key;
            copy.transform.SetParent(root, false);
            result[key] = copy;
        }
    }

    // ---------------------------------------------------------------- mốc lưu
    internal static CheckpointAltar Camp(string name, string id, Vector3 spawnAt, float yaw)
    {
        GameObject go = GO(name);
        GameObject spawn = Empty("SpawnPoint", go.transform, spawnAt);
        spawn.transform.rotation = Quaternion.Euler(0, yaw, 0);
        var altar = go.AddComponent<CheckpointAltar>();
        Set(altar, "saveService", save); Set(altar, "checkpointId", id); Set(altar, "spawnPoint", spawn.transform);
        Set(altar, "worldState", world); Set(altar, "craftingPanel", One<CraftingPanel>());
        return altar;
    }

    // ---------------------------------------------------------------- Ấn Núi
    internal static EarthTile Tile(string name, string id, Vector2 footprint, string lockedBy = null, bool obstacle = false, bool remote = false)
    {
        GameObject go = GO(name);
        GameObjectUtility.SetStaticEditorFlags(go, 0);
        var tile = go.AddComponent<EarthTile>();
        GameObject proxy = Child("AimProxy", go.transform, go.transform.position, Interact);
        BoxCollider aim = Box(proxy, Vector3.up, new Vector3(footprint.x, 1.95f, footprint.y));
        aim.enabled = false;
        Set(tile, "worldState", world); Set(tile, "tileId", id); Set(tile, "baseY", go.transform.position.y);
        Set(tile, "aimProxy", aim); Vec2(tile, "footprint", footprint);
        if (lockedBy != null) Set(tile, "lockedByPuzzleId", lockedBy);
        if (obstacle)
        {
            var nav = go.AddComponent<NavMeshObstacle>();
            nav.shape = NavMeshObstacleShape.Box;
            nav.center = new Vector3(0, -1, 0); nav.size = new Vector3(footprint.x, 2, footprint.y);
            nav.carving = true; nav.enabled = false;
            Set(tile, "navObstacle", nav);
        }
        if (remote) { Set(tile, "remote", true); Set(tile, "autoLowerAfter", 3f); }
        return tile;
    }

    static void Tiles()
    {
        Vector2 two = new Vector2(2, 2);
        for (int i = 1; i <= 2; i++) Tile("Tile_P1_" + i, "c3_tile_p1_" + i, two);
        for (int i = 1; i <= 3; i++) Tile("Tile_P2_" + i, "c3_tile_p2_" + i, two);
        var shape = new EarthTile[4];
        for (int i = 0; i < 4; i++) shape[i] = Tile("Tile_P3_S" + (i + 1), "c3_tile_p3_s" + (i + 1), two, WorldIds.PuzzleDangNui);
        for (int i = 1; i <= 3; i++) Tile("Tile_P4_W" + i, "c3_tile_p4_w" + i, two, null, true);

        // Phù điêu chỉ rõ khi rọi đèn trong 5 m.
        GameObject relief = GO("Relief_C3_Shape");
        GameObject point = Empty("RevealPoint", relief.transform, new Vector3(-3.2f, 0.4f, 45.5f));
        var reveal = relief.AddComponent<LanternRevealSurface>();
        Set(reveal, "revealContent", FindDeep(relief.transform, "C3_Relief_Mountain_Glow").gameObject);
        Set(reveal, "revealPoint", point.transform);

        // Cổng P3: hai cánh trượt, khối chặn riêng để cánh trượt không kẹt An.
        GameObject gateGo = GO("Gate_P3");
        DoubleLeafGate gate = SlidingGate(gateGo, "C3_Gate_P3_DoorL", "C3_Gate_P3_DoorR");
        var puzzle = Empty("Puzzle_C3_DangNui", root, new Vector3(0, -2, 40)).AddComponent<EarthShapePuzzle>();
        Set(puzzle, "worldState", world); Set(puzzle, "tiles", shape); Set(puzzle, "gate", gate);
    }

    static DoubleLeafGate SlidingGate(GameObject go, string left, string right)
    {
        Transform l = FindDeep(go.transform, left), r = FindDeep(go.transform, right);
        foreach (Collider c in l.GetComponents<Collider>().Concat(r.GetComponents<Collider>()).ToArray()) UnityEngine.Object.DestroyImmediate(c);
        GameObject block = Child("Blocker", go.transform, go.transform.position, Env);
        BoxCollider blocker = Box(block, new Vector3(0, 1.7f, 0), new Vector3(3f, 3.4f, 0.45f));
        var gate = go.AddComponent<DoubleLeafGate>();
        Set(gate, "leftLeaf", l); Set(gate, "rightLeaf", r); Set(gate, "blocker", blocker);
        Set(gate, "duration", 2.2f); Set(gate, "travel", 1.4f);
        return gate;
    }

    // ---------------------------------------------------------------- bia và bệ
    static void Knowledge(GameObject textTemplate)
    {
        for (int i = 1; i <= 5; i++)
        {
            GameObject go = GO("Lore_C3_P" + i);
            go.transform.Rotate(0, 180, 0, Space.World); // mặt chữ (−Z cục bộ) quay ra phòng
            Transform content = go.transform.Find("RevealContent");
            GameObject text = UnityEngine.Object.Instantiate(textTemplate, content, false);
            text.name = "Text";
            text.transform.localPosition = new Vector3(0, 1.15f, -0.17f);
            text.transform.localRotation = Quaternion.identity;
            var reveal = go.AddComponent<LanternRevealSurface>();
            Set(reveal, "revealContent", content.gameObject); Set(reveal, "revealPoint", go.transform.Find("RevealPoint"));
            var stele = go.AddComponent<LoreStele>();
            Set(stele, "worldState", world); Set(stele, "lore", Chapter03Data.Lore[i - 1]); Set(stele, "reveal", reveal);
            Set(stele, "text3D", text.GetComponent<TMP_Text>()); Set(stele, "readPanel", story);
        }

        string[] displays = { "Fragment_VanhNui_Display", "Fragment_VanhNui_2_Display", "Fragment_VanhNui_3_Display" };
        for (int k = 1; k <= 3; k++)
        {
            GameObject show = GO(displays[k - 1]);
            for (int j = 1; j <= 3; j++)
            {
                Transform piece = show.transform.Find("C3_VanhNui_Frag_" + j);
                if (j != k) { piece.gameObject.SetActive(false); continue; }
                Bounds b = piece.GetComponent<Renderer>().bounds;   // đưa mảnh về giữa bệ
                piece.position += new Vector3(show.transform.position.x - b.center.x, 0, show.transform.position.z - b.center.z);
            }
            Pedestal(k, show, (RewardType.Fragment, "c3_frag_" + k, 1));
        }
        Pedestal(4, GO("Pickup_AnNuiLon"), (RewardType.BossTool, WorldIds.ToolAnNuiLon, 1), (RewardType.Item, InventoryService.ThuocMau, 2));
        SealProxy();

        JournalPanel journal = One<JournalPanel>();
        var so = new SerializedObject(journal);
        SerializedProperty all = so.FindProperty("allLore");
        var list = new List<UnityEngine.Object>();
        for (int i = 0; i < all.arraySize; i++) list.Add(all.GetArrayElementAtIndex(i).objectReferenceValue);
        foreach (LoreDefinition lore in Chapter03Data.Lore) if (!list.Contains(lore)) list.Add(lore);
        Set(journal, "allLore", list.ToArray());
    }

    // Vật trưng bày trên trụ cách bệ câu hỏi P4 vài mét: bấm E ngay tại vật cũng mở đúng câu hỏi của bệ.
    internal static void SealProxy() => DisplayProxy("Pickup_AnNuiLon", "QuizPedestal_C3_P4", "Nhận Ấn Núi Lớn", 0.3f);

    internal static void DisplayProxy(string display, string pedestal, string label, float topY)
    {
        GameObject go = GO(display); go.layer = Interact;
        foreach (Collider c in go.GetComponents<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        float floor = GO(pedestal).transform.position.y, k = go.transform.lossyScale.y;   // hộp gồm cả trụ lẫn vật, 1 m mỗi cạnh
        Box(go, new Vector3(0, ((floor + topY) / 2 - go.transform.position.y) / k, 0), new Vector3(1f, topY - floor, 1f) / k);
        if (!go.TryGetComponent(out InteractionProxy proxy)) proxy = go.AddComponent<InteractionProxy>();
        Set(proxy, "target", GO(pedestal).GetComponent<QuizPedestal>()); Set(proxy, "label", label);
    }

    static void Pedestal(int index, GameObject closed, params (RewardType, string, int)[] gives)
    {
        var p = GO("QuizPedestal_C3_P" + index).AddComponent<QuizPedestal>();
        Set(p, "worldState", world); Set(p, "inventory", inventory); Set(p, "rewardService", rewards); Set(p, "quizPanel", quiz);
        Set(p, "pedestalId", "c3_ped_p" + index); Set(p, "quiz", Chapter03Data.Quiz("p" + index)); Set(p, "closedVisual", closed);
        SetRewards(p, gives);
    }

    static void Pickups()
    {
        GameObject seal = GO("Pickup_AnNui");
        seal.layer = Interact;
        Box(seal, Vector3.zero, new Vector3(0.9f, 0.9f, 0.9f));
        var ability = seal.AddComponent<AbilityPickup>();
        Set(ability, "worldState", world); Set(ability, "storyPanel", story); Set(ability, "abilityId", WorldIds.AbilityEarth);
        Set(ability, "displayName", "Ấn Núi"); Set(ability, "card", Chapter03Data.StoryCard("SC_C3_AnNui"));
        var glow = seal.AddComponent<StateVisual>();
        Set(glow, "worldState", world); EnumSet(glow, "set", StateSet.Abilities); Set(glow, "id", WorldIds.AbilityEarth);
        Set(glow, "hideWhenSet", new[] { FindDeep(seal.transform, "Light_C3_AnNui").gameObject });

        foreach (string kind in new[] { "la_cam", "linh_chi" })
            for (int i = 1; i <= 3; i++)
            {
                string id = $"c3_pickup_{kind}_0{i}";
                var item = GO($"Pickup_c3_{kind}_0{i}").AddComponent<ItemPickup>();
                Set(item, "worldState", world); Set(item, "inventory", inventory); Set(item, "pickupId", id);
                Set(item, "itemId", kind == "la_cam" ? InventoryService.LaCam : InventoryService.LinhChi);
            }
    }

    // ---------------------------------------------------------------- địch
    static void Enemies(GameObject ghost)
    {
        Transform group = Empty("Enemies", root, Vector3.zero).transform;
        var routes = new[]
        {
            new[] { new Vector3(-3.2f, -2, 50.8f), new Vector3(-2.6f, -2, 55.6f) },
            new[] { new Vector3(2.6f, -2, 52.8f), new Vector3(0.6f, -2, 50.2f) }
        };
        for (int i = 0; i < 2; i++)
        {
            UnityEngine.Object.DestroyImmediate(GO("VIS_HacAnh_" + (i + 1)));
            GameObject go = i == 0 ? UnityEngine.Object.Instantiate(ghost, group) : ghost;
            go.transform.SetParent(group, false);
            go.name = "HacAnh_C3_" + (i + 1);
            go.transform.SetPositionAndRotation(routes[i][0], Quaternion.Euler(0, i == 0 ? 0 : 200, 0));
            // Báo đòn bằng ánh sáng và tàn lửa trước thân, không dùng vệt đỏ phẳng trên đất.
            UnityEngine.Object.DestroyImmediate(go.transform.Find("Telegraph").gameObject);
            GameObject warn = Warning(go.transform, new Vector3(0, 1.1f, 0.9f), 3f, 5f, 0.35f);
            var points = new Transform[2];
            for (int k = 0; k < 2; k++) points[k] = Empty($"Patrol_{i + 1}_{k + 1}", group, routes[i][k]).transform;
            var brain = go.GetComponent<EnemyBrain>();
            Set(brain, "telegraph", warn); Set(brain, "patrolPoints", points);
        }

        var definition = Chapter03Data.Enemy("ED_HoVeDaNho");
        for (int i = 1; i <= 2; i++)
        {
            GameObject model = GO("VIS_HoVeDaNho_" + i);
            Vector3 at = model.transform.position; at.y = -2;
            GameObject go = Empty("HoVeDaNho_C3_" + i, group, at);
            go.layer = Enemy;
            go.transform.rotation = Quaternion.Euler(0, 180, 0);
            model.transform.SetParent(go.transform, true);
            model.transform.localRotation = Quaternion.identity;
            var body = go.AddComponent<CapsuleCollider>();
            body.center = new Vector3(0, 0.85f, 0); body.height = 1.7f; body.radius = 0.5f;
            var agent = go.AddComponent<NavMeshAgent>();
            agent.radius = 0.45f; agent.height = 1.7f; agent.speed = 1.8f; agent.acceleration = 10; agent.angularSpeed = 300; agent.stoppingDistance = 1.2f;
            var health = go.AddComponent<EnemyHealth>(); Set(health, "definition", definition);
            GameObject aim = Child("AimPoint", go.transform, at + Vector3.up * 1.1f, 0);
            GameObject hit = Child("LanternHitbox", go.transform, at, LanternTarget);
            var cap = hit.AddComponent<CapsuleCollider>(); cap.center = new Vector3(0, 0.85f, 0); cap.height = 1.7f; cap.radius = 0.45f;
            var lantern = go.AddComponent<EnemyLanternReceiver>(); Set(lantern, "definition", definition); Set(lantern, "aimPoint", aim.transform);
            var brain = go.AddComponent<EnemyBrain>();
            Set(brain, "definition", definition); Set(brain, "slamRadius", 2f);
            Set(brain, "telegraph", Warning(go.transform, new Vector3(0, 0.15f, 0), 3.4f, 7f, 1.3f));
            var view = model.AddComponent<EnemyPresentation>();
            Set(view, "health", health); Set(view, "brain", brain); Set(view, "animator", model.GetComponentInChildren<Animator>(true));
            Set(view, "brainAttackPose", "Slam"); Set(view, "stoneVoice", true);
        }
    }

    internal static GameObject Warning(Transform parent, Vector3 local, float range, float intensity, float radius)
    {
        GameObject go = Empty("Telegraph_Light", parent, parent.TransformPoint(local));
        Lib.PointLight("Light_Telegraph", go.transform, go.transform.position, "#FF7A1A", range, intensity);
        Lib.Particles("VFX_Telegraph", go.transform, go.transform.position, Lib.ParticleMat("M34_FX_Ember", "#FFC060", true), 40, 0.5f, 1.6f, 0.07f,
            new Color(1, .75f, .35f, 1), new Color(1, .35f, .1f, .5f), radius: radius, angle: 8f, max: 40);
        go.SetActive(false);
        return go;
    }

    // ---------------------------------------------------------------- Rết Đá
    static BossRetDa Boss(out RetDaFocusReceiver focus)
    {
        GameObject display = GO("Boss_RetDa_Display");
        Transform head = FindDeep(display.transform, "RetDa_Head");
        GameObject go = Empty("Boss_RetDa", root, new Vector3(0, -7, 85));
        var health = go.AddComponent<EnemyHealth>(); Set(health, "definition", Chapter03Data.Enemy("ED_RetDa"));

        Transform glow = FindDeep(display.transform, "Light_RetDa_Glow");
        Vector3 glowOffset = Quaternion.Inverse(head.rotation) * (glow.position - head.position);
        head.SetParent(go.transform, false); head.localPosition = Vector3.zero; head.localRotation = Quaternion.identity;
        glow.SetParent(go.transform, false); glow.localPosition = glowOffset;

        var parts = new List<Transform>();
        for (int i = 1; i <= 8; i++) parts.Add(FindDeep(display.transform, "RetDa_Segment_" + i));
        parts.Add(FindDeep(display.transform, "RetDa_Tail"));
        foreach (Transform p in parts) { p.SetParent(go.transform, false); p.localPosition = Vector3.down * 2; }
        UnityEngine.Object.DestroyImmediate(display);

        GameObject aim = Child("AimPoint", go.transform, go.transform.position + Vector3.up * 0.3f, 0);
        GameObject hurt = Child("HeadHurtbox", go.transform, go.transform.position, Hurt);
        var hurtCol = hurt.AddComponent<SphereCollider>(); hurtCol.radius = 0.85f;
        GameObject target = Child("HeadLanternTarget", go.transform, go.transform.position, LanternTarget);
        var lanternCol = target.AddComponent<SphereCollider>(); lanternCol.radius = 0.8f;
        hurtCol.enabled = lanternCol.enabled = false;

        var boss = go.AddComponent<BossRetDa>();
        focus = go.AddComponent<RetDaFocusReceiver>();
        Set(focus, "boss", boss); Set(focus, "aimPoint", aim.transform);

        string[] ids = { "W1", "W2", "E3", "E4" };
        var holes = new Transform[4]; var tiles = new EarthTile[4]; var lights = new Light[4];
        var dust = new ParticleSystem[4]; var marks = new GameObject[4];
        Transform arena = Empty("Arena_RetDa", root, Vector3.zero).transform;
        for (int i = 0; i < 4; i++)
        {
            float side = i < 2 ? -1 : 1, z = i % 2 == 0 ? 81.5f : 88.5f;
            GameObject hole = Empty("HolePoint_" + ids[i], arena, new Vector3(side * 9f, -4, z));
            hole.transform.rotation = Quaternion.LookRotation(new Vector3(-side, 0, 0));
            holes[i] = hole.transform;
            tiles[i] = Tile("ArenaTile_" + ids[i], "c3_arena_" + ids[i].ToLowerInvariant(), new Vector2(2.5f, 2f), null, false, true);
            lights[i] = GO("Light_Hole_" + ids[i]).GetComponent<Light>();
            dust[i] = Lib.Particles("VFX_HoleDust_" + ids[i], arena, new Vector3(side * 8.6f, -3.7f, z), Lib.ParticleMat("M34_FX_RockDust", "#8C8577", false, 0.5f),
                38, 1.3f, 1.6f, 0.8f, new Color(.62f, .55f, .46f, .7f), new Color(.4f, .36f, .3f, 0), ParticleSystemShapeType.Box, gravity: .15f,
                euler: new Vector3(-90, 0, 0), box: new Vector3(.8f, 2.6f, .3f), max: 70, sizeEnd: 2f);
            var main = dust[i].main; main.playOnAwake = false;
            marks[i] = i < 2 ? Strips("LaneMarks_" + ids[i], arena, new Vector3(-9f, 0, z), new Vector3(9f, 0, z), 1.2f, 0.4f) : marks[i - 2];
        }
        foreach (GameObject m in marks) m.SetActive(false);

        var spacing = new[] { .52f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, .5f };
        Set(boss, "worldState", world); Set(boss, "bossId", WorldIds.BossRetDa); Set(boss, "displayName", "Rết Đá");
        Set(boss, "saveOnDefeat", save); Set(boss, "defeatCheckpointId", "c3_cp_arena");
        Set(boss, "holes", holes); Set(boss, "oppositeHole", new[] { 2, 3, 0, 1 }); Set(boss, "holeTiles", tiles);
        Set(boss, "holeLights", lights); Set(boss, "holeDust", dust); Set(boss, "laneMarks", marks);
        Set(boss, "headVisual", head); Set(boss, "segments", parts.ToArray()); Set(boss, "segmentSpacing", spacing);
        Set(boss, "headColliders", new Collider[] { hurtCol, lanternCol }); Set(boss, "focus", focus); Set(boss, "headGlow", glow.GetComponent<Light>());
        return boss;
    }

    // Hai vạch nứt phát sáng mảnh chạy dọc hai mép làn, bám theo cao độ nền.
    static GameObject Strips(string name, Transform parent, Vector3 from, Vector3 to, float half, float step)
    {
        GameObject group = Empty(name, parent, Vector3.zero);
        Vector3 dir = (to - from).normalized, across = new Vector3(dir.z, 0, -dir.x);
        Material mat = Lib.M("M34_Warning");
        var meshes = new List<CombineInstance>();
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh cubeMesh = cube.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(cube);
        int n = Mathf.CeilToInt(Vector3.Distance(from, to) / step), seed = 0;
        foreach (float side in new[] { -half, half })
            for (int i = 0; i < n; i++)
            {
                seed++;
                float jag = ((seed * 7919) % 13 / 13f - .5f) * .16f;   // gãy khúc như vết nứt
                Vector3 p = from + dir * (step * (i + .5f)) + across * (side + jag);
                if (!Physics.Raycast(new Vector3(p.x, -1.2f, p.z), Vector3.down, out RaycastHit hit, 4f, 1 << Env, QueryTriggerInteraction.Ignore)) continue;
                p.y = hit.point.y + .035f;
                Quaternion turn = Quaternion.FromToRotation(Vector3.up, hit.normal) * Quaternion.LookRotation(dir) * Quaternion.Euler(0, jag * 130, 0);
                meshes.Add(new CombineInstance { mesh = cubeMesh, transform = Matrix4x4.TRS(p, turn, new Vector3(.07f + Mathf.Abs(jag) * .3f, .03f, step * 1.02f)) });
            }
        var mesh = new Mesh { name = name };
        mesh.CombineMeshes(meshes.ToArray(), true, true);
        group.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = group.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        group.SetActive(false);
        return group;
    }

    // ---------------------------------------------------------------- Hành Lang Đá Lăn
    static void BoulderTrap()
    {
        var lane = new EarthTile[3];
        for (int i = 0; i < 3; i++) lane[i] = Tile("Tile_P4_L" + (i + 1), "c3_tile_p4_l" + (i + 1), new Vector2(3, 2), null, true);

        GameObject template = GO("Boulder_P4_ShatterTemplate");
        Material dustMat = Lib.ParticleMat("M34_FX_RockDust", "#8C8577", false, 0.5f);
        var pool = new RollingBoulder[2];
        for (int i = 0; i < 2; i++)
        {
            GameObject go = Empty("Boulder_P4_" + (i + 1), root, template.transform.position);
            GameObject visual = Lib.Place("C3_Boulder", go.transform, go.transform.position, 0, 1, "Visual", false);
            foreach (Collider c in visual.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
            GameObject pieces = UnityEngine.Object.Instantiate(template, go.transform, true);
            pieces.name = "Fragments"; pieces.transform.localPosition = Vector3.zero;
            visual.SetActive(false); pieces.SetActive(false);
            ParticleSystem puff = Lib.Particles("VFX_Shatter", go.transform, go.transform.position, dustMat, 0, 1.4f, 3.2f, 1.1f,
                new Color(.62f, .57f, .5f, .75f), new Color(.45f, .42f, .37f, 0), ParticleSystemShapeType.Sphere, .8f, gravity: .1f, max: 50, sizeEnd: 2f);
            var main = puff.main; main.playOnAwake = false; main.loop = false; main.duration = 1f;
            var emission = puff.emission; emission.SetBursts(new[] { new ParticleSystem.Burst(0, 28) });
            var boulder = go.AddComponent<RollingBoulder>();
            Set(boulder, "visual", visual.transform); Set(boulder, "fragments", pieces.transform); Set(boulder, "shatterDust", puff);
            pool[i] = boulder;
        }
        UnityEngine.Object.DestroyImmediate(template);

        GameObject zone = GO("Trap_P4_Zone");
        zone.layer = IgnoreRay;
        // Gồm cả hốc tránh: nấp trong hốc thì đá vẫn lăn theo nhịp để dụ địch vào làn.
        BoxCollider area = Box(zone, new Vector3(-0.85f, 0.5f, 0), new Vector3(5.1f, 4.6f, 9f), true);
        GameObject chute = GO("BoulderChute_P4");
        var trap = zone.AddComponent<RollingBoulderTrap>();
        Set(trap, "worldState", world); Set(trap, "zone", area); Set(trap, "chute", chute.transform); Set(trap, "pool", pool); Set(trap, "laneTiles", lane);
        Set(trap, "warningLight", FindDeep(chute.transform, "Light_Chute_Warning").GetComponent<Light>());
        Set(trap, "dust", FindDeep(chute.transform, "VFX_ChuteDust").GetComponent<ParticleSystem>());
        Set(trap, "laneMarks", Strips("LaneMarks_Boulder", root, new Vector3(0, 0, 57), new Vector3(0, 0, 65.6f), 1.36f, .4f));
        Set(trap, "waitingBoulder", GO("Boulder_P4_Display"));
    }

    // ---------------------------------------------------------------- cửa vào đấu trường
    static void ArenaEntrance(BossRetDa boss)
    {
        GameObject door = Empty("Door_C3_Arena", root, new Vector3(-3.5f, -2, 72.3f));
        GameObject leaves = Lib.Place("C3_Gate_P3", door.transform, door.transform.position, 180, 1f, "Door", false);
        DoubleLeafGate gate = SlidingGate(leaves, "C3_Gate_P3_DoorL", "C3_Gate_P3_DoorR");
        var req = door.AddComponent<RequirementDoor>();
        Set(req, "worldState", world); Set(req, "doorId", WorldIds.DoorArenaC3); Set(req, "doorName", "cổng Điện Sơn Tinh"); Set(req, "door", leaves);
        Set(req, "saveService", save); Set(req, "saveCheckpointId", "c3_cp_arena");
        SetRequirements(req, "requirements", (StateSet.Fragments, "c3_frag_1", "mảnh Vành Núi 1"), (StateSet.Fragments, "c3_frag_2", "mảnh Vành Núi 2"),
            (StateSet.Fragments, "c3_frag_3", "mảnh Vành Núi 3"), (StateSet.BossTools, WorldIds.ToolAnNuiLon, "Ấn Núi Lớn"));

        GameObject back = Empty("Gate_C3_Back", root, new Vector3(-3.5f, -4, 76.35f));
        back.layer = Env;
        Box(back, new Vector3(0, 2, 0), new Vector3(3.4f, 4, 0.35f));
        for (int i = -1; i <= 1; i++)
        {
            GameObject bar = Lib.Place("C3_Column", back.transform, back.transform.position + new Vector3(i, 0, 0), 0, 1, "Bar", false);
            Bounds b = Lib.Bounds(bar);
            bar.transform.localScale = new Vector3(.55f / b.size.x, 3.6f / b.size.y, .55f / b.size.z);
            foreach (Collider c in bar.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        }

        GameObject enter = Empty("ArenaGate_C3", root, new Vector3(-3.5f, -2.5f, 78.2f));
        enter.layer = IgnoreRay;
        Box(enter, Vector3.zero, new Vector3(5.5f, 3, 2), true);
        var body = enter.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
        var arena = enter.AddComponent<ArenaGate>();
        Set(arena, "worldState", world); Set(arena, "boss", boss); Set(arena, "gateBehind", back); Set(arena, "bossId", WorldIds.BossRetDa);
        Set(arena, "requiredDoorId", WorldIds.DoorArenaC3); Set(arena, "doorPresentation", gate);
        back.SetActive(false);
    }

    // ---------------------------------------------------------------- bệ, Sơn Tinh, cổng ra
    static void Ending()
    {
        // BuildC3 đặt sẵn Vành Núi đã phục dựng ở chỗ này: đưa nó lên bệ và chỉ hiện sau khi ghép đủ mảnh.
        GameObject ring = GO("RelicAltar_C3");
        Vector3 foot = ring.transform.position;
        ring.name = "RestoredVisual";
        GameObject altarGo = Empty("RelicAltar_C3", root, foot);
        GameObject plinth = Lib.Place("C3_Column", altarGo.transform, foot, 0, 1, "Plinth", false);
        plinth.transform.localScale = new Vector3(1.45f, .11f, 1.45f);
        foreach (Collider c in plinth.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        float top = Lib.Bounds(plinth).max.y;
        ring.transform.SetParent(altarGo.transform, true);
        ring.transform.position = new Vector3(foot.x, top, foot.z);
        GameObject solid = Child("PlinthCollider", altarGo.transform, foot, Env);
        Box(solid, new Vector3(0, .22f, 0), new Vector3(1.4f, .44f, 1.4f));
        GameObject hit = Child("InteractArea", altarGo.transform, foot, Interact);
        Box(hit, new Vector3(0, .65f, 0), new Vector3(1.3f, 1.3f, 1.3f));
        Lib.PointLight("Light_Restored", ring.transform, ring.transform.position + new Vector3(0, 1.1f, -1f), "#FFB45A", 5, 2.5f);
        GameObject ready = Empty("ReadyGlow", altarGo.transform, foot + Vector3.up * 1.1f);
        Lib.PointLight("Light_Ready", ready.transform, ready.transform.position, "#F28C28", 4.5f, 2.2f);
        Lib.Particles("VFX_Ready", ready.transform, foot + Vector3.up * .5f, Lib.ParticleMat("M34_FX_Ember", "#FFC060", true), 12, 2f, .5f, .06f,
            new Color(1, .85f, .5f, 1), new Color(1, .55f, .2f, .3f), radius: .45f, angle: 4f, max: 40);
        ring.SetActive(false); ready.SetActive(false);

        var altar = altarGo.AddComponent<RelicAltar>();
        Set(altar, "worldState", world); Set(altar, "saveService", save); Set(altar, "storyPanel", story);
        Set(altar, "restoredVisual", ring); Set(altar, "readyGlow", ready); Set(altar, "fragmentIds", new[] { "c3_frag_1", "c3_frag_2", "c3_frag_3" });
        Set(altar, "bossId", WorldIds.BossRetDa); Set(altar, "bossName", "Rết Đá"); Set(altar, "restoredId", WorldIds.RelicRestoredC3); Set(altar, "relicName", "Vành Núi");
        Set(altar, "grantAbility", ""); Set(altar, "checkpointId", "c3_cp_arena"); Set(altar, "endsChapter", false);
        Set(altar, "restorationCard", Chapter03Data.StoryCard("SC_C3_RelicRestored"));

        GameObject god = GO("LinhThan_C3");
        GameObject spirit = Empty("SpiritGlow", god.transform, god.transform.position + Vector3.up * 1.6f);
        Lib.PointLight("Light_Spirit", spirit.transform, spirit.transform.position + Vector3.back * 1.1f, "#FFC36B", 6, 4f);
        Lib.Particles("VFX_Spirit", spirit.transform, spirit.transform.position, Lib.ParticleMat("M34_FX_Ember", "#FFC060", true), 14, 2.6f, .35f, .07f,
            new Color(1, .85f, .5f, 1), new Color(1, .6f, .2f, .4f), ParticleSystemShapeType.Sphere, 1.1f, max: 60);
        spirit.SetActive(false);
        var talk = god.AddComponent<QuizSequence>();
        Set(talk, "worldState", world); Set(talk, "quizPanel", quiz); Set(talk, "storyPanel", story); Set(talk, "sequenceId", WorldIds.LinhThanDoneC3);
        Set(talk, "requiredPuzzleId", WorldIds.RelicRestoredC3); Set(talk, "speakerName", "Sơn Tinh");
        Set(talk, "quizzes", new[] { Chapter03Data.Quiz("lt1"), Chapter03Data.Quiz("lt2"), Chapter03Data.Quiz("lt3") });
        Set(talk, "completionCard", Chapter03Data.StoryCard("SC_C3_Awaken")); Set(talk, "visual", spirit);
        Set(talk, "saveService", save); Set(talk, "saveCheckpointId", "c3_cp_arena");

        GameObject exit = GO("ChapterExit_C3");
        Vector3 mouth = new Vector3(2.7f, -2.8f, 94.75f);
        Lib.Block("ExitVoid", exit.transform, new Vector3(.7f, -4f, 94.9f), new Vector3(4.7f, 1.6f, 95.2f), "M34_Void");
        GameObject portal = Empty("Portal", exit.transform, mouth + Vector3.up * 1.5f);
        portal.transform.rotation = Quaternion.identity;
        portal.layer = Interact;
        Box(portal, Vector3.zero, new Vector3(2.6f, 3, .2f));
        Lib.PointLight("Light_Exit", portal.transform, portal.transform.position + Vector3.back * .8f, "#3CE3E6", 5, 3f);
        Lib.Particles("VFX_Exit", portal.transform, portal.transform.position + Vector3.back * .15f, Lib.ParticleMat("M34_FX_ExitMist", "#3CE3E6", true, .35f), 16, 2.4f, .3f, .8f,
            new Color(.3f, .9f, .9f, .35f), new Color(.1f, .5f, .55f, 0), ParticleSystemShapeType.Box, euler: Vector3.zero, box: new Vector3(2.2f, 2.6f, .1f), max: 60, sizeEnd: 1.6f);
        portal.SetActive(false);
        var leave = exit.AddComponent<ChapterExit>();
        Set(leave, "worldState", world); Set(leave, "requiredPuzzleId", WorldIds.LinhThanDoneC3); Set(leave, "revealPuzzleId", WorldIds.RelicRestoredC3);
        Set(leave, "nextScene", "05_SongNgamThuyTinh"); Set(leave, "nextCheckpointId", "c4_cp_start");
        Set(leave, "label", "Đi xuống sông ngầm của Thủy Tinh"); Set(leave, "guardianName", "Sơn Tinh"); Set(leave, "portalVisual", portal);
        Set(leave, "storyPanel", story); Set(leave, "endTitle", "Chương 3 hoàn thành — Thành Đá Sơn Tinh");
        Set(leave, "endBody", "Vành Núi đã được phục dựng và Sơn Tinh đã thức tỉnh. Ấn Núi theo An đi tiếp.\n\nPhía dưới là sông ngầm của Thủy Tinh. Chương 4 chưa có trong bản này; tiến trình của An đã được lưu tại Điện Sơn Tinh.");
        Set(leave, "saveService", save); Set(leave, "exitCheckpointId", "c3_cp_arena");
    }

    // ---------------------------------------------------------------- HUD
    static void Hud(BossRetDa boss, RetDaFocusReceiver focus)
    {
        GameObject hudRoot = GO("C34_UI_Hud");
        Transform bar = hudRoot.transform.Find("HUD_BossBar"), prompt = hudRoot.transform.Find("HUD_EarthTilePrompt");
        // Ruột thanh máu: BossBase kéo anchorMax.x nên cần vùng cha cố định và neo co giãn.
        var fill = (RectTransform)bar.Find("Bar_Fill");
        RectTransform area = RT("Bar_Area", bar, new Vector2(.5f, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(804, 20));
        area.SetSiblingIndex(fill.GetSiblingIndex());
        fill.SetParent(area, false);
        Stretch(fill, Vector2.zero, Vector2.one);
        Stretch((RectTransform)fill.Find("Bar_Shine"), new Vector2(0, .7f), new Vector2(1, .9f));
        Set(boss, "bossBar", bar.gameObject); Set(boss, "bossBarFill", fill);

        Transform warning = bar.Find("Warning");
        var hud = hudRoot.AddComponent<Chapter03Hud>();
        Set(hud, "scanner", One<InteractionScanner>()); Set(hud, "genericPrompt", GO("TXT_InteractionPrompt").GetComponent<TMP_Text>());
        Set(hud, "tileGroup", prompt.gameObject); Set(hud, "tilePrompt", prompt.Find("TXT_Prompt").GetComponent<TMP_Text>());
        Set(hud, "pips", Enumerable.Range(0, 3).Select(i => prompt.Find("Pip_" + i).GetComponent<Image>()).ToArray());
        Set(hud, "pipLabels", Enumerable.Range(0, 3).Select(i => prompt.Find("TXT_Pip_" + i).GetComponent<TMP_Text>()).ToArray());
        Set(hud, "boss", boss); Set(hud, "focus", focus);
        Set(hud, "warningGroup", warning.gameObject); Set(hud, "warningText", warning.Find("TXT_Warning").GetComponent<TMP_Text>());
    }

    internal static void Stretch(RectTransform r, Vector2 min, Vector2 max)
    {
        r.anchorMin = min; r.anchorMax = max; r.pivot = new Vector2(0, .5f);
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    // ---------------------------------------------------------------- lời vọng, nhiệm vụ, camera
    static void Echoes()
    {
        var echo = Empty("SpiritEcho_C3", root, Vector3.zero).AddComponent<SpiritEcho>();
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
        Vector3 gate = new Vector3(16, 5, 14);
        Z(new Vector3(0, 2, 0), gate, "An: “Cổng xếp đá... hoa văn hình núi. Ai đã dựng thành dưới lòng đất thế này?”", 4.5f, StateSet.Abilities, WorldIds.AbilityEarth);
        Z(new Vector3(0, 2, 0), gate, "Sơn Tinh: “...Kẻ mang đèn. Ta nghe bước chân ngươi trên đá.”", 4f, StateSet.Abilities, WorldIds.AbilityEarth);
        Z(new Vector3(0, 1, 14), new Vector3(12, 5, 5), "Sơn Tinh: “Vực chỉ là chỗ chưa có núi. Dựng đất lên, ngươi sẽ có đường.”", 4.5f, StateSet.Fragments, "c3_frag_2");
        Z(new Vector3(-3.2f, -1, 43), new Vector3(6, 4, 4), "An: “Bốn đỉnh núi: cao, thấp, vừa, cao.”", 4.5f, StateSet.Puzzles, WorldIds.PuzzleDangNui);
        S(StateSet.Puzzles, WorldIds.PuzzleDangNui, "Sơn Tinh: “Đúng dáng núi ngày ta còn đứng giữa trời. Cửa này chỉ mở cho người nhớ hình núi.”", 5f);
        S(StateSet.BossTools, WorldIds.ToolAnNuiLon, "Sơn Tinh: “Với Ấn Núi Lớn, ngươi gọi được đất từ xa. Đất rung ở miệng hang nào thì bịt miệng hang đó.”", 6f);
        S(StateSet.Bosses, WorldIds.BossRetDa, "Sơn Tinh: “Thân đá vỡ... lòng thành ta nhẹ đi rồi.”", 4.5f);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Quest()
    {
        var quest = One<ChapterQuestTracker>();
        var steps = new (string text, StateSet set, string id)[]
        {
            ("Nhận Ấn Núi giữa Cổng Thành Đá.", StateSet.Abilities, WorldIds.AbilityEarth),
            ("Dựng hai ô đất làm bậc lên gờ,\ntrả lời Bệ Vấn Đáp lấy mảnh 1.", StateSet.Fragments, "c3_frag_1"),
            ("Nâng ba ô đất làm cầu qua vực,\nlấy mảnh 2 ở bờ bắc.", StateSet.Fragments, "c3_frag_2"),
            ("Rọi đèn xem phù điêu,\ndựng bốn ô đất đúng dáng núi.", StateSet.Puzzles, WorldIds.PuzzleDangNui),
            ("Qua cổng đá, lấy mảnh 3.", StateSet.Fragments, "c3_frag_3"),
            ("Vượt hầm và Hành Lang Đá Lăn,\nnhận Ấn Núi Lớn.", StateSet.BossTools, WorldIds.ToolAnNuiLon),
            ("Đánh bại Rết Đá: hang nào rung\nthì nâng khối đất bịt hang đó.", StateSet.Bosses, WorldIds.BossRetDa),
            ("Phục dựng Vành Núi tại bệ.", StateSet.Puzzles, WorldIds.RelicRestoredC3),
            ("Trả lời Sơn Tinh.", StateSet.Puzzles, WorldIds.LinhThanDoneC3)
        };
        var so = new SerializedObject(quest);
        so.FindProperty("doneText").stringValue = "Đi qua cổng xuống sông ngầm.";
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

    internal static void Camera()
    {
        GameObject cam = GO("PlayerFollowCamera");
        var rumble = cam.GetComponent<CameraRumble>();
        if (!rumble) rumble = cam.AddComponent<CameraRumble>();
        Set(rumble, "noise", cam.GetComponent<CinemachineBasicMultiChannelPerlin>());
        // Scene không có skybox: nền tối để khe ghép tường không lộ màu sáng mặc định.
        var lens = GO("MainCamera").GetComponent<UnityEngine.Camera>();
        lens.clearFlags = CameraClearFlags.SolidColor; lens.backgroundColor = new Color(.035f, .04f, .04f, 1);
        // Lời vọng dùng thanh thông báo ở đáy màn hình, nên nhấc lời nhắc E lên trên thanh đó.
        var prompt = (RectTransform)GO("TXT_InteractionPrompt").transform;
        prompt.anchoredPosition = new Vector2(prompt.anchoredPosition.x, 176f);
        Set(One<InteractionScanner>(), "cameraRayDistance", 32f); // ô đấu trường: tầm 25 m tính từ An, cộng khoảng lùi camera
    }

    internal static void BakeNavMesh(string path)
    {
        Physics.SyncTransforms();
        var surface = FindAll<NavMeshSurface>().First();
        surface.BuildNavMesh();
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(surface.navMeshData, path);
        EditorUtility.SetDirty(surface);
    }

    internal static void AddToBuild(string path)
    {
        var list = EditorBuildSettings.scenes.ToList();
        if (list.Any(s => s.path == path)) return;
        list.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
