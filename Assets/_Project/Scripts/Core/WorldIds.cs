using System;
using System.Collections.Generic;

// Danh mục ID hợp lệ theo StateSet cho mọi chương đã làm. Không đổi ID sau khi đã có bản lưu.
// (Bản ScriptableObject WorldIdCatalog trong spec chưa làm; lớp tĩnh này giữ cùng vai trò.)
public static class WorldIds
{
    // Chương 1
    public const string FlagLantern = "equipment_lantern";
    public const string ClueDrum = "c1_clue_drum";
    public const string ClueMirror = "c1_clue_mirror";
    public const string GuideCampIntro = "c1_guide_camp_intro";
    public const string GuideCampControls = "c1_guide_camp_controls";
    public const string GuideKimQuy = "c1_guide_kim_quy";
    public const string GuideWindC2 = "c2_guide_wind";
    public const string ClueBellsC2 = "c2_clue_bells";
    public const string SealGarden = "seal_vuon_01";
    public const string DoorKimQuy = "door_dan_kim_quy";
    public const string GuardianBoss = "guardian_01";
    public const string RelicRestoredC1 = "c1_relic_restored";
    public const string LegacyRelicRestoredFlag = "relic_restored"; // bản lưu v4 đầu tiên dùng Flags

    // Năng lực (PlayerAbilities)
    public const string MovementKit = "movement_kit";
    public const string AbilityWind = "ability_wind";
    public const string AbilityEarth = "ability_earth";
    public const string AbilityWater = "ability_water";

    // Chương 3
    public const string BossRetDa = "c3_boss_ret_da";
    public const string ToolAnNuiLon = "c3_tool_an_nui_lon";
    public const string PuzzleDangNui = "c3_pz_dang_nui";
    public const string RelicRestoredC3 = "c3_relic_restored";
    public const string LinhThanDoneC3 = "c3_linhthan_done";
    public const string DoorArenaC3 = "c3_door_arena";

    // Chương 4
    public const string BossThuongLuong = "c4_boss_thuong_luong";
    public const string ToolNgocTrieu = "c4_tool_ngoc_trieu";
    public const string PuzzleCuaVan = "c4_pz_cua_van";
    public const string PuzzleDenNgap = "c4_pz_den_ngap";
    public const string LeverA = "c4_lever_a";
    public const string LeverB = "c4_lever_b";
    public const string KeyDenNgap = "c4_key_den";
    public const string RelicRestoredC4 = "c4_relic_restored";
    public const string LinhThanDoneC4 = "c4_linhthan_done";
    public const string DoorArenaC4 = "c4_door_arena";

    // Khóa số nguyên lưu trong WorldSnapshot.ints: mức 0–2 của ô đất Ấn Núi và của mực nước.
    // Ô đất và mực nước trong đấu trường không lưu.
    public const string TilePrefix = "tile:";
    public const string WaterPrefix = "water:";
    public const int MaxTileLevel = 2;
    private static readonly HashSet<string> KnownInts = Set(
        "tile:c3_tile_p1_1", "tile:c3_tile_p1_2",
        "tile:c3_tile_p2_1", "tile:c3_tile_p2_2", "tile:c3_tile_p2_3",
        "tile:c3_tile_p3_s1", "tile:c3_tile_p3_s2", "tile:c3_tile_p3_s3", "tile:c3_tile_p3_s4",
        "tile:c3_tile_p4_w1", "tile:c3_tile_p4_w2", "tile:c3_tile_p4_w3",
        "tile:c3_tile_p4_l1", "tile:c3_tile_p4_l2", "tile:c3_tile_p4_l3",
        "tile:c4_tile_p2_1", "tile:c4_tile_p3_1", "tile:c4_tile_p3_2",
        "water:c4_water_p1", "water:c4_water_p2", "water:c4_water_p3",
        "tile:c5_tile_p2", "water:c5_water_p2");

