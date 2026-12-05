#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Chapter05P6ContinueProbe : MonoBehaviour
{
    public const string Key="SonDoong.C5.P6ContinueProbe";
    const string Dir="docs/reports/C5_P6A_2026-11-12";
    [Serializable] sealed class Report
    {public string mode="Editor isolated native SaveAt/ReturnToMainMenu/GameSession.Continue; prior victory/ending1 is explicit test fixture, not P5 gameplay acceptance";public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),warnings=new List<string>();}
    readonly Report report=new Report();readonly Dictionary<string,string> hashes=new Dictionary<string,string>();bool finished,oldBackground;string file;bool initialValid;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install()
    {if(!SessionState.GetBool(Key,false)||SceneManager.GetActiveScene().path!=Chapter05EditorEntry.ScenePath)return;SessionState.SetBool(Key,false);var go=new GameObject("C5_P6_Continue_OptIn");DontDestroyOnLoad(go);go.AddComponent<Chapter05P6ContinueProbe>();}
    static string Hash(string p){if(!File.Exists(p))return null;using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p)));}
    void Awake(){oldBackground=Application.runInBackground;Application.runInBackground=true;foreach(var n in new[]{"save_v1.json","save_v1.json.bak","save_v1.json.tmp"}){string p=Path.Combine(Application.persistentDataPath,n);hashes[p]=Hash(p);}SaveService.ClearEditorContinueTestSlot();initialValid=SaveService.HasValidSave();Application.logMessageReceived+=Log;StartCoroutine(Run());}
    void Log(string t,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.errors.Add(t+"\n"+stack);else if(type==LogType.Warning)report.warnings.Add(t);}
    void Check(bool value,string label){(value?report.checks:report.failures).Add(label);}
    IEnumerator Wait(Func<bool> ready,string label){float end=Time.realtimeSinceStartup+25;while(!ready()&&Time.realtimeSinceStartup<end)yield return null;Check(ready(),label);}
    IEnumerator Run()
    {
        yield return Wait(()=>AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,"Direct C5 enters Playing");
        var progress=FindAnyObjectByType<Chapter05P5Progress>();var save=FindObjectsByType<SaveService>(FindObjectsInactive.Include).Single();var world=FindAnyObjectByType<WorldStateStore>();
        file="P6A_Continue_"+Guid.NewGuid().ToString("N")+".json";Check(progress.ConfigureEditorSaveSlot(file),"Unique instance writer slot selected");progress.EnsureServices();yield return Wait(()=>progress.IsReady,"Existing SaveService is ready");
        var fixture=(WorldSnapshot)typeof(Chapter05P4Probe).GetMethod("RelicFixture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        fixture.Get(StateSet.Puzzles).AddRange(new[]{"c5_relics_placed","c5_dai_van_dap","c5_pz_trong_bon_vanh"});fixture.Get(StateSet.Bosses).Add(Chapter05P5Progress.BossId);fixture.Get(StateSet.Flags).Add("ending_1_seen");fixture.ints.Add(new IntEntryDto{key=Chapter05P5Progress.PhaseKey,value=4});world.Restore(fixture);yield return null;
        Check(save.SaveAt("c5_cp_altar"),"Native schema4 ending fixture saves at altar");Check(SaveService.UseEditorContinueTestSlot(file),"Read hook accepts valid C5 slot only");
        var oldWorld=world;AppRoot.Instance.Session.ReturnToMainMenu();yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.MainMenuScene&&AppRoot.Instance.Session.State==GameSession.SessionState.MainMenu,"Native ReturnToMainMenu completes");
        Check(oldWorld==null,"Menu unloads old world");Check(GameSession.CanLoadScene("06_TrucLinhMach"),"Only appended C5 build entry is streamable");
        Check(SaveService.TryReadSaved(out SaveData disk)&&disk.chapterId=="c5"&&disk.checkpointId=="c5_cp_altar"&&disk.schemaVersion==4,"Static Continue reader resolves isolated schema4 altar save");
        Chapter05P6Entry.QueueEditorLoad(file,false);AppRoot.Instance.Session.Continue();
        yield return Wait(()=>SceneManager.GetActiveScene().name=="06_TrucLinhMach"&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,"Real GameSession.Continue returns to C5");
        world=FindAnyObjectByType<WorldStateStore>();save=FindObjectsByType<SaveService>(FindObjectsInactive.Include).Single();var motor=FindAnyObjectByType<PlayerMotor>();
        Check(world&&world.RestoreVersion>0&&world.Has(StateSet.Flags,"ending_1_seen"),"Continue restores snapshot into a new C5 world");Check(save.IsReady,"C5 bootstrap enables existing service before native restore");
        Check(Vector3.Distance(motor.transform.position,new Vector3(0,7.2f,89.5f))<.3f,"Continue positions An at Dan Dong Te altar checkpoint");
        Check(world.Has(StateSet.Bosses,Chapter05P5Progress.BossId)&&!world.Has(StateSet.Flags,"hidden_memory_ring"),"Boss victory restored without granting hidden ring");
        Check(AppRoot.Instance.Input.GameplayEnabled,"Native Continue restores Gameplay map");
        SaveService.ClearEditorContinueTestSlot();Check(SaveService.HasValidSave()==initialValid,"Clearing test read hook restores default C1/C2 save routing");Finish();
    }
    void Finish(){if(finished)return;finished=true;SaveService.ClearEditorContinueTestSlot();foreach(var pair in hashes)Check(Hash(pair.Key)==pair.Value,"Personal save unchanged: "+Path.GetFileName(pair.Key));Application.logMessageReceived-=Log;Application.runInBackground=oldBackground;SessionState.SetBool(Key,false);File.WriteAllText(Dir+"/ContinuePlayMode.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;}
    void OnDestroy(){if(!finished)Finish();}
}
#endif
