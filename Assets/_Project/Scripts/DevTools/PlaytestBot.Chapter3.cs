#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Kịch bản chương 3 (8 ca nghiệm thu trong spec C3). Chạy được khi cửa sổ Unity không có focus:
// An đi bằng PlayerMotor.AddExternalVelocity (va chạm, trọng lực thật), còn E gọi thẳng Interact
// sau khi kiểm bằng tia ngắm từ camera giống InteractionScanner. Không thay cho chơi tay bằng bàn phím.
public partial class PlaytestBot
{
    private const int ScanMask = 2313;
    private static readonly FieldInfo VerticalVelocity = typeof(PlayerMotor).GetField("verticalVelocity", BindingFlags.NonPublic | BindingFlags.Instance);
    private static WorldStateStore World3 => Find<WorldStateStore>();
    // Đặt thư mục để chụp ảnh tại các thời điểm chính; null thì không chụp.
    public static string ShotDir;
    // Chương đang chạy, để dùng chung bước đọc bia và bệ Vấn Đáp cho C3 và C4.
    private string chapterTag = "c3";
    private IEnumerator Shot(string name, Vector3? lookAt = null)
    {
        if (string.IsNullOrEmpty(ShotDir)) yield break;
        if (lookAt.HasValue) yield return Aim(lookAt.Value);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(ShotDir, name + ".png"));
        yield return null;
        yield return null;
    }

    // Cửa sổ không focus thì InteractionScanner không chọn đích; gán thay để soát HUD ô đất.
    [DefaultExecutionOrder(150)]
    private class FakeTarget : MonoBehaviour
    {
        public MonoBehaviour Tile;
        private static readonly FieldInfo Target = typeof(InteractionScanner).GetField("currentTarget", BindingFlags.NonPublic | BindingFlags.Instance);
        private void LateUpdate() { if (Tile != null) Target.SetValue(Find<InteractionScanner>(), Tile); }
    }

    private IEnumerator TileShot(string name, EarthTile tile, Vector3 lookAt)
    {
        if (string.IsNullOrEmpty(ShotDir)) yield break;
        FakeTarget fake = gameObject.AddComponent<FakeTarget>();
        fake.Tile = tile;
        yield return Shot(name, lookAt);
        Destroy(fake);
    }

    private static EarthTile TileOf(string name) => FindByName(name).GetComponent<EarthTile>();

    // checkpoint: mốc bắt đầu; extra: thêm tiến trình chương 3 có sẵn.
    public static void WriteChapter3Save(string checkpoint = "c3_cp_start", bool readyForArena = false) =>
        System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath, "save_v1.json"), JsonUtility.ToJson(Chapter3Data(checkpoint, readyForArena), true));

    public static SaveData Chapter3Data(string checkpoint = "c3_cp_start", bool readyForArena = false)
    {
        SaveData data = new SaveData { chapterId = "c3", checkpointId = checkpoint, sceneName = GameSession.ThirdChapterScene };
        void Add(StateSet set, params string[] ids) => data.world.sets.Add(new StringSetDto { set = set.ToString(), ids = new List<string>(ids) });
        Add(StateSet.Flags, WorldIds.FlagLantern);
        Add(StateSet.Seals, WorldIds.SealGarden);
        Add(StateSet.Doors, readyForArena ? new[] { WorldIds.DoorKimQuy, "c2_door_arena", WorldIds.DoorArenaC3 } : new[] { WorldIds.DoorKimQuy, "c2_door_arena" });
        Add(StateSet.Bosses, WorldIds.GuardianBoss, "c2_boss_chim_lac");
        var fragments = new List<string> { WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC, "c2_frag_1", "c2_frag_2", "c2_frag_3" };
        var puzzles = new List<string> { WorldStateStore.DrumPuzzleId, WorldStateStore.MirrorPuzzleId, WorldIds.RelicRestoredC1, "c2_pz_chuong_gio", "c2_relic_restored", "c2_linhthan_done" };
        var tools = new List<string> { "c2_tool_long_gio_lon" };
        var abilities = new List<string> { WorldIds.MovementKit, WorldIds.AbilityWind };
        if (readyForArena)
        {
            fragments.AddRange(new[] { "c3_frag_1", "c3_frag_2", "c3_frag_3" });
            puzzles.Add(WorldIds.PuzzleDangNui); tools.Add(WorldIds.ToolAnNuiLon); abilities.Add(WorldIds.AbilityEarth);
        }
        Add(StateSet.Fragments, fragments.ToArray());
        Add(StateSet.Puzzles, puzzles.ToArray());
        Add(StateSet.BossTools, tools.ToArray());
        Add(StateSet.Abilities, abilities.ToArray());
        data.inventory.Add(new InventorySlotDto { slot = 0, itemId = InventoryService.ThuocMau, quantity = 1 });
        return data;
    }

    private IEnumerator ContinueThenChapter3(bool arenaOnly)
    {
        WriteChapter3Save(arenaOnly ? "c3_cp_arena" : "c3_cp_start", arenaOnly);
        yield return WaitUntil(() => AppRoot.Instance != null && Session.State == GameSession.SessionState.MainMenu, 20f, "Main Menu");
        ClickButton("BTN_Continue");
        yield return WaitPlaying(25f);
        Check(SceneManager.GetActiveScene().name == GameSession.ThirdChapterScene, "Tiếp tục mở 04_ThanhDaSonTinh");
        yield return WaitSeconds(0.5f);
        if (!arenaOnly) yield return Rooms1To4();
        yield return ArenaAndEnding();
    }

    // Hồi quy: bản lưu của người chơi vẫn đọc được, C1 và C2 nạp sạch, cổng C2 sang C3, rồi đánh bằng input thật.
    private IEnumerator Chapter3Links()
    {
        int errors = 0;
        Application.LogCallback count = (m, t, k) => { if (k == LogType.Error || k == LogType.Exception || k == LogType.Assert) 
        {
            errors++;
            Log("Console: " + m);
        } };
        Application.logMessageReceived += count;
        yield return WaitUntil(() => AppRoot.Instance != null && Session.State == GameSession.SessionState.MainMenu, 20f, "Main Menu");
        foreach (string scene in new[] { GameSession.FirstChapterScene, GameSession.SecondChapterScene })
        {
            bool first = scene == GameSession.FirstChapterScene;
            WriteChapter3Save();
            SaveService.TryReadSaved(out SaveData data);
            data.sceneName = scene; data.chapterId = first ? "c1" : "c2"; data.checkpointId = first ? SaveService.KimQuyCheckpointId : "c2_cp_arena";
            System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath, "save_v1.json"), JsonUtility.ToJson(data, true));
            Session.Continue();
            yield return WaitSeconds(0.5f);
            yield return WaitPlaying(30f);
            yield return WaitSeconds(1.5f);
            Check(SceneManager.GetActiveScene().name == scene && !Vitals.IsDead, "Nạp được " + scene);
            if (first) { Session.ReturnToMainMenu(); yield return WaitUntil(() => Session.State == GameSession.SessionState.MainMenu, 15f, "về menu"); }
        }
        ChapterExit exit = FindByName("ChapterExit_C2").GetComponent<ChapterExit>();
        Check(exit.CanInteract(Player), "Cổng chương 2 dùng được");
        exit.Interact(Player);
        yield return WaitUntil(() => SceneManager.GetActiveScene().name == GameSession.ThirdChapterScene, 25f, "cổng C2 mở chương 3");
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        Check(SaveService.TryReadSaved(out SaveData moved) && moved.checkpointId == "c3_cp_start" && World3.Has(StateSet.Puzzles, "c2_linhthan_done"), "Sang chương 3, lưu tại c3_cp_start, giữ tiến trình");
        Application.logMessageReceived -= count;
        Check(errors == 0, $"Console có {errors} lỗi khi qua 3 chương");
        if (Failed) yield break;

        if (!Application.isFocused) { Log("BỎ QUA đánh bằng input: cửa sổ Unity không có focus"); yield break; }
        yield return WalkTo(new Vector3(0f, 0, -3.7f));
        yield return Interact(new Vector3(0, 1.6f, -2f), "Ấn Núi");
        yield return CloseStory("thẻ Ấn Núi");
        yield return WalkTo(new Vector3(3f, 0, 0.7f));
        yield return Interact(new Vector3(3f, 0.6f, 2.2f), "Nâng khối đất");
        yield return WaitSeconds(0.8f);
        Check(TileOf("Tile_P1_1").Level == 1, "Phím E thật nâng ô đất lên mức 1");
        Player.GetComponent<PlayerMotor>().Teleport(new Vector3(1.5f, -1.9f, 48.6f), Quaternion.identity);
        yield return WaitSeconds(0.5f);
        string Alive()
        {
            var parts = new List<string>();
            foreach (EnemyBrain b in FindObjectsByType<EnemyBrain>())
                if (!b.GetComponent<EnemyHealth>().IsDead) parts.Add($"{b.name} {b.GetComponent<EnemyHealth>().Current:0}");
            return parts.Count + " [" + string.Join(", ", parts) + "]";
        }
        Log("Địch P4 lúc đầu: " + Alive());
        foreach (string n in new[] { "HacAnh_C3_2", "HacAnh_C3_1", "HoVeDaNho_C3_1", "HoVeDaNho_C3_2" })
        {
            Transform t = FindByName(n);
            if (t == null) continue;
            yield return FightBrain(t.GetComponent<EnemyBrain>(), 60f);
            if (Failed) yield break;
            Vitals.RestoreFull();
            Log("Còn sống: " + Alive());
        }
        Check(Alive().StartsWith("0 "), "Cả 4 địch P4 bị hạ bằng chuột trái giả lập");
    }

    // ---------------------------------------------------------------- tiện ích
    private IEnumerator Go(Vector3 target, float tolerance = 0.25f, float timeout = 12f, float speed = 5f)
    {
        float end = Time.time + timeout;
        while (true)
        {
            Vector3 d = target - Player.transform.position;
            d.y = 0f;
            if (d.magnitude <= tolerance) yield break;
            if (Vitals.IsDead) { Fail($"An chết khi đi tới {target}"); yield break; }
            if (Time.time > end) { Fail($"Không đi tới được {target}, đang ở {Player.transform.position}"); yield break; }
            Player.GetComponent<PlayerMotor>().AddExternalVelocity(d.normalized * Mathf.Min(speed, d.magnitude / Mathf.Max(Time.deltaTime, 0.001f)));
            yield return null;
        }
    }

    private IEnumerator GoPath(params Vector3[] points) { foreach (Vector3 p in points) { yield return Go(p); if (Failed) yield break; } }

    // Nhảy đúng vận tốc nhảy thật (1,2 m) rồi đi tới đích.
    private IEnumerator JumpTo(Vector3 target)
    {
        PlayerMotor motor = Player.GetComponent<PlayerMotor>();
        yield return WaitUntil(() => motor.IsGrounded, 2f, "An chạm đất trước khi nhảy");
        VerticalVelocity.SetValue(motor, Mathf.Sqrt(2f * 20f * 1.2f));
        yield return Go(target, 0.3f, 3f, 4f);
        yield return WaitUntil(() => motor.IsGrounded, 2f, $"đáp xuống {target}");
        Check(Mathf.Abs(Player.transform.position.y - target.y) < 0.25f, $"Nhảy lên cao độ {target.y:0.0} (y = {Player.transform.position.y:0.00})");
    }

    // Tia giữa màn hình từ camera thật có chọn đúng vật không (cùng luật với InteractionScanner).
    // Như người chơi: xoay camera tới khi tâm ngắm nằm trên vật hai khung liền, không chờ camera hết rung.
    private IEnumerator CanTarget(Vector3 point, MonoBehaviour expected, string what, float timeout = 2f)
    {
        int held = 0;
        string hitName = "không trúng";
        float end = Clock + timeout;
        while (held < 2 && Clock < end)
        {
            Transform cam = Camera.main.transform;
            Vector3 v = point - cam.position;
            Cam.SetAngles(Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, Mathf.Atan2(-v.y, new Vector2(v.x, v.z).magnitude) * Mathf.Rad2Deg);
            yield return null;
            held = Targets(expected, out hitName) ? held + 1 : 0;
        }
        Check(held >= 2, $"Ngắm được {what} ({hitName})");
    }

    private static bool Targets(MonoBehaviour expected, out string hitName)
    {
        Transform cam = Camera.main.transform;
        hitName = "không trúng";
        if (!Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 32f, ScanMask, QueryTriggerInteraction.Ignore)) return false;
        var target = hit.collider.GetComponentInParent<IInteractable>();
        float reach = target is IInteractRange r ? r.MaxInteractDistance : 3f;
        float distance = Vector3.Distance(hit.point, Player.transform.position + Vector3.up * 1.2f);
        hitName = $"{(target is MonoBehaviour m ? m.name + "/" : "")}{hit.collider.name} cách {distance:0.0} m";
        return ReferenceEquals(target, expected) && distance <= reach + 0.3f && target.CanInteract(Player);
    }

    private IEnumerator Use(MonoBehaviour target, Vector3 aim, string what)
    {
        yield return CanTarget(aim, target, what);
        if (Failed) yield break;
        ((IInteractable)target).Interact(Player);
        yield return WaitSeconds(0.2f);
    }

    private IEnumerator Raise(string name, int level)
    {
        EarthTile tile = TileOf(name);
        for (int i = 0; i < 3 && tile.Level != level; i++)
        {
            if (!tile.CanInteract(Player)) { Fail($"{name} không cho tương tác"); yield break; }
            int before = tile.Level;
            tile.Interact(Player);
            if (tile.Level == before) { Fail($"{name} không đổi mức: {tile.Prompt}"); yield break; }
            yield return WaitUntil(() => !tile.IsMoving, 2f, name + " ngừng di chuyển");
        }
        Check(tile.Level == level, $"{name} ở mức {tile.Level}");
    }

    private IEnumerator CloseStory(string what)
    {
        StoryCardPanel panel = Find<StoryCardPanel>();
        yield return WaitUntil(() => panel.IsOpen, 3f, what);
        yield return WaitSeconds(0.3f);
        panel.CloseFromBack();
        yield return WaitSeconds(0.3f);
    }

    private IEnumerator Pedestal3(int index, Vector3 aim, bool wrongFirst = false, MonoBehaviour via = null)
    {
        QuizPedestal bed = FindByName("QuizPedestal_" + chapterTag.ToUpper() + "_P" + index).GetComponent<QuizPedestal>();
        yield return Use(via ? via : bed, aim, via ? via.name : "bệ Vấn Đáp P" + index);
        QuizPanel quiz = Find<QuizPanel>();
        yield return WaitUntil(() => quiz.IsOpen, 2f, "bảng câu hỏi P" + index);
        if (Failed) yield break;
        if (wrongFirst)
        {
            quiz.Choose((quiz.Current.correctIndex + 1) % 4);
            yield return WaitSeconds(0.1f);
            Check(quiz.IsOpen, "Trả lời sai: được thử lại");
            ((UnityEngine.UI.Button)typeof(QuizPanel).GetField("retryButton", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(quiz)).onClick.Invoke();
        }
        if (quiz.IsOpen) quiz.Choose(quiz.Current.correctIndex);
        yield return WaitSeconds(0.3f);
        Check(bed.IsOpened, $"Bệ P{index} đã trao thưởng");
    }

    private IEnumerator ReadStele(int index, Vector3 stand)
    {
        yield return Go(stand);
        string id = chapterTag + "_lore_p" + index;
        yield return WaitUntil(() => World3.Has(StateSet.Lore, id), 2f, "bia P" + index + " hiện chữ khi rọi đèn");
        Check(World3.Has(StateSet.Lore, id), "Đọc bia P" + index);
    }

    private IEnumerator LanternOn()
    {
        LanternController lantern = Player.GetComponent<LanternController>();
        if (!lantern.IsLanternOn)
        {
            const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
            typeof(LanternController).GetField("lanternOn", hidden).SetValue(lantern, true);
            typeof(LanternController).GetMethod("RefreshVisuals", hidden).Invoke(lantern, null);
        }
        yield return null;
        Check(lantern.HasLantern && lantern.IsLanternOn, "Đèn Sen đang bật");
    }

    // ---------------------------------------------------------------- P1 → P4
    private IEnumerator Rooms1To4()
    {
        WorldStateStore world = World3;
        yield return LanternOn();

        // Ca 2 trước khi có Ấn Núi
        yield return Go(new Vector3(3f, 0, 0.8f));
        TileOf("Tile_P1_1").Interact(Player);
        yield return null;
        Check(TileOf("Tile_P1_1").Level == 0, "Chưa có Ấn Núi: ô đất không nghe lệnh");

        yield return Go(new Vector3(0f, 0, -3.8f));
        yield return Use(FindByName("Pickup_AnNui").GetComponent<AbilityPickup>(), new Vector3(0, 1.6f, -2f), "Ấn Núi");
        yield return WaitSeconds(0.4f);
        yield return Shot("01_card_annui");
        yield return CloseStory("thẻ hướng dẫn Ấn Núi");
        Check(world.Has(StateSet.Abilities, WorldIds.AbilityEarth), "Nhận Ấn Núi");
        yield return ReadStele(1, new Vector3(-4.6f, 0, 2f));
        yield return Shot("02_stele_p1", new Vector3(-7f, 1.2f, 2f));

        yield return Go(new Vector3(3f, 0, 0.6f));
        EarthTile t1 = TileOf("Tile_P1_1"), t2 = TileOf("Tile_P1_2");
        yield return CanTarget(new Vector3(3f, 0.6f, 2.2f), t1, "ô đất P1_1");
        yield return Raise("Tile_P1_1", 1); yield return Raise("Tile_P1_1", 2); yield return Raise("Tile_P1_1", 0); yield return Raise("Tile_P1_1", 1);
        yield return JumpTo(new Vector3(3f, 1f, 3f));
        t1.Interact(Player); yield return null;
        Check(t1.Level == 1 && !t1.IsMoving, "Ca 2: không nâng được ô đang đứng");
        yield return CanTarget(new Vector3(3f, 0.6f, 4.6f), t2, "ô đất P1_2 khi đứng trên P1_1");
        yield return TileShot("03_tile_hud", t2, new Vector3(3f, 0.6f, 4.6f));
        yield return Raise("Tile_P1_2", 2);
        yield return JumpTo(new Vector3(3f, 2f, 5f));
        yield return Go(new Vector3(3.6f, 2, 6.9f));
        yield return Shot("04_pedestal_p1", new Vector3(5f, 3.1f, 7f));
        yield return Pedestal3(1, new Vector3(5f, 2.8f, 7f), true);
        Check(world.Has(StateSet.Fragments, "c3_frag_1") && !world.Has(StateSet.QuizFirstTry, "c3_qz_p1"), "Mảnh 1; sai lần đầu thì không có điểm Tri Thức");
        if (Failed) yield break;

        // Ca 1: rơi vực P2 thì chết, hồi sinh ở mốc
        yield return GoPath(new Vector3(3f, 2, 5f), new Vector3(0f, 0, 5f), new Vector3(0f, 0, 10f), new Vector3(2.5f, 0, 15f));
        int tileBefore = t2.Level;
        Player.GetComponent<PlayerMotor>().Teleport(new Vector3(3f, 0.1f, 16f), Quaternion.identity);
        float fallEnd = Time.time + 8f;
        while (!Vitals.IsDead && Time.time < fallEnd)
        {
            if (Player.transform.position.z < 19f) Player.GetComponent<PlayerMotor>().AddExternalVelocity(Vector3.forward * 5f);
            yield return null;
        }
        Check(Vitals.IsDead, $"Ca 1: rơi vực thì chết (y = {Player.transform.position.y:0.0}, ô P1_2 mức {tileBefore})");
        Session.Respawn();
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        world = World3;
        Check(Vector3.Distance(Player.transform.position, FindByName("CP_C3_Start").position) < 4f && !Vitals.IsDead, $"Ca 1: hồi sinh tại lửa trại P1 ({Player.transform.position})");
        Check(!world.Has(StateSet.Fragments, "c3_frag_1") && TileOf("Tile_P1_1").Level == 0, "Tiến trình chưa lưu được trả về mốc");
        if (Failed) yield break;

        // Làm lại P1 nhanh rồi lưu ở lửa trại
        yield return LanternOn();
        world.TryAdd(StateSet.Abilities, WorldIds.AbilityEarth);
        yield return Go(new Vector3(3f, 0, 0.6f));
        yield return Raise("Tile_P1_1", 1); yield return Raise("Tile_P1_2", 2);
        yield return JumpTo(new Vector3(3f, 1f, 3f)); yield return JumpTo(new Vector3(3f, 2f, 5f));
        yield return Go(new Vector3(3.6f, 2, 6.9f));
        yield return Pedestal3(1, new Vector3(5f, 2.8f, 7f));
        yield return GoPath(new Vector3(3f, 2, 5f), new Vector3(0f, 0, 5f), new Vector3(0f, 0, 10f));

        // Ca 3: cầu P2
        yield return Go(new Vector3(0f, 0, 15.6f));
        yield return CanTarget(new Vector3(0f, -0.1f, 17.5f), TileOf("Tile_P2_1"), "ô cầu P2_1 từ mép vực");
        yield return Raise("Tile_P2_1", 2);
        yield return Go(new Vector3(0f, 0, 18f));
        yield return CanTarget(new Vector3(0f, -0.1f, 19.6f), TileOf("Tile_P2_2"), "ô cầu P2_2 khi đứng trên P2_1");
        yield return Raise("Tile_P2_2", 2);
        yield return Go(new Vector3(0f, 0, 20f));
        yield return Raise("Tile_P2_3", 2);
        yield return Shot("05_bridge", new Vector3(0f, 0.6f, 26f));
        yield return Go(new Vector3(0f, 0, 24.5f));
        Check(Mathf.Abs(Player.transform.position.y) < 0.12f, $"Ca 3: đi qua cầu bằng phẳng (y = {Player.transform.position.y:0.00})");
        yield return ReadStele(2, new Vector3(-3.2f, 0, 25.6f));
        yield return Go(new Vector3(2.4f, 0, 25.6f));
        yield return Pedestal3(2, new Vector3(4.3f, 0.8f, 25.6f));

        // P3: ca 4 và 5
        yield return GoPath(new Vector3(0, 0, 27f), new Vector3(0, -2, 34f));
        Check(Mathf.Abs(Player.transform.position.y + 2f) < 0.15f, $"Xuống dốc P2–P3 (y = {Player.transform.position.y:0.00})");
        yield return ReadStele(3, new Vector3(4f, -2, 36f));
        yield return Go(new Vector3(-3.6f, -2, 35f));
        CheckpointAltar mid = FindByName("CP_C3_Mid").GetComponent<CheckpointAltar>();
        yield return Go(new Vector3(0, -2, 37.6f));
        yield return Raise("Tile_P3_S2", 1);
        yield return Go(new Vector3(-3.6f, -2, 35f));
        yield return Use(mid, new Vector3(-5.5f, -1.4f, 35f), "lửa trại P3");
        CraftingPanel craft = Find<CraftingPanel>();
        if (craft.IsOpen) craft.CloseFromBack();
        yield return WaitSeconds(0.3f);
        yield return Go(new Vector3(0, -2, 37.6f));
        yield return Raise("Tile_P3_S2", 2); yield return Raise("Tile_P3_S1", 1);
        Session.Respawn();   // cùng đường với F9
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        world = World3;
        Check(TileOf("Tile_P3_S2").Level == 1 && TileOf("Tile_P3_S1").Level == 0 && TileOf("Tile_P2_2").Level == 2, "Ca 5: tải lại trả ô đất về đúng mức lúc lưu");
        Vector3 mark = Player.transform.position;
        yield return Go(new Vector3(0, -2, 37f));
        Check(Vector3.Distance(mark, Player.transform.position) > 1.5f, "Ca 5: An đi được ngay sau khi tải, không kẹt");
        if (Failed) yield break;

        yield return LanternOn();
        yield return GoPath(new Vector3(0, -2, 38f), new Vector3(0, -2, 43f), new Vector3(-3.2f, -2, 43.4f));
        yield return WaitSeconds(0.5f);
        Check(FindByName("C3_Relief_Mountain_Glow").gameObject.activeInHierarchy, "Rọi đèn: phù điêu dáng núi sáng");
        yield return Shot("06_relief", new Vector3(-3.2f, 1f, 46f));
        yield return Raise("Tile_P3_S1", 2); yield return Raise("Tile_P3_S4", 2);
        Check(!world.Has(StateSet.Puzzles, WorldIds.PuzzleDangNui), "Ca 4: dáng núi chưa đúng thì không có gì xảy ra");
        yield return Raise("Tile_P3_S3", 1); yield return Raise("Tile_P3_S2", 0);
        yield return WaitSeconds(0.2f);
        Check(world.Has(StateSet.Puzzles, WorldIds.PuzzleDangNui), "Ca 4: dựng đúng 2-0-1-2 thì giải xong");
        Check(!TileOf("Tile_P3_S1").CanInteract(Player), "Ca 4: bốn ô đã khóa");
        yield return WaitSeconds(2.6f);
        yield return Shot("07_gate_p3", new Vector3(3.5f, -0.5f, 46.3f));
        Check(FindByName("Gate_P3").GetComponent<DoubleLeafGate>().IsFullyOpen, "Ca 4: cổng P3 mở");

        // P4: địch thật, ca 8
        yield return GoPath(new Vector3(3.5f, -2, 44.5f), new Vector3(3f, -2, 48.6f));
        yield return Pedestal3(3, new Vector3(4.2f, -1.2f, 48.3f));
        yield return GuardTest();
        yield return BoulderTest();
        if (Failed) yield break;

        yield return GoPath(new Vector3(-2.6f, -2, 64.6f), new Vector3(-3.4f, -2, 67f), new Vector3(2.2f, -2, 67.6f));
        yield return ReadStele(4, new Vector3(2.4f, -2, 67.6f));
        // Bấm E ngay tại Ấn Núi Lớn trên trụ; bệ P4 vẫn phải ngắm được.
        yield return Go(new Vector3(-1.2f, -2, 69.6f));
        yield return CanTarget(new Vector3(-1.2f, -1.2f, 71.2f), FindByName("QuizPedestal_C3_P4").GetComponent<QuizPedestal>(), "bệ Vấn Đáp P4");
        yield return Pedestal3(4, new Vector3(1.2f, -0.4f, 69.6f), false, FindByName("Pickup_AnNuiLon").GetComponent<InteractionProxy>());
        Check(world.Has(StateSet.BossTools, WorldIds.ToolAnNuiLon), "Nhận Ấn Núi Lớn");
        yield return Go(new Vector3(-3.5f, -2, 69.4f));
        yield return Shot("11_arena_door", new Vector3(-3.5f, -0.6f, 72.3f));
        yield return Go(new Vector3(-3.5f, -2, 70.6f));
        yield return Use(FindByName("Door_C3_Arena").GetComponent<RequirementDoor>(), new Vector3(-3.2f, -0.6f, 72.3f), "cổng Điện Sơn Tinh");
        Check(world.Has(StateSet.Doors, WorldIds.DoorArenaC3), "Cổng Điện Sơn Tinh mở");
        yield return WaitSeconds(2.6f);
    }

    private IEnumerator GuardTest()
    {
        EnemyBrain guard = FindByName("HoVeDaNho_C3_2").GetComponent<EnemyBrain>();
        Check(guard.GetComponent<NavMeshAgent>().isOnNavMesh && FindByName("HacAnh_C3_1").GetComponent<NavMeshAgent>().isOnNavMesh, "Địch P4 đứng trên NavMesh");
        // Hai hộ vệ đứng gần nhau, cùng nện thì An mất 40 máu. Tạm gỡ con kia để chỉ đo một đòn.
        GameObject other = FindByName("HoVeDaNho_C3_1").gameObject;
        other.SetActive(false);
        float hp = Vitals.CurrentHealth;
        bool warned = false, slammed = false;
        Transform light = FindDeepChild(guard.transform, "Telegraph_Light");
        float end = Time.time + 25f;
        while (Time.time < end && !slammed && !Vitals.IsDead)
        {
            // Giữ An cạnh hộ vệ; gỡ Hắc Ảnh để chỉ đo đòn nện.
            foreach (string n in new[] { "HacAnh_C3_1", "HacAnh_C3_2" })
            {
                Transform g = FindByName(n);
                if (g != null && g.gameObject.activeSelf) g.gameObject.SetActive(false);
            }
            if (guard.State == EnemyState.Attack && light.gameObject.activeSelf)
            {
                if (!warned) { yield return Shot("08_guard", guard.transform.position + Vector3.up * 0.8f); }
                warned = true;
            }
            else if (guard.State != EnemyState.Attack)
            {
                Vector3 d = guard.transform.position - Player.transform.position; d.y = 0;
                if (d.magnitude > 1.7f) Player.GetComponent<PlayerMotor>().AddExternalVelocity(d.normalized * 3f);
            }
            if (Vitals.CurrentHealth < hp - 1f) slammed = true;
            yield return null;
        }
        Check(warned && slammed && Mathf.Approximately(hp - Vitals.CurrentHealth, 20f), $"Hộ Vệ Đá Nhỏ báo trước rồi nện −{hp - Vitals.CurrentHealth:0} máu");
        other.SetActive(true);
        foreach (string n in new[] { "HoVeDaNho_C3_1", "HoVeDaNho_C3_2" })
        {
            EnemyHealth h = FindByName(n).GetComponent<EnemyHealth>();
            for (int i = 0; i < 4; i++) h.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player));
            Check(h.IsDead, n + " chết sau 4 nhát 20");
        }
    }

    private static Transform FindDeepChild(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
        return null;
    }

    private IEnumerator BoulderTest()
    {
        RollingBoulderTrap trap = Find<RollingBoulderTrap>();
        Check(trap.DropCount == 0, "Ngoài vùng bẫy: chưa thả đá");
        yield return Go(new Vector3(0, -2, 56f));
        yield return Go(new Vector3(0, -2, 60f));   // khe giữa L1 và L2
        float hp = Vitals.CurrentHealth;
        yield return WaitUntil(() => trap.IsWarning, 6f, "máng đá báo trước");
        float t0 = Time.time;
        StartCoroutine(Shot("09_boulder_warning", new Vector3(0, -0.6f, 66f)));
        yield return WaitUntil(() => trap.DropCount > 0, 3f, "thả đá");
        Check(Time.time - t0 > 0.85f, $"Ca 8: báo trước {Time.time - t0:0.00} giây");
        yield return WaitSeconds(0.25f);
        StartCoroutine(Shot("10_boulder_roll"));
        yield return WaitUntil(() => Vitals.CurrentHealth < hp, 3f, "đá trúng An");
        float z = Player.transform.position.z;
        yield return WaitSeconds(0.45f);
        Check(Mathf.Approximately(hp - Vitals.CurrentHealth, 20f) && Player.transform.position.z < z - 1f,
            $"Ca 8: trúng đá −{hp - Vitals.CurrentHealth:0} máu, lùi {z - Player.transform.position.z:0.0} m");

        // Nâng ô làn chắn đá. Đứng ở mép bắc L1: quá z = 59,8 thì tia ngắm từ sau lưng trúng L1 trước.
        yield return Go(new Vector3(0, -2, 59.6f), 0.1f);
        EarthTile l2 = TileOf("Tile_P4_L2");
        yield return CanTarget(new Vector3(0, -1.2f, 60.8f), l2, "ô làn L2 từ khe trống");
        yield return Raise("Tile_P4_L2", 2);
        hp = Vitals.CurrentHealth;
        int drops = trap.DropCount;
        yield return WaitUntil(() => trap.DropCount > drops, 9f, "viên đá kế tiếp");
        yield return WaitSeconds(1.6f);
        bool rolling = false;
        foreach (RollingBoulder b in FindObjectsByType<RollingBoulder>()) rolling |= b.IsRolling;
        Check(!rolling && Mathf.Approximately(hp, Vitals.CurrentHealth), "Ca 8: ô mức 2 làm đá vỡ, An không mất máu");

        // Hốc tránh và địch trúng đá
        yield return Raise("Tile_P4_L2", 0);
        drops = trap.DropCount;
        yield return WaitUntil(() => trap.DropCount > drops, 9f, "đá lăn qua trước khi chạy");
        yield return WaitSeconds(1.5f);
        yield return GoPath(new Vector3(0, -2, 61.5f), new Vector3(-2.5f, -2, 61.5f));
        Transform bait = FindByName("HacAnh_C3_1");
        bait.gameObject.SetActive(true);
        bait.GetComponent<EnemyBrain>().enabled = false;
        bait.GetComponent<NavMeshAgent>().Warp(new Vector3(0, -2, 61.5f));
        EnemyHealth ghost = bait.GetComponent<EnemyHealth>();
        hp = Vitals.CurrentHealth;
        drops = trap.DropCount;
        yield return WaitUntil(() => trap.DropCount > drops, 9f, "đá khi An nấp");
        yield return WaitSeconds(1.8f);
        Check(Mathf.Approximately(ghost.Current, 20f), $"Ca 8: Hắc Ảnh trúng đá còn {ghost.Current:0}/60 máu");
        Check(Mathf.Approximately(hp, Vitals.CurrentHealth), "Ca 8: nấp hốc tránh an toàn");
        bait.gameObject.SetActive(false);

        yield return GoPath(new Vector3(-0.3f, -2, 62f), new Vector3(-0.4f, -2, 64.4f), new Vector3(-4f, -2, 64.6f));
        yield return WaitSeconds(0.3f);
        drops = trap.DropCount;
        yield return WaitSeconds(6f);
        Check(!trap.PlayerInZone && trap.DropCount <= drops + 1, "Ca 8: ra khỏi vùng thì không thả đá mới");
    }

    // ---------------------------------------------------------------- P5
    private IEnumerator EnterArena()
    {
        yield return GoPath(new Vector3(-3.5f, -2, 71f), new Vector3(-3.5f, -4, 77.4f), new Vector3(-2.5f, -4, 80f));
        BossRetDa boss = Find<BossRetDa>();
        Check(boss.IsActive, "Vào đấu trường: Rết Đá thức dậy");
        Check(FindByName("Gate_C3_Back").gameObject.activeInHierarchy, "Cổng sau lưng đóng");
    }

    private IEnumerator ArenaAndEnding()
    {
        if (Failed) yield break;
        yield return EnterArena();
        BossRetDa boss = Find<BossRetDa>();
        EnemyHealth health = boss.GetComponent<EnemyHealth>();

        // Cú lao: không chắn, đứng trong làn
        yield return WaitUntil(() => boss.State == BossRetDa.RetState.Rumble, 8f, "đất rung");
        float t0 = Time.time;
        int hole = boss.ActiveHole;
        StartCoroutine(Shot("12_boss_rumble", FindByName("HolePoint_" + new[] { "W1", "W2", "E3", "E4" }[hole]).position + Vector3.up));
        float laneZ = hole % 2 == 0 ? 81.5f : 88.5f;
        yield return Go(new Vector3(-2.2f, -4, laneZ), 0.3f, 3f, 7f);
        yield return WaitUntil(() => boss.State == BossRetDa.RetState.ChargeTelegraph, 3f, "báo trước cú lao");
        Check(Time.time - t0 > 1f, $"Ca 6: rung báo trước {Time.time - t0:0.0} giây");
        float hp = Vitals.CurrentHealth;
        StartCoroutine(Shot("13_boss_telegraph", FindByName("HolePoint_" + new[] { "W1", "W2", "E3", "E4" }[hole]).position + Vector3.up * 0.6f));
        yield return WaitUntil(() => boss.State == BossRetDa.RetState.Charge, 3f, "lao");
        yield return WaitSeconds(0.3f);
        StartCoroutine(Shot("14_boss_charge"));
        yield return WaitUntil(() => boss.State == BossRetDa.RetState.Emerging, 6f, "lao xong và bò lên sân");
        Check(Mathf.Approximately(hp - Vitals.CurrentHealth, 25f), $"Ca 6: cú lao trúng −{hp - Vitals.CurrentHealth:0} máu");
        Check(!health.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player)), "Rết không kẹt thì không nhận sát thương");
        yield return FieldMoves(boss);
        if (Failed) yield break;
        yield return Go(new Vector3(0, -4, 85f));

        // Bịt hang
        yield return Trap(boss, true);
        if (Failed) yield break;

        // Chết và vào lại
        Vitals.Kill();
        yield return WaitSeconds(1f);
        Session.Respawn();
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        boss = Find<BossRetDa>();
        Check(!boss.IsActive && Mathf.Approximately(boss.Health, 220f) && Player.transform.position.z < 73f, "Ca 6: chết thì về mốc, trùm đầy máu");
        bool low = true;
        foreach (string n in new[] { "W1", "W2", "E3", "E4" }) low &= TileOf("ArenaTile_" + n).Level == 0;
        Check(low && !FindByName("Gate_C3_Back").gameObject.activeSelf, "Ca 6: ô đấu trường về 0, cổng mở lại");
        yield return EnterArena();
        yield return Go(new Vector3(0, -4, 85f));
        health = boss.GetComponent<EnemyHealth>();
        for (int i = 0; i < 8 && !health.IsDead && !Failed; i++) yield return Trap(boss, false);
        Check(health.IsDead && World3.Has(StateSet.Bosses, WorldIds.BossRetDa), "Ca 6: hạ Rết Đá");
        yield return WaitSeconds(1.4f);
        Check(!FindByName("Gate_C3_Back").gameObject.activeSelf, "Thắng thì cổng mở");

        Session.Respawn();
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        Check(!Find<BossRetDa>().gameObject.activeSelf && World3.Has(StateSet.Bosses, WorldIds.BossRetDa), "Ca 6: tải lại, Rết Đá không sống lại");

        // Bẫy tắt sau khi thắng
        RollingBoulderTrap trap = Find<RollingBoulderTrap>();
        Player.GetComponent<PlayerMotor>().Teleport(new Vector3(0, -1.9f, 60f), Quaternion.identity);
        yield return WaitSeconds(4f);
        Check(trap.DropCount == 0 && !trap.IsWarning, "Ca 8: thắng Rết Đá thì bẫy đá tắt");
        Player.GetComponent<PlayerMotor>().Teleport(new Vector3(-3.5f, -1.9f, 70.6f), Quaternion.identity);

        // Ca 7
        yield return LanternOn();
        yield return GoPath(new Vector3(-3.5f, -4, 77.4f), new Vector3(0, -4, 86.5f), new Vector3(0, -2.8f, 89.3f));
        Check(Mathf.Abs(Player.transform.position.y + 2.8f) < 0.2f, $"Lên bậc điện thờ (y = {Player.transform.position.y:0.00})");
        yield return Go(new Vector3(-3.2f, -2.8f, 89.8f));
        yield return ReadStele(5, new Vector3(-3.4f, -2.8f, 89.8f));
        RelicAltar altar = FindByName("RelicAltar_C3").GetComponent<RelicAltar>();
        yield return Go(new Vector3(0.9f, -2.8f, 89.3f));
        yield return Shot("15b_altar_ready", FindByName("InteractArea").position + Vector3.up * 0.4f);
        yield return Use(altar, FindByName("InteractArea").position + Vector3.up * 0.6f, "bệ Vành Núi");
        Check(altar.IsRestored, "Ca 7: phục dựng Vành Núi");
        yield return WaitSeconds(0.5f);
        yield return Shot("16_card_sontinh");
        yield return CloseStory("lời Sơn Tinh");
        yield return Go(new Vector3(0.2f, -2.8f, 89f));
        yield return Shot("17_shrine", new Vector3(0.6f, -1.4f, 93f));
        QuizSequence god = FindByName("LinhThan_C3").GetComponent<QuizSequence>();
        yield return Go(new Vector3(-1.4f, -2.8f, 90.4f));
        yield return Use(god, new Vector3(-1.4f, -1.4f, 92f), "Sơn Tinh");
        QuizPanel quiz = Find<QuizPanel>();
        for (int i = 0; i < 3; i++)
        {
            yield return WaitUntil(() => quiz.IsOpen, 2f, "câu hỏi Sơn Tinh " + (i + 1));
            if (Failed) yield break;
            quiz.Choose(quiz.Current.correctIndex);
            yield return WaitSeconds(0.2f);
        }
        yield return WaitSeconds(0.5f);
        yield return Shot("18_card_awaken");
        yield return CloseStory("thẻ Sơn Tinh thức tỉnh");
        Check(World3.Has(StateSet.Puzzles, WorldIds.LinhThanDoneC3), "Ca 7: trả lời xong Sơn Tinh");
        Check(SaveService.TryReadSaved(out SaveData saved) && saved.checkpointId == "c3_cp_arena" && saved.world.Get(StateSet.Puzzles).Contains(WorldIds.LinhThanDoneC3), "Bản lưu ghi đủ kết thúc chương 3");
        yield return Go(new Vector3(2.7f, -2.8f, 92.6f));
        yield return Use(FindByName("ChapterExit_C3").GetComponent<ChapterExit>(), new Vector3(2.7f, -1.3f, 94.7f), "cổng xuống sông ngầm");
        yield return WaitSeconds(0.5f);
        yield return WaitUntil(() => SceneManager.GetActiveScene().name == GameSession.FourthChapterScene, 25f, "Ca 7: cổng mở chương 4");
        yield return WaitPlaying(25f);
        Check(SaveService.TryReadSaved(out SaveData next) && next.checkpointId == "c4_cp_start", "Ca 7: sang chương 4 tại c4_cp_start");
    }

    // Trên sân: đứng yên gần trùm, đo lượng máu mất của từng đòn và chụp lại. Trùm tự chọn đòn nên chờ tới khi đủ hai loại.
    private IEnumerator FieldMoves(BossRetDa boss)
    {
        bool slam = false, sweep = false;
        float until = Time.time + 150f;
        while (!(slam && sweep) && Time.time < until && !Failed)
        {
            BossRetDa.RetState s = boss.State;
            if (s != BossRetDa.RetState.Slam && s != BossRetDa.RetState.Sweep || (s == BossRetDa.RetState.Slam ? slam : sweep)) { Vitals.RestoreFull(); yield return null; continue; }
            bool isSlam = s == BossRetDa.RetState.Slam;
            Vitals.RestoreFull();
            float hp = Vitals.CurrentHealth, t0 = Time.time, hitAt = -1f;
            StartCoroutine(OutsideAfter(isSlam ? 0.55f : 0.4f, isSlam ? "14b_slam_telegraph" : "14d_sweep_telegraph", boss.transform, 6.5f, 1.8f, () => boss.HeadPosition));
            StartCoroutine(OutsideAfter(isSlam ? 1.02f : 0.78f, isSlam ? "14c_slam_hit" : "14e_sweep_hit", boss.transform, 6.5f, 1.8f, () => boss.HeadPosition));
            while (boss.State == s)
            {
                if (hitAt < 0f && Vitals.CurrentHealth < hp) hitAt = Time.time - t0;
                yield return null;
            }
            if (hitAt < 0f) { Log($"{s}: An ở ngoài tầm, chờ lượt khác"); continue; }
            float lost = hp - Vitals.CurrentHealth, from = isSlam ? 29f / 30f : 19f / 30f, to = isSlam ? 37f / 30f : 29f / 30f;
            Check(Mathf.Approximately(lost, isSlam ? 20f : 18f), $"{s}: trúng −{lost:0} máu");
            Check(hitAt > from - 0.08f && hitAt < to + 0.12f, $"{s}: chạm ở {hitAt * 30f:0} khung (cửa sổ {from * 30f:0}–{to * 30f:0})");
            if (isSlam) slam = true; else sweep = true;
        }
        Check(slam && sweep, "Rết Đá dùng đủ hai đòn trên sân");
        Log($"Bộ não Rết Đá: {boss.Brain.Current}, ML {boss.Brain.MlDecisions}, FSM {boss.Brain.FallbackDecisions}, lần cuối {boss.Brain.LastDecisionMs:0.00} ms {boss.Brain.FallbackReason}");
    }

    // Chờ hang rung, bịt hang từ xa, đo lượt kẹt. detailed: kiểm đèn, trần sát thương, thời gian kẹt.
    private IEnumerator Trap(BossRetDa boss, bool detailed)
    {
        EnemyHealth health = boss.GetComponent<EnemyHealth>();
        // Đang rung dở thì bỏ, chờ lượt rung kế tiếp để có đủ thời gian báo trước.
        yield return WaitUntil(() => { Vitals.RestoreFull(); return boss.State != BossRetDa.RetState.Rumble; }, 5f, "hết lượt rung dở");
        yield return WaitUntil(() => { Vitals.RestoreFull(); return boss.State == BossRetDa.RetState.Rumble; }, 60f, "đất rung lượt mới");
        if (Failed) yield break;
        string[] names = { "ArenaTile_W1", "ArenaTile_W2", "ArenaTile_E3", "ArenaTile_E4" };
        EarthTile tile = TileOf(names[boss.ActiveHole]);
        float rumbleAt = Time.time;
        if (detailed) yield return CanTarget(tile.transform.position + Vector3.up, tile, tile.name + " từ giữa sân");
        if (Failed) yield break;
        if (tile.Level == 0) tile.Interact(Player);
        if (detailed) Log($"Nâng {tile.name} sau {Time.time - rumbleAt:0.00} giây kể từ lúc đất rung");
        yield return WaitUntil(() => boss.State == BossRetDa.RetState.Stuck, 3f, $"rết kẹt ở {tile.name}");
        if (Failed) yield break;
        float t0 = Time.time, before = health.Current;
        yield return WaitSeconds(1f);
        Vector3 head = boss.HeadPosition; head.y = -4f;
        Vector3 side = head + (Player.transform.position - head).normalized * 1.5f;
        yield return Go(new Vector3(side.x, -4, side.z), 0.35f, 2.5f, 7f);
        if (detailed)
        {
            Collider hurt = FindByName("HeadHurtbox").GetComponent<Collider>();
            float gap = Vector3.Distance(hurt.ClosestPoint(Player.transform.position + Vector3.up), Player.transform.position + Vector3.up);
            Check(hurt.enabled && gap < 1.5f, $"Đầu rết lộ ra, cách An {gap:0.0} m, trong tầm Dao đồng");
            RetDaFocusReceiver focus = boss.GetComponent<RetDaFocusReceiver>();
            StartCoroutine(Shot("15_boss_stuck", boss.HeadPosition));
            Check(focus.CanReceiveFocus, "Đầu rết nhận được chiếu đèn");
            float until = Time.time + 1.1f;
            while (Time.time < until) { focus.ReceiveFocus(Time.deltaTime); yield return null; }
            Check(boss.IsWeakened, "Chiếu đèn 1 giây làm rết yếu đi");
        }
        if (detailed) yield return RealKnife(health, boss.HeadPosition, "Rết Đá");
        for (int i = 0; i < 6; i++) health.TryTakeDamage(new DamageInfo(Player, 20, DamageTeam.Player));
        if (detailed) Check(Mathf.Approximately(before - health.Current, 70f), $"Trần sát thương mỗi lượt kẹt: {before - health.Current:0}");
        if (health.IsDead) yield break;
        yield return WaitUntil(() => boss.State != BossRetDa.RetState.Stuck, 6f, "rết lặn lại");
        if (detailed) Check(Time.time - t0 > 3.8f && Time.time - t0 < 4.8f, $"Ca 6: rết kẹt {Time.time - t0:0.0} giây");
        yield return Go(new Vector3(0, -4, 85f), 0.5f, 6f);
    }
}
#endif
