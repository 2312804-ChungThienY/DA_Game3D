#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Đi hết tuyến C1/C2 trên bản đồ theo hồ sơ 3D: kịch bản "c1r"/"c2r", chạy khi Play thẳng scene 02/03.
// Đi theo NavMesh bằng phím giả lập (không dịch chuyển). Quái thường tắt; trùm đánh thật. Ghi đè save: sao lưu trước khi chạy.
public partial class PlaytestBot
{
    private static Vector3 arenaMin = new Vector3(-7.5f, 0f, 92f), arenaMax = new Vector3(7.5f, 0f, 106.5f);

    private IEnumerator WalkNav(Vector3 target, float tolerance = 0.5f)
    {
        Vector3 from = Player.transform.position;
        if (!NavMesh.SamplePosition(from, out NavMeshHit a, 2.5f, NavMesh.AllAreas) || !NavMesh.SamplePosition(target, out NavMeshHit b, 2.5f, NavMesh.AllAreas)) { Fail($"Không có NavMesh gần {from} → {target}"); yield break; }
        NavMeshPath path = new NavMeshPath();
        NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path);
        if (path.status != NavMeshPathStatus.PathComplete) { Fail($"NavMesh đứt: {from} → {target}"); yield break; }
        for (int i = 1; i < path.corners.Length; i++)
        {
            yield return WalkTo(path.corners[i], i == path.corners.Length - 1 ? tolerance : 0.35f, 40f, Vector3.Distance(path.corners[i], Player.transform.position) > 8f);
            if (Failed) yield break;
        }
    }

    private static void QuietEnemies()
    {
        foreach (EnemyHealth h in FindObjectsByType<EnemyHealth>())
            if (h.GetComponent<StoneGuardian>() == null && h.GetComponent<BossChimLac>() == null) h.gameObject.SetActive(false);
    }

    private IEnumerator CloseCard()
    {
        yield return WaitSeconds(0.4f);
        for (int i = 0; i < 4 && Session.State != GameSession.SessionState.Playing; i++) { yield return Tap(Key.Escape); yield return WaitSeconds(0.35f); }
    }

    private static Vector3 Center(string n) { Transform t = FindByName(n); Collider c = t.GetComponentInChildren<Collider>(); return c != null ? c.bounds.center : t.position; }

    private IEnumerator Use(string name, Vector3 stand, string what)
    {
        yield return WalkNav(stand, 0.4f);
        if (Failed) yield break;
        yield return Interact(Center(name), "");
        if (!Failed) Log($"E: {what}");
    }

    private IEnumerator Route1()
    {
        yield return WaitPlaying();
        QuietEnemies();
        WorldStateStore world = Find<WorldStateStore>();
        yield return Use("PF_LanternPickup", new Vector3(0f, 0f, 0.4f), "Lồng Đèn"); yield return CloseCard();
        Check(Player.GetComponent<LanternController>().HasLantern, "Nhận Lồng Đèn Sen");
        yield return WalkNav(new Vector3(0f, 0f, 14.5f));
        SealTarget seal = Find<SealTarget>();
        yield return Aim(new Vector3(0f, 1.5f, 19.5f)); SetMouse(MouseButton.Right, true);
        yield return WaitUntil(() => seal.IsSolved, 5f, "Focus xóa phong ấn"); SetMouse(MouseButton.Right, false);
        Check(seal.IsSolved, "Khu 1: Focus xóa phong ấn"); yield return WaitSeconds(1.5f);
        yield return Use("Pickup_DrumA", new Vector3(18f, 0f, 66f), "mảnh A"); yield return CloseCard();
        Check(world.HasRelic(WorldStateStore.DrumA), "Khu 2: nhận mảnh A"); yield return null; CheckGlow("Pickup_DrumA");
        yield return WalkNav(new Vector3(-14f, 0f, 138f)); Check(true, "Đi bộ Khu 2 → Khu 3");
        foreach (string d in new[] { "A", "C", "B" })
        {
            float x = d == "A" ? -17f : d == "B" ? -14f : -11f;
            yield return Use("Drum_" + d, new Vector3(x, 0f, 142.2f), "trống " + d);
            yield return WaitSeconds(0.4f);
        }
        yield return WaitUntil(() => world.HasSolvedPuzzle(WorldStateStore.DrumPuzzleId), 4f, "giải trống A-C-B"); Check(world.HasSolvedPuzzle(WorldStateStore.DrumPuzzleId), "Khu 3: giải trống, cửa mở"); yield return WaitSeconds(2f); yield return CloseCard();
        yield return Use("Pickup_DrumB", new Vector3(-14f, 0f, 149.4f), "mảnh B"); yield return CloseCard();
        Check(world.HasRelic(WorldStateStore.DrumB), "Khu 3: nhận mảnh B");
        yield return WalkNav(new Vector3(25f, 0f, 212.6f)); Check(true, "Đi bộ Khu 3 → Khu 4");
        for (int i = 0; i < 8 && !world.HasSolvedPuzzle(WorldStateStore.MirrorPuzzleId); i++)
        {
            yield return Use("Mirror_01", new Vector3(25f, 0f, 213f), "gương 1");
            for (int k = 0; k < 4 && !world.HasSolvedPuzzle(WorldStateStore.MirrorPuzzleId); k++) { yield return Use("Mirror_02", new Vector3(30f, 0f, 213f), "gương 2"); yield return WaitSeconds(1.3f); }
            if (Failed) yield break;
        }
        Check(world.HasSolvedPuzzle(WorldStateStore.MirrorPuzzleId), "Khu 4: xoay gương giải câu đố"); yield return WaitSeconds(2f); yield return CloseCard();
        yield return Use("Pickup_DrumC", new Vector3(25f, 0f, 222.3f), "mảnh C"); yield return CloseCard();
        Check(world.RelicCount == 3, "Đủ 3 mảnh");
        yield return Use("CP_TruocDan", new Vector3(6.2f, 0f, 264f), "bếp lửa trước đàn"); yield return CloseCard();
        yield return Route1Arena();
    }

    // Chỉ Khu 5 (kịch bản "c1r5"): đặt An trước cổng với đủ 3 mảnh.
    private IEnumerator Route1Tail()
    {
        yield return WaitPlaying(); QuietEnemies(); WorldStateStore world = Find<WorldStateStore>();
        yield return Use("PF_LanternPickup", new Vector3(0f, 0f, 0.4f), "Lồng Đèn"); yield return CloseCard();
        foreach (string id in new[] { WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC }) world.TryAdd(StateSet.Fragments, id);
        world.TryAdd(StateSet.Seals, WorldIds.SealGarden); world.TrySolvePuzzle(WorldStateStore.DrumPuzzleId); world.TrySolvePuzzle(WorldStateStore.MirrorPuzzleId);
        PlaceAt(new Vector3(0f, 0.1f, 264f)); yield return WaitSeconds(0.5f); yield return Route1Arena();
    }

    private static void PlaceAt(Vector3 p) { CharacterController cc = Player.GetComponent<CharacterController>(); cc.enabled = false; Player.transform.position = p; cc.enabled = true; }

    private IEnumerator Route1Arena()
    {
        WorldStateStore world = Find<WorldStateStore>();
        yield return WalkNav(new Vector3(0f, 0f, 268f));
        yield return Interact(new Vector3(0f, 1.8f, 270f), "Mở cổng");
        Check(world.Has(StateSet.Doors, WorldIds.DoorKimQuy), "Khu 5: mở cổng Đàn Kim Quy"); yield return WaitSeconds(2f);
        yield return WalkTo(new Vector3(0f, 0f, 273f));          // NavMesh nướng khi cổng đóng
        yield return Use("Pickup_thuoc_mau_01", new Vector3(1.2f, 0f, 274.6f), "thuốc");
        yield return WalkNav(new Vector3(0f, 0f, 280f)); Check(Find<ArenaGate>().IsLocked, "Đấu trường khóa cổng");
        arenaMin = new Vector3(-15.5f, 0f, 278.5f); arenaMax = new Vector3(15.5f, 0f, 299.5f);
        yield return BeforeBoss(Find<StoneGuardian>()); if (Failed) yield break;
        if (stopRoute) { stopRoute = false; yield break; }
        yield return FightGuardian(); if (Failed) yield break;
        BrainReport(Find<StoneGuardian>()); if (Failed) yield break;
        yield return WalkNav(new Vector3(0f, 1.8f, 305f));
        Check(Player.transform.position.y > 1.5f, "Leo bậc lên thềm thờ");
        yield return Interact(Center("Altar_TrongDong"), "Phục dựng");
        yield return WaitUntil(() => world.Has(StateSet.Puzzles, WorldIds.RelicRestoredC1), 4f, "phục dựng trống");
        Check(world.Has(StateSet.Abilities, WorldIds.MovementKit), "Phục dựng trống, nhận Quà Kim Quy");
    }

    private IEnumerator Quiz(string pedestal, Vector3 stand, StateSet set, string id)
    {
        yield return Use(pedestal, stand, pedestal); if (Failed) yield break;
        QuizPanel quiz = Find<QuizPanel>();
        yield return WaitUntil(() => quiz.IsOpen, 3f, "bảng câu hỏi " + pedestal); if (Failed) yield break;
        quiz.Choose(quiz.Current.correctIndex); yield return WaitSeconds(0.6f); yield return CloseCard();
        Check(Find<WorldStateStore>().Has(set, id), $"{pedestal}: trả lời đúng nhận {id}");
    }

    private IEnumerator Route2()
    {
        yield return WaitPlaying();
        QuietEnemies();
        WorldStateStore world = Find<WorldStateStore>();
        FinishedChapter1(world);
        yield return Use("Pickup_LongChimLac", new Vector3(-2.2f, 0f, 0.2f), "Lông Chim Lạc"); yield return CloseCard();
        Check(world.Has(StateSet.Abilities, WorldIds.AbilityWind), "P1: nhận Lông Chim Lạc"); yield return null; CheckGlow("Pickup_LongChimLac");
        yield return WalkNav(new Vector3(3.5f, 0f, -3f));
        yield return RideColumn(new Vector3(3.5f, 0f, -5f), 5.5f, new Vector3(6f, 5f, -4.2f));
        yield return Quiz("QuizPedestal_C2_P1", new Vector3(6.2f, 5f, -4.4f), StateSet.Fragments, "c2_frag_1"); if (Failed) yield break;
        yield return WalkNav(new Vector3(17.6f, 5f, -5f)); Check(true, "Đi bộ P1 → P2");
        yield return RideColumn(new Vector3(18.6f, 5f, -7.6f), 9.5f, new Vector3(19.6f, 9f, -4.4f));
        yield return RideColumn(new Vector3(22.2f, 9f, -5.4f), 13.5f, new Vector3(22.6f, 13f, -8f));
        yield return Quiz("QuizPedestal_C2_P2", new Vector3(22.6f, 13f, -8.4f), StateSet.Fragments, "c2_frag_2"); if (Failed) yield break;
        yield return WalkNav(new Vector3(38f, 13f, 14.4f)); Check(true, "Đi bộ P2 → P3");
        yield return Use("CP_C2_Mid", new Vector3(39f, 13f, 14.2f), "lưu giữa chương"); yield return CloseCard();
        Vector3[] stand = { new Vector3(35.2f, 13f, 16f), new Vector3(40.5f, 13f, 16.6f), new Vector3(35.2f, 13f, 21f) };
        foreach (int i in new[] { 1, 2, 0 })
        {
            yield return Use($"Bell_{i + 1}", stand[i], $"chuông {i + 1}"); yield return WaitSeconds(0.45f); if (Failed) yield break;
        }
        yield return WaitUntil(() => world.Has(StateSet.Puzzles, "c2_pz_chuong_gio"), 4f, "giải chuông gió 2-3-1");
        Check(FindByName("WindColumn_P3_Final").GetComponent<WindColumn>().IsActive, "P3: chuông đúng, cột gió cuối bật"); yield return WaitSeconds(1f); yield return CloseCard();
        yield return RideColumn(new Vector3(37.8f, 13f, 19.8f), 18.5f, new Vector3(38f, 18f, 23.4f));
        yield return Quiz("QuizPedestal_C2_P3", new Vector3(37.8f, 18f, 24f), StateSet.Fragments, "c2_frag_3"); if (Failed) yield break;
        yield return WalkNav(new Vector3(36.6f, 18f, 28.8f));
        yield return JumpGap(new Vector3(30.6f, 18f, 29f), new Vector3(25f, 18f, 29f)); if (Failed) yield break;
        yield return RideColumn(new Vector3(24.3f, 18f, 26.4f), 21.5f, new Vector3(24.3f, 21f, 23.6f)); Check(Player.transform.position.y > 20.5f, "P4: lên gờ trái bằng cột gió");
        yield return RideColumn(new Vector3(24.3f, 21f, 26.4f), 18.5f, new Vector3(23f, 18f, 29f));
        yield return RideColumn(new Vector3(24.3f, 18f, 31.6f), 21.5f, new Vector3(24.3f, 21f, 34.4f)); Check(Player.transform.position.y > 20.5f, "P4: lên gờ phải bằng cột gió");
        yield return RideColumn(new Vector3(24.3f, 21f, 31.6f), 18.5f, new Vector3(23f, 18f, 29f));
        yield return JumpGap(new Vector3(22.4f, 18f, 29f), new Vector3(17f, 18f, 29f)); if (Failed) yield break;
        yield return WalkNav(new Vector3(10.6f, 18f, 29f)); yield return WaitSeconds(0.5f);
        yield return Quiz("QuizPedestal_C2_P4", new Vector3(8.4f, 18f, 30f), StateSet.BossTools, "c2_tool_long_gio_lon"); if (Failed) yield break;
        yield return Route2Arena();
    }

    internal static void FinishedChapter1(WorldStateStore world)
    {
        world.TryAdd(StateSet.Flags, WorldIds.FlagLantern); world.TryAdd(StateSet.Seals, WorldIds.SealGarden); world.TryAdd(StateSet.Doors, WorldIds.DoorKimQuy); world.TryAdd(StateSet.Bosses, WorldIds.GuardianBoss);
        foreach (string id in new[] { WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC }) world.TryAdd(StateSet.Fragments, id);
        foreach (string id in new[] { WorldStateStore.DrumPuzzleId, WorldStateStore.MirrorPuzzleId, WorldIds.RelicRestoredC1 }) world.TryAdd(StateSet.Puzzles, id);
        world.TryAdd(StateSet.Abilities, WorldIds.MovementKit); Player.GetComponent<LanternController>().TryReceiveLantern();
    }

    // Chỉ P5 (kịch bản "c2r5"): đặt An ở sân trước cổng với đủ đồ.
    private IEnumerator Route2Tail()
    {
        yield return WaitPlaying(); QuietEnemies(); WorldStateStore world = Find<WorldStateStore>(); FinishedChapter1(world);
        yield return Use("Pickup_LongChimLac", new Vector3(-2.2f, 0f, 0.2f), "Lông Chim Lạc"); yield return CloseCard();
        foreach (string id in new[] { "c2_frag_1", "c2_frag_2", "c2_frag_3" }) world.TryAdd(StateSet.Fragments, id);
        foreach (string id in new[] { "c2_qz_p1", "c2_qz_p2", "c2_qz_p3" }) world.TryAdd(StateSet.QuizAnswered, id);
        world.TryAdd(StateSet.Puzzles, "c2_pz_chuong_gio"); PlaceAt(new Vector3(10.6f, 18.1f, 29f)); yield return WaitSeconds(0.5f);
        yield return Quiz("QuizPedestal_C2_P4", new Vector3(8.4f, 18f, 30f), StateSet.BossTools, "c2_tool_long_gio_lon"); if (Failed) yield break;
        yield return Route2Arena();
    }

    private IEnumerator Route2Arena()
    {
        WorldStateStore world = Find<WorldStateStore>();
        yield return WalkNav(new Vector3(5.8f, 18f, 29f)); Vector3 shutL = FindByName("Leaf_Left").right, shutR = FindByName("Leaf_Right").right;
        yield return Interact(new Vector3(3.8f, 19.5f, 29f), "Mở cổng");
        Check(world.Has(StateSet.Doors, "c2_door_arena"), "Mở cổng Đỉnh Tổ Chim"); yield return WaitSeconds(2f); CheckDoor(shutL, shutR);
        yield return WalkTo(new Vector3(-2f, 18f, 29f)); Check(Find<ArenaGate>().IsLocked, "P5: đấu trường khóa cổng");
        yield return BeforeBoss(Find<BossChimLac>()); if (Failed) yield break;
        if (stopRoute) { stopRoute = false; yield break; }
        yield return FightChimLac(new Vector3(-6.2f, 18f, 29f)); if (Failed) yield break;
        BrainReport(FindObjectsByType<BossChimLac>(FindObjectsInactive.Include)[0]); if (Failed) yield break;
        yield return WaitSeconds(4f); yield return CloseCard();
        yield return WalkNav(new Vector3(-11.4f, 18f, 29f)); yield return Interact(Center("RelicAltar_C2"), "Phục dựng"); yield return WaitSeconds(1f); yield return CloseCard();
        Check(world.Has(StateSet.Puzzles, "c2_relic_restored"), "Phục dựng Mặt Trời Lông Chim");
        yield return Use("LinhThan_C2", new Vector3(-11.6f, 18f, 31.4f), "Linh Thần Chim Lạc"); QuizPanel quiz = Find<QuizPanel>();
        for (int i = 0; i < 3 && !Failed; i++) { yield return WaitUntil(() => quiz.IsOpen, 3f, $"câu Linh Thần {i + 1}"); if (Failed) yield break; quiz.Choose(quiz.Current.correctIndex); yield return WaitSeconds(0.4f); }
        yield return WaitSeconds(0.8f); if (Find<StoryCardPanel>().IsOpen) ClickButton("BTN_Continue"); yield return CloseCard();
        Check(world.Has(StateSet.Puzzles, "c2_linhthan_done"), "Linh Thần Vấn Đáp xong"); yield return WaitSeconds(2f);
        yield return WalkNav(new Vector3(-6.2f, 18f, 22.2f)); yield return Aim(new Vector3(-6.2f, 19.5f, 20.2f)); yield return WaitSeconds(0.3f);
        Check(Prompt.Length > 0, $"Cổng chương sang C3 hiện lời nhắc: \"{Prompt}\"");
    }
}
#endif
