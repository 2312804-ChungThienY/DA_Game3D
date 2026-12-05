using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class Chapter05P1SaveCompatibilityTests
{
    static Type Runtime(string n) => AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(n)).First(t=>t!=null);
    static bool Read(bool answered,bool claimed,bool firstTry=false,string scene="06_TrucLinhMach")
    {
        string sets="{\"set\":\"Flags\",\"ids\":[\"equipment_lantern\"]},{\"set\":\"Lore\",\"ids\":[\"c5_lore_p1\"]}";
        if(answered)sets+=",{\"set\":\"QuizAnswered\",\"ids\":[\"c5_qz_p1\"]}";
        if(claimed)sets+=",{\"set\":\"Pickups\",\"ids\":[\"c5_ped_p1\"]}";
        if(firstTry)sets+=",{\"set\":\"QuizFirstTry\",\"ids\":[\"c5_qz_p1\"]}";
        string json="{\"schemaVersion\":4,\"chapterId\":\"c5\",\"sceneName\":\""+scene+"\",\"checkpointId\":\"c5_cp_start\",\"inventory\":[],\"world\":{\"sets\":["+sets+"],\"ints\":[]}}";
        string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../SourceAssets/TestSaves/C5_P4/P1_Compatibility_"+Guid.NewGuid().ToString("N")+".json"));
        File.WriteAllText(path,json);object[] args={path,null};
        bool valid=(bool)Runtime("SaveService").GetMethod("TryRead",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
        if(valid)Assert.That(args[1].GetType().GetField("schemaVersion").GetValue(args[1]),Is.EqualTo(4));
        return valid;
    }
    [TestCase(false,false,true)] [TestCase(true,false,true)]
    [TestCase(false,true,false)] [TestCase(true,true,true)]
    public void P1ClaimRequiresAnsweredQuizAndDoesNotRequireC3C4(bool answered,bool claimed,bool valid)
    {Assert.That(Read(answered,claimed),Is.EqualTo(valid));}
    [Test] public void P1FirstTryRequiresAnsweredQuiz()
    {Assert.That(Read(false,false,true),Is.False);Assert.That(Read(true,true,true),Is.True);}
    [Test] public void P1CheckpointCannotBelongToC1()
    {Assert.That(Read(false,false,false,"02_HangLinhMach"),Is.False);}
}