    private static readonly Dictionary<StateSet, HashSet<string>> Known = new Dictionary<StateSet, HashSet<string>>
    {
        { StateSet.Fragments, Set(WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC,
                                  "c2_frag_1", "c2_frag_2", "c2_frag_3",
                                  "c3_frag_1", "c3_frag_2", "c3_frag_3",
                                  "c4_frag_1", "c4_frag_2", "c4_frag_3") },
        { StateSet.Puzzles, Set(WorldStateStore.DrumPuzzleId, WorldStateStore.MirrorPuzzleId, RelicRestoredC1,
                                "c2_pz_chuong_gio", "c2_wind_p3_final", "c2_relic_restored", "c2_linhthan_done",
                                "c3_relic_restored", "c4_relic_restored", "c5_relics_placed",
                                "c5_dai_van_dap", "c5_pz_trong_bon_vanh", "c5_qz_coi_nguon", "c5_pz_chien_luy",
                                PuzzleDangNui, RelicRestoredC3, LinhThanDoneC3,
                                LeverA, LeverB, PuzzleCuaVan, PuzzleDenNgap, RelicRestoredC4, LinhThanDoneC4) },
        { StateSet.Pickups, Set(
            "pickup_la_cam_01", "pickup_la_cam_02", "pickup_la_cam_03",
            "pickup_linh_chi_01", "pickup_linh_chi_02", "pickup_linh_chi_03",
            "pickup_thuoc_mau_01",
            "c2_ped_p1", "c2_ped_p2", "c2_ped_p3", "c2_ped_p4",
            "c2_pickup_la_cam_01", "c2_pickup_linh_chi_01", "c2_pickup_linh_chi_02",
            "c2_pickup_la_cam_03", "c2_pickup_la_cam_04", "c2_pickup_la_cam_05", "c2_pickup_la_cam_06", "c2_pickup_la_cam_07", "c2_pickup_linh_chi_03", "c2_pickup_linh_chi_04", "c2_pickup_linh_chi_05", "c2_pickup_linh_chi_06",
            "c5_ped_p1", "c5_ped_p3",
            "c3_ped_p1", "c3_ped_p2", "c3_ped_p3", "c3_ped_p4",
            "c3_pickup_la_cam_01", "c3_pickup_la_cam_02", "c3_pickup_la_cam_03",
            "c3_pickup_linh_chi_01", "c3_pickup_linh_chi_02", "c3_pickup_linh_chi_03",
            "c4_ped_p1", "c4_ped_p2", "c4_ped_p3", "c4_ped_p4", KeyDenNgap,
            "c4_pickup_la_cam_01", "c4_pickup_la_cam_02", "c4_pickup_la_cam_03",
            "c4_pickup_linh_chi_01", "c4_pickup_linh_chi_02", "c4_pickup_linh_chi_03") },
        { StateSet.Seals, Set(SealGarden) },
        { StateSet.Doors, Set(DoorKimQuy, "c2_door_arena", DoorArenaC3, DoorArenaC4) },
        { StateSet.Bosses, Set(GuardianBoss, "c2_boss_chim_lac", "c5_boss_hac_suong", BossRetDa, BossThuongLuong) },
        { StateSet.BossTools, Set("c2_tool_long_gio_lon", ToolAnNuiLon, ToolNgocTrieu) },
        { StateSet.Abilities, Set(MovementKit, AbilityWind, AbilityEarth, AbilityWater) },
        { StateSet.Lore, Set("c1_lore_1", "c1_lore_2", "c1_lore_3",
                             "c2_lore_p1", "c2_lore_p2", "c2_lore_p3", "c2_lore_p4", "c2_lore_p5", "c5_lore_p4",
                             "c5_lore_p4_review_c3", "c5_lore_p4_review_c4", "c5_lore_p1", "c5_lore_p3", "c5_lore_p2", "c5_lore_p5",
                             "c3_lore_p1", "c3_lore_p2", "c3_lore_p3", "c3_lore_p4", "c3_lore_p5",
                             "c4_lore_p1", "c4_lore_p2", "c4_lore_p3", "c4_lore_p4", "c4_lore_p5") },
        { StateSet.QuizAnswered, Set("c2_qz_p1", "c2_qz_p2", "c2_qz_p3", "c2_qz_p4", "c2_qz_lt1", "c2_qz_lt2", "c2_qz_lt3",
            "c5_qz_dai_1", "c5_qz_dai_2", "c5_qz_dai_3", "c5_qz_dai_4", "c5_qz_dai_5", "c5_qz_coi_nguon_1", "c5_qz_coi_nguon_2", "c5_qz_p1", "c5_qz_p3",
            "c3_qz_p1", "c3_qz_p2", "c3_qz_p3", "c3_qz_p4", "c3_qz_lt1", "c3_qz_lt2", "c3_qz_lt3",
            "c4_qz_p1", "c4_qz_p2", "c4_qz_p3", "c4_qz_p4", "c4_qz_lt1", "c4_qz_lt2", "c4_qz_lt3") },
        { StateSet.QuizFirstTry, Set("c2_qz_p1", "c2_qz_p2", "c2_qz_p3", "c2_qz_p4", "c2_qz_lt1", "c2_qz_lt2", "c2_qz_lt3",
            "c5_qz_dai_1", "c5_qz_dai_2", "c5_qz_dai_3", "c5_qz_dai_4", "c5_qz_dai_5", "c5_qz_coi_nguon_1", "c5_qz_coi_nguon_2", "c5_qz_p1", "c5_qz_p3",
            "c3_qz_p1", "c3_qz_p2", "c3_qz_p3", "c3_qz_p4", "c3_qz_lt1", "c3_qz_lt2", "c3_qz_lt3",
            "c4_qz_p1", "c4_qz_p2", "c4_qz_p3", "c4_qz_p4", "c4_qz_lt1", "c4_qz_lt2", "c4_qz_lt3") },
        { StateSet.Flags, Set(FlagLantern,ClueDrum,ClueMirror,GuideCampIntro,GuideCampControls,GuideKimQuy,GuideWindC2,ClueBellsC2,"hidden_memory_ring","ending_1_seen","ending_2_seen") }
    };

