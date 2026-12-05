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

// Explicit opt-in; verifies live particles and real lift triggers without OS input simulation.
public sealed class Chapter02WindVefectsProbe : MonoBehaviour
{
    [Serializable]class Report
    {
        public string environment="Unity 6000.4.8f1 Editor Play Mode. Actual particle advancement, trigger lift and state activation; AI isolated. Not a Windows benchmark or keyboard landing test.";
        public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>();
    }
    readonly Report report=new Report();string[] paths;byte[][] originals;bool finished,oldBackground;float began;
    static T Find<T>()where T:Component=>FindAnyObjectByType<T>();
    static T[] All<T>()where T:Component=>FindObjectsByType<T>(FindObjectsInactive.Include);
    static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    static GameObject Visual(WindColumn w)=>Field<GameObject>(w,"visual");
    static Transform Effect(WindColumn w)=>Visual(w).transform.Find("VIS_Vefects_JadeUpdraft");
    static byte[] Bytes(string p)=>File.Exists(p)?File.ReadAllBytes(p):null;
    static bool Same(byte[] a,byte[] b)=>a==null?b==null:b!=null&&a.SequenceEqual(b);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Init()
    {
        if(!SessionState.GetBool("SonDoong.C2VefectsWindProbe",false))return;SessionState.SetBool("SonDoong.C2VefectsWindProbe",false);
        var g=new GameObject("C2VefectsWindProbe");DontDestroyOnLoad(g);g.AddComponent<Chapter02WindVefectsProbe>();
    }
    void Awake()
    {
        began=Time.realtimeSinceStartup;oldBackground=Application.runInBackground;Application.runInBackground=true;
        var path=Path.Combine(Application.persistentDataPath,"save_v1.json");paths=new[]{path,path+".bak",path+".tmp"};originals=paths.Select(Bytes).ToArray();
        Application.logMessageReceived+=Log;
        foreach(var c in All<EnemyBrain>())c.enabled=false;foreach(var c in All<ThrowerBrain>())c.enabled=false;foreach(var c in All<ArenaGate>())c.enabled=false;foreach(var c in All<CheckpointTrigger>())c.enabled=false;foreach(var c in All<BossChimLac>())c.enabled=false;
    }
    void Log(string s,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.errors.Add(s);}
    void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);report.checks.Add(message);}
    void Update(){if(!finished&&Time.realtimeSinceStartup-began>75){report.failures.Add("Probe exceeded 75 real seconds.");Finish();}}
    IEnumerator Wait(Func<bool> condition,float seconds,string label)
    {float end=Time.realtimeSinceStartup+seconds;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Check(condition(),label);}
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
    IEnumerator Run()
    {
        yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.SecondChapterScene&&AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing&&Find<SaveService>()?.IsReady==true,35,"C2 session and save service ready");
        var world=Find<WorldStateStore>();world.Restore(new WorldSnapshot());
        var winds=All<WindColumn>();Check(winds.Length==7,"Seven original wind roots present");
        foreach(var wind in winds)
        {
            var effect=Effect(wind);Check(effect&&effect.GetComponentsInChildren<ParticleSystem>(true).Length==8,"Four Vefects layers with source emitters: "+wind.name);
            Check(!Visual(wind).GetComponent<Renderer>().enabled&&!Visual(wind).transform.Find("VIS_C2_WindParticles").gameObject.activeSelf,"Legacy cylinder and particles retired: "+wind.name);
            Check(effect.GetComponentsInChildren<Collider>(true).Length==0&&effect.GetComponentsInChildren<MonoBehaviour>(true).Length==0,"Presentation adds no colliders or scripts: "+wind.name);
            Check(effect.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m).All(m=>m.shader&&m.shader.isSupported),"Effect shaders supported: "+wind.name);
        }
        var puzzle=winds.Single(w=>w.name=="WindColumn_P3_Final");var arena=winds.Single(w=>w.name=="WindColumn_Arena");
        Check(!puzzle.IsActive&&!Visual(puzzle).activeSelf,"Puzzle wind starts hidden and inactive");
        Check(!arena.IsActive&&!Visual(arena).activeSelf,"Arena wind stays hidden without Long Gio Lon");
        puzzle.Activate();Check(puzzle.IsActive&&Effect(puzzle).gameObject.activeInHierarchy,"Puzzle activation enables the new effect through the original visual ref");
        world.TryAdd(StateSet.BossTools,"c2_tool_long_gio_lon");Check(arena.IsActive&&Effect(arena).gameObject.activeInHierarchy,"Boss-tool state activates arena effect");
        var tutorial=winds.Single(w=>w.name=="WindColumn_P1_Tut");var motor=Find<PlayerMotor>();
        world.TryAdd(StateSet.Abilities,WorldIds.MovementKit);world.TryAdd(StateSet.Abilities,WorldIds.AbilityWind);world.TryAdd(StateSet.Flags,WorldIds.FlagLantern);Find<LanternController>().ApplySavedState(true);
        motor.Teleport(tutorial.transform.position+Vector3.up*.15f,Quaternion.Euler(0,90,0));Physics.SyncTransforms();
        yield return Wait(()=>motor.IsHovering&&motor.transform.position.y>tutorial.transform.position.y+2,6,"Original physical wind trigger lifts player with the new art");
        var flow=Effect(tutorial).GetComponentsInChildren<ParticleSystem>(true).Single(p=>p.name=="Wind Particles");
        yield return Wait(()=>flow.particleCount>0,4,"Vefects mesh ribbons are emitting live particles");
        var particles=new ParticleSystem.Particle[flow.main.maxParticles];int count=flow.GetParticles(particles);var before=particles.Take(count).GroupBy(p=>p.randomSeed).ToDictionary(g=>g.Key,g=>g.First().position);
        int frame=Time.frameCount;float time=Time.time;yield return new WaitForSeconds(.45f);count=flow.GetParticles(particles);
        Check(Time.frameCount>frame&&Time.time>time+.2f,"Actual game frames and scaled simulation time advance");
        Check(particles.Take(count).Any(p=>before.TryGetValue(p.randomSeed,out var old)&&p.position.y>old.y+.1f),"Surviving Vefects ribbon particles visibly rise over time");
        Check(flow.velocityOverLifetime.orbitalY.constant>0&&flow.rotationOverLifetime.y.constant>0,"Gentle orbital drift and ribbon rotation stay enabled");
        foreach(var ps in Effect(tutorial).GetComponentsInChildren<ParticleSystem>(true))Check(ps.particleCount<=ps.main.maxParticles,"Live particle cap respected: "+ps.name);
        ScreenCapture.CaptureScreenshot("docs/images/c2-wind-vefects-game-2026-11-08.png");yield return null;
        world.Restore(new WorldSnapshot());Check(!puzzle.IsActive&&!arena.IsActive&&!Effect(puzzle).gameObject.activeInHierarchy&&!Effect(arena).gameObject.activeInHierarchy,"Restoring unsolved/no-tool state turns off both new effects");
        Check(paths.Select((p,i)=>Same(Bytes(p),originals[i])).All(x=>x),"Visual and lift regression did not write personal save files");
    }
    void Finish()
    {
        if(finished)return;finished=true;Time.timeScale=1;
        try{for(int i=0;i<paths.Length;i++)if(!Same(Bytes(paths[i]),originals[i])){if(originals[i]!=null)File.WriteAllBytes(paths[i],originals[i]);else if(File.Exists(paths[i]))File.Delete(paths[i]);}}
        catch(Exception e){report.failures.Add("Save preservation: "+e);}
        Application.runInBackground=oldBackground;Application.logMessageReceived-=Log;Directory.CreateDirectory("docs/reports");File.WriteAllText("docs/reports/C2_WindVefects_PlayMode_2026-11-08.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
}
#endif
