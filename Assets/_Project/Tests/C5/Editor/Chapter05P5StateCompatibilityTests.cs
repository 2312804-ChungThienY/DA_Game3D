using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class Chapter05P5StateCompatibilityTests
{
    static Type Runtime(string n)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(n)).First(t=>t!=null);
    static bool Read(string json,string name)
    {
        string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../SourceAssets/TestSaves/C5_P4/P5A_Compatibility"));Directory.CreateDirectory(dir);
        string file=Path.Combine(dir,name+".json");File.WriteAllText(file,json);
        return (bool)Runtime("SaveService").GetMethod("TryRead",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{file,null});
    }
    static string P4World=>(string)typeof(Chapter05SaveCompatibilityTests).GetProperty("BaseWorld",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
    static string World=>P4World.Replace("\"c2_linhthan_done\"","\"c2_linhthan_done\",\"c3_relic_restored\",\"c4_relic_restored\",\"c5_relics_placed\",\"c5_dai_van_dap\",\"c5_pz_trong_bon_vanh\"");
    static string Save(string world,string checkpoint="c5_cp_boss")=>"{\"schemaVersion\":4,\"chapterId\":\"c5\",\"sceneName\":\"06_TrucLinhMach\",\"checkpointId\":\""+checkpoint+"\",\"inventory\":[],\"world\":"+world+"}";
    [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
    public void NativeC5AcceptsExactlyValidPhaseRange(int phase)
    {
        string world=World.Replace("\"ints\":[]","\"ints\":[{\"key\":\"c5_boss_phase\",\"value\":"+phase+"}]");
        Assert.That(Read(Save(world),"phase_"+phase),Is.True);
    }
    [TestCase(0)] [TestCase(5)] [TestCase(-1)]
    public void NativeC5RejectsInvalidPhases(int phase)
    {
        string world=World.Replace("\"ints\":[]","\"ints\":[{\"key\":\"c5_boss_phase\",\"value\":"+phase+"}]");
        Assert.That(Read(Save(world),"invalid_phase_"+phase),Is.False);
    }
    [Test]
    public void ExistingP4WithoutIntegersStillReads()
    { Assert.That(Read(Save(World,"c5_cp_altar"),"old_P4_no_ints"),Is.True); }
    [Test]
    public void BossAndEscapeCannotSkipPhaseOrVictoryRequirements()
    {
        Assert.That(Read(Save(World),"missing_phase"),Is.False);
        string phase3=World.Replace("\"ints\":[]","\"ints\":[{\"key\":\"c5_boss_phase\",\"value\":3}]");
        Assert.That(Read(Save(phase3,"c5_cp_escape"),"escape_before_victory"),Is.False);
        string bad=phase3.Replace("\"guardian_01\"","\"guardian_01\",\"c5_boss_hac_suong\"");
        Assert.That(Read(Save(bad,"c5_cp_escape"),"victory_before_phase4"),Is.False);
        Assert.That(Read(Save(bad.Replace("\"value\":3","\"value\":4"),"c5_cp_escape"),"valid_victory"),Is.True);
    }
    [Test]
    public void DuplicateAndUnknownIntegerKeysAreRejected()
    {
        string duplicate=World.Replace("\"ints\":[]","\"ints\":[{\"key\":\"c5_boss_phase\",\"value\":3},{\"key\":\"c5_boss_phase\",\"value\":4}]");
        Assert.That(Read(Save(duplicate),"duplicate_key"),Is.False);
        Assert.That(Read(Save(duplicate.Replace("c5_boss_phase","unknown_key")),"unknown_key"),Is.False);
    }
    [Test]
    public void IntegerExportRestoreReplacesStateAndNotifiesOnce()
    {
        var go=new GameObject("C5_Integer_Compatibility_Fixture");
        try
        {
            var world=go.AddComponent(Runtime("WorldStateStore"));var type=world.GetType();int events=0;
            type.GetEvent("Changed").AddEventHandler(world,new Action(()=>events++));
            type.GetMethod("SetInt").Invoke(world,new object[]{"c5_boss_phase",3});
            type.GetMethod("SetInt").Invoke(world,new object[]{"c5_boss_phase",3});Assert.That(events,Is.EqualTo(1));
            object snapshot=type.GetMethod("Export").Invoke(world,null);
            Assert.That(JsonUtility.ToJson(snapshot),Does.Contain("c5_boss_phase"));
            type.GetMethod("SetInt").Invoke(world,new object[]{"c5_boss_phase",4});int before=events;
            type.GetMethod("Restore").Invoke(world,new[]{snapshot});Assert.That(events,Is.EqualTo(before+1));
            Assert.That(type.GetMethod("GetInt").Invoke(world,new object[]{"c5_boss_phase",1}),Is.EqualTo(3));
            type.GetMethod("Restore").Invoke(world,new object[]{Activator.CreateInstance(Runtime("WorldSnapshot"))});
            Assert.That(type.GetMethod("GetInt").Invoke(world,new object[]{"c5_boss_phase",1}),Is.EqualTo(1));
        }
        finally { UnityEngine.Object.DestroyImmediate(go); }
    }
}
