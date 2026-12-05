using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class Chapter05P6SaveCompatibilityTests
{
    static Type Runtime(string n)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(n)).First(t=>t!=null);
    static string Prior=>(string)typeof(Chapter05P5StateCompatibilityTests).GetProperty("World",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
    static string Save(bool boss,string flag,bool ring)
    {
        string w=Prior.Replace("\"ints\":[]","\"ints\":[{\"key\":\"c5_boss_phase\",\"value\":4}]");
        if(boss)w=w.Replace("\"guardian_01\"","\"guardian_01\",\"c5_boss_hac_suong\"");
        if(flag!=null)w=w.Replace("\"equipment_lantern\"","\"equipment_lantern\",\""+flag+"\"");
        if(ring)w=w.Replace("\"equipment_lantern\"","\"equipment_lantern\",\"hidden_memory_ring\"").Replace("\"c5_dai_van_dap\"","\"c5_dai_van_dap\",\"c5_qz_coi_nguon\"");
        return "{\"schemaVersion\":4,\"chapterId\":\"c5\",\"sceneName\":\"06_TrucLinhMach\",\"checkpointId\":\"c5_cp_altar\",\"inventory\":[],\"world\":"+w+"}";
    }
    static string Write(string json)
    {
        string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../SourceAssets/TestSaves/C5_P4/"));Directory.CreateDirectory(dir);
        string path=Path.Combine(dir,"P6_Compatibility_"+Guid.NewGuid().ToString("N")+".json");File.WriteAllText(path,json);return path;
    }
    static bool Read(string path)=>(bool)Runtime("SaveService").GetMethod("TryRead",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{path,null});
    [TestCase(true,"ending_1_seen",false,true)]
    [TestCase(false,"ending_1_seen",false,false)]
    [TestCase(true,"ending_2_seen",false,false)]
    [TestCase(true,"ending_2_seen",true,true)]
    [TestCase(true,null,false,true)]
    public void NativeEndingSaveEnforcesPrerequisitesWithoutSchemaChange(bool boss,string flag,bool ring,bool expected)
    {Assert.That(Read(Write(Save(boss,flag,ring))),Is.EqualTo(expected));}
    [Test] public void ContinueHookAcceptsOnlyValidC5AndCannotEscapeFixtureDirectory()
    {
        var t=Runtime("SaveService");var use=t.GetMethod("UseEditorContinueTestSlot");var clear=t.GetMethod("ClearEditorContinueTestSlot");
        try
        {
            Assert.That(use.Invoke(null,new object[]{"../save_v1.json"}),Is.False);
            string bad=Write("{}");Assert.That(use.Invoke(null,new object[]{Path.GetFileName(bad)}),Is.False);
            string c1=Write("{\"version\":1,\"checkpointId\":\"cp_trai\",\"hasLantern\":true}");
            Assert.That(Read(c1),Is.True);Assert.That(use.Invoke(null,new object[]{Path.GetFileName(c1)}),Is.False,"legacy C1 cannot select test Continue routing");
            string valid=Write(Save(true,"ending_1_seen",false));Assert.That(use.Invoke(null,new object[]{Path.GetFileName(valid)}),Is.True);
            object[] args={null};Assert.That(t.GetMethod("TryReadSaved").Invoke(null,args),Is.True);
            Assert.That(args[0].GetType().GetField("checkpointId").GetValue(args[0]),Is.EqualTo("c5_cp_altar"));
            File.WriteAllText(valid,File.ReadAllText(c1));Assert.That(t.GetMethod("TryReadSaved").Invoke(null,new object[]{null}),Is.False,"a replaced C1 file cannot retain C5 routing");
        }
        finally{clear.Invoke(null,null);}
    }
    [Test] public void BuildSettingsKeepOriginalSceneOrderAndAppendOnlyC5()
    {
        string[] expected={"00_Boot","01_MainMenu","02_HangLinhMach","03_GiengTroiChimLac","06_TrucLinhMach"};
        Assert.That(EditorBuildSettings.scenes.Select(s=>Path.GetFileNameWithoutExtension(s.path)),Is.EqualTo(expected));
        Assert.That(EditorBuildSettings.scenes.All(s=>s.enabled),Is.True);
    }
}
