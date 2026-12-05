#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public sealed class Chapter05P5Probe : MonoBehaviour
{
    public const string RequestKey="SonDoong.C5.P5AProbe";
    const string ReportPath="docs/reports/C5_P5A_2026-11-12/P5PlayMode.json";
    [Serializable] sealed class Report
    {
        public string mode="Unity 6000.4.8f1 Editor Play Mode; real EnemyHealth/BossBase filters/native SaveService/scene reload/input; four phase mechanics replaced ONLY by opt-in RAM lifecycle fixtures; not complete combat or Earth/Water acceptance";
        public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),warnings=new List<string>(),expectedErrors=new List<string>(),notes=new List<string>();
    }
    readonly Report report=new Report(); readonly Dictionary<string,string> personal=new Dictionary<string,string>();
    WorldStateStore world;SaveService save;Chapter05P5Progress progress;Chapter05P5Arena arena;BossHacSuongVuong boss;PlayerMotor motor;PlayerVitals vitals;
    Keyboard keyboard,oldKeyboard;Mouse mouse,oldMouse;InputActionAsset actions;UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices;
    bool finished,oldBackground,expectedIo;float lastProgress;string fileName,slot;
    MethodInfo consoleSetFlag;object errorPauseFlag;bool originalErrorPause;
    static T Get<T>(object o,string field)=>(T)o.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    static string Hash(string p){if(!File.Exists(p))return null;using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(p)));}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if(!SessionState.GetBool(RequestKey,false)||SceneManager.GetActiveScene().path!=Chapter05EditorEntry.ScenePath)return;
        SessionState.SetBool(RequestKey,false);var go=new GameObject("C5_P5A_OptIn_LifecycleFixture");DontDestroyOnLoad(go);go.AddComponent<Chapter05P5Probe>();
    }
    void Awake()
    {
        oldBackground=Application.runInBackground;Application.runInBackground=true;lastProgress=Time.realtimeSinceStartup;
        var console=typeof(Editor).Assembly.GetType("UnityEditor.ConsoleWindow",true);var flags=console.GetNestedType("ConsoleFlags",BindingFlags.Public|BindingFlags.NonPublic);errorPauseFlag=Enum.Parse(flags,"ErrorPause");
        var bindings=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;originalErrorPause=(bool)console.GetMethod("HasFlag",bindings).Invoke(null,new[]{errorPauseFlag});consoleSetFlag=console.GetMethod("SetFlag",bindings);consoleSetFlag.Invoke(null,new object[]{errorPauseFlag,false});
        fileName="P5A_"+Guid.NewGuid().ToString("N")+".json";slot=Path.GetFullPath(Path.Combine(Application.dataPath,"../SourceAssets/TestSaves/C5_P4/",fileName));
        foreach(string n in new[]{"save_v1.json","save_v1.json.bak","save_v1.json.tmp"}){string p=Path.Combine(Application.persistentDataPath,n);personal[p]=Hash(p);}
        Application.logMessageReceived+=Log;StartCoroutine(Run());
    }
    void Log(string text,string trace,LogType type)
    {
        if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){if(expectedIo&&text.StartsWith("Không lưu được"))report.expectedErrors.Add(text);else report.errors.Add(text+"\n"+trace);}
        else if(type==LogType.Warning)report.warnings.Add(text);
    }
    void Check(bool value,string label){lastProgress=Time.realtimeSinceStartup;(value?report.checks:report.failures).Add(label);}
    void Update(){if(!finished&&Time.realtimeSinceStartup-lastProgress>90){Check(false,"P5 probe stalled");Finish();}}
    IEnumerator Wait(Func<bool> condition,float timeout,string label){float end=Time.realtimeSinceStartup+timeout;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Check(condition(),label);}
    void Bind()
    {
        world=FindAnyObjectByType<WorldStateStore>();save=FindObjectsByType<SaveService>(FindObjectsInactive.Include).Single();progress=FindAnyObjectByType<Chapter05P5Progress>();arena=FindAnyObjectByType<Chapter05P5Arena>();boss=FindObjectsByType<BossHacSuongVuong>(FindObjectsInactive.Include).Single();motor=FindAnyObjectByType<PlayerMotor>();vitals=motor.GetComponent<PlayerVitals>();
    }
    void InstallMechanicFixture()
    {
        foreach(var existing in Get<HacSuongPhaseMechanic[]>(boss,"phaseMechanics")) if(existing) existing.LeavePhase();
        var fixtures=new HacSuongPhaseMechanic[4];for(int i=0;i<4;i++)fixtures[i]=boss.gameObject.AddComponent<Chapter05P5FixtureMechanic>();
        typeof(BossHacSuongVuong).GetField("phaseMechanics",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(boss,fixtures);
        report.notes.Add("Four opt-in phase slots allow damage only for lifecycle tests. No attacks, Earth/Water or production fixture saved.");
    }
    WorldSnapshot FullP4Fixture()
    {
        var s=new WorldSnapshot();
        s.sets.Add(new StringSetDto{set="Flags",ids=new List<string>{WorldIds.FlagLantern,"hidden_memory_ring"}});
        s.sets.Add(new StringSetDto{set="Seals",ids=new List<string>{WorldIds.SealGarden}});
        s.sets.Add(new StringSetDto{set="Fragments",ids=new List<string>{WorldStateStore.DrumA,WorldStateStore.DrumB,WorldStateStore.DrumC}});
        s.sets.Add(new StringSetDto{set="Puzzles",ids=new List<string>{WorldStateStore.DrumPuzzleId,WorldStateStore.MirrorPuzzleId,WorldIds.RelicRestoredC1,"c2_relic_restored","c2_linhthan_done","c3_relic_restored","c4_relic_restored","c5_relics_placed","c5_dai_van_dap","c5_pz_trong_bon_vanh","c5_qz_coi_nguon"}});
        s.sets.Add(new StringSetDto{set="Doors",ids=new List<string>{WorldIds.DoorKimQuy}});
        s.sets.Add(new StringSetDto{set="Bosses",ids=new List<string>{WorldIds.GuardianBoss,"c2_boss_chim_lac"}});
        s.sets.Add(new StringSetDto{set="Abilities",ids=new List<string>{WorldIds.MovementKit}});
        s.sets.Add(new StringSetDto{set="QuizAnswered",ids=new List<string>{"c5_qz_dai_1","c5_qz_dai_2","c5_qz_dai_3","c5_qz_dai_4","c5_qz_dai_5","c5_qz_coi_nguon_1","c5_qz_coi_nguon_2"}});
        return s;
    }
    IEnumerator Focus()
    {
        float end=Time.realtimeSinceStartup+20,next=0;
        while((!Application.isFocused||!AppRoot.Instance.Input.GameplayActive)&&Time.realtimeSinceStartup<end)
        {if(Time.realtimeSinceStartup>next){EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();next=Time.realtimeSinceStartup+1;}yield return null;}
        Check(AppRoot.Instance.Input.GameplayActive,"Real InputReader focus guard remains active");
    }
    IEnumerator Walk(float seconds,Key key)
    {
        float end=Time.time+seconds;while(Time.time<end){InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));yield return null;}InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;yield return null;
    }
    bool Damage(float value,DamageTeam team=DamageTeam.Player)=>boss.Health.TryTakeDamage(new DamageInfo(gameObject,value,team));
    SaveData Disk()=>JsonUtility.FromJson<SaveData>(File.ReadAllText(slot));
    IEnumerator ReachNextPhase(int next)
    {
        Check(Damage(120),"EnemyHealth accepts lethal phase hit "+boss.Phase);
        Check(boss.Flow.State==HacSuongPhaseFlow.PhaseState.Transition&&!world.Has(StateSet.Bosses,Chapter05P5Progress.BossId),"Depletion starts transition without BossBase victory/hide");
        Check(!Damage(999)&&boss.gameObject.activeSelf,"Transition invulnerable; actor not hidden by shared OnDied");
        yield return Wait(()=>boss.Phase==next,5,"Transition commits phase "+next);
        Check(boss.Health.Current==120&&progress.SavedPhase==next,"Phase "+next+" begins at full 120HP and matching world integer");
        Check(Disk().world.ints.Single(i=>i.key==Chapter05P5Progress.PhaseKey).value==next,"Native disk phase "+next+" retained");
    }
    IEnumerator Run()
    {
        yield return Wait(()=>AppRoot.Instance&&AppRoot.Instance.Input.IsReady&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,20,"C5 Editor reaches Playing");Bind();
        Check(!save.IsReady&&!boss.gameObject.activeSelf,"P1 entry leaves P5/save services dormant");
        Check(!arena.TryEnter()&&progress.SavedPhase==0&&!File.Exists(slot),"P5 cannot start or save without P4 ring prerequisite");
        Check(!world.Has(StateSet.Puzzles,"c3_relic_restored")&&!world.Has(StateSet.Puzzles,"c4_relic_restored"),"Production scene grants no C3/C4 completion");
        Check(progress.ConfigureEditorSaveSlot(fileName),"P5 fixture selects unique isolated slot before service Start");progress.EnsureServices();yield return Wait(()=>progress.IsReady,10,"Existing P4 SaveService ready for native P5 transactions");
        oldKeyboard=Keyboard.current;oldMouse=Mouse.current;keyboard=InputSystem.AddDevice<Keyboard>("C5P5Keyboard");mouse=InputSystem.AddDevice<Mouse>("C5P5Mouse");keyboard.MakeCurrent();mouse.MakeCurrent();actions=InputSystem.actions;oldDevices=actions.devices;actions.devices=new InputDevice[]{keyboard,mouse};
        world.Restore(FullP4Fixture());yield return null;
        Check(boss.Health.Max==120&&boss.Health.Current==120,"Existing EnemyHealth uses dedicated 120HP definition");
        motor.Teleport(new Vector3(0,7.2f,104.6f),Quaternion.identity);motor.GetComponent<PlayerCameraController>().SetAngles(0,0);yield return Focus();yield return Walk(1.8f,Key.W);
        Check(arena.IsEngaged&&boss.IsActive&&progress.SavedPhase==1,"Real W crosses checkpoint and arena trigger; native phase1 starts");
        Check(motor.transform.position.z>107.6f,"Back gate closes only after player is safely inside");
        Check(Get<GameObject>(arena,"gateBehind").activeSelf&&Get<GameObject>(arena,"gateNorth").activeSelf,"Both arena gates locked during fight");
        yield return Walk(1.2f,Key.S);Check(motor.transform.position.z>=107.4f,"Real reverse movement collides with back gate");
        Check(!Damage(120)&&boss.Health.Current==120&&boss.HasCurrentMechanic,"Production phase1 shield blocks damage before Focus");
        InstallMechanicFixture();boss.ResetBoss(); // Base reset calls C5 OnReset, then re-enter via the director.
        save.LoadGame();yield return null;Bind();InstallMechanicFixture();
        motor.Teleport(new Vector3(0,7.2f,109.5f),Quaternion.identity);yield return null;
        if(!arena.IsEngaged)Check(arena.TryEnter(),"Lifecycle fixture explicitly re-enters arena");
        Check(!Damage(10,DamageTeam.Enemy)&&!Damage(float.NaN)&&!Damage(-1),"EnemyHealth rejects wrong team and invalid damage");
        Check(Damage(20)&&boss.Health.Current==100,"Real damage reduces only current phase HP");
        Check(!world.Has(StateSet.Bosses,Chapter05P5Progress.BossId)&&!progress.SaveVictory()&&!progress.SaveNextPhase(4),"Cannot grant victory or skip directly to phase4");
        Check(!progress.SaveNextPhase(2)&&progress.SavedPhase==1,"Adapter cannot advance a living phase through a direct call");
        Check(Damage(100),"Phase1 HP can reach zero through EnemyHealth");
        float beforePause=boss.Flow.TransitionRemaining;AppRoot.Instance.Session.Pause();yield return new WaitForSecondsRealtime(.25f);
        Check(boss.Flow.TransitionRemaining==beforePause&&!Damage(1),"Pause freezes transition and damage");AppRoot.Instance.Session.Resume();
        yield return new WaitForSeconds(2.6f);Check(boss.Phase==1&&!world.Has(StateSet.Bosses,Chapter05P5Progress.BossId),"Before 3 seconds phase1 persists and boss is not defeated");
        yield return Wait(()=>boss.Phase==2,2,"Three-second transition reaches phase2");Check(boss.Health.Current==120&&progress.SavedPhase==2,"Phase2 reset/full HP and world phase committed");
        // Force transition save failure; phase2 remains the last committed phase.
        Check(Damage(120),"Phase2 depletes");string oldHash=Hash(slot);expectedIo=true;
        using(var locked=new FileStream(slot+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
        {yield return Wait(()=>boss.Flow.State==HacSuongPhaseFlow.PhaseState.AwaitingPhaseSave,5,"Failed phase save enters retry state");}
        expectedIo=false;EditorApplication.isPaused=false;
        Check(progress.SavedPhase==2&&boss.Phase==2&&Hash(slot)==oldHash&&!Damage(10),"Save failure rolls back phase3; old disk retained and boss invulnerable");
        Check(arena.SavePending&&Get<GameObject>(arena,"retryInteraction").activeSelf,"Failed phase exposes C5 retry interaction");
        Get<GameObject>(arena,"retryInteraction").GetComponent<Chapter05P5SaveRetry>().Interact(motor.gameObject);
        Check(boss.Phase==3&&progress.SavedPhase==3&&boss.Health.Current==120&&!arena.SavePending,"Retry commits phase3 exactly once at full HP");
        var phase3Disk=Disk();Check(phase3Disk.schemaVersion==4&&phase3Disk.checkpointId==Chapter05P5Progress.BossCheckpoint&&phase3Disk.world.ints.Single().value==3,"Native schema4 checkpoint contains phase3");
        Check(Get<GameObject[]>(arena,"supportMarkers").Select(x=>x.activeSelf).SequenceEqual(new[]{true,true,true,false}),"Phase3 restores cumulative support markers1-3 only");
        Check(Damage(37)&&boss.Health.Current==83,"Phase3 damage remains temporary");
        int oldBossId=boss.GetInstanceID(),oldWorldId=world.GetInstanceID();vitals.Kill();yield return Wait(()=>!arena,15,"Existing C5 Entry unloads scene after actual player death");
        yield return Wait(()=>FindAnyObjectByType<Chapter05P5Arena>()&&!FindAnyObjectByType<Chapter05P5Arena>().ResumeInProgress&&FindAnyObjectByType<Chapter05P5Progress>().IsReady,20,"P5 isolated native restore finishes after scene reload");Bind();
        Check(world.GetInstanceID()!=oldWorldId&&boss.GetInstanceID()!=oldBossId,"Death created fresh world/boss scene objects, not an in-memory HP reset");
        Check(boss.Phase==3&&progress.SavedPhase==3&&boss.Health.Current==120&&!vitals.IsDead&&vitals.CurrentHealth==vitals.MaxHealth,"Death in phase3 respawns at saved phase3 with full phase/player HP");
        Check(Vector3.Distance(motor.transform.position,new Vector3(0,7.2f,105.5f))<.2f,"Respawn uses c5_cp_boss spawn");
        Check(world.Has(StateSet.Flags,"hidden_memory_ring")&&!world.Has(StateSet.Bosses,Chapter05P5Progress.BossId),"P4 hidden ring survives P5 death; boss victory remains absent");
        Check(!arena.IsEngaged&&!Get<GameObject>(arena,"gateBehind").activeSelf&&Get<GameObject>(arena,"gateNorth").activeSelf,"Respawn unlocks entrance and waits for arena re-entry");
        Check(!Get<HacSuongPhaseMechanic[]>(boss,"phaseMechanics").Any(m=>m is Chapter05P5FixtureMechanic)&&!Get<HacSuongPhaseMechanic[]>(boss,"phaseMechanics")[2]&&!Get<HacSuongPhaseMechanic[]>(boss,"phaseMechanics")[3],"Scene reload discards all Editor fixtures; phase3/4 remain missing");InstallMechanicFixture();
        motor.Teleport(new Vector3(0,7.2f,109.5f),Quaternion.identity);yield return null;if(!arena.IsEngaged)Check(arena.TryEnter(),"Phase3 restarts only on new arena entry");
        Check(boss.Phase==3&&boss.IsActive,"Resumed fight starts phase3, not phase1");yield return ReachNextPhase(4);
        Check(!progress.IsDefeated&&Get<GameObject>(arena,"gateNorth").activeSelf,"Completing phase3 still does not mark whole boss defeated");
        Check(!progress.SaveVictory()&&!progress.IsDefeated,"Adapter cannot commit victory while phase4 still has HP");
        // Victory save failure must keep the north gate locked and old phase4 disk.
        oldHash=Hash(slot);expectedIo=true;
        using(var locked=new FileStream(slot+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))Check(Damage(120),"Final-phase health depletes");
        expectedIo=false;EditorApplication.isPaused=false;
        Check(boss.Flow.State==HacSuongPhaseFlow.PhaseState.AwaitingVictorySave&&!progress.IsDefeated&&Hash(slot)==oldHash,"Final save failure rolls back victory and preserves old phase4 save");
        Check(Get<GameObject>(arena,"gateNorth").activeSelf&&arena.SavePending,"North gate remains locked until successful final commit");
        Check(arena.RetrySave(),"Final native victory save retries successfully");
        Check(progress.IsDefeated&&world.Has(StateSet.Bosses,Chapter05P5Progress.BossId)&&!boss.gameObject.activeSelf&&!boss.IsActive,"Only successful phase4 completion marks victory and hides boss");
        Check(!Get<GameObject>(arena,"gateNorth").activeSelf&&!Get<GameObject>(arena,"gateBehind").activeSelf,"Successful victory opens both gates");
        var win=Disk();Check(win.schemaVersion==4&&win.chapterId=="c5"&&win.checkpointId==Chapter05P5Progress.EscapeCheckpoint&&win.world.ints.Single().value==4&&win.world.Get(StateSet.Bosses).Contains(Chapter05P5Progress.BossId),"Native victory save contains phase4/boss flag/escape checkpoint");
        string wonHash=Hash(slot);Check(!arena.RetrySave()&&Hash(slot)==wonHash,"Replay cannot save or award victory twice");
        save.ApplySnapshot(phase3Disk);yield return null;
        Check(!progress.IsDefeated&&boss.gameObject.activeSelf&&boss.Phase==3&&boss.Health.Current==120&&Get<GameObject>(arena,"gateNorth").activeSelf,"Restoring an earlier native phase snapshot revives boss correctly after victory");
        save.LoadGame();yield return null;Check(progress.IsDefeated&&!boss.gameObject.activeSelf,"Native load of victory hides boss again");
        EditorSceneManager.LoadSceneInPlayMode(Chapter05EditorEntry.ScenePath,new LoadSceneParameters(LoadSceneMode.Single));yield return null;yield return null;Bind();
        Check(progress.ConfigureEditorSaveSlot(fileName),"Fresh scene configures same isolated P5 slot");progress.EnsureServices();yield return Wait(()=>progress.IsReady,10,"Fresh native service ready");Check(progress.LoadSavedCheckpoint(),"Fresh scene reads native victory from disk");yield return null;
        Check(progress.IsDefeated&&progress.SavedPhase==4&&!boss.gameObject.activeSelf&&!Get<GameObject>(arena,"gateNorth").activeSelf,"Fresh scene restores phase4 victory/gate state");
        Check(boss.Phase==4&&boss.Flow.State==HacSuongPhaseFlow.PhaseState.Defeated,"Inactive boss in fresh victory scene still restores explicit Defeated phase4 state");
        Check(Vector3.Distance(motor.transform.position,new Vector3(0,7.2f,130.5f))<.2f,"Victory load uses registered escape save point without starting P6");
        Check(!world.Has(StateSet.Abilities,WorldIds.AbilityEarth)&&!world.Has(StateSet.Abilities,WorldIds.AbilityWater),"No Earth/Water ability granted by P5 lifecycle");
        report.notes.Add("Native fixture slot: "+slot);Finish();
    }
    void Finish()
    {
        if(finished)return;finished=true;foreach(var p in personal)Check(Hash(p.Key)==p.Value,"Personal save unchanged: "+Path.GetFileName(p.Key));
        if(actions)actions.devices=oldDevices;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(mouse!=null)InputSystem.RemoveDevice(mouse);if(oldKeyboard!=null)oldKeyboard.MakeCurrent();if(oldMouse!=null)oldMouse.MakeCurrent();
        Application.runInBackground=oldBackground;Application.logMessageReceived-=Log;SessionState.SetBool(RequestKey,false);File.WriteAllText(ReportPath,JsonUtility.ToJson(report,true));EditorApplication.isPaused=false;EditorApplication.isPlaying=false;
        if(consoleSetFlag!=null)consoleSetFlag.Invoke(null,new object[]{errorPauseFlag,originalErrorPause});
    }
    void OnDestroy(){if(!finished)Finish();}
}

// Installed only by Chapter05P5Probe. No attack or ability implementation.
public sealed class Chapter05P5FixtureMechanic : HacSuongPhaseMechanic
{
    private bool active;
    public override bool IsReady=>isActiveAndEnabled;
    public override bool CanReceiveDamage=>active;
    public override void EnterPhase(BossHacSuongVuong boss){active=true;}
    public override void LeavePhase(){active=false;}
    public override void ResetPhase(){active=false;}
}
#endif