    static WorldIds(){foreach(string id in Known[StateSet.QuizAnswered])Known[StateSet.Flags].Add("quiz_wrong_"+id);}
    public static string QuizMistakeFlag(string quizId)=>IsKnown(StateSet.QuizAnswered,quizId)?"quiz_wrong_"+quizId:null;

    // Mốc lưu theo scene.
    private static readonly Dictionary<string, string> CheckpointScene = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        { "cp_trai", "02_HangLinhMach" }, { "cp_dien_trong", "02_HangLinhMach" },
        { "cp_truoc_dan", "02_HangLinhMach" }, { "cp_kim_quy", "02_HangLinhMach" },
        { "c2_cp_start", "03_GiengTroiChimLac" }, { "c2_cp_mid", "03_GiengTroiChimLac" },
        { "c2_cp_arena", "03_GiengTroiChimLac" },
        { "c5_cp_start", "06_TrucLinhMach" }, { "c5_cp_bridge", "06_TrucLinhMach" },
        { "c5_cp_altar", "06_TrucLinhMach" },
        { "c5_cp_boss", "06_TrucLinhMach" }, { "c5_cp_escape", "06_TrucLinhMach" },
        { "c3_cp_start", "04_ThanhDaSonTinh" }, { "c3_cp_mid", "04_ThanhDaSonTinh" },
        { "c3_cp_arena", "04_ThanhDaSonTinh" },
        { "c4_cp_start", "05_SongNgamThuyTinh" }, { "c4_cp_mid", "05_SongNgamThuyTinh" },
        { "c4_cp_arena", "05_SongNgamThuyTinh" }
    };

    // Only the implemented C5 phase key is registered; no Earth/Water state is invented.
    public static bool IsKnownIntKey(string key) => key == "c5_boss_phase";
    public static bool IsValidIntValue(string key, int value) =>
        (IsKnownIntKey(key) && value >= 1 && value <= 4) || (IsKnownInt(key) && value >= 0 && value <= MaxTileLevel);

    public static bool IsKnown(StateSet set, string id)
    {
        return !string.IsNullOrEmpty(id) && Known.TryGetValue(set, out HashSet<string> ids) && ids.Contains(id);
    }

    public static bool IsKnownInt(string key) => key != null && KnownInts.Contains(key);

    public static bool IsValidInt(string key, int value) =>
        (IsKnownInt(key) && value >= 0 && value <= MaxTileLevel) || (IsKnownIntKey(key) && value >= 1 && value <= 4);

    public static bool IsKnownCheckpoint(string id) => id != null && CheckpointScene.ContainsKey(id);

    public static string SceneOfCheckpoint(string id) =>
        id != null && CheckpointScene.TryGetValue(id, out string scene) ? scene : null;

    private static HashSet<string> Set(params string[] ids) => new HashSet<string>(ids, StringComparer.Ordinal);
}
