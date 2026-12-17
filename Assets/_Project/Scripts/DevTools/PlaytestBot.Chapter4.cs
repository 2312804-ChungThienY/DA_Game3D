#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Kịch bản chương 4 (8 ca nghiệm thu trong spec C4). Cùng cách lái An với kịch bản chương 3:
// va chạm và trọng lực thật, E kiểm bằng tia ngắm rồi gọi Interact. Không thay cho chơi tay.
public partial class PlaytestBot
{
    private static readonly Vector3 Vuc = new Vector3(0, 0, 86);
    private static WaterShrine ShrineOf(string name) => FindByName(name).GetComponent<WaterShrine>();

    public static void WriteChapter4Save(string checkpoint = "c4_cp_start", bool readyForArena = false, bool atChapter3End = false) =>
        System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath, "save_v1.json"), JsonUtility.ToJson(Chapter4Data(checkpoint, readyForArena, atChapter3End), true));

    public static SaveData Chapter4Data(string checkpoint = "c4_cp_start", bool readyForArena = false, bool atChapter3End = false)
    {
        SaveData data = new SaveData { chapterId = "c4", checkpointId = checkpoint, sceneName = GameSession.FourthChapterScene };
        if (atChapter3End) { data.chapterId = "c3"; data.checkpointId = "c3_cp_arena"; data.sceneName = GameSession.ThirdChapterScene; }
        void Add(StateSet set, List<string> ids) => data.world.sets.Add(new StringSetDto { set = set.ToString(), ids = ids });
        var doors = new List<string> { WorldIds.DoorKimQuy, "c2_door_arena", WorldIds.DoorArenaC3 };
        var fragments = new List<string> { WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC, "c2_frag_1", "c2_frag_2", "c2_frag_3", "c3_frag_1", "c3_frag_2", "c3_frag_3" };
        var puzzles = new List<string> { WorldStateStore.DrumPuzzleId, WorldStateStore.MirrorPuzzleId, WorldIds.RelicRestoredC1, "c2_pz_chuong_gio", "c2_relic_restored", "c2_linhthan_done",
            WorldIds.PuzzleDangNui, WorldIds.RelicRestoredC3, WorldIds.LinhThanDoneC3 };
        var tools = new List<string> { "c2_tool_long_gio_lon", WorldIds.ToolAnNuiLon };
        var abilities = new List<string> { WorldIds.MovementKit, WorldIds.AbilityWind, WorldIds.AbilityEarth };
        var pickups = new List<string>();
        if (readyForArena)
        {
            doors.Add(WorldIds.DoorArenaC4);
            fragments.AddRange(new[] { "c4_frag_1", "c4_frag_2", "c4_frag_3" });
            puzzles.AddRange(new[] { WorldIds.LeverA, WorldIds.LeverB, WorldIds.PuzzleCuaVan, WorldIds.PuzzleDenNgap });
            tools.Add(WorldIds.ToolNgocTrieu); abilities.Add(WorldIds.AbilityWater); pickups.Add(WorldIds.KeyDenNgap);
        }
        Add(StateSet.Flags, new List<string> { WorldIds.FlagLantern });
        Add(StateSet.Seals, new List<string> { WorldIds.SealGarden });
        Add(StateSet.Doors, doors);
        Add(StateSet.Bosses, new List<string> { WorldIds.GuardianBoss, "c2_boss_chim_lac", WorldIds.BossRetDa });
        Add(StateSet.Fragments, fragments);
        Add(StateSet.Puzzles, puzzles);
        Add(StateSet.BossTools, tools);
        Add(StateSet.Abilities, abilities);
        Add(StateSet.Pickups, pickups);
        data.inventory.Add(new InventorySlotDto { slot = 0, itemId = InventoryService.ThuocMau, quantity = 1 });
        return data;
    }

    private IEnumerator ContinueThenChapter4(bool arenaOnly)
    {
        chapterTag = "c4";
        WriteChapter4Save(arenaOnly ? "c4_cp_arena" : "c4_cp_start", arenaOnly);
        yield return WaitUntil(() => AppRoot.Instance != null && Session.State == GameSession.SessionState.MainMenu, 20f, "Main Menu");
        ClickButton("BTN_Continue");
        yield return WaitPlaying(25f);
        Check(SceneManager.GetActiveScene().name == GameSession.FourthChapterScene, "Tiếp tục mở 05_SongNgamThuyTinh");
        yield return WaitSeconds(0.5f);
        if (!arenaOnly)
        {
            if (StartRoom > 1) yield return SkipTo(StartRoom);
            if (StartRoom <= 1) yield return C4BenNgam();
            if (StartRoom <= 2) yield return C4CuaVan();
            if (StartRoom <= 3) yield return C4DenNgap();
            yield return C4ThacNguoc();
        }
        yield return C4Arena();
        yield return C4Ending();
    }

    // Chạy lại từ một phòng giữa chương khi đang sửa lỗi; lượt nghiệm thu luôn để 1.
    public static int StartRoom = 1;
    private IEnumerator SkipTo(int room)
    {
        WorldStateStore w = World3;
        w.TryAdd(StateSet.Abilities, WorldIds.AbilityWater);
        w.TryAdd(StateSet.Fragments, "c4_frag_1");
        if (room > 2) { w.TryAdd(StateSet.Puzzles, WorldIds.LeverB); w.TryAdd(StateSet.Puzzles, WorldIds.LeverA); w.TryAdd(StateSet.Fragments, "c4_frag_2"); w.SetInt("water:c4_water_p2", 2); }
        if (room > 3) { w.TryAdd(StateSet.Pickups, WorldIds.KeyDenNgap); w.TryAdd(StateSet.Puzzles, WorldIds.PuzzleDenNgap); w.TryAdd(StateSet.Fragments, "c4_frag_3"); }
        yield return LanternOn();
        yield return WaitSeconds(2.8f);
        Vector3[] at = { new Vector3(-6.7f, 0.1f, 11f), new Vector3(0.4f, 0.1f, 30f), new Vector3(1.5f, 0.1f, 48.4f) };
        Player.GetComponent<PlayerMotor>().Teleport(at[room - 2], Quaternion.identity);
        yield return WaitSeconds(0.5f);
    }

    // Cổng C3 sang C4 rồi thử phím thật nếu cửa sổ có focus.
    private IEnumerator Chapter4Link()
    {
        chapterTag = "c4";
        int errors = 0;
        Application.LogCallback count = (m, t, k) => { if (k == LogType.Error || k == LogType.Exception || k == LogType.Assert) { errors++; Log("Console: " + m); } };
        yield return WaitUntil(() => AppRoot.Instance != null && Session.State == GameSession.SessionState.MainMenu, 20f, "Main Menu");
        Application.logMessageReceived += count;
        WriteChapter4Save(atChapter3End: true);
        Session.Continue();
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(30f);
        ChapterExit exit = FindByName("ChapterExit_C3").GetComponent<ChapterExit>();
        Check(exit.CanInteract(Player), "Cổng chương 3 dùng được");
        exit.Interact(Player);
        yield return WaitUntil(() => SceneManager.GetActiveScene().name == GameSession.FourthChapterScene, 25f, "cổng C3 mở chương 4");
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        Check(SaveService.TryReadSaved(out SaveData moved) && moved.checkpointId == "c4_cp_start" && World3.Has(StateSet.Puzzles, WorldIds.LinhThanDoneC3), "Sang chương 4, lưu tại c4_cp_start, giữ tiến trình");
        Check(World3.Has(StateSet.Abilities, WorldIds.AbilityWind) && World3.Has(StateSet.Abilities, WorldIds.AbilityEarth), "Còn đủ Lông Chim Lạc và Ấn Núi");
        Application.logMessageReceived -= count;
        Check(errors == 0, $"Console có {errors} lỗi khi sang chương 4");
        if (Failed) yield break;
        if (!Application.isFocused) { Log("BỎ QUA phím thật: cửa sổ Unity không có focus"); yield break; }
        yield return WalkTo(new Vector3(0, 0, -4.7f));
        yield return Interact(new Vector3(0, 1.62f, -3f), "Ngọc Nước");
        yield return CloseStory("thẻ Ngọc Nước");
        yield return WalkTo(new Vector3(-4, 0, -2.6f));
        yield return Interact(new Vector3(-4, 1f, -1f), "Đổi mực nước");
        yield return WaitSeconds(2f);
        Check(ShrineOf("Shrine_P1").Target.Level == 1, "Phím E thật đổi mực nước lên Giữa");
        Check(FindByName("HUD_WaterShrinePrompt").gameObject.activeInHierarchy && FindByName("C4_WaterGauge").gameObject.activeInHierarchy, "HUD đền nước và thước mực nước hiện khi ngắm thật");
    }

    // ---------------------------------------------------------------- tiện ích
    // Đúng luật DeepWaterGuard: chỗ trả An về có thể ở giữa dốc, miễn là mực nước cao nhất cũng không ngập quá 1,1 m.
    private static bool OnDryGround(WaterBody pool) => pool.HighestY - Player.transform.position.y < 1.15f;

    private IEnumerator SetWater(string shrineName, int level)
    {
        WaterShrine shrine = ShrineOf(shrineName);
        for (int i = 0; i < 3 && shrine.Target.Level != level; i++)
        {
            int before = shrine.Target.Level;
            shrine.Interact(Player);
            if (shrine.Target.Level == before) { Fail($"{shrineName} không đổi mức: {shrine.Prompt}"); yield break; }
            yield return WaitUntil(() => !shrine.Target.IsMoving, 4f, shrineName + " ngừng đổi nước");
        }
        Check(shrine.Target.Level == level, $"{shrineName}: mực {WaterBody.LevelNames[shrine.Target.Level]} (y = {shrine.Target.SurfaceY:0.0})");
    }

    // Đi vào nước sâu: phải bị đẩy về chỗ khô, mất đúng 10 máu.
    private IEnumerator Drown(Vector3 toward, Vector3 expectNear, string what)
    {
        DeepWaterGuard guard = Find<DeepWaterGuard>();
        float hp = Vitals.CurrentHealth, end = Time.time + 6f;
        int count = guard.RescueCount;
        while (guard.RescueCount == count && Time.time < end)
        {
            Vector3 d = toward - Player.transform.position;
            d.y = 0;
            Player.GetComponent<PlayerMotor>().AddExternalVelocity(Vector3.ClampMagnitude(d * 8f, 5f));
            yield return null;
        }
        yield return WaitSeconds(0.3f);
        Vector3 p = Player.transform.position;
        Check(guard.RescueCount == count + 1 && Mathf.Approximately(hp - Vitals.CurrentHealth, 10f) && Vector3.Distance(p, expectNear) < 3.5f && p.y > -0.5f,
            $"{what}: −{hp - Vitals.CurrentHealth:0} máu, về {p}");
    }

    private IEnumerator C4Reload()
    {
        Session.Respawn();   // cùng đường với F9
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
    }

    private IEnumerator SaveAtMid()
    {
        yield return Go(new Vector3(-4.3f, 0, 32.8f));
        yield return Use(FindByName("CP_C4_Mid").GetComponent<CheckpointAltar>(), FindByName("CP_C4_Mid").position + Vector3.up * 0.5f, "lửa trại P3");
        CraftingPanel craft = Find<CraftingPanel>();
        if (craft.IsOpen) craft.CloseFromBack();
        yield return WaitSeconds(0.3f);
    }

    private IEnumerator TargetShot(string name, MonoBehaviour target, Vector3 lookAt)
    {
        if (string.IsNullOrEmpty(ShotDir)) yield break;
        FakeTarget fake = gameObject.AddComponent<FakeTarget>();
        fake.Tile = target;
        yield return Shot(name, lookAt);
        Destroy(fake);
    }

    // ---------------------------------------------------------------- P1
    private IEnumerator C4BenNgam()
    {
        yield return LanternOn();
        yield return Shot("01_bending", new Vector3(0, 0.5f, 4f));
        WaterShrine shrine = ShrineOf("Shrine_P1");
        yield return Go(new Vector3(-4, 0, -2.6f));
        shrine.Interact(Player);
        yield return null;
        Check(shrine.Target.Level == 0 && !shrine.Target.IsMoving, "Chưa có Ngọc Nước: đền không nghe lệnh");

        // Xuống lòng hồ khi nước Thấp rồi leo dốc ra được
        yield return GoPath(new Vector3(2.3f, 0, -0.8f), new Vector3(2.3f, -2.5f, 2.5f), new Vector3(1.9f, -2.5f, 6.6f), new Vector3(-2.6f, -2.5f, 6.7f), new Vector3(-2.6f, 0, -0.5f));
        Check(Mathf.Abs(Player.transform.position.y) < 0.15f, $"Ca 1: nước Thấp, xuống hồ rồi leo dốc ra (y = {Player.transform.position.y:0.00})");

        yield return Go(new Vector3(0f, 0, -4.7f));
        yield return Use(FindByName("Pickup_NgocNuoc").GetComponent<AbilityPickup>(), new Vector3(0, 1.62f, -3f), "Ngọc Nước");
        yield return WaitSeconds(0.4f);
        yield return Shot("02_card_ngocnuoc");
        yield return CloseStory("thẻ hướng dẫn Ngọc Nước");
        Check(World3.Has(StateSet.Abilities, WorldIds.AbilityWater), "Nhận Ngọc Nước");
        yield return ReadStele(1, new Vector3(5.4f, 0, -1.4f));
        yield return Shot("03_stele_p1", FindByName("Lore_C4_P1").position + Vector3.up * 1.2f);

        yield return GoPath(new Vector3(0, 0, -1f), new Vector3(-4, 0, -2.6f));
        yield return CanTarget(new Vector3(-4, 1f, -1f), shrine, "đền nước P1");
        yield return TargetShot("04_shrine_hud", shrine, new Vector3(-4, 1f, -1f));
        FloatingPlatform raft = FindByName("Raft_P1").GetComponent<FloatingPlatform>();
        for (int level = 1; level <= 3; level++)
        {
            yield return SetWater("Shrine_P1", level % 3);
            Check(Mathf.Abs(raft.TopY - shrine.Target.SurfaceY - 0.2f) < 0.03f, $"Ca 2: bè theo mặt nước (mặt bè {raft.TopY:0.0})");
        }
        yield return SetWater("Shrine_P1", 2);
        yield return Go(new Vector3(1f, 0, -0.5f));
        yield return Drown(new Vector3(5.5f, 0, 2.5f), new Vector3(1f, 0, -0.5f), "Ca 1: bước xuống nước sâu P1");
        yield return Go(new Vector3(0.4f, 0, -0.45f));
        yield return JumpTo(new Vector3(0.4f, 0.1f, 3.4f));
        shrine.Interact(Player);
        yield return null;
        Check(shrine.Target.Level == 2 && !shrine.Target.IsMoving, "Ca 2: đứng trên bè thì đền không đổi nước");
        yield return Shot("05_raft", new Vector3(5, 1, 7));
        yield return Go(new Vector3(1.1f, 0, 4.5f));
        yield return JumpTo(new Vector3(3.7f, 0.5f, 5.8f));
        yield return Go(new Vector3(4.6f, 0.5f, 6.1f));
        yield return Shot("06_pedestal_p1", FindByName("QuizPedestal_C4_P1").position + Vector3.up * 1.2f);
        yield return Pedestal3(1, new Vector3(5.9f, 1.3f, 7.1f), true);
        Check(World3.Has(StateSet.Fragments, "c4_frag_1"), "Mảnh Vành Sóng 1");
        yield return Go(new Vector3(3.5f, 0.5f, 5.6f));
        yield return JumpTo(new Vector3(0.9f, 0.1f, 4.2f));
        yield return Go(new Vector3(0, 0, 2.5f));
        yield return JumpTo(new Vector3(0, 0, -0.7f));
        yield return GoPath(new Vector3(-2.2f, 0, -2.6f), new Vector3(-6.3f, 0, -2.6f), new Vector3(-6.3f, 0, 11f));
    }

    // ---------------------------------------------------------------- P2
    private IEnumerator C4CuaVan()
    {
        if (Failed) yield break;
        WorldStateStore world = World3;
        yield return Go(new Vector3(0.6f, 0, 10.8f));
        yield return CanTarget(new Vector3(1.2f, 1f, 12f), ShrineOf("Shrine_P2"), "đền nước P2");
        yield return ReadStele(2, new Vector3(4f, 0, 12.6f));
        yield return SetWater("Shrine_P2", 0);
        yield return Shot("07_p2_low", new Vector3(-2, -1.5f, 21));
        yield return GoPath(new Vector3(-0.8f, 0, 13.4f), new Vector3(-0.8f, -2, 16.4f), new Vector3(-4.5f, -2, 21f));
        Check(Mathf.Abs(Player.transform.position.y + 2f) < 0.15f, $"Ca 3: xuống đáy hồ P2 (y = {Player.transform.position.y:0.00})");
        yield return Use(FindByName("Lever_B").GetComponent<SluiceLever>(), new Vector3(-6.2f, -1.1f, 21f), "cần gạt B");
        yield return WaitSeconds(0.6f);
        yield return Shot("08_lever_b", new Vector3(-6.2f, -1.2f, 21f));
        Check(world.Has(StateSet.Puzzles, WorldIds.LeverB) && !world.Has(StateSet.Puzzles, WorldIds.PuzzleCuaVan), "Ca 3: một cần chưa đủ mở van");
        yield return Go(new Vector3(-3f, -2, 17.6f));
        yield return CanTarget(new Vector3(-3f, -1.4f, 15.6f), TileOf("Tile_P2_1"), "ô đất P2_1 dưới đáy");
        yield return Raise("Tile_P2_1", 1);
        yield return Go(new Vector3(-3f, -2, 16.7f));
        yield return JumpTo(new Vector3(-3f, -1f, 15f));
        yield return JumpTo(new Vector3(-3f, 0f, 13.4f));
        yield return GoPath(new Vector3(-0.5f, 0, 11f), new Vector3(0.6f, 0, 10.8f));
        yield return SetWater("Shrine_P2", 2);
        yield return GoPath(new Vector3(3.5f, 0, 13.2f), new Vector3(6.5f, 0, 13.4f), new Vector3(6.55f, -0.35f, 17f));
        yield return JumpTo(new Vector3(3.9f, 0.1f, 18.2f));
        yield return Shot("09_p2_high", new Vector3(0, 1.5f, 28));
        yield return JumpTo(new Vector3(5.8f, 1.1f, 18.6f));
        yield return Use(FindByName("Lever_A").GetComponent<SluiceLever>(), new Vector3(6.1f, 1.9f, 19.6f), "cần gạt A");
        Check(world.Has(StateSet.Puzzles, WorldIds.PuzzleCuaVan), "Ca 3: đủ hai cần thì cửa van mở");
        yield return WaitSeconds(2.7f);
        Check(FindByName("Gate_P2").GetComponent<StateGate>().IsFullyOpen, "Ca 3: cánh van kéo lên hết");
        yield return Shot("10_gate_open", new Vector3(0, 1.5f, 28));
        yield return JumpTo(new Vector3(3.9f, 0.1f, 19f));
        yield return Go(new Vector3(3.2f, 0, 19.6f));
        yield return JumpTo(new Vector3(3.2f, 0.1f, 23f));
        yield return Go(new Vector3(3.2f, 0, 24.7f));
        yield return JumpTo(new Vector3(3.0f, 0, 26.6f));
        yield return GoPath(new Vector3(0, 0, 27f), new Vector3(0.4f, 0, 30.2f));
        yield return Pedestal3(2, FindByName("QuizPedestal_C4_P2").position + Vector3.up * 0.8f);
    }

    // ---------------------------------------------------------------- P3
    private IEnumerator C4DenNgap()
    {
        if (Failed) yield break;
        WorldStateStore world = World3;
        yield return Go(new Vector3(-0.6f, 0, 33f));
        yield return ReadStele(3, new Vector3(2.4f, 0, 33.4f));
        yield return GoPath(new Vector3(1f, 0, 33.4f), new Vector3(-4.4f, 0, 33.5f));
        yield return WaitSeconds(0.6f);
        Check(FindDeepChild(FindByName("Relief_C4_Temple"), "C4_Relief_Temple_Glow").gameObject.activeInHierarchy, "Rọi đèn từ bờ nam: phù điêu đền sáng");
        yield return Shot("11_p3", new Vector3(-4.6f, 1f, 46f));
        yield return SaveAtMid();

        WaterShrine shrine = ShrineOf("Shrine_P3");
        WaterBody pool = shrine.Target;
        yield return Go(new Vector3(4.4f, 0, 33.2f));
        yield return CanTarget(new Vector3(5.9f, 1f, 33f), shrine, "đền nước P3");

        // Ca 8, lượt một: lấy chìa rồi cố ý ở lại
        yield return SetWater("Shrine_P3", 2);
        yield return SetWater("Shrine_P3", 0);
        float lowAt = Time.time;
        Check(world.GetInt("water:c4_water_p3", -1) == 1, "Ca 8: mức Thấp của Triều Ngầm được ghi là Giữa");
        yield return GoPath(new Vector3(0, 0, 33.6f), new Vector3(0, -3, 40f), new Vector3(-6.4f, -3, 40.5f), new Vector3(-8.8f, -3, 40.5f));
        yield return Use(FindByName("Key_DenNgap").GetComponent<TempleKey>(), new Vector3(-10, -1.35f, 40.5f), "chìa Đền Ngập");
        Check(world.Has(StateSet.Pickups, WorldIds.KeyDenNgap), $"Nhặt chìa sau {Time.time - lowAt:0.0} giây kể từ khi nước cạn");
        yield return Shot("12_key_room", new Vector3(-7, -1.8f, 40.5f));
        yield return WaitUntil(() => shrine.IsWarning, 12f, "cảnh báo nước sắp dâng");
        float warnAt = Time.time;
        yield return Shot("13_tide_warning");
        float hp = Vitals.CurrentHealth;
        yield return WaitUntil(() => shrine.Phase == WaterShrine.ShrinePhase.Refilling, 5f, "nước dâng lại");
        Check(Time.time - warnAt > 2.6f, $"Ca 8: cảnh báo {Time.time - warnAt:0.0} giây, nước giữ Thấp {Time.time - lowAt:0.0} giây");
        yield return WaitUntil(() => Vitals.CurrentHealth < hp, 4f, "nước đẩy An ra");
        yield return WaitSeconds(0.4f);
        Check(Mathf.Approximately(hp - Vitals.CurrentHealth, 10f) && OnDryGround(pool) && Player.transform.position.z < 36f && world.Has(StateSet.Pickups, WorldIds.KeyDenNgap),
            $"Ca 8: ở lại đáy −{hp - Vitals.CurrentHealth:0} máu, về {Player.transform.position}, vẫn giữ chìa");
        yield return WaitUntil(() => !pool.IsMoving && shrine.Phase == WaterShrine.ShrinePhase.Idle, 5f, "nước về Giữa");
        if (Failed) yield break;

        // Ca 4: tải lại thì chìa về chỗ cũ, nước về mức lúc lưu
        yield return C4Reload();
        world = World3; shrine = ShrineOf("Shrine_P3"); pool = shrine.Target;
        Check(!world.Has(StateSet.Pickups, WorldIds.KeyDenNgap) && FindByName("Key_DenNgap").GetComponent<TempleKey>().CanInteract(Player) && pool.Level == 1 && Player.transform.position.y > -0.2f,
            $"Ca 4: tải lại, chìa về chỗ cũ, nước ở Giữa, An ở {Player.transform.position}");
        Check(FindByName("Gate_P2").GetComponent<StateGate>().IsFullyOpen && ShrineOf("Shrine_P2").Target.Level == 2, "Ca 4: cửa van vẫn mở, nước P2 vẫn Cao");

        // Ca 8, lượt hai: dựng bậc trước, lưu lúc nước Thấp, rồi leo bậc ra kịp
        yield return LanternOn();
        yield return Go(new Vector3(-5f, 0, 33.4f));
        yield return CanTarget(new Vector3(-5f, -0.9f, 34.8f), TileOf("Tile_P3_2"), "ô đất P3_2 từ bờ nam");
        yield return Raise("Tile_P3_2", 2);
        yield return Go(new Vector3(-5f, -1, 35.2f));
        yield return Raise("Tile_P3_1", 1);
        yield return JumpTo(new Vector3(-4.2f, 0, 33.4f));
        yield return GoPath(new Vector3(4.4f, 0, 33.2f));
        yield return SetWater("Shrine_P3", 2);
        yield return SetWater("Shrine_P3", 0);
        yield return SaveAtMid();
        yield return C4Reload();
        world = World3; shrine = ShrineOf("Shrine_P3"); pool = shrine.Target;
        Check(pool.Level == 1 && shrine.Phase == WaterShrine.ShrinePhase.Idle && TileOf("Tile_P3_2").Level == 2, "Ca 8: lưu lúc nước Thấp, tải lại nước ở Giữa");
        yield return LanternOn();
        yield return Go(new Vector3(4.4f, 0, 33.2f));
        yield return SetWater("Shrine_P3", 2);
        yield return SetWater("Shrine_P3", 0);
        lowAt = Time.time;
        yield return GoPath(new Vector3(0, 0, 33.6f), new Vector3(0, -3, 40f), new Vector3(-6.4f, -3, 40.5f), new Vector3(-8.8f, -3, 40.5f));
        FindByName("Key_DenNgap").GetComponent<TempleKey>().Interact(Player);
        yield return GoPath(new Vector3(-6.2f, -3, 40.5f), new Vector3(-5f, -3, 38.7f));
        yield return JumpTo(new Vector3(-5f, -2, 37f));
        yield return JumpTo(new Vector3(-5f, -1, 35f));
        yield return JumpTo(new Vector3(-4.2f, 0, 33.4f));
        Check(Time.time - lowAt < 10f && shrine.Phase == WaterShrine.ShrinePhase.Holding && world.Has(StateSet.Pickups, WorldIds.KeyDenNgap), $"Ca 8: lấy chìa và leo bậc ra trong {Time.time - lowAt:0.0} giây");
        yield return WaitUntil(() => shrine.Phase == WaterShrine.ShrinePhase.Idle, 16f, "triều về Giữa");

        // Nước Cao: hai bè, gờ bắc, gian trên
        yield return Go(new Vector3(4.4f, 0, 33.2f));
        yield return SetWater("Shrine_P3", 2);
        yield return Go(new Vector3(2.4f, 0, 33.75f));
        yield return JumpTo(new Vector3(2.7f, 0.1f, 36.4f));
        yield return Go(new Vector3(2.7f, 0, 38.1f));
        yield return JumpTo(new Vector3(2.7f, 0.1f, 40.6f));
        yield return Go(new Vector3(2.7f, 0, 42.4f));
        yield return JumpTo(new Vector3(2.4f, 0, 45.1f));
        yield return JumpTo(new Vector3(4.2f, 1f, 45.2f));
        yield return JumpTo(new Vector3(6.1f, 2f, 45f));
        yield return JumpTo(new Vector3(5.9f, 3f, 43.2f));
        yield return Go(new Vector3(5.6f, 3, 41.6f));
        yield return Use(FindByName("KeySocket_DenNgap").GetComponent<KeySocket>(), new Vector3(6.9f, 4.5f, 41.5f), "ổ chìa gian trên");
        Check(world.Has(StateSet.Puzzles, WorldIds.PuzzleDenNgap), "Đặt chìa: giải xong Đền Ngập");
        yield return Shot("14_key_socket", new Vector3(6.9f, 4.4f, 41.5f));
        yield return WaitSeconds(2.6f);
        yield return GoPath(new Vector3(5.9f, 3, 43.4f), new Vector3(6f, 2, 45f), new Vector3(4.2f, 1, 45.2f), new Vector3(2f, 0, 45.1f), new Vector3(0, 0, 45f));
        Check(FindByName("Gate_P3").GetComponent<StateGate>().IsFullyOpen, "Cổng đền P3 mở");
        yield return Shot("15_gate_p3", new Vector3(0, 1.6f, 48));
        yield return GoPath(new Vector3(0, 0, 47.6f), new Vector3(1.5f, 0, 48.4f));
        yield return Pedestal3(3, FindByName("QuizPedestal_C4_P3").position + Vector3.up * 0.8f);
    }

    // ---------------------------------------------------------------- P4
    private IEnumerator C4ThacNguoc()
    {
        if (Failed) yield break;
        yield return GoPath(new Vector3(-2f, 0, 49.4f), new Vector3(-3.4f, 0, 51.5f));
        yield return Shot("16_p4", new Vector3(0, 1.5f, 62));
        yield return Drown(new Vector3(1.5f, 0, 51.5f), new Vector3(-3.4f, 0, 51.5f), "Ca 1: rơi xuống kênh P4");
        WaterShadowAmbush ambush = Find<WaterShadowAmbush>();
        Check(!ambush.Triggered && FindByName("HacAnhNuoc_C4_1") is Transform hidden && !hidden.gameObject.activeSelf, "Hắc Ảnh Nước chưa trồi khi An chưa tới");
        yield return Go(new Vector3(-4f, 0, 54.5f));
        yield return WaitUntil(() => ambush.Triggered, 2f, "kích hoạt phục kích");
        yield return WaitSeconds(0.95f);
        EnemyHealth first = FindByName("HacAnhNuoc_C4_1").GetComponent<EnemyHealth>();
        Check(first.gameObject.activeSelf && !first.GetComponent<Collider>().enabled, "Đang trồi: chưa có collider nên chưa đánh được");
        yield return Shot("17_rise", first.transform.position + Vector3.up);
        float end = Time.time + 8f;
        while (ambush.Risen < 3 && Time.time < end) { Vitals.RestoreFull(); yield return null; }
        Check(ambush.Risen == 3, "Ba Hắc Ảnh Nước trồi đủ");
        yield return WaitSeconds(0.2f);
        bool onMesh = true, chasing = false;
        foreach (string n in new[] { "HacAnhNuoc_C4_1", "HacAnhNuoc_C4_2", "HacAnhNuoc_C4_3" })
        {
            Transform t = FindByName(n);
            onMesh &= t.GetComponent<NavMeshAgent>().isOnNavMesh;
            EnemyState s = t.GetComponent<EnemyBrain>().State;
            chasing |= s == EnemyState.Chase || s == EnemyState.Attack;
        }
        Check(onMesh && chasing, "Hắc Ảnh Nước đứng trên lối đi và đuổi theo An");
        yield return Shot("18_fight", new Vector3(-4, 1, 60));
        Vitals.RestoreFull();
        foreach (string n in new[] { "HacAnhNuoc_C4_1", "HacAnhNuoc_C4_2", "HacAnhNuoc_C4_3" })
        {
            EnemyHealth h = FindByName(n).GetComponent<EnemyHealth>();
            for (int i = 0; i < 4; i++) h.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player));
            Check(h.IsDead, n + " chết sau 4 nhát 20 (70 máu)");
        }

        // Ca 5
        for (int i = 1; i <= 2 && !Failed; i++)
        {
            Transform t = FindByName("HacAnhVoDa_C4_" + i);
            EnemyHealth h = t.GetComponent<EnemyHealth>();
            ArmorShellReceiver shell = t.GetComponent<ArmorShellReceiver>();
            t.GetComponent<EnemyBrain>().enabled = false;
            Vector3 front = t.position + Vector3.back * 2.2f;
            yield return Go(new Vector3(front.x, 0, front.z));
            Vector3 chest = t.position + Vector3.up * 1.3f;
            if (i == 1) yield return Shot("19_shell", chest);
            Check(!h.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player)) && Mathf.Approximately(h.Current, 60f), "Ca 5: còn giáp thì chém không mất máu");
            float until = Time.time + 1f;
            while (Time.time < until) { shell.ReceiveFocus(Time.deltaTime); yield return null; }
            Check(shell.ShellIntact, "Ca 5: rọi 1 giây giáp chưa vỡ");
            until = Time.time + 0.6f;
            while (Time.time < until) { shell.ReceiveFocus(Time.deltaTime); yield return null; }
            Check(!shell.ShellIntact, "Ca 5: rọi đủ 1,5 giây thì vỡ giáp");
            yield return WaitSeconds(0.15f);
            if (i == 1) yield return Shot("20_shell_broken", chest);
            for (int k = 0; k < 3; k++) h.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player));
            Check(h.IsDead, "Ca 5: vỡ giáp thì 3 nhát hạ được");
        }
        yield return GoPath(new Vector3(-4f, 0, 67f), new Vector3(-4f, 0, 69.6f), new Vector3(3.2f, 0, 69.8f));
        yield return ReadStele(4, new Vector3(3.2f, 0, 69.8f));
        yield return GoPath(new Vector3(0, 0, 69.8f), new Vector3(-3.3f, 0, 72.2f));
        // Bệ P4 vẫn ngắm được, nhưng nhận ngọc bằng cách bấm E ngay tại Ngọc Triều trên trụ.
        yield return CanTarget(new Vector3(-4.8f, 0.8f, 72.4f), FindByName("QuizPedestal_C4_P4").GetComponent<QuizPedestal>(), "bệ Vấn Đáp P4");
        yield return GoPath(new Vector3(0, 0, 69.8f), new Vector3(1.8f, 0, 69.6f));
        yield return Pedestal3(4, new Vector3(1.8f, 1.5f, 71.4f), false, FindByName("Pickup_NgocTrieu").GetComponent<InteractionProxy>());
        yield return Go(new Vector3(0, 0, 69.8f));
        Check(World3.Has(StateSet.BossTools, WorldIds.ToolNgocTrieu), "Nhận Ngọc Triều");
        yield return Go(new Vector3(-0.6f, 0, 72.6f));
        yield return Shot("21_arena_door", new Vector3(0, 1.6f, 74.4f));
        yield return Use(FindByName("DoorLogic_C4_Arena").GetComponent<RequirementDoor>(), new Vector3(0, 1.4f, 74.3f), "cổng Vực Thuồng Luồng");
        Check(World3.Has(StateSet.Doors, WorldIds.DoorArenaC4), "Cổng Vực Thuồng Luồng mở");
        yield return WaitSeconds(2.7f);
    }

    // ---------------------------------------------------------------- P5
    private static Vector3 Around(float degrees, float radius, float y = 0f) =>
        Vuc + new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad) * radius, y, Mathf.Sin(degrees * Mathf.Deg2Rad) * radius);

    private IEnumerator C4EnterArena()
    {
        yield return GoPath(new Vector3(0, 0, 73.4f), new Vector3(0, 0, 77.8f));
        BossThuongLuong boss = Find<BossThuongLuong>();
        yield return WaitSeconds(0.1f);
        Check(boss.IsActive, "Vào đấu trường: Thuồng Luồng thức dậy");
        Check(FindByName("Gate_C4_Back").gameObject.activeInHierarchy, "Cổng sau lưng đóng");
    }

    private IEnumerator Slammed(BossThuongLuong boss, bool dodge)
    {
        yield return WaitUntil(() => { Vitals.RestoreFull(); return boss.State == BossThuongLuong.LuongState.SurfaceTelegraph && Vector3.Distance(Player.transform.position, boss.LaneOrigin) < 9.5f; }, 120f, "Thuồng Luồng trồi trong tầm 10 m");
        float t0 = Time.time, hp = Vitals.CurrentHealth;
        int slams = boss.SlamCount;
        if (!dodge) StartCoroutine(LateShot("22_telegraph", 0.75f, boss));
        if (!dodge) StartCoroutine(OutsideAfter(0.8f, "22b_tail_outside", boss.transform, 11f, 3f, () => boss.HeadPosition));
        if (!dodge) StartCoroutine(OutsideAfter(1.06f, "23a_tail_outside", boss.transform, 11f, 3f, () => boss.HeadPosition));
        while (boss.SlamCount == slams && Time.time - t0 < 3f)
        {
            // Né sau khi làn đã chốt (0,35 giây cuối), đi bộ ngang làn.
            if (dodge && Time.time - t0 > 0.67f)
            {
                Vector3 side = Vector3.Cross(Vector3.up, boss.LaneDirection), from = Player.transform.position - boss.LaneOrigin;
                if (Vector3.Dot(side, from) < 0) side = -side;
                Player.GetComponent<PlayerMotor>().AddExternalVelocity(side * 5f);
            }
            yield return null;
        }
        float warned = Time.time - t0;
        if (!dodge) StartCoroutine(Shot("23_slam"));
        yield return WaitSeconds(0.45f);
        float lost = hp - Vitals.CurrentHealth;
        if (dodge) Check(Mathf.Approximately(lost, 0f), $"Ca 6: rời làn sau khi chốt thì né được (−{lost:0})");
        else Check(Mathf.Approximately(lost, 22f) && warned > 0.95f, $"Ca 6: báo trước {warned:0.00} giây, đứng yên mất {lost:0} máu");
    }

    // Thủy pháo và vồ mồi: đứng yên trong tầm, đo máu mất và khung chạm.
    private IEnumerator WaterMoves(BossThuongLuong boss)
    {
        bool cannon = false, bite = false;
        float until = Time.time + 200f;
        while (!(cannon && bite) && Time.time < until && !Failed)
        {
            BossThuongLuong.LuongState s = boss.State;
            if (s == BossThuongLuong.LuongState.Surface && boss.TargetDistance > 5.5f)
            {
                // Lại gần điểm trồi để cú vồ nằm trong tầm.
                Vector3 p = boss.PointPosition(boss.Point) - Vuc; p.y = 0f;
                Vector3 me = Player.transform.position - Vuc;
                float now = Mathf.Atan2(me.z, me.x) * Mathf.Rad2Deg, turn = Mathf.DeltaAngle(now, Mathf.Atan2(p.z, p.x) * Mathf.Rad2Deg);
                yield return Go(Around(now + Mathf.Clamp(turn, -15f, 15f), 8.2f), 0.5f, 4f, 7f);
                continue;
            }
            if (s != BossThuongLuong.LuongState.Cannon && s != BossThuongLuong.LuongState.Bite || (s == BossThuongLuong.LuongState.Cannon ? cannon : bite)) { Vitals.RestoreFull(); yield return null; continue; }
            bool isBeam = s == BossThuongLuong.LuongState.Cannon;
            Vitals.RestoreFull();
            float hp = Vitals.CurrentHealth, t0 = Time.time, hitAt = -1f;
            StartCoroutine(OutsideAfter(isBeam ? 0.6f : 0.45f, isBeam ? "23b_cannon_charge" : "23d_bite_telegraph", boss.transform, 7f, 1.5f, () => boss.HeadPosition));
            StartCoroutine(OutsideAfter(isBeam ? 1.1f : 0.8f, isBeam ? "23c_cannon_beam" : "23e_bite_hit", boss.transform, 7f, 1.5f, () => boss.HeadPosition));
            while (boss.State == s)
            {
                if (hitAt < 0f && Vitals.CurrentHealth < hp) hitAt = Time.time - t0;
                yield return null;
            }
            if (hitAt < 0f) { Log($"{s}: An ở ngoài tầm, chờ lượt khác"); continue; }
            float lost = hp - Vitals.CurrentHealth, from = isBeam ? 25f / 30f : 21f / 30f, to = isBeam ? 42f / 30f : 1f;
            Check(Mathf.Approximately(lost, isBeam ? 20f : 24f), $"{s}: trúng −{lost:0} máu");
            Check(hitAt > from - 0.08f && hitAt < to + 0.12f, $"{s}: chạm ở {hitAt * 30f:0} khung (cửa sổ {from * 30f:0}–{to * 30f:0})");
            if (isBeam) cannon = true; else bite = true;
        }
        Check(cannon && bite, "Thuồng Luồng dùng đủ thủy pháo và vồ mồi");
        Log($"Bộ não Thuồng Luồng: {boss.Brain.Current}, ML {boss.Brain.MlDecisions}, FSM {boss.Brain.FallbackDecisions}, lần cuối {boss.Brain.LastDecisionMs:0.00} ms {boss.Brain.FallbackReason}");
    }

    private IEnumerator LateShot(string name, float delay, BossThuongLuong boss)
    {
        yield return new WaitForSeconds(delay - 0.35f);
        yield return Shot(name, boss.HeadPosition);
    }

    // Từ cạnh đền: rút nước, nhảy xuống đáy, đi vòng chân đảo tới đầu thuồng luồng.
    private IEnumerator Drain(BossThuongLuong boss, bool detailed, bool stay)
    {
        EnemyHealth health = boss.GetComponent<EnemyHealth>();
        WaterShrine shrine = ShrineOf("Shrine_Arena");
        // Phần này chỉ đo nhịp rút nước; bot không né trong lúc chờ nên được hồi máu.
        yield return WaitUntil(() => { Vitals.RestoreFull(); return shrine.Phase == WaterShrine.ShrinePhase.Idle; }, 25f, "Ngọc Triều hồi sức");
        yield return WaitUntil(() => { Vitals.RestoreFull(); return boss.State == BossThuongLuong.LuongState.Surface || boss.State == BossThuongLuong.LuongState.SurfaceTelegraph || !boss.IsActive; }, 20f, "Thuồng Luồng trồi trước khi rút nước");
        if (Failed) yield break;
        if (detailed) yield return CanTarget(Vuc + Vector3.up * 1.1f, shrine, "đền giữa vực");
        shrine.Interact(Player);
        yield return null;
        yield return WaitUntil(() => boss.State == BossThuongLuong.LuongState.Stranded, 1f, "Thuồng Luồng mắc cạn");
        float t0 = Time.time, before = health.Current;
        Check(!health.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player)), "Nước chưa cạn thì chưa đánh được");
        yield return WaitUntil(() => boss.IsVulnerable, 2f, "đầu lộ ra");
        if (Failed) yield break;
        Vector3 head = boss.HeadPosition - Vuc;
        float goal = Mathf.Atan2(head.z, head.x) * Mathf.Rad2Deg;
        float turn = Mathf.DeltaAngle(180f, goal);
        int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(turn) / 35f));
        for (int i = 1; i <= steps; i++) yield return Go(Around(180f + turn * i / steps, 2.15f, -3f), 0.3f, 4f, 6f);
        yield return Go(Around(goal, head.magnitude > 3f ? new Vector2(head.x, head.z).magnitude - 1.35f : 2.5f, -3f), 0.3f, 3f, 6f);
        if (Failed) yield break;
        Collider hurt = FindByName("HeadHurtbox").GetComponent<Collider>();
        Vector3 chest = Player.transform.position + Vector3.up;
        float gap = Vector3.Distance(hurt.ClosestPoint(chest), chest);
        Check(hurt.enabled && gap < 2.2f, $"Tới đầu sau {Time.time - t0:0.0} giây, cách {gap:0.0} m, trong tầm Dao đồng");
        if (detailed)
        {
            yield return Shot("24_stranded", boss.HeadPosition);
            Outside("24b_stranded_outside", boss.HeadPosition + new Vector3(3f, 5.5f, -5f), boss.HeadPosition);
            ThuongLuongFocusReceiver focus = boss.GetComponent<ThuongLuongFocusReceiver>();
            float until = Time.time + 1.1f;
            while (Time.time < until) { focus.ReceiveFocus(Time.deltaTime); yield return null; }
            Check(boss.IsWeakened, "Chiếu đèn 1 giây làm thuồng luồng yếu đi");
        }
        before = health.Current;
        if (detailed) yield return RealKnife(health, boss.HeadPosition, "Thuồng Luồng");
        for (int i = 0; i < 6; i++) health.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player));
        if (detailed) Check(Mathf.Approximately(before - health.Current, 80f), $"Trần sát thương mỗi lượt mắc cạn: {before - health.Current:0}");
        if (health.IsDead) yield break;
        float hp = Vitals.CurrentHealth;
        if (stay)
        {
            yield return WaitUntil(() => shrine.Phase == WaterShrine.ShrinePhase.Refilling, 10f, "nước đấu trường dâng");
            Log($"Nước cạn giữ {Time.time - t0:0.0} giây kể từ khi gọi");
            yield return WaitUntil(() => Vitals.CurrentHealth < hp, 4f, "nước đẩy An lên");
            yield return WaitSeconds(0.3f);
            Check(Mathf.Approximately(hp - Vitals.CurrentHealth, 10f) && OnDryGround(shrine.Target), $"Ca 6: ở lại đáy thì −{hp - Vitals.CurrentHealth:0} máu, về {Player.transform.position}");
            Check(!boss.IsVulnerable && !health.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player)), "Nước dâng thì trùm hết mắc cạn");
        }
        else
        {
            // Chạy lên bằng dốc nam rồi vòng về cầu hẹp phía tây.
            float from = Mathf.Atan2(Player.transform.position.z - 86f, Player.transform.position.x) * Mathf.Rad2Deg, back = Mathf.DeltaAngle(from, -90f);
            int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(back) / 35f));
            for (int i = 1; i <= n; i++) yield return Go(Around(from + back * i / n, 2.2f, -3f), 0.3f, 4f, 6f);
            yield return Go(new Vector3(0, 0, 78.4f), 0.3f, 5f, 6f);
            Check(Player.transform.position.y > -0.3f && Mathf.Approximately(hp, Vitals.CurrentHealth), $"Ca 6: chạy dốc nam lên kịp, không mất máu (y = {Player.transform.position.y:0.0})");
        }
        yield return ToIslet();
    }

    private IEnumerator ToIslet()
    {
        Vector3 p = Player.transform.position - Vuc;
        if (new Vector2(p.x, p.z).magnitude > 2.2f)
        {
            float from = Mathf.Atan2(p.z, p.x) * Mathf.Rad2Deg, turn = Mathf.DeltaAngle(from, 180f);
            if (Mathf.Abs(p.z) > 0.6f || p.x > 0f)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(turn) / 25f));
                for (int i = 0; i <= n; i++) { Vitals.RestoreFull(); yield return Go(Around(from + turn * i / n, 8.4f), 0.4f, 5f, 6f); }
            }
        }
        Vitals.RestoreFull();
        yield return Go(new Vector3(-1.3f, 0, 86f), 0.3f, 6f, 6f);
    }

    private IEnumerator C4Arena()
    {
        if (Failed) yield break;
        yield return C4EnterArena();
        BossThuongLuong boss = Find<BossThuongLuong>();
        EnemyHealth health = boss.GetComponent<EnemyHealth>();
        yield return Go(Around(250f, 8.4f));
        Check(!health.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player)), "Thuồng Luồng dưới nước không nhận sát thương");
        yield return Slammed(boss, false);
        yield return Slammed(boss, true);
        yield return Slammed(boss, true);
        yield return WaterMoves(boss);
        if (Failed) yield break;
        yield return ToIslet();
        yield return Drain(boss, true, true);
        if (Failed) yield break;
        float healFrom = health.Current;
        yield return WaitSeconds(6f);
        Vitals.RestoreFull();
        yield return WaitSeconds(3f);
        Check(health.Current > healFrom, $"Lặn lâu thì hồi máu ({healFrom:0} → {health.Current:0})");

        Vitals.Kill();
        yield return WaitSeconds(1f);
        yield return C4Reload();
        boss = Find<BossThuongLuong>();
        health = boss.GetComponent<EnemyHealth>();
        Check(!boss.IsActive && Mathf.Approximately(boss.Health, 240f) && Player.transform.position.z < 74f, "Ca 6: chết thì về mốc, trùm đầy máu");
        Check(ShrineOf("Shrine_Arena").Target.Level == 1 && !FindByName("Gate_C4_Back").gameObject.activeSelf, "Ca 6: nước đấu trường về Giữa, cổng mở lại");
        yield return C4EnterArena();
        yield return ToIslet();
        for (int i = 0; i < 6 && !health.IsDead && !Failed; i++)
        {
            yield return Drain(boss, false, i == 1);
            if (boss.Enraged && !health.IsDead) { int s = boss.SlamCount; yield return WaitUntil(() => boss.State == BossThuongLuong.LuongState.Submerged, 20f, "lặn"); Vitals.RestoreFull(); Log($"Máu {health.Current:0}, đã quất {s} lần"); }
        }
        Check(health.IsDead && World3.Has(StateSet.Bosses, WorldIds.BossThuongLuong), "Ca 6: hạ Thuồng Luồng");
        yield return WaitSeconds(1.4f);
        Check(!FindByName("Gate_C4_Back").gameObject.activeSelf, "Thắng thì cổng mở");
        yield return C4Reload();
        BossThuongLuong gone = FindAnyObjectByType<BossThuongLuong>(FindObjectsInactive.Include);
        Check(!gone.gameObject.activeSelf && World3.Has(StateSet.Bosses, WorldIds.BossThuongLuong), "Ca 6: tải lại, Thuồng Luồng không sống lại");
    }

    private IEnumerator C4Ending()
    {
        if (Failed) yield break;
        yield return LanternOn();
        yield return GoPath(new Vector3(0, 0, 73.4f), new Vector3(0, 0, 77.8f));
        for (float a = 265f; a >= 90f; a -= 25f) yield return Go(Around(a, 8.4f));
        yield return GoPath(new Vector3(0, 0, 96.6f), new Vector3(0, 0.6f, 98.7f));
        Check(Mathf.Abs(Player.transform.position.y - 0.6f) < 0.15f, $"Lên điện thờ (y = {Player.transform.position.y:0.00})");
        yield return ReadStele(5, new Vector3(-2.9f, 0.6f, 99.9f));
        yield return Go(new Vector3(0.3f, 0.6f, 99.2f));
        RelicAltar altar = FindByName("RelicAltar_C4").GetComponent<RelicAltar>();
        yield return Shot("25_altar_ready", new Vector3(1.2f, 1.6f, 101f));
        yield return Use(altar, new Vector3(1.7f, 1.4f, 100.2f), "bệ Vành Sóng");
        Check(altar.IsRestored, "Ca 7: phục dựng Vành Sóng");
        yield return WaitSeconds(0.5f);
        yield return Shot("26_card_thuytinh");
        yield return CloseStory("lời Thủy Tinh");
        QuizSequence god = FindByName("LinhThan_C4").GetComponent<QuizSequence>();
        yield return Go(new Vector3(-1f, 0.6f, 100.6f));
        yield return Use(god, new Vector3(-1f, 2f, 102.4f), "Thủy Tinh");
        QuizPanel quiz = Find<QuizPanel>();
        for (int i = 0; i < 3; i++)
        {
            yield return WaitUntil(() => quiz.IsOpen, 2f, "câu hỏi Thủy Tinh " + (i + 1));
            if (Failed) yield break;
            if (i == 0) yield return Shot("27_quiz");
            quiz.Choose(quiz.Current.correctIndex);
            yield return WaitSeconds(0.2f);
        }
        yield return WaitSeconds(0.5f);
        yield return Shot("28_card_hoagiai");
        yield return CloseStory("thẻ hòa giải");
        Check(World3.Has(StateSet.Puzzles, WorldIds.LinhThanDoneC4) && FindByName("VFX_Reconciliation").gameObject.activeInHierarchy, "Ca 7: trả lời xong, luồng lửa và nước hiện");
        yield return Go(new Vector3(-0.6f, 0.6f, 98.6f));
        yield return WaitSeconds(1.2f);
        yield return Shot("29_reconciled", new Vector3(0.6f, 2f, 101.5f));
        Check(SaveService.TryReadSaved(out SaveData saved) && saved.checkpointId == "c4_cp_arena" && saved.world.Get(StateSet.Puzzles).Contains(WorldIds.LinhThanDoneC4), "Bản lưu ghi đủ kết thúc chương 4");
        Check(World3.Has(StateSet.Abilities, WorldIds.AbilityWind) && World3.Has(StateSet.Abilities, WorldIds.AbilityEarth) && World3.Has(StateSet.Abilities, WorldIds.AbilityWater), "Ca 7: còn đủ ba năng lực");
        yield return GoPath(new Vector3(3.6f, 0.6f, 99f), new Vector3(3.8f, 0.6f, 102.2f));
        yield return Use(FindByName("ChapterExit_C4").GetComponent<ChapterExit>(), new Vector3(3.8f, 1.9f, 103.9f), "cổng xuống Trục Linh Mạch");
        yield return WaitSeconds(0.5f);
        yield return Shot("30_chapter_end");
        Check(Session.State == GameSession.SessionState.ChapterComplete && Find<StoryCardPanel>().IsOpen, "Ca 7: chưa có chương 5 nên hiện thẻ kết chương 4");
    }
}
#endif
