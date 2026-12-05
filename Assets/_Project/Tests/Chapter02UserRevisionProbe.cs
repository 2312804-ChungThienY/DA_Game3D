#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Explicitly armed Editor regression. Never runs during normal play or in a build.
public sealed class Chapter02UserRevisionProbe : MonoBehaviour
{
    [Serializable] class Report
    {
        public string environment="Unity 6000.4.8f1 Editor Play Mode; direct production interaction APIs; C1 progression fixture, AI isolated. Not keyboard Q/E or a full chapter playthrough.";
        public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),skipped=new List<string>();
    }
    readonly Report report=new Report();
    string[] paths;byte[][] original;bool finished,oldBackground;float began;
    static T Find<T>()where T:Component=>FindAnyObjectByType<T>();
    static T[] All<T>()where T:Component=>FindObjectsByType<T>(FindObjectsInactive.Include);
    static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    static byte[] Bytes(string p)=>File.Exists(p)?File.ReadAllBytes(p):null;
    static bool Same(byte[] a,byte[] b)=>a==null?b==null:b!=null&&a.SequenceEqual(b);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Init()
    {
        if(!SessionState.GetBool("SonDoong.C2UserRevisionProbe",false))return;
        SessionState.SetBool("SonDoong.C2UserRevisionProbe",false);
        var g=new GameObject("C2UserRevisionProbe");DontDestroyOnLoad(g);g.AddComponent<Chapter02UserRevisionProbe>();
    }
    void Awake()
    {
        oldBackground=Application.runInBackground;Application.runInBackground=true;began=Time.realtimeSinceStartup;
        var p=Path.Combine(Application.persistentDataPath,"save_v1.json");paths=new[]{p,p+".bak",p+".tmp"};original=paths.Select(Bytes).ToArray();
        var dir="Logs/C2UserRevisionSaveBackup_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff");Directory.CreateDirectory(dir);
        for(int i=0;i<3;i++)if(original[i]!=null)File.WriteAllBytes(dir+"/"+i+".original",original[i]);
        Application.logMessageReceived+=Log;SceneManager.sceneLoaded+=Loaded;
    }
    void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.errors.Add(message);}
    void Loaded(Scene s,LoadSceneMode mode)=>Isolate();
    void Isolate(){foreach(var c in All<EnemyBrain>())c.enabled=false;foreach(var c in All<ThrowerBrain>())c.enabled=false;foreach(var c in All<ArenaGate>())c.enabled=false;foreach(var c in All<CheckpointTrigger>())c.enabled=false;foreach(var c in All<BossChimLac>())c.enabled=false;}
    void Check(bool condition,string label){if(!condition)throw new InvalidOperationException(label);report.checks.Add(label);}
    void Update(){if(!finished&&Time.realtimeSinceStartup-began>100){report.failures.Add("Regression exceeded 100 seconds.");Finish();}}
    IEnumerator Wait(Func<bool> ready,float seconds,string label)
    {float end=Time.realtimeSinceStartup+seconds;while(!ready()&&Time.realtimeSinceStartup<end)yield return null;Check(ready(),label);}
    IEnumerator Start()
    {
        var stack=new Stack<IEnumerator>();stack.Push(Run());
        while(stack.Count>0)
        {
            bool more=false;object next=null;Exception failure=null;
            try{more=stack.Peek().MoveNext();if(more)next=stack.Peek().Current;}catch(Exception e){failure=e;}
            if(failure!=null){report.failures.Add(failure.ToString());break;}
            if(!more){stack.Pop();continue;}if(next is IEnumerator nested)stack.Push(nested);else yield return next;
        }
        Finish();
    }
    IEnumerator Ready()
    {
        yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.SecondChapterScene&&AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing&&Find<SaveService>()?.IsReady==true,35,"C2 session/save service ready");
        Isolate();yield return null;
    }
    IEnumerator Run()
    {
        yield return Ready();
        var world=Find<WorldStateStore>();var inventory=Find<InventoryService>();var player=Find<PlayerMotor>();
        world.Restore(new WorldSnapshot());inventory.Restore(new List<InventorySlotDto>());
        foreach(string id in new[]{WorldStateStore.DrumA,WorldStateStore.DrumB,WorldStateStore.DrumC})world.TryAdd(StateSet.Fragments,id);
        foreach(string id in new[]{WorldStateStore.DrumPuzzleId,WorldStateStore.MirrorPuzzleId,WorldIds.RelicRestoredC1})world.TryAdd(StateSet.Puzzles,id);
        world.TryAdd(StateSet.Seals,WorldIds.SealGarden);world.TryAdd(StateSet.Doors,WorldIds.DoorKimQuy);world.TryAdd(StateSet.Bosses,WorldIds.GuardianBoss);
        world.TryAdd(StateSet.Flags,WorldIds.FlagLantern);world.TryAdd(StateSet.Abilities,WorldIds.MovementKit);world.TryAdd(StateSet.Abilities,WorldIds.AbilityWind);Find<LanternController>().ApplySavedState(true);
        Check(All<ItemPickup>().Length==12&&All<LoreStele>().Length==5&&All<WindColumn>().Length==7,"Runtime counts: 12 herbs, five steles, seven unchanged winds");
        var leaf=All<ItemPickup>().Single(p=>Field<string>(p,"pickupId")=="c2_pickup_la_cam_05");var mushroom=All<ItemPickup>().Single(p=>Field<string>(p,"pickupId")=="c2_pickup_linh_chi_02");
        leaf.Interact(player.gameObject);mushroom.Interact(player.gameObject);
        Check(!leaf.gameObject.activeSelf&&!mushroom.gameObject.activeSelf&&inventory.Count(InventoryService.LaCam)==1&&inventory.Count(InventoryService.LinhChi)==1,"New herb interactions grant exactly one each and hide claimed objects");
        var beforeCraft=paths.Select(Bytes).ToArray();var ui=All<InventoryPanel>().Single();ui.Open();yield return null;
        Check(ui.IsOpen&&AppRoot.Instance.Session.State==GameSession.SessionState.InMenu,"Inventory opens and pauses gameplay");
        Field<Button>(ui,"craftPotionButton").onClick.Invoke();
        Check(inventory.Count(InventoryService.ThuocMau)==1&&inventory.Count(InventoryService.LaCam)==0&&inventory.Count(InventoryService.LinhChi)==0,"Wired craft button atomically consumes 1+1 and creates one FirstAidKit");
        Check(!ui.TryCraftPotion()&&inventory.Count(InventoryService.ThuocMau)==1,"Immediate repeat cannot grant a duplicate");
        Check(paths.Select((p,i)=>Same(Bytes(p),beforeCraft[i])).All(x=>x),"Crafting does not write primary, backup or temporary save");
        yield return new WaitForSecondsRealtime(.4f);ScreenCapture.CaptureScreenshot("docs/images/c2-revision-inventory-2026-11-08.png");yield return null;
        ui.Close();yield return null;
        if(Application.isFocused)
        {
            var vitals=Find<PlayerVitals>();vitals.TryTakeDamage(new DamageInfo(null,45,DamageTeam.Enemy));float health=vitals.CurrentHealth;
            yield return new WaitForSeconds(.3f); // Respect the production hurt/interact lock.
            Check(Find<PotionUser>().TryUsePotion()&&Mathf.Approximately(vitals.CurrentHealth,health+35)&&inventory.Count(InventoryService.ThuocMau)==0,"Production potion-use command consumes one FirstAidKit and heals 35");
            inventory.TryAdd(InventoryService.ThuocMau,1);
            Check(!Find<PotionUser>().TryUsePotion()&&inventory.Count(InventoryService.ThuocMau)==1,"Existing heal cooldown blocks repeat use without consuming");
        }
        else
        {
            Check(!Find<PotionUser>().TryUsePotion()&&inventory.Count(InventoryService.ThuocMau)==1,"Unfocused Editor correctly blocks consumable use without consuming");
            report.skipped.Add("Healing 35 and live-use cooldown: Unity never obtained OS focus. Production PlayerActionState focus guard retained; Q keyboard was not simulated.");
        }
        var door=Find<RequirementDoor>();var gate=Find<DoubleLeafGate>();var blocker=Field<Collider>(gate,"blocker");
        door.Interact(player.gameObject);Check(!door.IsOpen&&blocker.enabled,"Progression gate stays closed when fragments/tool are missing");
        foreach(string id in new[]{"c2_frag_1","c2_frag_2","c2_frag_3"})world.TryAdd(StateSet.Fragments,id);world.TryAdd(StateSet.BossTools,"c2_tool_long_gio_lon");
        door.Interact(player.gameObject);Check(door.IsOpen&&blocker.enabled&&!gate.IsFullyOpen,"Valid opening commits the saved door state while collider waits for animation");
        yield return new WaitForSeconds(.8f);Check(!gate.IsFullyOpen&&blocker.enabled&&Quaternion.Angle(Field<Transform>(gate,"leftLeaf").localRotation,Quaternion.identity)>5f,"Both leaves swing gradually into the arena rather than disappearing instantly");
        yield return new WaitForSeconds(2.2f);Check(gate.IsFullyOpen&&!blocker.enabled,"At 2.8 seconds doorway collider releases");
        Check(SaveService.TryReadSaved(out var saved)&&saved.sceneName==GameSession.SecondChapterScene,"Native progression-door save reads successfully");
        AppRoot.Instance.Session.Continue();yield return null;yield return Ready();
        world=Find<WorldStateStore>();inventory=Find<InventoryService>();
        Check(Find<DoubleLeafGate>().IsFullyOpen&&!Field<Collider>(Find<DoubleLeafGate>(),"blocker").enabled,"Native Continue restores open leaves instantly with a clear doorway");
        Check(world.Has(StateSet.Pickups,"c2_pickup_la_cam_05")&&world.Has(StateSet.Pickups,"c2_pickup_linh_chi_02")&&inventory.Count(InventoryService.ThuocMau)==1,"Native Continue retains active herb claims and crafted consumable");
        var altar=Find<RelicAltar>();altar.Interact(Find<PlayerMotor>().gameObject);Check(!altar.IsRestored,"Final altar rejects restoration before the bird is defeated");
        world.TryAdd(StateSet.Bosses,"c2_boss_chim_lac");altar.Interact(Find<PlayerMotor>().gameObject);
        Check(altar.IsRestored&&!world.Has(StateSet.Puzzles,"c2_linhthan_done"),"Boss-defeated fixture unlocks original restoration; final quiz is still required");
    }
    void Finish()
    {
        if(finished)return;finished=true;Time.timeScale=1;
        try{for(int i=0;i<3;i++){if(original[i]!=null)File.WriteAllBytes(paths[i],original[i]);else if(File.Exists(paths[i]))File.Delete(paths[i]);}Check(paths.Select((p,i)=>Same(Bytes(p),original[i])).All(x=>x),"Personal primary, backup and temporary saves restored byte-for-byte");}
        catch(Exception e){report.failures.Add("Save restore: "+e);}
        Application.runInBackground=oldBackground;Application.logMessageReceived-=Log;SceneManager.sceneLoaded-=Loaded;
        Directory.CreateDirectory("docs/reports");File.WriteAllText("docs/reports/C2_UserRevision_PlayMode_2026-11-08.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
}
#endif
