using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

[Category("C5SaveCompatibility")]
public sealed class Chapter05SaveCompatibilityTests
{
    static Type SaveType => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("SaveService")).First(t => t != null);
    static string DirectoryPath => Path.GetFullPath(Path.Combine(Application.dataPath, "../SourceAssets/TestSaves/C5_P4/Compatibility"));
    static bool Read(string json, string label, out object data)
    {
        Directory.CreateDirectory(DirectoryPath);
        string path = Path.Combine(DirectoryPath, label + ".json"); File.WriteAllText(path, json);
        object[] args = { path, null };
        bool result = (bool)SaveType.GetMethod("TryRead", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, args);
        data = args[1]; return result;
    }
    static string BaseWorld => "{\"sets\":[" +
        "{\"set\":\"Flags\",\"ids\":[\"equipment_lantern\"]}," +
        "{\"set\":\"Seals\",\"ids\":[\"seal_vuon_01\"]}," +
        "{\"set\":\"Fragments\",\"ids\":[\"relic_drum_a\",\"relic_drum_b\",\"relic_drum_c\"]}," +
        "{\"set\":\"Puzzles\",\"ids\":[\"pz_trong_01\",\"pz_guong_01\",\"c1_relic_restored\",\"c2_relic_restored\",\"c2_linhthan_done\"]}," +
        "{\"set\":\"Doors\",\"ids\":[\"door_dan_kim_quy\"]}," +
        "{\"set\":\"Bosses\",\"ids\":[\"guardian_01\",\"c2_boss_chim_lac\"]}," +
        "{\"set\":\"Abilities\",\"ids\":[\"movement_kit\"]}],\"ints\":[]}";
    static string Native(string chapter, string scene, string checkpoint, string world) =>
        "{\"schemaVersion\":4,\"chapterId\":\"" + chapter + "\",\"sceneName\":\"" + scene +
        "\",\"checkpointId\":\"" + checkpoint + "\",\"inventory\":[],\"world\":" + world + "}";

    [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)] [TestCase(5)]
    public void LegacyChapterOneStillMigratesWithoutChangingSchemaContract(int version)
    {
        string slots = string.Join(",", Enumerable.Repeat("{\"itemId\":\"\",\"quantity\":0}", 12));
        string json = "{\"version\":" + version + ",\"checkpointId\":\"cp_trai\",\"collectedRelics\":[],\"solvedPuzzles\":[]," +
            "\"defeatedEnemies\":[],\"collectedPickups\":[],\"inventory\":[" + slots + "]}";
        Assert.That(Read(json, "Legacy" + version, out object migrated), Is.True);
        Assert.That((int)migrated.GetType().GetField("schemaVersion").GetValue(migrated), Is.EqualTo(4));
        Assert.That((string)migrated.GetType().GetField("sceneName").GetValue(migrated), Is.EqualTo("02_HangLinhMach"));
    }

    [TestCase("c1", "02_HangLinhMach", "cp_kim_quy")]
    [TestCase("c2", "03_GiengTroiChimLac", "c2_cp_arena")]
    public void ExistingNativeChapterSavesStillReadAndRoundTrip(string chapter, string scene, string checkpoint)
    {
        Assert.That(Read(Native(chapter, scene, checkpoint, BaseWorld), "Native_" + chapter, out object save), Is.True);
        Assert.That(Read(JsonUtility.ToJson(save), "RoundTrip_" + chapter, out object again), Is.True);
        Assert.That((string)again.GetType().GetField("chapterId").GetValue(again), Is.EqualTo(chapter));
        Assert.That((string)again.GetType().GetField("checkpointId").GetValue(again), Is.EqualTo(checkpoint));
    }

    [Test]
    public void C5CaptureRecognizesChapterWithoutChangingExistingMappings()
    {
        var method = SaveType.GetMethod("ChapterOf", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.That(method.Invoke(null, new object[] { "02_HangLinhMach" }), Is.EqualTo("c1"));
        Assert.That(method.Invoke(null, new object[] { "03_GiengTroiChimLac" }), Is.EqualTo("c2"));
        Assert.That(method.Invoke(null, new object[] { "06_TrucLinhMach" }), Is.EqualTo("c5"));
    }

    [Test]
    public void C5SaveValidationRejectsSkippedRelicAndPuzzlePrerequisites()
    {
        string bad = BaseWorld.Replace("\"c2_linhthan_done\"", "\"c2_linhthan_done\",\"c5_pz_trong_bon_vanh\"");
        Assert.That(Read(Native("c5", "06_TrucLinhMach", "c5_cp_altar", bad), "C5_Invalid_Skipped", out _), Is.False);
        string full = BaseWorld.Replace("\"c2_linhthan_done\"", "\"c2_linhthan_done\",\"c3_relic_restored\",\"c4_relic_restored\",\"c5_relics_placed\",\"c5_dai_van_dap\",\"c5_pz_trong_bon_vanh\",\"c5_qz_coi_nguon\"")
            .Replace("\"equipment_lantern\"", "\"equipment_lantern\",\"hidden_memory_ring\"");
        Assert.That(Read(Native("c5", "06_TrucLinhMach", "c5_cp_altar", full), "C5_Valid_AllRelics_Fixture", out object save), Is.True);
        Assert.That(Read(JsonUtility.ToJson(save), "C5_Valid_RoundTrip_Fixture", out _), Is.True);
    }
}
