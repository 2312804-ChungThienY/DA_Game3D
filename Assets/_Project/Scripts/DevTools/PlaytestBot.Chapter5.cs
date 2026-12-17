#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vuong = BossHacSuongVuong.VuongState;

// Kịch bản chương 5: tiến trình đã qua C1–C4 để mở thẳng 06_TrucLinhMach.
public partial class PlaytestBot
{
    public static SaveData Chapter5Data(string checkpoint = "c5_cp_start", bool bossDead = false)
    {
        SaveData data = Chapter4Data("c4_cp_arena", true);
        data.chapterId = "c5"; data.checkpointId = checkpoint; data.sceneName = GameSession.FifthChapterScene;
        void Add(StateSet set, params string[] ids)
        {
            StringSetDto dto = data.world.sets.Find(s => s.set == set.ToString());
            if (dto == null) data.world.sets.Add(dto = new StringSetDto { set = set.ToString(), ids = new List<string>() });
            foreach (string id in ids) if (!dto.ids.Contains(id)) dto.ids.Add(id);
        }
        Add(StateSet.Bosses, WorldIds.BossThuongLuong);
        Add(StateSet.Puzzles, WorldIds.RelicRestoredC4, WorldIds.LinhThanDoneC4);
        if (checkpoint != "c5_cp_start") Add(StateSet.Puzzles, WorldIds.PuzzleThanhTay);
        if (bossDead) Add(StateSet.Bosses, WorldIds.BossHacSuong);
        data.inventory.Clear();
        data.inventory.Add(new InventorySlotDto { slot = 0, itemId = InventoryService.ThuocMau, quantity = 3 });
        return data;
    }

