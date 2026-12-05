#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Explicit opt-in regression for the new C2 coordinates. Does not run on normal play/build.
public sealed class Chapter02ApprovedWorldProbe : MonoBehaviour
{
    [Serializable] class Report
    {
        public string mode="Unity 6000.4.8f1 Editor Play Mode: C1 progression fixture; AI isolated; wind trigger; InputReader walking/jump only when real Game View focus is available (otherwise explicitly skipped); three native save/menu/Continue checkpoints; five Game View captures. Not a manual full-chapter or Windows performance test.";
        public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),screenshots=new List<string>(),skipped=new List<string>();
    }
    readonly Report report=new Report();
    string[] paths,hashes;bool[] existed;string folder;bool finished,completed,oldBackground,oldMaximized;
    PlayerMotor motor;WorldStateStore world;Keyboard keyboard,previousKeyboard;float lastProgress;
    static T Find<T>() where T:Component => FindAnyObjectByType<T>();
    static T[] All<T>() where T:Component => FindObjectsByType<T>(FindObjectsInactive.Include);
    static string Hash(string p){if(!File.Exists(p))return "absent";using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(File.ReadAllBytes(p)));}
    static readonly Vector3[] Old={Vector3.zero,new Vector3(5,0,16),new Vector3(5,0,31),new Vector3(5,0,38),new Vector3(5,0,38)};
    static readonly Vector3[] New={Vector3.zero,new Vector3(22,0,-5),new Vector3(37.75f,0,18),new Vector3(37.75f,0,29),new Vector3(37.75f,0,29)};
    static readonly float[] Yaw={90,90,0,-90,-90};
    static Vector3 Map(int i,Vector3 p)=>New[i]+Quaternion.Euler(0,Yaw[i],0)*(p-Old[i]);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Init()
    {
        if(!SessionState.GetBool("SonDoong.C2ApprovedProbe",false))return;
        SessionState.SetBool("SonDoong.C2ApprovedProbe",false);
        var go=new GameObject("C2ApprovedProbe");DontDestroyOnLoad(go);go.AddComponent<Chapter02ApprovedWorldProbe>();
    }
    void Awake()
    {
        oldBackground=Application.runInBackground;Application.runInBackground=true;Application.logMessageReceived+=Log;
        oldMaximized=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).maximized;
        string p=Path.Combine(Application.persistentDataPath,"save_v1.json");paths=new[]{p,p+".bak",p+".tmp"};existed=paths.Select(File.Exists).ToArray();hashes=paths.Select(Hash).ToArray();
        folder="Logs/C2ApprovedSaveBackup_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff");Directory.CreateDirectory(folder);
        for(int i=0;i<paths.Length;i++)if(existed[i])File.Copy(paths[i],folder+"/"+i+".original");
        SceneManager.sceneLoaded+=Loaded;Isolate();lastProgress=Time.realtimeSinceStartup;
    }
    void Log(string s,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.errors.Add(s);}
    void Loaded(Scene scene,LoadSceneMode mode)=>Isolate();
    void Isolate(){foreach(var c in All<EnemyBrain>())c.enabled=false;foreach(var c in All<ThrowerBrain>())c.enabled=false;foreach(var c in All<ArenaGate>())c.enabled=false;foreach(var c in All<CheckpointTrigger>())c.enabled=false;}
    void Check(bool ok,string message)
    {if(!ok)throw new InvalidOperationException(message);report.checks.Add(message);lastProgress=Time.realtimeSinceStartup;File.WriteAllText("Logs/C2Approved-progress.json",JsonUtility.ToJson(report,true));}
    void Update(){if(!finished&&Time.realtimeSinceStartup-lastProgress>100){report.failures.Add("Probe stalled; focused="+Application.isFocused);Finish();}}
    IEnumerator Start()
    {
        var stack=new Stack<IEnumerator>();stack.Push(Run());
        while(stack.Count>0)
        {
            bool more=false;object current=null;Exception error=null;
            try{more=stack.Peek().MoveNext();if(more)current=stack.Peek().Current;}catch(Exception e){error=e;}
            if(error!=null){report.failures.Add(error.ToString());break;}
            if(!more){stack.Pop();continue;}if(current is IEnumerator nested)stack.Push(nested);else yield return current;
        }
        Finish();
    }
    void Finish()
    {
        if(finished)return;finished=true;Time.timeScale=1;
        if(!completed&&report.failures.Count==0)report.failures.Add("Interrupted before completion.");
        if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(previousKeyboard!=null)previousKeyboard.MakeCurrent();
        try
        {
            for(int i=0;i<paths.Length;i++){if(existed[i])File.Copy(folder+"/"+i+".original",paths[i],true);else if(File.Exists(paths[i]))File.Delete(paths[i]);}
            Check(paths.Select(Hash).SequenceEqual(hashes),"Personal primary, backup and temp saves restored byte-for-byte");
        }catch(Exception e){report.failures.Add("Save restoration: "+e);}
        Application.runInBackground=oldBackground;Application.logMessageReceived-=Log;SceneManager.sceneLoaded-=Loaded;
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).maximized=oldMaximized;
        Directory.CreateDirectory("docs/reports");File.WriteAllText("docs/reports/C2_Approved_PlayMode_2026-11-08.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
    IEnumerator Wait(Func<bool> condition,float timeout,string label)
    {float end=Time.realtimeSinceStartup+timeout;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Check(condition(),label);}
    IEnumerator Ready()
    {
        yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.SecondChapterScene&&AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing&&Find<SaveService>()?.IsReady==true,55,"C2 session ready");
        motor=Find<PlayerMotor>();world=Find<WorldStateStore>();Isolate();for(int i=0;i<5;i++)yield return null;
    }
    void Position(Vector3 p,float yaw)
    {Keys();motor.enabled=true;motor.Teleport(p,Quaternion.Euler(0,yaw,0));motor.GetComponent<PlayerCameraController>().SetAngles(yaw,8);Physics.SyncTransforms();}
    void Keys(params Key[] keys){if(keyboard!=null)InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));}
    IEnumerator Drive(Vector3 destination)
    {
        float end=Time.realtimeSinceStartup+14;
        while(true)
        {
            var delta=destination-motor.transform.position;delta.y=0;if(delta.magnitude<.25f)break;
            if(Time.realtimeSinceStartup>end){Keys();throw new InvalidOperationException("Walking blocked: "+motor.transform.position+" -> "+destination);}
            motor.GetComponent<PlayerCameraController>().SetAngles(Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg,8);Keys(Key.W);yield return null;
        }
        Keys();yield return null;Check(true,"Physical InputReader walk reached "+destination);
        Check(motor.transform.position.y>destination.y-.5f,"Controller remained supported on connector");
    }
    IEnumerator Screenshot(int zone)
    {
        yield return new WaitForSecondsRealtime(.8f);
        string p="docs/images/c2-approved-game-p"+(zone+1)+"-2026-11-08.png";Directory.CreateDirectory("docs/images");var requested=DateTime.UtcNow;ScreenCapture.CaptureScreenshot(p);
        yield return Wait(()=>File.Exists(p)&&File.GetLastWriteTimeUtc(p)>=requested,10,"Fresh Game View P"+(zone+1));report.screenshots.Add(p);
    }
    IEnumerator Run()
    {
        yield return Ready();
        world.Restore(new WorldSnapshot());Find<InventoryService>().Restore(new List<InventorySlotDto>());
        foreach(string id in new[]{WorldStateStore.DrumA,WorldStateStore.DrumB,WorldStateStore.DrumC})world.TryAdd(StateSet.Fragments,id);
        foreach(string id in new[]{WorldStateStore.DrumPuzzleId,WorldStateStore.MirrorPuzzleId,WorldIds.RelicRestoredC1})world.TryAdd(StateSet.Puzzles,id);
        world.TryAdd(StateSet.Seals,WorldIds.SealGarden);world.TryAdd(StateSet.Doors,WorldIds.DoorKimQuy);world.TryAdd(StateSet.Bosses,WorldIds.GuardianBoss);
        foreach(string id in new[]{WorldIds.MovementKit,WorldIds.AbilityWind})world.TryAdd(StateSet.Abilities,id);
        world.TryAdd(StateSet.Flags,WorldIds.FlagLantern);Find<LanternController>().ApplySavedState(true);
        previousKeyboard=Keyboard.current;keyboard=InputSystem.AddDevice<Keyboard>("C2ApprovedKeyboard");keyboard.MakeCurrent();Keys();yield return null;
        var view=EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor"));view.maximized=true;view.Focus();
        float focusEnd=Time.realtimeSinceStartup+15;
        while(!(Application.isFocused&&AppRoot.Instance.Input.GameplayActive)&&Time.realtimeSinceStartup<focusEnd)yield return null;
        bool focused=Application.isFocused&&AppRoot.Instance.Input.GameplayActive;
        if(focused)Check(true,"Real Game View focus and gameplay input active");
        else report.skipped.Add("Space landing and four connector InputReader walks: Editor Game View never obtained OS/gameplay focus. Production input guard retained.");
        Check(All<WindColumn>().Length==7&&All<QuizPedestal>().Length==4&&All<SequenceInputNode>().Length==3,"C2 runtime mechanic counts retained");
        // Real trigger/lift and real Space+W input in the rotated opening room.
        var wind=All<WindColumn>().Single(w=>w.name=="WindColumn_P1_Tut");
        Position(wind.transform.position+Vector3.up*.1f,90);
        yield return Wait(()=>motor.IsHovering,5,"Rotated P1 wind trigger raises player into hover");
        if(focused)
        {
            Keys(Key.W,Key.Space);yield return null;Keys(Key.W);yield return new WaitForSeconds(.48f);Keys();yield return new WaitForSeconds(1.0f);
            Check(motor.transform.position.x>5&&motor.transform.position.x<8.2f&&motor.transform.position.y>4.7f,"Space from hover lands on rotated P1 ledge");
            Position(new Vector3(11,5.1f,-5),90);yield return Drive(new Vector3(15,5.1f,-5));
            Position(new Vector3(31,13.1f,-9.25f),90);yield return Drive(new Vector3(41.8f,13.1f,-9.25f));
            yield return Drive(new Vector3(42,13.1f,10.6f));
            Position(new Vector3(37.75f,18.1f,25.4f),0);yield return Drive(new Vector3(37.75f,18.1f,28.5f));
        }
        var points=new[]{new Vector3(0,.1f,-6),new Vector3(4.5f,9.1f,13.6f),new Vector3(6.5f,13.1f,27),new Vector3(5,18.1f,43),new Vector3(5,18.1f,76)};
        var atmosphere=Find<Chapter02Atmosphere>();var zoneMethod=typeof(Chapter02Atmosphere).GetMethod("ZoneAt",BindingFlags.Instance|BindingFlags.NonPublic);
        for(int i=0;i<points.Length;i++)
        {
            Position(Map(i,points[i]),Yaw[i]);yield return new WaitForSeconds(.25f);
            Check((int)zoneMethod.Invoke(atmosphere,new object[]{motor.transform.position})==i,"Correct ring-map zone banner P"+(i+1));
            Check(!Physics.CheckCapsule(motor.transform.position+Vector3.up*.4f,motor.transform.position+Vector3.up*1.4f,.28f,1<<3,QueryTriggerInteraction.Ignore),"Player/camera standing clearance P"+(i+1));
            yield return Screenshot(i);
        }
        foreach(string id in new[]{"c2_cp_start","c2_cp_mid","c2_cp_arena"})
        {
            Check(Find<SaveService>().SaveAt(id),"Native save at "+id);
            AppRoot.Instance.Session.ReturnToMainMenu();yield return Wait(()=>AppRoot.Instance.Session.State==GameSession.SessionState.MainMenu,30,"Main menu loaded");
            AppRoot.Instance.Session.Continue();yield return Ready();
            var cp=All<MonoBehaviour>().OfType<ICheckpoint>().Single(c=>c.CheckpointId==id);
            Check(Vector3.Distance(motor.transform.position,cp.SpawnPoint.position)<.6f,"Continue uses new spawn for "+id);
            Check(!Physics.CheckCapsule(cp.SpawnPoint.position+Vector3.up*.4f,cp.SpawnPoint.position+Vector3.up*1.4f,.28f,1<<3,QueryTriggerInteraction.Ignore),"Continue spawn capsule clear "+id);
        }
        completed=true;
    }
}
#endif
