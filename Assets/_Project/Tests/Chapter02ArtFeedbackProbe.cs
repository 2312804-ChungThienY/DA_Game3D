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

public sealed class Chapter02ArtFeedbackProbe : MonoBehaviour
{
    [Serializable]class Report {public string mode="Unity 6000.4.8f1 Editor Play Mode; actual arena trigger and door animation, direct world-state/ability fixtures, AI isolated. Not manual combat or a Windows build.";public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>();}
    readonly Report report=new Report();string[] paths;byte[][] originals;bool finished,oldBackground;float began;
    static T[] All<T>()where T:Component=>FindObjectsByType<T>(FindObjectsInactive.Include);
    static T Find<T>()where T:Component=>FindAnyObjectByType<T>();
    static T Field<T>(object o,string name)=>(T)o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    static byte[] Bytes(string p)=>File.Exists(p)?File.ReadAllBytes(p):null;
    static bool Same(byte[] a,byte[] b)=>a==null?b==null:b!=null&&a.SequenceEqual(b);
    static Bounds Geometry(Transform t){var rs=t.GetComponentsInChildren<Renderer>(true).Where(r=>r is MeshRenderer||r is SkinnedMeshRenderer).ToArray();if(rs.Length==0)throw new InvalidOperationException("No mesh renderers under "+t.name);var b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);return b;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Init()
    {
        if(!SessionState.GetBool("SonDoong.C2ArtFeedbackProbe",false))return;SessionState.SetBool("SonDoong.C2ArtFeedbackProbe",false);
        var g=new GameObject("C2ArtFeedbackProbe");DontDestroyOnLoad(g);g.AddComponent<Chapter02ArtFeedbackProbe>();
    }
    void Awake()
    {
        began=Time.realtimeSinceStartup;oldBackground=Application.runInBackground;Application.runInBackground=true;Application.logMessageReceived+=Log;
        string p=Path.Combine(Application.persistentDataPath,"save_v1.json");paths=new[]{p,p+".bak",p+".tmp"};originals=paths.Select(Bytes).ToArray();
        foreach(var c in All<EnemyBrain>())c.enabled=false;foreach(var c in All<ThrowerBrain>())c.enabled=false;foreach(var c in All<CheckpointTrigger>())c.enabled=false;foreach(var c in All<ArenaGate>())c.enabled=false;foreach(var c in All<BossChimLac>())c.enabled=false;
    }
    void Log(string s,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.errors.Add(s);}
    void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);report.checks.Add(label);}
    void Update(){if(!finished&&Time.realtimeSinceStartup-began>80){report.failures.Add("Probe exceeded 80 seconds.");Finish();}}
    IEnumerator Wait(Func<bool> condition,float seconds,string label){float end=Time.realtimeSinceStartup+seconds;while(!condition()&&Time.realtimeSinceStartup<end)yield return null;Check(condition(),label);}
    IEnumerator Start()
    {
        var stack=new Stack<IEnumerator>();stack.Push(Run());while(stack.Count>0){bool more=false;object next=null;Exception failure=null;try{more=stack.Peek().MoveNext();if(more)next=stack.Peek().Current;}catch(Exception e){failure=e;}if(failure!=null){report.failures.Add(failure.ToString());break;}if(!more){stack.Pop();continue;}if(next is IEnumerator nested)stack.Push(nested);else yield return next;}Finish();
    }
    IEnumerator Run()
    {
        yield return Wait(()=>SceneManager.GetActiveScene().name==GameSession.SecondChapterScene&&AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing&&Find<SaveService>()?.IsReady==true,35,"C2 session ready");
        var world=Find<WorldStateStore>();world.Restore(new WorldSnapshot());
        var lantern=Find<LanternController>();lantern.ApplySavedState(true);yield return null;
        var visual=Field<GameObject>(lantern,"lanternVisual");var lotus=visual.transform.Find("VIS_LotusLantern_C2");
        Check(lotus&&lotus.gameObject.activeInHierarchy&&lotus.GetComponent<LotusLanternVisual>(),"Lotus lamp is mounted on the original hand anchor and live controller");
        Check(!visual.transform.Find("Body").GetComponent<Renderer>().enabled&&lotus.Find("VIS_Lotus_A21").gameObject.activeInHierarchy,"Prototype round body hidden; existing A21 lotus model visible");
        Check(Geometry(lotus.Find("VIS_Lotus_A21")).size.y>.25f&&Geometry(lotus.Find("VIS_Lotus_A21")).size.y<.38f,"Lotus lamp body is hand-sized, approximately 32cm high");
        Check(Vector3.Dot(lotus.up,Vector3.up)>.99f&&Mathf.Abs((visual.transform.position-lotus.position).y-.22f)<.03f,"Held lotus stays upright beneath the grip");
        lantern.ApplySavedState(false);Check(!visual.activeSelf,"Saved unowned/off lantern hides the lotus through the original controller");lantern.ApplySavedState(true);
        var pickups=All<ItemPickup>();Check(pickups.Count(p=>p.gameObject.activeInHierarchy&&Field<string>(p,"itemId")==InventoryService.LaCam)==3&&pickups.Count(p=>p.gameObject.activeInHierarchy&&Field<string>(p,"itemId")==InventoryService.LinhChi)==3,"Three active leaves and three active mushrooms across the chapter");
        foreach(var p in pickups.Where(p=>p.gameObject.activeInHierarchy&&Field<string>(p,"itemId")==InventoryService.LaCam))
        {
            var model=p.transform.Find("VIS_LaCam_BroadLeaf");Check(model&&Geometry(model).size.y>.6f&&model.GetComponentsInChildren<MeshFilter>().All(m=>AssetDatabase.GetAssetPath(m.sharedMesh).Contains("Plant_2.fbx")),"Broad leaf model replaces grass: "+p.name);
        }
        Check(Find<InventoryService>().GetDefinition(InventoryService.LaCam).icon,"Leaf item has its matching broad-leaf icon");
        var ability=Find<AbilityPickup>();var permanent=All<Transform>().Single(t=>t.name=="VIS_AbilityFeather_PersistentAltar");world.TryAdd(StateSet.Abilities,WorldIds.AbilityWind);
        Check(ability.GetComponentsInChildren<Renderer>(true).All(r=>!r.enabled)&&permanent.gameObject.activeInHierarchy&&permanent.GetComponentsInChildren<Renderer>().All(r=>r.enabled),"First feather disappears after claim while its ritual altar stays visible");
        foreach(var p in All<QuizPedestal>())
        {
            var body=p.transform.Find("VIS_Feather_RitualAltar");Check(body&&body.GetComponentsInChildren<MeshRenderer>().Any(r=>r.name.Contains("Trong")||AssetDatabase.GetAssetPath(r.GetComponent<MeshFilter>().sharedMesh).Contains("TrongDong")),"Carved stone and engraved sun crown installed: "+p.name);
        }
        var exit=Find<ChapterExit>();var portal=Field<GameObject>(exit,"portalVisual");Check(!portal.activeSelf,"Exit portal remains hidden before the final quiz");
        world.TryAdd(StateSet.Puzzles,"c2_linhthan_done");yield return null;
        var frame=portal.transform.Find("VIS_ExitGate_Aligned");var b=Geometry(frame);
        Check(portal.activeSelf&&Mathf.Abs(b.min.y-exit.transform.position.y)<.08f&&Vector3.Distance(b.center,new Vector3(exit.transform.position.x,b.center.y,exit.transform.position.z))<.08f&&b.size.x>1.5f,"Exit frame is grounded and centred on relocated interaction");
        var door=Find<DoubleLeafGate>();var arena=Find<ArenaGate>();var blocker=Field<GameObject>(arena,"gateBehind");var left=Field<Transform>(door,"leftLeaf");var right=Field<Transform>(door,"rightLeaf");
        var leftClosed=left.localPosition;var rightClosed=right.localPosition;world.TryAdd(StateSet.Doors,"c2_door_arena");
        yield return new WaitForSeconds(.9f);
        Check(left.localPosition==leftClosed&&right.localPosition==rightClosed&&Quaternion.Angle(left.localRotation,Quaternion.identity)>5,"Entry door uses fixed outer hinges, with no side translation");
        yield return new WaitForSeconds(2.1f);Check(door.IsFullyOpen&&!Field<Collider>(door,"blocker").enabled,"Inward door opens fully and releases the original blocker");
        var lc=left.parent.InverseTransformPoint(Geometry(left).center);var rc=right.parent.InverseTransformPoint(Geometry(right).center);Check(lc.z>.3f&&rc.z>.3f,"Both door panels move behind the gate plane into the arena");
        arena.enabled=true;var boss=Find<BossChimLac>();boss.enabled=true;
        Find<PlayerMotor>().Teleport(new Vector3(arena.transform.position.x,18.18f,arena.transform.position.z),Quaternion.Euler(0,270,0));Physics.SyncTransforms();
        yield return Wait(()=>arena.IsLocked&&door.IsArenaLocked,4,"Actual arena trigger locks the same hinged doors and wakes the existing boss");boss.enabled=false;
        Check(blocker.GetComponentsInChildren<Renderer>(true).All(r=>!r.enabled),"Arena blocker retains collision without showing the purple blockout");
        yield return new WaitForSeconds(3);
        Check(Quaternion.Angle(left.localRotation,Quaternion.identity)<1&&Field<Collider>(door,"blocker").enabled,"Locked arena shows closed carved doors");
        world.TryAdd(StateSet.Bosses,"c2_boss_chim_lac");yield return new WaitForSeconds(3);
        Check(!arena.IsLocked&&!door.IsArenaLocked&&door.IsFullyOpen,"Boss-defeated fixture unlocks and reopens the doors");
        Check(paths.Select((p,i)=>Same(Bytes(p),originals[i])).All(x=>x),"Visual/arena regression did not alter personal saves");
    }
    void Finish()
    {
        if(finished)return;finished=true;Time.timeScale=1;
        try{for(int i=0;i<paths.Length;i++)if(!Same(Bytes(paths[i]),originals[i])){if(originals[i]!=null)File.WriteAllBytes(paths[i],originals[i]);else if(File.Exists(paths[i]))File.Delete(paths[i]);}}
        catch(Exception e){report.failures.Add("Save preservation: "+e);}
        Application.runInBackground=oldBackground;Application.logMessageReceived-=Log;Directory.CreateDirectory("docs/reports");File.WriteAllText("docs/reports/C2_ArtFeedback_PlayMode_2026-11-08.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
}
#endif
