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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// These proofs validate orchestration ONLY, never Earth/Water gameplay.
public sealed class Chapter05P6FixtureProof : EscapeChallengeProof
{
    public bool Satisfied;
    public override bool IsReady => isActiveAndEnabled;
    public override bool IsSatisfied => Satisfied;
    public override void ResetAttempt() => Satisfied = false;
}
public sealed class Chapter05P6Probe : MonoBehaviour
{
    public const string RequestKey="SonDoong.C5.P6Probe";
    const string Dir="docs/reports/C5_P6A_2026-11-12";
    [Serializable] sealed class Report
    {
        public string mode="Unity 6000.4.8f1 Editor: real input/motor/E1 rocks/WindColumn/native death/save/Continue and StoryCardPanel button callbacks. Boss victory/prior progress/ring and two EarthWater completion proofs are explicit isolated Editor fixtures; no full escape/EarthWater/P5 victory acceptance.";
        public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),warnings=new List<string>(),notes=new List<string>();
    }
    readonly Report report=new Report();readonly Dictionary<string,string> hashes=new Dictionary<string,string>();
    EscapeSequence sequence;EndingController ending;FallingRockSpawner rocks;Chapter05P5Progress progress;SaveService save;WorldStateStore world;PlayerMotor motor;PlayerVitals vitals;StoryCardPanel panel;EndingShrine shrine;Chapter05P6Entry entry;
    Keyboard keyboard,oldKeyboard;Mouse mouse,oldMouse;InputActionAsset actions;UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices;
    bool finished,oldBackground,expectedIo;float lastProgress,oldCapture;string file,slot;UnityEngine.Random.State randomState;
    static T Get<T>(object o,string f){for(var t=o.GetType();t!=null;t=t.BaseType){var field=t.GetField(f,BindingFlags.Instance|BindingFlags.NonPublic);if(field!=null)return (T)field.GetValue(o);}throw new MissingFieldException(f);}
    static void Set(object o,string f,object value)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,value);
    static string Hash(string p){if(!File.Exists(p))return null;using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p)));}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install()
    {if(!SessionState.GetBool(RequestKey,false)||SceneManager.GetActiveScene().path!=Chapter05EditorEntry.ScenePath)return;SessionState.SetBool(RequestKey,false);var go=new GameObject("C5_P6A_OptIn_Fixture");DontDestroyOnLoad(go);go.AddComponent<Chapter05P6Probe>();}
    void Awake(){oldBackground=Application.runInBackground;Application.runInBackground=true;oldCapture=Time.captureDeltaTime;randomState=UnityEngine.Random.state;lastProgress=Time.realtimeSinceStartup;foreach(var n in new[]{"save_v1.json","save_v1.json.bak","save_v1.json.tmp"}){var p=Path.Combine(Application.persistentDataPath,n);hashes[p]=Hash(p);}Application.logMessageReceived+=Log;StartCoroutine(Run());}
    void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){if(expectedIo&&text.StartsWith("Không lưu được game:")){report.notes.Add("Expected isolated I/O: "+text);EditorApplication.delayCall+=()=>{if(this&&expectedIo)EditorApplication.isPaused=false;};}else report.errors.Add(text+"\n"+stack);}else if(type==LogType.Warning)report.warnings.Add(text);}
    void Check(bool value,string label){lastProgress=Time.realtimeSinceStartup;(value?report.checks:report.failures).Add(label);File.WriteAllText(Dir+"/P6Progress.json",JsonUtility.ToJson(report,true));}
    void Update(){if(!finished&&Time.realtimeSinceStartup-lastProgress>90){Check(false,"P6 probe stalled");Finish();}}
    IEnumerator Wait(Func<bool> f,float seconds,string label){float end=Time.realtimeSinceStartup+seconds;while(!f()&&Time.realtimeSinceStartup<end)yield return null;Check(f(),label);}
    void Bind(){sequence=FindAnyObjectByType<EscapeSequence>();ending=FindAnyObjectByType<EndingController>();rocks=FindAnyObjectByType<FallingRockSpawner>();progress=FindAnyObjectByType<Chapter05P5Progress>();save=FindObjectsByType<SaveService>(FindObjectsInactive.Include).Single();world=FindAnyObjectByType<WorldStateStore>();motor=FindAnyObjectByType<PlayerMotor>();vitals=motor.GetComponent<PlayerVitals>();panel=FindObjectsByType<StoryCardPanel>(FindObjectsInactive.Include).Single();shrine=FindObjectsByType<EndingShrine>(FindObjectsInactive.Include).Single();entry=FindAnyObjectByType<Chapter05P6Entry>();}
    IEnumerator Focus(){float end=Time.realtimeSinceStartup+20,next=0;while((!Application.isFocused||!AppRoot.Instance.Input.GameplayActive)&&Time.realtimeSinceStartup<end){if(Time.realtimeSinceStartup>next){EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();next=Time.realtimeSinceStartup+1;}yield return null;}Check(AppRoot.Instance.Input.GameplayActive,"Production Gameplay input focus active");}
    IEnumerator Walk(float seconds,Key key){yield return Focus();float end=Time.time+seconds;while(Time.time<end&&AppRoot.Instance.Input.GameplayActive){InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));yield return null;}InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;yield return null;}
    IEnumerator ClickCard(){Get<Button>(panel,"continueButton").onClick.Invoke();yield return null;yield return null;}
    IEnumerator Capture(string name){ScreenCapture.CaptureScreenshot(Dir+"/"+name+".png");yield return new WaitForEndOfFrame();yield return null;}
    WorldSnapshot Fixture()
    {
        var snapshot=(WorldSnapshot)typeof(Chapter05P4Probe).GetMethod("RelicFixture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        snapshot.Get(StateSet.Puzzles).AddRange(new[]{"c5_relics_placed","c5_dai_van_dap","c5_pz_trong_bon_vanh"});snapshot.Get(StateSet.Bosses).Add(Chapter05P5Progress.BossId);snapshot.Get(StateSet.Abilities).Add(WorldIds.AbilityWind);snapshot.ints.Add(new IntEntryDto{key=Chapter05P5Progress.PhaseKey,value=4});return snapshot;
    }
    void SeedRock(){for(int i=1;i<1000;i++){UnityEngine.Random.InitState(i);if(UnityEngine.Random.Range(0f,3f)<.3f){UnityEngine.Random.InitState(i);return;}}}
    IEnumerator BoundaryRock(Vector3 position,float yaw)
    {
        motor.Teleport(position,Quaternion.Euler(0,yaw,0));motor.GetComponent<PlayerCameraController>().SetAngles(yaw,0);vitals.IsInvulnerable=true;rocks.ResetAttempt();SeedRock();
        yield return Wait(()=>rocks.Pending>0,3,"Boundary-facing E1 warning spawns");Vector3 delta=rocks.LastSpawnPosition-motor.transform.position;delta.y=0;
        Check(Vector3.Dot(delta,motor.transform.forward)>=-.002f&&delta.magnitude<=3.002f&&rocks.LastSpawnPosition.z>=131.999f&&rocks.LastSpawnPosition.z<=152.001f,"Boundary clipping keeps rock ahead within E1, yaw="+yaw);rocks.ResetAttempt();
    }
    IEnumerator Respawn(WorldStateStore old)
    {
        yield return Wait(()=>old==null,15,"Death unloads previous C5 world");
        yield return Wait(()=>FindAnyObjectByType<Chapter05P6Entry>()&&!FindAnyObjectByType<Chapter05P6Entry>().ResumeInProgress&&FindAnyObjectByType<Chapter05P5Progress>().IsReady,25,"New C5 loads native isolated escape checkpoint");Bind();yield return null;yield return null;
        yield return Wait(()=>sequence.Flow.State==EscapeRunState.RunState.Running,5,"Respawn start trigger begins a fresh escape");
        Check(!vitals.IsDead&&vitals.CurrentHealth==100&&Vector3.Distance(motor.transform.position,new Vector3(0,7.2f,130.5f))<.3f,"Respawn at c5_cp_escape with full player HP");
        Check(sequence.Flow.Remaining>88.5f&&sequence.Flow.Completed==0&&rocks.Pending==0,"Timer/proofs/rocks reset; remaining time not resumed");
        Check(world.Has(StateSet.Bosses,Chapter05P5Progress.BossId),"Saved boss victory survives escape death");
    }
    IEnumerator CompleteE1Walk()
    {
        motor.Teleport(new Vector3(0,7.2f,132.75f),Quaternion.identity);motor.GetComponent<PlayerCameraController>().SetAngles(0,0);vitals.IsInvulnerable=true;yield return new WaitForSeconds(.1f);
        yield return Walk(6.1f,Key.W);yield return Wait(()=>sequence.Flow.Completed==1,2,"Real W crosses E1 witnesses and completes falling-rock corridor");
        yield return Walk(.6f,Key.W);Check(motor.transform.position.z<151.75f&&sequence.Flow.Completed==1,"Real E2 wall blocks An; static Earth marker provides no step");
    }
    IEnumerator ContinueNative()
    {
        Check(SaveService.UseEditorContinueTestSlot(file),"Continue reader selects only the valid C5 fixture");Chapter05P6Entry.QueueEditorLoad(file,false);AppRoot.Instance.Session.Continue();
        yield return Wait(()=>SceneManager.GetActiveScene().name=="06_TrucLinhMach"&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,25,"Actual Continue returns from Menu to C5");Bind();
        Check(world.RestoreVersion>0&&Vector3.Distance(motor.transform.position,new Vector3(0,7.2f,89.5f))<.3f,"Continue restores ending at Dan Dong Te");
        Check(sequence.Flow.State==EscapeRunState.RunState.Waiting&&sequence.Flow.Remaining==90&&sequence.Flow.Completed==0,"Continue at altar does not restart or resume a partially elapsed escape");
    }
    IEnumerator Run()
    {
        yield return Wait(()=>AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,20,"C5 enters Playing");Bind();
        Check(!sequence.TryStart()&&!ending.Play()&&sequence.Flow.State==EscapeRunState.RunState.Locked,"Production P6 cannot start or end before final boss victory");
        Check(Get<EscapeChallengeProof>(sequence,"earthProof")==null&&Get<EscapeChallengeProof>(sequence,"waterProof")==null,"Saved Earth/Water slots are missing and fail closed");
        file="P6A_"+Guid.NewGuid().ToString("N")+".json";slot=Path.GetFullPath(Path.Combine(Application.dataPath,"../SourceAssets/TestSaves/C5_P4/",file));Check(progress.ConfigureEditorSaveSlot(file),"Unique Editor slot selected before service Start");progress.EnsureServices();yield return Wait(()=>progress.IsReady,10,"Native C5 services ready");
        oldKeyboard=Keyboard.current;oldMouse=Mouse.current;keyboard=InputSystem.AddDevice<Keyboard>("P6Keyboard");mouse=InputSystem.AddDevice<Mouse>("P6Mouse");keyboard.MakeCurrent();mouse.MakeCurrent();actions=InputSystem.actions;oldDevices=actions.devices;actions.devices=new InputDevice[]{keyboard,mouse};
        world.Restore(Fixture());yield return null;motor.Teleport(new Vector3(0,7.2f,131),Quaternion.identity);yield return Wait(()=>sequence.Flow.State==EscapeRunState.RunState.Running,3,"Boss victory plus real start trigger starts90s escape");
        Check(sequence.Flow.Remaining>88&&sequence.Flow.Completed==0&&!sequence.TryStart(),"Attempt starts full and cannot be restarted while running");Check(!shrine.CanInteract(motor.gameObject)&&!ending.Replay(),"Shrine cannot bypass the first escape without a previously seen ending");
        motor.Teleport(new Vector3(0,7.2f,142),Quaternion.identity);vitals.IsInvulnerable=false;rocks.ResetAttempt();SeedRock();float hp=vitals.CurrentHealth;
        yield return Wait(()=>rocks.Pending>0,3,"E1 creates an actual warning every1.2s");Vector3 toRock=rocks.LastSpawnPosition-motor.transform.position;toRock.y=0;Check(Vector3.Dot(toRock,motor.transform.forward)>=-.001f&&toRock.magnitude<=3.001f&&rocks.LastSpawnPosition.z>=132&&rocks.LastSpawnPosition.z<=152,"Rock point stays in E1 and zero-to-three metres ahead of An");int impact=rocks.Impacts;yield return new WaitForSeconds(.65f);Check(rocks.Impacts==impact&&vitals.CurrentHealth==hp,"One-second warning does not deal early damage");
        // Position fixture for an impact test: other actors can consume Unity.Random
        // after SeedRock. Stand on the actual spawned warning, rather than assuming
        // the next shared RNG draw still places that warning within An's radius.
        motor.Teleport(rocks.LastSpawnPosition+Vector3.up*.17f,Quaternion.identity);Physics.SyncTransforms();
        report.notes.Add("Impact fixture positions An on the real spawned E1 warning; no rock/damage callback is fabricated.");
        float remaining=sequence.Flow.Remaining;AppRoot.Instance.Session.Pause();yield return new WaitForSecondsRealtime(.3f);Check(sequence.Flow.Remaining==remaining&&rocks.Impacts==impact,"Pause freezes timer and rock warning");AppRoot.Instance.Session.Resume();
        yield return Wait(()=>vitals.CurrentHealth<hp,3,"Actual falling-rock impact reaches An");Check(Mathf.Approximately(hp-vitals.CurrentHealth,20),"Rock damage is20 through PlayerVitals");hp=vitals.CurrentHealth;yield return new WaitForSeconds(.2f);Check(vitals.CurrentHealth==hp,"One rock cannot repeatedly damage the same actor");
        yield return BoundaryRock(new Vector3(0,7.2f,132.05f),180);yield return BoundaryRock(new Vector3(0,7.2f,151.35f),0);
        motor.Teleport(new Vector3(0,7.2f,131),Quaternion.identity);vitals.IsInvulnerable=true;rocks.ResetAttempt();var old=world;float capture=Time.captureDeltaTime;Time.captureDeltaTime=.3f;
        yield return Wait(()=>old==null||vitals.IsDead,35,"Actual 90 game-second timer reaches Kill through accelerated Editor frames");Time.captureDeltaTime=capture;yield return Respawn(old);
        motor.Teleport(new Vector3(0,7.2f,142),Quaternion.identity);vitals.RestoreFull();vitals.TryTakeDamage(new DamageInfo(gameObject,80,DamageTeam.Neutral));rocks.ResetAttempt();SeedRock();old=world;
        float warningDeadline=Time.realtimeSinceStartup+5;while(rocks.Pending==0&&Time.realtimeSinceStartup<warningDeadline)yield return null;
        if(rocks.Pending>0){motor.Teleport(rocks.LastSpawnPosition+Vector3.up*.17f,Quaternion.identity);Physics.SyncTransforms();}
        capture=Time.captureDeltaTime;Time.captureDeltaTime=.32f;yield return Wait(()=>old==null||vitals.IsDead,8,"Real falling rock kills An at20HP even when a0.32s frame overshoots impact lifetime");Time.captureDeltaTime=capture;yield return Respawn(old);
        yield return CompleteE1Walk();Check(!sequence.VerifyStage(2)&&!sequence.VerifyStage(3),"Unimplemented Earth/Water cannot complete through marker overlap");
        save.LoadGame();yield return new WaitForSeconds(.1f);Check(sequence.Flow.Completed==0&&sequence.Flow.Remaining>89,"Native Load resets completed witnesses and timer instead of saving escape progress");yield return CompleteE1Walk();
        motor.Teleport(new Vector3(0,7.2f,166),Quaternion.identity);vitals.IsInvulnerable=true;yield return Wait(()=>motor.IsHovering&&motor.transform.position.y>=17.69f,4,"Reused unmodified C2 WindColumn genuinely lifts An to E4 top");
        Check(sequence.Flow.Completed==1&&!sequence.VerifyStage(4),"Wind cannot prove E4 before missing Earth/Water challenges");motor.Teleport(new Vector3(0,17.2f,170),Quaternion.identity);yield return new WaitForSeconds(.2f);Check(!sequence.TryExit()&&!ending.Play(),"Exit trigger and direct Play reject an incomplete first escape");
        // Explicit Editor orchestration fixtures only; no Earth/Water geometry/controller is created.
        var earth=sequence.gameObject.AddComponent<Chapter05P6FixtureProof>();var water=sequence.gameObject.AddComponent<Chapter05P6FixtureProof>();Set(sequence,"earthProof",earth);Set(sequence,"waterProof",water);earth.Satisfied=true;water.Satisfied=true;
        motor.Teleport(new Vector3(0,7.2f,154),Quaternion.identity);Check(sequence.VerifyStage(2),"Fixture Earth proof advances only the next stage");motor.Teleport(new Vector3(0,7.2f,163),Quaternion.identity);Check(sequence.VerifyStage(3),"Fixture Water proof advances only after Earth");
        motor.Teleport(new Vector3(0,7.2f,166),Quaternion.identity);motor.GetComponent<PlayerCameraController>().SetAngles(0,0);yield return Wait(()=>sequence.Flow.Completed==4,5,"Actual base-to-top Wind lift proves E4 after prior fixture challenges");
        Check(SaveService.UseEditorContinueTestSlot(file),"Valid C5 slot configures native menu Continue before ending");yield return Walk(1.6f,Key.W);yield return Wait(()=>ending.IsRunning&&panel.IsOpen,4,"Actual W lands on exit ledge and starts ending only via exit trigger");
        Check(ending.SelectedEnding==1&&ending.CardsClosed==0&&!world.Has(StateSet.Flags,EndingController.Ending1Flag),"No hidden ring selects four-card ending1; seen flag not granted early");Check(sequence.Flow.State==EscapeRunState.RunState.Exited&&rocks.Pending==0,"Valid exit stops timer and all hazards");
        yield return Capture("Ending1_FirstCard");for(int i=0;i<3;i++){yield return ClickCard();Check(ending.CardsClosed==i+1&&!world.Has(StateSet.Flags,EndingController.Ending1Flag),"Ending1 card"+(i+1)+" closes without an early seen flag");}
        string before=Hash(slot);expectedIo=true;
        // SaveAt and rollback are synchronous. Do not carry the file lock across UI frames.
        using(var locked=new FileStream(slot+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
        {Get<Button>(panel,"continueButton").onClick.Invoke();Check(ending.SavePending&&ending.IsRunning&&!world.Has(StateSet.Flags,EndingController.Ending1Flag)&&Hash(slot)==before,"Ending save failure rolls back flag, keeps old file and stays in retry UI");}
        yield return null;yield return null;expectedIo=false;EditorApplication.isPaused=false;yield return ClickCard();yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.MainMenuScene,10,"Successful retry saves seen ending then returns to Menu");
        Check(SaveService.TryReadSaved(out SaveData disk)&&disk.checkpointId=="c5_cp_altar"&&disk.world.Get(StateSet.Flags).Contains(EndingController.Ending1Flag)&&!disk.world.Get(StateSet.Flags).Contains(EndingController.Ending2Flag),"Native ending1 save targets altar and preserves branch identity");
        yield return ContinueNative();Check(!world.Has(StateSet.Flags,"hidden_memory_ring")&&world.Has(StateSet.Flags,EndingController.Ending1Flag),"Continue retains seen ending1 without fabricating secret ring");
        Check(FindObjectsByType<Chapter05P6FixtureProof>(FindObjectsInactive.Include).Length==0&&Get<EscapeChallengeProof>(sequence,"earthProof")==null,"Scene reload discards every Earth/Water fixture");
        // Secret acquisition is isolated branch setup only, never actual MemoryStele completion.
        var secret=world.Export();secret.Get(StateSet.Flags).Add("hidden_memory_ring");secret.Get(StateSet.Puzzles).Add("c5_qz_coi_nguon");var lore=Get<LoreDefinition[]>(ending,"allLore");secret.sets.RemoveAll(s=>s.set==StateSet.Lore.ToString());secret.sets.Add(new StringSetDto{set=StateSet.Lore.ToString(),ids=new List<string>{lore[0].loreId,lore[1].loreId}});world.Restore(secret);Check(world.Count(StateSet.Lore)==2&&world.Has(StateSet.Lore,lore[0].loreId)&&world.Has(StateSet.Lore,lore[1].loreId),"Lore fixture creates an actual snapshot set with two known IDs");Check(save.SaveAt("c5_cp_altar"),"Isolated secret fixture persists through native save without modifying production scene");
        motor.Teleport(new Vector3(0,5.2f,116.6f),Quaternion.identity);yield return Focus();
        for(int i=0;i<40;i++){Vector3 d=shrine.transform.position+Vector3.up*.2f-Camera.main.transform.position;var angles=Quaternion.LookRotation(d).eulerAngles;motor.GetComponent<PlayerCameraController>().SetAngles(angles.y,Mathf.DeltaAngle(0,angles.x));yield return null;}
        Check(shrine.CanInteract(motor.gameObject),"Previously seen ending unlocks reachable replay shrine");InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));yield return null;yield return null;InputSystem.QueueStateEvent(keyboard,new KeyboardState());
        yield return Wait(()=>ending.IsRunning&&panel.IsOpen,3,"Real E and existing InteractionScanner start shrine replay");Check(ending.SelectedEnding==2&&!world.Has(StateSet.Flags,EndingController.Ending2Flag),"Secret fixture selects ending2 without granting its seen flag early");
        for(int i=0;i<6;i++){yield return ClickCard();Check(ending.CardsClosed==i+1&&!world.Has(StateSet.Flags,EndingController.Ending2Flag),"Ending2 story card"+(i+1)+" completes before final commit");}
        string body=Get<TMPro.TMP_Text>(panel,"bodyText").text;Check(panel.IsOpen&&body.Contains("• "+lore[0].title+"\n")&&body.Contains("• "+lore[1].title+"\n")&&!body.Contains("• "+lore[2].title+"\n"),"Knowledge credits list only collected LoreDefinition titles");report.notes.Add("Actual knowledge credits: "+body);yield return Capture("Ending2_KnowledgeCredits");yield return ClickCard();yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.MainMenuScene,10,"Six cards plus knowledge credits commit ending2 then return to Menu");
        Check(SaveService.TryReadSaved(out disk)&&disk.schemaVersion==4&&disk.world.Get(StateSet.Flags).Contains(EndingController.Ending1Flag)&&disk.world.Get(StateSet.Flags).Contains(EndingController.Ending2Flag)&&disk.world.Get(StateSet.Flags).Contains("hidden_memory_ring"),"Native schema4 retains both seen endings and secret ring");Check(!File.ReadAllText(slot).Contains("Remaining")&&!File.ReadAllText(slot).Contains("remaining"),"Native save has no escape time remaining");
        yield return ContinueNative();Check(world.Has(StateSet.Flags,EndingController.Ending2Flag)&&world.Has(StateSet.Flags,"hidden_memory_ring")&&!ending.IsRunning,"Second Continue restores altar and both endings without autoplay");
        report.notes.Add("Two Earth/Water fixtures and actor teleports verify orchestration only; E1 W movement, E4 Wind ascent/exit W, damage/death, native Continue and shrine E used actual systems. Timeout uses .3s captureDeltaTime frames, not a90s wall-clock/manual test.");report.notes.Add("Unique slot: "+slot);Finish();
    }
    void Finish()
    {
        if(finished)return;finished=true;SaveService.ClearEditorContinueTestSlot();foreach(var p in hashes)Check(Hash(p.Key)==p.Value,"Personal save unchanged: "+Path.GetFileName(p.Key));
        if(actions)actions.devices=oldDevices;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(mouse!=null)InputSystem.RemoveDevice(mouse);if(oldKeyboard!=null)oldKeyboard.MakeCurrent();if(oldMouse!=null)oldMouse.MakeCurrent();UnityEngine.Random.state=randomState;Time.captureDeltaTime=oldCapture;Application.runInBackground=oldBackground;Application.logMessageReceived-=Log;SessionState.SetBool(RequestKey,false);File.WriteAllText(Dir+"/P6PlayMode.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
}
#endif
