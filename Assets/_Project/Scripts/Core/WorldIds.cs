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

    private static readonly Dictionary<StateSet, HashSet<string>> Known = new Dictionary<StateSet, HashSet<string>>
    {
        { StateSet.Fragments, Set(WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC,
                                  "c2_frag_1", "c2_frag_2", "c2_frag_3") },
        { StateSet.Puzzles, Set(WorldStateStore.DrumPuzzleId, WorldStateStore.MirrorPuzzleId, RelicRestoredC1,
                                "c2_pz_chuong_gio", "c2_wind_p3_final", "c2_relic_restored", "c2_linhthan_done",
                                "c3_relic_restored", "c4_relic_restored", "c5_relics_placed",
                                "c5_dai_van_dap", "c5_pz_trong_bon_vanh", "c5_qz_coi_nguon", "c5_pz_chien_luy") },
        { StateSet.Pickups, Set(
            "pickup_la_cam_01", "pickup_la_cam_02", "pickup_la_cam_03",
            "pickup_linh_chi_01", "pickup_linh_chi_02", "pickup_linh_chi_03",
            "pickup_thuoc_mau_01",
            "c2_ped_p1", "c2_ped_p2", "c2_ped_p3", "c2_ped_p4",
            "c2_pickup_la_cam_01", "c2_pickup_linh_chi_01", "c2_pickup_linh_chi_02",
            "c2_pickup_la_cam_03", "c2_pickup_la_cam_04", "c2_pickup_la_cam_05", "c2_pickup_la_cam_06", "c2_pickup_la_cam_07", "c2_pickup_linh_chi_03", "c2_pickup_linh_chi_04", "c2_pickup_linh_chi_05", "c2_pickup_linh_chi_06",
            "c5_ped_p1", "c5_ped_p3") },
        { StateSet.Seals, Set(SealGarden) },
        { StateSet.Doors, Set(DoorKimQuy, "c2_door_arena") },
        { StateSet.Bosses, Set(GuardianBoss, "c2_boss_chim_lac", "c5_boss_hac_suong") },
        { StateSet.BossTools, Set("c2_tool_long_gio_lon") },
        { StateSet.Abilities, Set(MovementKit, AbilityWind, AbilityEarth, AbilityWater) },
        { StateSet.Lore, Set("c1_lore_1", "c1_lore_2", "c1_lore_3",
                             "c2_lore_p1", "c2_lore_p2", "c2_lore_p3", "c2_lore_p4", "c2_lore_p5", "c5_lore_p4",
                             "c5_lore_p4_review_c3", "c5_lore_p4_review_c4", "c5_lore_p1", "c5_lore_p3", "c5_lore_p2", "c5_lore_p5") },
        { StateSet.QuizAnswered, Set("c2_qz_p1", "c2_qz_p2", "c2_qz_p3", "c2_qz_p4", "c2_qz_lt1", "c2_qz_lt2", "c2_qz_lt3",
            "c5_qz_dai_1", "c5_qz_dai_2", "c5_qz_dai_3", "c5_qz_dai_4", "c5_qz_dai_5", "c5_qz_coi_nguon_1", "c5_qz_coi_nguon_2", "c5_qz_p1", "c5_qz_p3") },
        { StateSet.QuizFirstTry, Set("c2_qz_p1", "c2_qz_p2", "c2_qz_p3", "c2_qz_p4", "c2_qz_lt1", "c2_qz_lt2", "c2_qz_lt3",
            "c5_qz_dai_1", "c5_qz_dai_2", "c5_qz_dai_3", "c5_qz_dai_4", "c5_qz_dai_5", "c5_qz_coi_nguon_1", "c5_qz_coi_nguon_2", "c5_qz_p1", "c5_qz_p3") },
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
        { "c5_cp_boss", "06_TrucLinhMach" }, { "c5_cp_escape", "06_TrucLinhMach" }
    };

    // Only the implemented C5 phase key is registered; no Earth/Water state is invented.
    public static bool IsKnownIntKey(string key) => key == "c5_boss_phase";
    public static bool IsValidIntValue(string key, int value) => IsKnownIntKey(key) && value >= 1 && value <= 4;

    public static bool IsKnown(StateSet set, string id)
    {
        return !string.IsNullOrEmpty(id) && Known.TryGetValue(set, out HashSet<string> ids) && ids.Contains(id);
    }

    public static bool IsKnownCheckpoint(string id) => id != null && CheckpointScene.ContainsKey(id);

    public static string SceneOfCheckpoint(string id) =>
        id != null && CheckpointScene.TryGetValue(id, out string scene) ? scene : null;

    private static HashSet<string> Set(params string[] ids) => new HashSet<string>(ids, StringComparer.Ordinal);
}
