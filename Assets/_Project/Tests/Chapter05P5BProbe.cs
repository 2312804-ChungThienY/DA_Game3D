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

// No phase mechanic or damage filter is substituted in this opt-in probe.
public sealed class Chapter05P5BProbe : MonoBehaviour
{
    public const string RequestKey="SonDoong.C5.P5BProbe";
    const string Dir="docs/reports/C5_P5B_2026-11-12";
    [Serializable] sealed class Report
    {
        public string mode="Unity 6000.4.8f1 Editor Play Mode; actual C5 phase1/2, EnemyProjectile, EnemyHealth, WindColumn C2, real input/native save/death reload. Prior relic/Wind progression and actor positions are test fixtures only; no mechanic/filter override; phase3/4 not accepted.";
        public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),warnings=new List<string>(),notes=new List<string>();
    }
    readonly Report report=new Report();readonly Dictionary<string,string> personal=new Dictionary<string,string>();
    WorldStateStore world;SaveService save;Chapter05P5Progress progress;Chapter05P5Arena arena;BossHacSuongVuong boss;PlayerMotor motor;PlayerVitals vitals;LanternController lantern;
    HacSuongShieldPhase p1;HacSuongAirPhase p2;HacSuongFocusTarget focus;HacSuongLightDome dome;WindColumn wind;
    Keyboard keyboard,oldKeyboard;Mouse mouse,oldMouse;InputActionAsset actions;UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices;
    bool finished,oldBackground;float lastProgress,oldCapture;string fileName,slot;
    static T Get<T>(object o,string field)
    {for(Type t=o.GetType();t!=null;t=t.BaseType){var f=t.GetField(field,BindingFlags.Instance|BindingFlags.NonPublic);if(f!=null)return (T)f.GetValue(o);}throw new MissingFieldException(field);}
    static string Hash(string p){if(!File.Exists(p))return null;using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p)));}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {if(!SessionState.GetBool(RequestKey,false)||UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=Chapter05EditorEntry.ScenePath)return;SessionState.SetBool(RequestKey,false);var go=new GameObject("C5_P5B_ActualCombat_OptIn");DontDestroyOnLoad(go);go.AddComponent<Chapter05P5BProbe>();}
    void Awake()
    {
        oldBackground=Application.runInBackground;Application.runInBackground=true;oldCapture=Time.captureDeltaTime;lastProgress=Time.realtimeSinceStartup;
        fileName="P5B_"+Guid.NewGuid().ToString("N")+".json";slot=Path.GetFullPath(Path.Combine(Application.dataPath,"../SourceAssets/TestSaves/C5_P4/",fileName));
        foreach(string n in new[]{"save_v1.json","save_v1.json.bak","save_v1.json.tmp"}){string p=Path.Combine(Application.persistentDataPath,n);personal[p]=Hash(p);}
        Application.logMessageReceived+=Log;StartCoroutine(Run());
    }
    void Log(string text,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.errors.Add(text+"\n"+trace);else if(type==LogType.Warning)report.warnings.Add(text);}
    void Check(bool value,string label){lastProgress=Time.realtimeSinceStartup;(value?report.checks:report.failures).Add(label);File.WriteAllText(Dir+"/P5BProgress.json",JsonUtility.ToJson(report,true));}
    void Update(){if(!finished&&Time.realtimeSinceStartup-lastProgress>90){Check(false,"P5B probe stalled");Finish();}}
    IEnumerator Wait(Func<bool> condition,float timeout,string label){float end=Time.realtimeSinceStartup+timeout;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Check(condition(),label);}
    void Bind()
    {
        world=FindAnyObjectByType<WorldStateStore>();save=FindObjectsByType<SaveService>(FindObjectsInactive.Include).Single();progress=FindAnyObjectByType<Chapter05P5Progress>();arena=FindAnyObjectByType<Chapter05P5Arena>();boss=FindObjectsByType<BossHacSuongVuong>(FindObjectsInactive.Include).Single();motor=FindAnyObjectByType<PlayerMotor>();vitals=motor.GetComponent<PlayerVitals>();lantern=motor.GetComponent<LanternController>();
        p1=FindAnyObjectByType<HacSuongShieldPhase>();p2=FindAnyObjectByType<HacSuongAirPhase>();focus=boss.GetComponentInChildren<HacSuongFocusTarget>(true);dome=FindObjectsByType<HacSuongLightDome>(FindObjectsInactive.Include).Single();wind=Get<WindColumn>(p2,"column");
    }
    WorldSnapshot PriorProgressFixture()
    {
        var s=(WorldSnapshot)typeof(Chapter05P4Probe).GetMethod("RelicFixture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        s.Get(StateSet.Puzzles).AddRange(new[]{"c5_relics_placed","c5_dai_van_dap","c5_pz_trong_bon_vanh"});s.Get(StateSet.Abilities).Add(WorldIds.AbilityWind);return s;
    }
    IEnumerator FocusEditor()
    {
        float end=Time.realtimeSinceStartup+20,next=0;
        while((!Application.isFocused||!AppRoot.Instance.Input.GameplayActive)&&Time.realtimeSinceStartup<end){if(Time.realtimeSinceStartup>next){EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();next=Time.realtimeSinceStartup+1;}yield return null;}
        Check(AppRoot.Instance.Input.GameplayActive,"Production InputReader focus guard active");
    }
    void AimNow(Vector3 point)
    {var d=point-Camera.main.transform.position;var a=Quaternion.LookRotation(d).eulerAngles;motor.GetComponent<PlayerCameraController>().SetAngles(a.y,Mathf.DeltaAngle(0,a.x));}
    IEnumerator Aim(Vector3 point){for(int i=0;i<30;i++){AimNow(point);yield return null;}}
    IEnumerator HoldRmb(float seconds)
    {
        yield return FocusEditor();InputSystem.QueueStateEvent(mouse,new MouseState());yield return null;yield return null;
        float end=Time.time+seconds;while(Time.time<end){AimNow(focus.AimPoint.position);InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Right));yield return null;}
        InputSystem.QueueStateEvent(mouse,new MouseState());yield return null;yield return null;
    }
    IEnumerator Melee()
    {
        var combat=motor.GetComponent<CombatController>();
        while(combat.IsAttacking)yield return null;
        yield return FocusEditor();InputSystem.QueueStateEvent(mouse,new MouseState());yield return null;yield return null;
        int count=Get<int>(combat,"attackCount");float end=Time.time+.25f;
        while(Get<int>(combat,"attackCount")==count&&Time.time<end)
        {InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return null;}
        InputSystem.QueueStateEvent(mouse,new MouseState());
        Check(Get<int>(combat,"attackCount")==count+1,"Real LMB begins exactly one native attack");
        report.notes.Add("LMB start: count="+Get<int>(combat,"attackCount")+", canAttack="+motor.GetComponent<PlayerActionState>().CanAttack+", HP="+vitals.CurrentHealth+", invulnerable="+vitals.IsInvulnerable);
        yield return Wait(()=>!combat.IsAttacking,1.2f,"Native melee finishes its active and recovery windows");
    }
    IEnumerator Capture(string name)
    {ScreenCapture.CaptureScreenshot(Dir+"/"+name+".png");yield return new WaitForEndOfFrame();yield return null;report.notes.Add("Screenshot: "+name+".png");}
    bool DamageBoss(float amount)=>boss.Health.TryTakeDamage(new DamageInfo(gameObject,amount,DamageTeam.Player));
    void BeginAt(Vector3 playerPosition,bool invulnerable)
    {save.LoadGame();motor.Teleport(playerPosition,Quaternion.identity);motor.GetComponent<PlayerCameraController>().SetAngles(0,0);arena.TryEnter();vitals.IsInvulnerable=invulnerable;}
    IEnumerator WaitRespawn(WorldStateStore oldWorld,int phase)
    {
        yield return Wait(()=>oldWorld==null,15,"Actual death unloads the old scene");
        yield return Wait(()=>FindAnyObjectByType<Chapter05P5Arena>()&&!FindAnyObjectByType<Chapter05P5Arena>().ResumeInProgress&&FindAnyObjectByType<Chapter05P5Progress>().IsReady,20,"Native isolated P5 resume completes");Bind();yield return FocusEditor();
        Check(progress.SavedPhase==phase&&boss.Phase==phase&&boss.Health.Current==120&&!vitals.IsDead,"Death restores phase "+phase+" and full 120 boss HP");
        Check(Vector3.Distance(motor.transform.position,new Vector3(0,7.2f,105.5f))<.25f,"Native checkpoint positions An at P5 entrance");
        Check(!p1.Running&&!p2.Running&&!arena.IsEngaged,"Restored phase waits for arena entry and resets transient AI");
    }
    IEnumerator Run()
    {
        yield return Wait(()=>AppRoot.Instance&&AppRoot.Instance.Input.IsReady&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,20,"C5 enters Playing");Bind();
        Check(!progress.CanEnter&&!arena.TryEnter()&&!world.Has(StateSet.Puzzles,"c3_relic_restored"),"Production scene requires actual P4 progress, grants no missing relics");
        Check(progress.ConfigureEditorSaveSlot(fileName),"P5B selects a unique Editor save slot");progress.EnsureServices();yield return Wait(()=>progress.IsReady,10,"Reused native SaveService ready");
        oldKeyboard=Keyboard.current;oldMouse=Mouse.current;keyboard=InputSystem.AddDevice<Keyboard>("P5BKeyboard");mouse=InputSystem.AddDevice<Mouse>("P5BMouse");keyboard.MakeCurrent();mouse.MakeCurrent();actions=InputSystem.actions;oldDevices=actions.devices;actions.devices=new InputDevice[]{keyboard,mouse};
        world.Restore(PriorProgressFixture());yield return null;motor.Teleport(new Vector3(0,7.2f,109.5f),Quaternion.identity);Check(arena.TryEnter(),"Actual shield phase enters using P5A director");vitals.IsInvulnerable=true;
        Check(boss.HasCurrentMechanic&&p1.Running&&p1.ShieldClosed&&!DamageBoss(20),"Shield phase rejects damage before Focus");
        Check(Get<HacSuongPhaseMechanic[]>(boss,"phaseMechanics")[2]==null&&Get<HacSuongPhaseMechanic[]>(boss,"phaseMechanics")[3]==null,"Earth/Water slots remain absent");
        yield return FocusEditor();Vector3 before=boss.transform.position;float start=Time.time;yield return new WaitForSeconds(.6f);float speed=Vector3.Distance(before,boss.transform.position)/(Time.time-start);
        Check(speed>1.3f&&speed<1.7f,"Phase1 actual transform chase is 1.5m/s");yield return Aim(focus.AimPoint.position);yield return Capture("P5_Phase1_Shield");
        focus.ReceiveFocus(float.NaN);focus.ReceiveFocus(-1);Check(focus.Progress==0,"Invalid focus deltas rejected");
        yield return HoldRmb(.8f);Check(p1.ShieldClosed&&!DamageBoss(20),"Less than two seconds does not break shield");yield return new WaitForSeconds(.35f);Check(focus.Progress==0,"Focus gap over 0.25s resets continuous progress");
        yield return HoldRmb(2.2f);Check(!p1.ShieldClosed&&boss.Health.Current==120,"Real Lantern Focus opens shield after two continuous seconds");
        float opened=Time.time;Check(DamageBoss(1),"Open shield permits real EnemyHealth damage");
        yield return new WaitForSeconds(7.3f);Check(!p1.ShieldClosed,"Shield remains open before eight seconds");
        yield return Wait(()=>p1.ShieldClosed,2,"Shield closes again at eight seconds");Check(!DamageBoss(1),"Reclosed shield blocks damage again");
        Check(dome.BlockedProjectiles>0,"Light dome blocks actual AI FogOrbs");
        // Isolate lantern arithmetic from normal recovery by holding Focus after reducing energy.
        BeginAt(new Vector3(0,7.2f,109.5f),true);yield return null;
        typeof(LanternController).GetField("energy",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(lantern,35f);
        yield return HoldRmb(.5f);Check(lantern.Energy>40&&lantern.Energy<65,"Dome adds 30 energy/s while real Focus consumes 12/s");
        Check(dome.BlocksSegment(dome.Center+Vector3.back*5,dome.Center+Vector3.forward*5,.3f),"Swept blocker covers a complete crossing, not only trigger overlap");
        int blocked=dome.BlockedProjectiles;var template=Get<HacSuongFogOrb>(p1,"orbTemplate");var injected=Instantiate(template,Get<Transform>(p1,"projectileContainer"));injected.transform.position=dome.Center+new Vector3(0,1,-5);injected.Launch(p1,dome,Vector3.forward,"P5B_sweep_fixture");injected.gameObject.SetActive(true);
        oldCapture=Time.captureDeltaTime;Time.captureDeltaTime=.8f;yield return null;Time.captureDeltaTime=oldCapture;yield return null;
        Check(!injected&&dome.BlockedProjectiles>blocked,"C5 wrapper destroys a crossing EnemyProjectile before its damage update");
        // Real AI orb outside the dome deals exactly15, without melee being in range yet.
        BeginAt(new Vector3(0,7.2f,128),false);yield return Wait(()=>vitals.CurrentHealth<100,6,"Actual AI FogOrb reaches unprotected An");
        Check(Mathf.Approximately(vitals.CurrentHealth,85),"Actual projectile deals 15 damage once");vitals.IsInvulnerable=true;
        // Real cleave: telegraph, pause, active window and per-attack deduplication.
        BeginAt(new Vector3(0,7.2f,112),false);yield return Wait(()=>p1.ActionState=="CleaveTelegraph",5,"Phase1 displays its close-range cleave telegraph");
        motor.Teleport(new Vector3(0,7.2f,113),Quaternion.identity);
        float hp=vitals.CurrentHealth;AppRoot.Instance.Session.Pause();yield return new WaitForSecondsRealtime(.25f);Check(vitals.CurrentHealth==hp&&p1.ActionState=="CleaveTelegraph","Pause freezes telegraph and damage");AppRoot.Instance.Session.Resume();
        yield return Wait(()=>vitals.CurrentHealth<hp,2,"Cleave active window reaches An");Check(Mathf.Approximately(hp-vitals.CurrentHealth,20),"Cleave deals20 after0.8s warning");hp=vitals.CurrentHealth;yield return new WaitForSeconds(.35f);Check(vitals.CurrentHealth==hp,"One cleave cannot hit the same actor repeatedly");
        vitals.RestoreFull();vitals.TryTakeDamage(new DamageInfo(gameObject,80,DamageTeam.Neutral));var oldWorld=world;yield return Wait(()=>vitals.IsDead||oldWorld==null,5,"Actual next cleave causes player death");yield return WaitRespawn(oldWorld,1);
        // Earn phase2 using the real shield and six actual LMB attacks; no damage filter override.
        motor.Teleport(new Vector3(0,7.2f,113.5f),Quaternion.identity);Check(arena.TryEnter(),"Re-enter actual phase1 after native respawn");vitals.IsInvulnerable=true;yield return HoldRmb(2.2f);Check(!p1.ShieldClosed,"Restored phase1 shield must be broken again");
        // Keep An on the real annulus, not 1.7m behind a boss still over the R4 pool.
        motor.GetComponent<PlayerCameraController>().SetAngles(0,0);yield return FocusEditor();
        for(int i=0;i<6&&boss.Phase==1;i++)
        {
            float prior=boss.Health.Current;yield return Melee();
            report.notes.Add("P1 hit"+(i+1)+": HP="+boss.Health.Current+", boss="+boss.transform.position+", An="+motor.transform.position+", yaw="+motor.GetComponent<PlayerCameraController>().Yaw+", stamina="+motor.GetComponent<PlayerStamina>().CurrentStamina+", input="+AppRoot.Instance.Input.GameplayActive+", shield="+p1.ShieldClosed);
            bool hit=boss.Health.Current<prior||boss.Flow.State==HacSuongPhaseFlow.PhaseState.Transition;Check(hit,"Real LMB damages exposed phase1: hit"+(i+1));if(!hit){Finish();yield break;}
        }
        Check(boss.Flow.State==HacSuongPhaseFlow.PhaseState.Transition&&!DamageBoss(10),"P5A three-second transition remains invulnerable");
        yield return Wait(()=>boss.Phase==2,5,"Actual phase1 completion commits phase2");Check(progress.SavedPhase==2&&boss.Health.Current==120&&!progress.IsDefeated,"Native phase2 full HP, no premature victory");
        // First exercise natural slam and a real phase2 combat death.
        motor.Teleport(new Vector3(0,7.2f,111),Quaternion.identity);vitals.RestoreFull();vitals.IsInvulnerable=false;yield return Wait(()=>p2.State==HacSuongAirPhase.AirState.SlamTelegraph,7,"Air phase hovers then telegraphs a slam");Check(!DamageBoss(20),"Hover/telegraph rejects boss damage");
        hp=vitals.CurrentHealth;yield return new WaitForSeconds(1.0f);Check(vitals.CurrentHealth==hp,"Slam does not damage during its1.2s warning");
        yield return Wait(()=>vitals.CurrentHealth<hp,2,"Actual slam deals damage at landing");Check(Mathf.Approximately(hp-vitals.CurrentHealth,25),"Slam deals25 exactly once");
        vitals.RestoreFull();vitals.TryTakeDamage(new DamageInfo(gameObject,75,DamageTeam.Neutral));oldWorld=world;
        yield return Wait(()=>vitals.IsDead||oldWorld==null,12,"Next real slam kills An at25HP");yield return WaitRespawn(oldWorld,2);
        Check(p1.ShieldClosed&&focus.Progress==0&&p2.State==HacSuongAirPhase.AirState.Waiting,"Save restore clears shield/focus/air attack transients");
        // Actual reused WindColumn lifts An; ground Focus is insufficient.
        motor.Teleport(new Vector3(4.2f,7.2f,122.2f),Quaternion.identity);Check(arena.TryEnter(),"Re-enter saved phase2");vitals.IsInvulnerable=true;
        Check(!p2.CanBeFocused&&!DamageBoss(20),"Ground cannot stun or damage hovering boss");
        // Native PlayerMotor settles within 0.3m below hoverTopY; do not wait past Hover for an unreachable exact Y.
        yield return Wait(()=>motor.IsHovering&&motor.transform.position.y>=15.19f,4,"Unmodified C2 WindColumn lifts An within native 0.3m hover tolerance");
        report.notes.Add("Actual Wind hover Y="+motor.transform.position.y+", configured top="+wind.HoverTopY);
        if(!motor.IsHovering){Finish();yield break;}
        Check(wind.IsActive&&WindColumn.PlayerInActiveColumn&&world.Has(StateSet.Abilities,WorldIds.AbilityWind),"Existing Wind ability and column are genuinely active");
        yield return Wait(()=>p2.State==HacSuongAirPhase.AirState.Hover,3,"Boss reaches actual air point");yield return Aim(focus.AimPoint.position);yield return Capture("P5_Phase2_WindFocus");
        Check(!Physics.CheckCapsule(new Vector3(0,16,118),new Vector3(0,19,118),.95f,1<<3,QueryTriggerInteraction.Ignore),"5m flying boss clears P5 ceiling");
        Check(!Physics.CheckSphere(Camera.main.transform.position,.1f,1<<3,QueryTriggerInteraction.Ignore),"Gameplay camera is clear of Environment while hovering");
        yield return HoldRmb(1.65f);Check(p2.StunsTriggered>0,"Real Focus from actual Wind hover triggers1.5s stun requirement");yield return Wait(()=>p2.State==HacSuongAirPhase.AirState.Stunned,2,"Boss lands into real four-second stun");
        if(p2.State!=HacSuongAirPhase.AirState.Stunned){Finish();yield break;}
        Vector3 side=boss.transform.position+Vector3.left*1.7f+Vector3.up*.2f;motor.Teleport(side,Quaternion.Euler(0,90,0));motor.GetComponent<PlayerCameraController>().SetAngles(90,0);yield return FocusEditor();float health=boss.Health.Current;yield return Melee();Check(Mathf.Approximately(health-boss.Health.Current,20),"Real LMB damages grounded stunned boss");
        Check(DamageBoss(200)&&boss.Health.Current==60&&!DamageBoss(20),"Existing BossBase stun window caps total damage at60");yield return Capture("P5_Phase2_Stunned");
        yield return Wait(()=>p2.State==HacSuongAirPhase.AirState.Returning||p2.State==HacSuongAirPhase.AirState.Hover,5,"Four-second stun ends and boss returns airborne");Check(!DamageBoss(20),"Damage closes outside landed/stunned windows");
        motor.Teleport(new Vector3(0,7.2f,111),Quaternion.identity);yield return Wait(()=>p2.State==HacSuongAirPhase.AirState.Landed,9,"Next actual slam exposes1.5s landed window");
        motor.Teleport(boss.transform.position+Vector3.back*1.7f+Vector3.up*.2f,Quaternion.identity);motor.GetComponent<PlayerCameraController>().SetAngles(0,0);yield return Melee();Check(boss.Health.Current==40,"Real LMB damages landed boss");Check(DamageBoss(40),"Remaining legal landed-window damage depletes phase2");
        yield return Wait(()=>boss.Phase==3,5,"Actual phase2 completion commits phase3 through P5A");Check(progress.SavedPhase==3&&boss.Health.Current==120&&!boss.HasCurrentMechanic&&!DamageBoss(999),"Phase3 remains blocked with no Earth replacement");
        var disk=JsonUtility.FromJson<SaveData>(File.ReadAllText(slot));Check(disk.schemaVersion==4&&disk.world.ints.Single().value==3&&!disk.world.Get(StateSet.Bosses).Contains(Chapter05P5Progress.BossId),"Native schema4 stores phase3 without a boss victory");
        Check(!world.Has(StateSet.Abilities,WorldIds.AbilityEarth)&&!world.Has(StateSet.Abilities,WorldIds.AbilityWater),"No Earth/Water abilities fabricated");
        report.notes.Add("Temporary player invulnerability used only to isolate Focus/camera/damage-window timing; real damage/death tests used invulnerability=false. Position fixtures do not replace movement/AI/phase mechanics.");report.notes.Add("Unique slot: "+slot);Finish();
    }
    void Finish()
    {
        if(finished)return;finished=true;foreach(var p in personal)Check(Hash(p.Key)==p.Value,"Personal save unchanged: "+Path.GetFileName(p.Key));
        if(actions)actions.devices=oldDevices;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(mouse!=null)InputSystem.RemoveDevice(mouse);if(oldKeyboard!=null)oldKeyboard.MakeCurrent();if(oldMouse!=null)oldMouse.MakeCurrent();
        Application.runInBackground=oldBackground;Time.captureDeltaTime=oldCapture;Application.logMessageReceived-=Log;SessionState.SetBool(RequestKey,false);File.WriteAllText(Dir+"/P5BPlayMode.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
}
#endif