    public static void WriteChapter5Save(string checkpoint = "c5_cp_start", bool bossDead = false) =>
        System.IO.File.WriteAllText(System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "save_v1.json"), UnityEngine.JsonUtility.ToJson(Chapter5Data(checkpoint, bossDead), true));

    private IEnumerator ContinueThenChapter5(string checkpoint, int ending = 0)
    {
        chapterTag = "c5";
        int errors = 0;
        Application.LogCallback count = (m, t, k) => { if (k == LogType.Error || k == LogType.Exception || k == LogType.Assert) { errors++; Log("Console: " + m); } };
        WriteChapter5Save(checkpoint, ending > 0);
        yield return WaitUntil(() => AppRoot.Instance != null && Session.State == GameSession.SessionState.MainMenu, 20f, "Main Menu");
        Application.logMessageReceived += count;
        Session.Continue();
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(30f);
        Check(SceneManager.GetActiveScene().name == GameSession.FifthChapterScene, "Tiếp tục mở 06_TrucLinhMach");
        yield return WaitSeconds(1f);
        yield return LanternOn();
        if (ending == 0)
        {
            if (checkpoint == "c5_cp_start") yield return C5Corridor();
            else FindByName("Enemies").gameObject.SetActive(false);   // chỉ thử trận trùm
            if (!Failed) yield return C5Boss();
        }
        else yield return C5Ending(ending);
        Application.logMessageReceived -= count;
        Check(errors == 0, $"Console có {errors} lỗi");
    }

    // ---------------------------------------------------------------- Khu 1 và 2
    private IEnumerator KillFoe(string name, bool stun = false)
    {
        C5EnemyBrain foe = FindByName(name).GetComponent<C5EnemyBrain>();
        EnemyHealth health = foe.GetComponent<EnemyHealth>();
        InputReader.AutoPlay = new InputReader.VirtualPad();
        float end = Time.time + 60f, next = 0f, lost = 0f, hp = Vitals.CurrentHealth;
        int swings = 0;
        bool stunned = false;
        while (!health.IsDead && Time.time < end && !Failed)
        {
            if (Vitals.CurrentHealth < hp) lost += hp - Vitals.CurrentHealth;
            if (Vitals.CurrentHealth < 45f) Vitals.RestoreFull();
            hp = Vitals.CurrentHealth;
            Vector3 to = foe.transform.position - Player.transform.position;
            to.y = 0f;
            FaceYaw(Player.transform.position, foe.transform.position, 6f);
            bool rooted = stun && !stunned && to.magnitude < 8f;
            HoldAction("Focus", rooted);
            if (rooted) yield return AimOnce(foe.transform.position + Vector3.up * 1.3f);
            stunned |= foe.IsStunned;
            InputReader.AutoPlay.Move = !rooted && to.magnitude > 1.5f ? Vector2.up : Vector2.zero;
            if (!rooted && to.magnitude < 1.9f && Time.time >= next) { Press("Attack"); swings++; next = Time.time + 0.62f; }
            yield return null;
        }
        InputReader.AutoPlay = null;
        Check(health.IsDead, $"Hạ {name}: {swings} nhát, An mất {lost:0} máu" + (stun ? stunned ? ", Đèn Sen làm choáng" : ", đèn chưa làm choáng" : ""));
        yield return WaitSeconds(0.3f);
    }

    private IEnumerator AimOnce(Vector3 point)
    {
        Transform cam = Camera.main.transform;
        Vector3 v = point - cam.position;
        Cam.SetAngles(Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, Mathf.Atan2(-v.y, new Vector2(v.x, v.z).magnitude) * Mathf.Rad2Deg);
        yield return null;
    }

    private IEnumerator C5Corridor()
    {
        yield return Shot("01_tien_sanh", new Vector3(0, 1.4f, 18));
        yield return Go(new Vector3(0, 0, 8));
        yield return GoPath(new Vector3(0, 0, 20f));
        StartCoroutine(OutsideAt(1.2f, "02_vu_anh", new Vector3(6f, 3f, 17f), () => Player.transform.position + Vector3.up));
        for (int i = 1; i <= 3 && !Failed; i++) yield return KillFoe("VuAnh_" + i);
        yield return GoPath(new Vector3(0, 0, 28), new Vector3(0, 0, 46));
        yield return Shot("03_vuc_gio", new Vector3(0, 2.5f, 62));
        yield return Go(new Vector3(0, 0, 52.4f));
        PlayerMotor motor = Player.GetComponent<PlayerMotor>();
        VerticalVelocity.SetValue(motor, Mathf.Sqrt(2f * 20f * 1.2f));
        foreach (float z in new[] { 55.8f, 61.5f })
        {
            yield return Go(new Vector3(0, 0, z), 0.4f, 4f, 5f);
            yield return WaitUntil(() => Player.transform.position.y > 4.5f, 5f, "cột gió nâng An lên +5 m");
            if (Failed) yield break;
            Log($"Cột gió z = {z}: y = {Player.transform.position.y:0.0}");
        }
        yield return Shot("04_cot_gio", new Vector3(0, 2f, 80));
        yield return Go(new Vector3(0, 1.5f, 67.6f), 0.3f, 5f, 5.5f);
        yield return WaitUntil(() => motor.IsGrounded, 4f, "đáp xuống nền giữa");
        Check(Mathf.Abs(Player.transform.position.y - 1.5f) < 0.2f, $"Qua vực bằng hai cột gió (y = {Player.transform.position.y:0.0})");
        StartCoroutine(OutsideAt(2.5f, "05_ho_truc", new Vector3(5f, 4.4f, 70f), () => Player.transform.position + Vector3.up));
        yield return KillFoe("HoTruc_1", true);
        yield return KillFoe("TanAnh_1");
        if (Failed) yield break;
        yield return Go(new Vector3(0, 1.5f, 83.1f));
        yield return CanTarget(new Vector3(0, 0.9f, 84.4f), TileOf("Tile_C5_P2_1"), "khối rune gần");
        yield return Shot("06_khoi_rune", new Vector3(0, 1f, 87));
        yield return Raise("Tile_C5_P2_1", 1);
        yield return Go(new Vector3(0, 1.5f, 85.3f), 0.25f, 4f, 4f);
        yield return Raise("Tile_C5_P2_2", 2);
        yield return JumpTo(new Vector3(0, 2.5f, 87.6f));
        yield return JumpTo(new Vector3(0, 3f, 90.2f));
        yield return KillFoe("HoTruc_2");
        yield return KillFoe("TanAnh_2");
        if (Failed) yield break;
        yield return Go(new Vector3(-3.2f, 3, 91.5f));
        CleansingShrine shrine = FindByName("Shrine_C5_Suoi").GetComponent<CleansingShrine>();
        yield return Use(shrine, new Vector3(-4.8f, 4.1f, 91.5f), "bệ Ngọc Nước");
        yield return WaitSeconds(0.35f);
        yield return Shot("07_rua_suong", new Vector3(0, 4, 104));
        yield return WaitSeconds(1.2f);
        Check(World3.Has(StateSet.Puzzles, WorldIds.PuzzleThanhTay), "Suối Thủy Tinh rửa sạch sương chắn lối");
        yield return Go(new Vector3(4.8f, 3, 99f));
        CheckpointAltar camp = FindByName("CP_C5_Arena").GetComponent<CheckpointAltar>();
        Check(camp.CanInteract(Player), "Lửa trại trước đấu trường dùng được");
        Check(Find<SaveService>().SaveAt("c5_cp_arena"), "Lưu trước đấu trường");
    }

    private IEnumerator OutsideAt(float delay, string name, Vector3 from, System.Func<Vector3> look)
    {
        yield return new WaitForSeconds(delay);
        Outside(name, from, look());
    }

    // ---------------------------------------------------------------- trùm
    private static readonly Vector3 Trong = new Vector3(0, 3, 131);
    private static Vector3 Goc(float degrees, float r) => Trong + new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad), 0, Mathf.Sin(degrees * Mathf.Deg2Rad)) * r;

    private IEnumerator C5Boss()
    {
        yield return GoPath(new Vector3(0, 3, 102), new Vector3(0, 3, 112f), new Vector3(0, 3, 116.6f));
        BossHacSuongVuong boss = Find<BossHacSuongVuong>();
        EnemyHealth health = boss.GetComponent<EnemyHealth>();
        yield return WaitUntil(() => boss.State == Vuong.Awaken, 3f, "Hắc Sương Vương thức tỉnh");
        Check(FindByName("CongKhoa_Truoc").gameObject.activeSelf, "Cổng sau lưng đã khóa");
        yield return WaitSeconds(1.1f);
        yield return Shot("10_thuc_tinh", boss.transform.position + Vector3.up * 2.4f);
        yield return Go(Goc(-18, 10.5f), 0.4f, 8f, 6f);
        bool quake = false, wind = false, beam = false, block = false, pool = false, wash = false, stun = false, storm = false, clones = false;
        float until = Time.time + 420f;
        Vuong seen = Vuong.Waiting;
        int stuns = 0;
        while (!health.IsDead && Time.time < until && !Failed)
        {
            Vuong s = boss.State;
            if (s == Vuong.Quake && s != seen && (!quake || !wind))
            {
                seen = s;
                bool dodge = quake;
                CorrosivePool.ClearAll();   // đo riêng từng chiêu
                Vitals.RestoreFull();
                float hp = Vitals.CurrentHealth, t0 = Time.time, at = -1f;
                if (dodge) StartCoroutine(Go(Goc(0, 10), 0.35f, 2f, 7f));
                StartCoroutine(OutsideAt(dodge ? 0.95f : 0.86f, dodge ? "12_ne_cot_gio" : "11_song_dia_chan", Goc(-38, 16) + Vector3.up * 5f, () => Vector3.Lerp(boss.transform.position, Player.transform.position, 0.5f) + Vector3.up * 1.6f));
                while (boss.State == Vuong.Quake) { if (at < 0f && Vitals.CurrentHealth < hp) at = (Time.time - t0) * 30f; yield return null; }
                float lost = hp - Vitals.CurrentHealth;
                if (!dodge) { if (lost > 0f) { quake = true; Check(Mathf.Approximately(lost, 24f) && at > 21f && at < 39f, $"Sóng Địa Chấn trúng −{lost:0} ở khung {at:0}"); } else Log("Sóng Địa Chấn: An ngoài tầm"); }
                else { wind = true; Check(lost <= 0f, $"Cột gió né Sóng Địa Chấn (−{lost:0}, y = {Player.transform.position.y:0.0})"); }
                yield return Go(Goc(-18, 10.5f), 0.5f, 6f, 6f);
                continue;
            }
            if (s == Vuong.Beam && s != seen && (!beam || !block))
            {
                seen = s;
                bool hide = beam;
                CorrosivePool.ClearAll();
                Vitals.RestoreFull();
                float hp = Vitals.CurrentHealth, t0 = Time.time, at = -1f;
                if (hide)
                {
                    EarthTile tile = null; Vector3 spot = default; float best = 99f;
                    foreach (string n in new[] { "NE", "NW", "SW", "SE" })
                    {
                        EarthTile t = TileOf("ArenaTile_C5_" + n);
                        Vector3 away = t.transform.position - boss.transform.position; away.y = 0f;
                        Vector3 p = t.transform.position + away.normalized * 2.1f;
                        float d = Vector3.Distance(p, Player.transform.position);
                        if (d < best) { best = d; tile = t; spot = p; }
                    }
                    StartCoroutine(HideBehind(tile, new Vector3(spot.x, 3, spot.z), best > 4f ? 0.4f : 0f));
                    Log($"Nâng {tile.name}, chạy {best:0.0} m vào sau khối");
                }
                StartCoroutine(OutsideAt(1.05f, hide ? "14_khoi_rune_chan_tia" : "13_tia_huy_diet", Goc(-60, 15) + Vector3.up * 5f, () => Vector3.Lerp(boss.transform.position, Player.transform.position, 0.6f) + Vector3.up * 1.4f));
                while (boss.State == Vuong.Beam) { if (at < 0f && Vitals.CurrentHealth < hp) at = (Time.time - t0) * 30f; yield return null; }
                float lost = hp - Vitals.CurrentHealth;
                if (!hide) { if (lost > 0f) { beam = true; Check(Mathf.Approximately(lost, 26f) && at > 23f && at < 47f, $"Tia Hủy Diệt trúng −{lost:0} ở khung {at:0}"); } else Log("Tia Hủy Diệt: hụt"); }
                else { block = lost <= 0f; Log(block ? "OK  Khối Ấn Núi chắn Tia Hủy Diệt (−0)" : $"Chưa kịp nấp, −{lost:0}"); }
                yield return Go(Goc(-18, 10.5f), 0.5f, 6f, 6f);
                continue;
            }
            if (s == Vuong.Corrosion && s != seen && !wash)
            {
                seen = s;
                Vitals.RestoreFull();
                float hp = Vitals.CurrentHealth;
                yield return WaitSeconds(2.2f);
                Outside("15_vung_ta_khi", Goc(-50, 15) + Vector3.up * 6f, Player.transform.position);
                pool = Vitals.CurrentHealth < hp;
                int before = CorrosivePool.CountNear(Trong, 20f);
                Log($"Vũng Tà Khí: {before} vũng, An mất {hp - Vitals.CurrentHealth:0} máu");
                yield return Go(Goc(8, 13.4f), 0.4f, 4f, 7f);
                CleansingShrine shrine = FindByName("Shrine_C5_Arena_E").GetComponent<CleansingShrine>();
                if (!shrine.CanInteract(Player)) { Log("Bệ nước đang hồi"); continue; }
                shrine.Interact(Player);
                StartCoroutine(OutsideAt(0.5f, "16_ngoc_nuoc_rua", Goc(-40, 16) + Vector3.up * 7f, () => Trong));
                yield return WaitSeconds(1.3f);
                wash = CorrosivePool.CountNear(Trong, 20f) == 0;
                Check(pool && wash, $"Ngọc Nước rửa sạch {before} vũng (còn {CorrosivePool.CountNear(Trong, 20f)})");
                yield return Go(Goc(-18, 10.5f), 0.5f, 6f, 6f);
                continue;
            }
            if (s == Vuong.Storm && s != seen)
            {
                seen = s;
                storm = true;
                StartCoroutine(OutsideAt(1.1f, "18_bao_vong", Goc(-60, 16) + Vector3.up * 6f, () => boss.transform.position + Vector3.up));
            }
            if (s == Vuong.Clones && s != seen)
            {
                seen = s;
                yield return WaitSeconds(1.5f);
                Outside("17_phan_than", Goc(-90, 15) + Vector3.up * 6.5f, Trong + Vector3.up * 1.4f);
                HacSuongIllusion[] all = FindObjectsByType<HacSuongIllusion>(FindObjectsInactive.Exclude);
                InputReader.AutoPlay = new InputReader.VirtualPad();
                int gone = 0;
                foreach (HacSuongIllusion i in all)
                {
                    if (!i.Shown) continue;
                    Vitals.RestoreFull();
                    for (float t = 0f; t < 6f && i.Shown; t += Time.deltaTime)
                    {
                        Vector3 d = i.AimPoint.position - Player.transform.position; d.y = 0f;
                        if (d.magnitude > 7.5f) Player.GetComponent<PlayerMotor>().AddExternalVelocity(d.normalized * 5f);
                        HoldAction("Focus", true);
                        Player.GetComponent<LanternController>().RefillEnergy();
                        yield return AimOnce(i.AimPoint.position);
                    }
                    if (!i.Shown) gone++;
                }
                InputReader.AutoPlay = null;
                clones = all.Length > 0 && gone == all.Length;
                Check(clones, $"Đèn Sen làm tan {gone}/{all.Length} ảo ảnh");
                continue;
            }
            if (s == Vuong.Hover || s == Vuong.Moving) seen = s;
            bool ready = boss.PhaseTwo || quake && wind && beam && block && wash;
            if (!ready || !boss.CanBeStunned && s != Vuong.Stun)
            {
                if (Vitals.CurrentHealth < 40f) Vitals.RestoreFull();
                yield return null;
                continue;
            }
            yield return Expose(boss, health, stuns == 0);
            if (boss.State == Vuong.Stun || stuns > 0) { }
            stuns++;
            stun = true;
        }
        yield return WaitSeconds(0.6f);
        Outside("19_tan_bien", boss.transform.position + new Vector3(5, 3.4f, -6), boss.transform.position + Vector3.up * 2f);
        Log($"Bộ não: {boss.Brain.Current}, ML {boss.Brain.MlDecisions}, FSM {boss.Brain.FallbackDecisions}; {stuns} lượt choáng");
        Check(health.IsDead, "Hạ Hắc Sương Vương");
        Check(quake && wind && beam && block && wash && stun && clones, $"Đủ cơ chế: sóng {quake}/{wind}, tia {beam}/{block}, vũng {wash}, choáng {stun}, phân thân {clones}, bão vòng {storm}");
        yield return WaitSeconds(5.5f);
        StateGate gate = FindByName("CongRa_NgaRe").GetComponent<StateGate>();
        Check(World3.Has(StateSet.Bosses, WorldIds.BossHacSuong) && gate.IsFullyOpen && !FindByName("CongKhoa_Truoc").gameObject.activeSelf, "Cờ trùm đã lưu, hai cổng mở");
        Check(SaveService.TryReadSaved(out SaveData saved) && saved.checkpointId == "c5_cp_fork", "Tự lưu ở ngã rẽ");
        yield return GoPath(Goc(60, 13), new Vector3(0, 3, 147), new Vector3(0, 3, 159));
        yield return Shot("20_nga_re", new Vector3(0, 4.4f, 168));
    }

    // Rọi Đèn Sen thật 1,5 giây vào lõi, rồi chém thật trong cửa sổ choáng.
    private IEnumerator Expose(BossHacSuongVuong boss, EnemyHealth health, bool detailed)
    {
        InputReader.AutoPlay = new InputReader.VirtualPad();
        float lit = 0f;
        for (float t = 0f; t < 12f && boss.State != Vuong.Stun && boss.State != Vuong.Dead; t += Time.deltaTime)
        {
            if (Vitals.CurrentHealth < 50f) Vitals.RestoreFull();
            Vector3 d = boss.transform.position - Player.transform.position; d.y = 0f;
            if (d.magnitude > 7f) Player.GetComponent<PlayerMotor>().AddExternalVelocity(d.normalized * 5f);
            HoldAction("Focus", true);
            Player.GetComponent<LanternController>().RefillEnergy();
            if (boss.FocusProgress > 0f) lit += Time.deltaTime;
            if (detailed && boss.FocusProgress > 0.6f) { detailed = false; Outside("21_chieu_loi", Player.transform.position + Player.transform.right * 3f + Vector3.up * 3f - Player.transform.forward * 3f, boss.CorePosition); }
            yield return AimOnce(boss.CorePosition);
        }
        HoldAction("Focus", false);
        if (boss.State != Vuong.Stun) { InputReader.AutoPlay = null; Log("Chưa rọi đủ 1,5 giây"); yield break; }
        float before = health.Current, next = 0f, from = Time.time;
        int swings = 0;
        bool shot = false;
        while (boss.State == Vuong.Stun)
        {
            Vector3 d = boss.transform.position - Player.transform.position; d.y = 0f;
            FaceYaw(Player.transform.position, boss.transform.position, 2f);
            InputReader.AutoPlay.Move = d.magnitude > 1.9f ? Vector2.up : Vector2.zero;
            if (d.magnitude > 3f) Player.GetComponent<PlayerMotor>().AddExternalVelocity(d.normalized * 3f);
            if (d.magnitude < 2.3f && Time.time >= next) { Press("Attack"); swings++; next = Time.time + 0.6f; }
            if (!shot && Time.time - from > 2f) { shot = true; Outside("22_choang_lo_loi", boss.transform.position + boss.transform.forward * 5f + boss.transform.right * 3f + Vector3.up * 2.6f, boss.transform.position + Vector3.up * 1.6f); }
            yield return null;
        }
        InputReader.AutoPlay = null;
        Log($"Choáng sau {lit:0.0} giây chiếu, {Time.time - from:0.0} giây, {swings} nhát dao, trùm mất {before - health.Current:0} → còn {health.Current:0}");
    }

    // ---------------------------------------------------------------- hai kết cục
    private IEnumerator C5Ending(int which)
    {
        yield return Shot("20_nga_re", new Vector3(0, 4.4f, 168));
        Check(FindByName("CongRa_NgaRe").GetComponent<StateGate>().IsFullyOpen, "Hạ trùm rồi thì cổng ngã rẽ mở sẵn");
        EndingController end;
        if (which == 1)
        {
            yield return GoPath(new Vector3(-3, 3, 160.5f), new Vector3(-8, 3, 162.6f), new Vector3(-8, 3, 166.2f), new Vector3(-8, 7.5f, 173.6f), new Vector3(-8.6f, 7.5f, 177), new Vector3(-10.4f, 7.5f, 180));
            yield return Shot("31_ho_ngoc", new Vector3(-13, 9.4f, 188.5f));
            yield return GoPath(new Vector3(-13, 7.5f, 181.6f), new Vector3(-13, 8.4f, 186.4f));
            end = FindByName("Ket1_BinhMinhLinhMach").GetComponent<EndingController>();
            Check(Player.transform.position.y > 8.2f, $"Lên bệ trống +4,5 m và bậc đài (y = {Player.transform.position.y:0.0})");
            yield return Use(end, new Vector3(-13, 9.4f, 187.4f), "Trống Đồng");
        }
        else
        {
            yield return GoPath(new Vector3(3, 3, 160.5f), new Vector3(8, 3, 162.6f), new Vector3(8, 3, 166.2f), new Vector3(8, -3, 175.4f), new Vector3(8.6f, -3, 179), new Vector3(11, -3, 184), new Vector3(11.6f, -3, 189));
            yield return Shot("41_vet_nut", new Vector3(13, 0.2f, 206));
            yield return GoPath(new Vector3(14, -3, 194), new Vector3(13.2f, -3, 200.6f));
            end = FindByName("Ket2_PhongAnVinhHang").GetComponent<EndingController>();
            Check(Player.transform.position.y < -2.8f, $"Xuống miệng vết nứt −6 m (y = {Player.transform.position.y:0.0})");
            yield return Use(end, new Vector3(13.1f, -1.9f, 202.2f), "Vết Nứt Thời Gian");
        }
        if (Failed) yield break;
        float t0 = Time.time;
        foreach (float f in new[] { 14f, 44f, 68f, 89f })
        {
            yield return WaitUntil(() => end.Frame >= f, 8f, $"đoạn diễn tới khung {f}");
            yield return Shot($"{(which == 1 ? 32 : 42)}_dien_{f:00}");
        }
        Log($"Đoạn diễn 90 khung trong {Time.time - t0:0.0} giây");
        StoryCardPanel panel = Find<StoryCardPanel>();
        yield return WaitUntil(() => panel.IsOpen, 8f, "thẻ kết thúc");
        yield return WaitSeconds(0.5f);
        yield return Shot(which == 1 ? "33_the_ket" : "43_the_ket");
        string flag = which == 1 ? WorldIds.Ending1 : WorldIds.Ending2;
        Check(SaveService.TryReadSaved(out SaveData saved) && saved.checkpointId == "c5_cp_fork" && World3.Has(StateSet.Flags, flag), "Kết cục đã ghi cờ và lưu ở ngã rẽ");
        ((UnityEngine.UI.Button)typeof(StoryCardPanel).GetField("continueButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(panel)).onClick.Invoke();
        yield return WaitUntil(() => Session.State == GameSession.SessionState.MainMenu, 12f, "đóng thẻ thì về Menu");
        Check(!EndingController.IsPlaying, "Đoạn diễn kết thúc sạch");
    }

    // Chạy qua mặt ô khi nó còn phẳng rồi mới nâng, để không đâm vào khối; không kịp thì thôi, lượt tia sau thử lại.
    private IEnumerator HideBehind(EarthTile tile, Vector3 at, float raiseAfter)
    {
        float t0 = Time.time;
        bool raised = false;
        while (Time.time - t0 < 1.6f && !Vitals.IsDead)
        {
            if (!raised && Time.time - t0 >= raiseAfter) { raised = true; tile.Interact(Player); }
            Vector3 d = at - Player.transform.position;
            d.y = 0f;
            if (d.magnitude <= 0.3f && raised) yield break;
            Player.GetComponent<PlayerMotor>().AddExternalVelocity(d.normalized * Mathf.Min(9f, d.magnitude / Mathf.Max(Time.deltaTime, 0.001f)));
            yield return null;
        }
    }
}
#endif
