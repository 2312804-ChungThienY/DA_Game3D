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

// Explicit Editor-only runtime fixtures. No test progress enters the authored scene.
public sealed class Chapter05P1ContentProbe : MonoBehaviour
{
    public const string Key="SonDoong.C5.P1ContentProbe";
    const string Dir="docs/reports/C5_P1_Content_2026-11-12";
    [Serializable] sealed class Report
    {
        public string mode="Unity 6000.4.8f1 Editor Play Mode; native LoreStele/QuizPanel/QuizPedestal/RewardService/SaveAt/LoadGame/Continue; isolated inventory/position/IO fixtures; no fabricated C3/C4 relics";
        public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),warnings=new List<string>(),expectedIoErrors=new List<string>(),notes=new List<string>();
    }
    readonly Report report=new Report();readonly Dictionary<string,string> personal=new Dictionary<string,string>();
    Chapter05P1Progress progress;SaveService save;WorldStateStore world;InventoryService inventory;PlayerMotor motor;PlayerVitals vitals;LanternController lantern;QuizPanel panel;
    Keyboard keyboard,previousKeyboard;InputActionAsset inputAsset;UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? previousDevices;
    bool finished,oldBackground,expectIo;string file,path;float deadline;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install()
    {
        if(!SessionState.GetBool(Key,false)||SceneManager.GetActiveScene().path!=Chapter05EditorEntry.ScenePath)return;
        SessionState.SetBool(Key,false);var go=new GameObject("C5_P1_Content_OptIn");DontDestroyOnLoad(go);go.AddComponent<Chapter05P1ContentProbe>();
    }
    static string Hash(string p){if(!File.Exists(p))return null;using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p)));}
    void Awake()
    {
        oldBackground=Application.runInBackground;Application.runInBackground=true;deadline=Time.realtimeSinceStartup+240;
        foreach(string n in new[]{"save_v1.json","save_v1.json.bak","save_v1.json.tmp"}){string p=Path.Combine(Application.persistentDataPath,n);personal[p]=Hash(p);}
        Application.logMessageReceived+=Log;StartCoroutine(Run());
    }
    void Update(){if(!finished&&Time.realtimeSinceStartup>deadline){Check(false,"P1 content probe timeout");Finish();}}
    void Log(string text,string stack,LogType type)
    {
        if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)
        {
            if(expectIo&&text.Contains("Sharing violation")){report.expectedIoErrors.Add(text);EditorApplication.delayCall+=()=>EditorApplication.isPaused=false;}
            else report.errors.Add(text+"\n"+stack);
        }
        else if(type==LogType.Warning)report.warnings.Add(text);
    }
    void Check(bool value,string label){(value?report.checks:report.failures).Add(label);}
    IEnumerator Wait(Func<bool> ready,string label,float seconds=20)
    {float end=Time.realtimeSinceStartup+seconds;while(!ready()&&Time.realtimeSinceStartup<end)yield return null;Check(ready(),label);}
    static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    T Find<T>() where T:UnityEngine.Object=>FindObjectsByType<T>(FindObjectsInactive.Include).Single();
    void Bind()
    {
        progress=Find<Chapter05P1Progress>();save=Find<SaveService>();world=Find<WorldStateStore>();inventory=Find<InventoryService>();motor=Find<PlayerMotor>();vitals=motor.GetComponent<PlayerVitals>();lantern=motor.GetComponent<LanternController>();panel=Find<QuizPanel>();
        foreach(var enemy in GameObject.Find("Gameplay/P1").GetComponentsInChildren<EnemyHealth>(true))enemy.gameObject.SetActive(false);
    }
    static WorldSnapshot Fresh()
    {var w=new WorldSnapshot();w.sets.Add(new StringSetDto{set="Flags",ids=new List<string>{WorldIds.FlagLantern}});return w;}
    void ResetFixture()
    {if(panel.IsOpen)panel.CloseFromBack();world.Restore(Fresh());inventory.Restore(new List<InventorySlotDto>());lantern.ApplySavedState(true);}
    Chapter05P1Interaction Proxy(string n)=>GameObject.Find("Gameplay/P1/"+n).GetComponent<Chapter05P1Interaction>();
    void AtQuiz(){motor.Teleport(new Vector3(0,.2f,37.5f),Quaternion.identity);motor.GetComponent<PlayerCameraController>().SetAngles(0,0);Physics.SyncTransforms();}
    IEnumerator OpenQuiz()
    {AtQuiz();Proxy("QuizPedestal_C5_P1").Interact(motor.gameObject);yield return Wait(()=>panel.IsOpen,"Native P1 QuizPanel opens through IInteractable");}
    bool ReadDisk(out SaveData data)
    {object[] args={path,null};bool ok=(bool)typeof(SaveService).GetMethod("TryRead",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);data=(SaveData)args[1];return ok;}
    IEnumerator FocusGame()
    {
        float end=Time.realtimeSinceStartup+10;
        while((!Application.isFocused||!AppRoot.Instance.Input.GameplayActive)&&Time.realtimeSinceStartup<end){EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();yield return null;}
        yield return null;yield return null;yield return null;
    }
    IEnumerator Run()
    {
        yield return Wait(()=>AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,"Direct C5 enters existing Playing session");Bind();
        file="P1_Content_"+Guid.NewGuid().ToString("N")+".json";path=Path.GetFullPath("SourceAssets/TestSaves/C5_P4/"+file);
        Check(!save.IsReady,"P1 services remain lazy until camp/interaction");Check(progress.ConfigureEditorSaveSlot(file),"Unique Editor writer slot selected before SaveService.Start");
        var cp=GameObject.Find("Gameplay/P1/CP_C5_Start").GetComponentInChildren<CheckpointAltar>(true);
        Check(cp.SpawnPoint.position==new Vector3(0,.2f,2)&&cp.CheckpointId=="c5_cp_start","Native P1 checkpoint targets exact Spawn_C5");
        Check(Vector3.Distance(motor.transform.position,new Vector3(0,0,2))<.3f,"Direct C5 still spawns inside P1 safely");
        vitals.TryTakeDamage(new DamageInfo(gameObject,20,DamageTeam.Neutral));motor.Teleport(new Vector3(-1,.2f,4),Quaternion.identity);Proxy("CP_C5_Start").Interact(motor.gameObject);
        yield return Wait(()=>save.IsReady&&File.Exists(path),"Camp E adapter activates the existing service and native SaveAt writes isolated slot");
        Check(vitals.CurrentHealth==vitals.MaxHealth&&lantern.Energy==lantern.MaxEnergy,"Camp save restores HP and lantern resources");
        Check(ReadDisk(out SaveData disk)&&disk.schemaVersion==4&&disk.chapterId=="c5"&&disk.checkpointId=="c5_cp_start","Native P1 file is schema4/C5/start checkpoint");
        Check(!world.Has(StateSet.Puzzles,"c3_relic_restored")&&!world.Has(StateSet.Puzzles,"c4_relic_restored"),"Camp grants no C3/C4 relic completion");

        var lore=GameObject.Find("Gameplay/P1/Lore_C5_P1").GetComponentInChildren<LoreStele>(true);var reveal=lore.GetComponent<LanternRevealSurface>();
        motor.Teleport(new Vector3(-2,.2f,8),Quaternion.identity);typeof(LanternController).GetField("lanternOn",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(lantern,false);yield return new WaitForSeconds(.3f);
        Check(!reveal.IsRevealed&&!lore.IsRead,"Lantern off cannot reveal or collect P1 lore");
        lantern.ApplySavedState(true);var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="P1_LOS_EditorFixture";wall.layer=3;wall.transform.position=new Vector3(-2,1.3f,9);wall.transform.localScale=new Vector3(1.5f,3,.2f);Physics.SyncTransforms();yield return new WaitForSeconds(.3f);
        Check(!reveal.IsRevealed&&!lore.IsRead,"Environment wall blocks native lore LOS");Destroy(wall);yield return null;yield return new WaitForSeconds(.3f);
        Check(reveal.IsRevealed&&lore.IsRead,"Real LanternRevealSurface reveals and records Lore_C5_P1");Proxy("Lore_C5_P1").Interact(motor.gameObject);yield return null;
        var cards=Find<StoryCardPanel>();Check(cards.IsOpen,"Lore E opens existing StoryCardPanel");cards.CloseFromBack();
        Check(progress.TrySaveCamp(),"Read lore can be saved at native P1 checkpoint");world.Restore(Fresh());save.LoadGame();yield return null;Check(world.Has(StateSet.Lore,"c5_lore_p1"),"Native LoadGame restores P1 lore");
        motor.Teleport(new Vector3(0,.2f,2),Quaternion.identity);yield return new WaitForSeconds(.3f);Check(!reveal.IsRevealed&&lore.IsRead,"Moving beyond reveal range hides text while journal lore persists");

        yield return OpenQuiz();panel.CloseFromBack();Check(!world.Has(StateSet.QuizAnswered,"c5_qz_p1")&&inventory.Count(InventoryService.ThuocMau)==0,"Esc cancels without answer, score or reward");
        yield return OpenQuiz();int correct=panel.Current.correctIndex;panel.Choose((correct+1)%4);Check(panel.IsOpen&&world.Has(StateSet.Flags,WorldIds.QuizMistakeFlag("c5_qz_p1")),"Wrong choice keeps panel open and records native mistake flag");
        panel.CloseFromBack();Check(progress.TrySaveCamp(),"Wrong-answer state saves without reward");save.LoadGame();yield return null;
        Check(world.Has(StateSet.Flags,WorldIds.QuizMistakeFlag("c5_qz_p1")),"Mistake penalty survives native Save/Load");
        yield return OpenQuiz();panel.Choose(correct);yield return null;yield return null;
        Check(world.Has(StateSet.QuizAnswered,"c5_qz_p1")&&!world.Has(StateSet.QuizFirstTry,"c5_qz_p1"),"Correct after wrong grants answered flag without first-try point");
        Check(inventory.Count(InventoryService.ThuocMau)==2&&progress.HasReward&&!progress.PendingSave,"Existing pedestal grants exactly two potions and completes native persistence");
        Check(ReadDisk(out disk)&&disk.world.Get(StateSet.Pickups).Contains("c5_ped_p1")&&disk.world.Get(StateSet.QuizAnswered).Contains("c5_qz_p1"),"Reward claim and quiz are persisted in one native snapshot");
        Check(!Proxy("QuizPedestal_C5_P1").CanInteract(motor.gameObject),"Claimed pedestal cannot grant twice");
        inventory.TryRemove(InventoryService.ThuocMau,1);Check(progress.TrySaveCamp(),"Consumed reward saves with claim retained");save.LoadGame();save.LoadGame();yield return null;
        Check(inventory.Count(InventoryService.ThuocMau)==1&&progress.HasReward,"Repeated LoadGame does not replenish consumed reward");

        ResetFixture();Check(progress.TrySaveCamp(),"Fresh first-try branch uses isolated empty fixture save");yield return OpenQuiz();panel.Choose(panel.Current.correctIndex);yield return null;yield return null;
        Check(world.Has(StateSet.QuizFirstTry,"c5_qz_p1")&&inventory.Count(InventoryService.ThuocMau)==2,"Native first correct choice grants one first-try flag and two potions");
        save.LoadGame();yield return null;Check(world.Has(StateSet.QuizFirstTry,"c5_qz_p1")&&inventory.Count(InventoryService.ThuocMau)==2,"First-try score and reward survive restore");
        Check(progress.Objective.Contains("rọi đèn"),"Quest tracker does not fabricate unread lore completion");

        ResetFixture();var full=new List<InventorySlotDto>();for(int i=0;i<InventoryService.SlotCount;i++)full.Add(new InventorySlotDto{slot=i,itemId=InventoryService.ThuocMau,quantity=5});inventory.Restore(full);Check(progress.TrySaveCamp(),"Full-inventory fixture saves in its own slot");
        yield return OpenQuiz();panel.Choose(panel.Current.correctIndex);yield return null;Check(world.Has(StateSet.QuizAnswered,"c5_qz_p1")&&!progress.HasReward&&inventory.Count(InventoryService.ThuocMau)==60,"Full bag records answer but grants neither partial reward nor claim");
        Check(progress.TrySaveCamp(),"Answered/full-bag state can save before claiming");save.LoadGame();yield return null;Check(!progress.HasReward&&world.Has(StateSet.QuizAnswered,"c5_qz_p1"),"Load retains pending pedestal without repeating quiz");
        inventory.TryRemove(InventoryService.ThuocMau,2);AtQuiz();Proxy("QuizPedestal_C5_P1").Interact(motor.gameObject);yield return null;yield return null;
        Check(!panel.IsOpen&&progress.HasReward&&inventory.Count(InventoryService.ThuocMau)==60,"Freeing exactly two spaces grants full reward once without reopening quiz");

        ResetFixture();Check(progress.TrySaveCamp(),"IO fixture has a previous valid native file");string before=Hash(path);yield return OpenQuiz();
        expectIo=true;using(var held=new FileStream(path+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
        {
            panel.Choose(panel.Current.correctIndex);yield return Wait(()=>report.expectedIoErrors.Count>0,"Native writer failure is exercised with a locked fixture tmp",5);
            Check(progress.PendingSave&&progress.HasReward&&inventory.Count(InventoryService.ThuocMau)==2,"IO failure keeps one complete RAM reward and exposes persistence retry");
            Check(Hash(path)==before,"Failed write preserves previous save bytes");
        }
        expectIo=false;AtQuiz();Proxy("QuizPedestal_C5_P1").Interact(motor.gameObject);yield return null;yield return null;
        Check(!progress.PendingSave&&inventory.Count(InventoryService.ThuocMau)==2,"Retry saves existing reward without granting a second copy");save.LoadGame();yield return null;
        Check(progress.HasReward&&inventory.Count(InventoryService.ThuocMau)==2,"Retried native file restores reward exactly once");

        ResetFixture();Check(progress.TrySaveCamp(),"Stale quiz callback fixture saves unanswered state");yield return OpenQuiz();save.LoadGame();yield return null;panel.Choose(correct);
        Check(!panel.IsOpen&&!progress.HasReward&&inventory.Count(InventoryService.ThuocMau)==0,"Native restore closes owned quiz and cannot invoke stale reward callback");
        Check(!world.Has(StateSet.QuizAnswered,"c5_qz_coi_nguon_1"),"P1 quiz never answers P4 secret quiz with reused content");

        previousKeyboard=Keyboard.current;keyboard=InputSystem.AddDevice<Keyboard>("C5P1ContentKeyboard");keyboard.MakeCurrent();inputAsset=InputSystem.actions;previousDevices=inputAsset.devices;inputAsset.devices=new InputDevice[]{keyboard};
        motor.Teleport(new Vector3(0,.2f,39),Quaternion.identity);motor.GetComponent<PlayerCameraController>().SetAngles(0,0);yield return FocusGame();float end=Time.time+4f,wallEnd=Time.realtimeSinceStartup+12f;
        while(motor.transform.position.z<=42.2f&&Time.time<end&&Time.realtimeSinceStartup<wallEnd)
        {if(!Application.isFocused)yield return FocusGame();InputSystem.QueueStateEvent(keyboard,new KeyboardState(UnityEngine.InputSystem.Key.W));yield return null;}
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
        report.notes.Add("P1-P2 W traversal: position="+motor.transform.position+", gameplayActive="+AppRoot.Instance.Input.GameplayActive+", session="+AppRoot.Instance.Session.State+", quizAnswered="+world.Has(StateSet.QuizAnswered,"c5_qz_p1"));
        Check(motor.transform.position.z>42&&!world.Has(StateSet.QuizAnswered,"c5_qz_p1"),"Real W crosses P1 to P2 without making optional quiz a new gate");
        Check(!world.Has(StateSet.Seals,"c5_seal_cau")&&!world.Has(StateSet.Abilities,WorldIds.AbilityEarth)&&!world.Has(StateSet.Abilities,WorldIds.AbilityWater),"Crossing corridor grants no P2 seal/Earth/Water state");
        inputAsset.devices=previousDevices;InputSystem.RemoveDevice(keyboard);keyboard=null;if(previousKeyboard!=null)previousKeyboard.MakeCurrent();

        yield return OpenQuiz();panel.Choose(panel.Current.correctIndex);yield return null;yield return null;AtQuiz();Check(progress.TrySaveCamp(),"Death test persists real P1 reward at start checkpoint");var oldWorld=world;
        vitals.IsInvulnerable=false;Check(vitals.TryTakeDamage(new DamageInfo(gameObject,1000,DamageTeam.Neutral)),"Native PlayerVitals accepts lethal P1 damage");
        yield return Wait(()=>oldWorld==null&&FindObjectsByType<Chapter05P1Progress>(FindObjectsInactive.Include).Length==1,"Existing Editor entry reloads C5 after death");Bind();
        yield return Wait(()=>world.RestoreVersion>0&&save.IsReady&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,"P1 death routing restores the same isolated native save");yield return null;
        Check(vitals.CurrentHealth==vitals.MaxHealth&&Vector3.Distance(motor.transform.position,new Vector3(0,0,2))<.3f,"Death respawns at Spawn_C5 with full HP");
        Check(progress.HasReward&&inventory.Count(InventoryService.ThuocMau)==2&&!Proxy("QuizPedestal_C5_P1").CanInteract(motor.gameObject),"Death/load keeps claim and exactly two potions");
        Check(SaveService.UseEditorContinueTestSlot(file),"Read-only native Continue hook accepts isolated P1 save");
        AppRoot.Instance.Session.ReturnToMainMenu();yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.MainMenuScene,"Native menu entry completes");
        Chapter05P6Entry.QueueEditorLoad(file,false);AppRoot.Instance.Session.Continue();yield return Wait(()=>SceneManager.GetActiveScene().name=="06_TrucLinhMach"&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,"Native Continue loads C5 P1 checkpoint");Bind();yield return null;
        Check(world.RestoreVersion>0&&progress.HasReward&&inventory.Count(InventoryService.ThuocMau)==2,"Native Continue retains P1 quiz reward without duplicate");
        Check(Vector3.Distance(motor.transform.position,new Vector3(0,0,2))<.3f&&AppRoot.Instance.Input.GameplayEnabled,"Continue restores correct spawn and Gameplay input");
        Check(!world.Has(StateSet.Puzzles,"c3_relic_restored")&&!world.Has(StateSet.Puzzles,"c4_relic_restored")&&!world.Has(StateSet.Flags,"hidden_memory_ring"),"Entire P1 test never grants missing relics or secret ring");
        var armor=GameObject.Find("Gameplay/P1/A_HacAnhVoDa");Check(armor.GetComponentsInChildren<Collider>(true).Length==0&&armor.GetComponentsInChildren<MonoBehaviour>(true).Length==0,"Armored shadow remains a non-gameplay dependency after reload/Continue");Finish();
    }
    void Finish()
    {
        if(finished)return;finished=true;SaveService.ClearEditorContinueTestSlot();
        if(inputAsset)inputAsset.devices=previousDevices;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(previousKeyboard!=null)previousKeyboard.MakeCurrent();
        foreach(var pair in personal)Check(Hash(pair.Key)==pair.Value,"Personal save unchanged: "+Path.GetFileName(pair.Key));
        Application.logMessageReceived-=Log;Application.runInBackground=oldBackground;SessionState.SetBool(Key,false);File.WriteAllText(Dir+"/P1ContentPlayMode.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
}
#endif
