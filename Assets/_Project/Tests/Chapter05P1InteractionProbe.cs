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
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class Chapter05P1InteractionProbe : MonoBehaviour
{
    public const string RequestKey="SonDoong.C5.P1InteractionProbe";
    const string Dir="docs/reports/C5_P1_Content_2026-11-12";
    [Serializable] sealed class Report
    {public List<string> checks=new List<string>(),failures=new List<string>(),errors=new List<string>(),warnings=new List<string>(),notes=new List<string>();public string mode="Editor native E/scanner/UI button and existing NavMeshAgent/EnemyBrain with isolated position/enemy fixtures; no combat controller replacement";}
    readonly Report report=new Report();readonly Dictionary<string,string> personal=new Dictionary<string,string>();
    PlayerMotor player;PlayerCameraController cameraController;Chapter05P1Progress progress;Keyboard keyboard,oldKeyboard;Mouse mouse,oldMouse;InputActionAsset actions;UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices;
    bool finished,oldBackground;float deadline;
    static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    static string Hash(string p){if(!File.Exists(p))return null;using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p)));}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install()
    {if(!SessionState.GetBool(RequestKey,false)||SceneManager.GetActiveScene().path!=Chapter05EditorEntry.ScenePath)return;SessionState.SetBool(RequestKey,false);new GameObject("C5_P1_Interaction_OptIn").AddComponent<Chapter05P1InteractionProbe>();}
    void Awake(){deadline=Time.realtimeSinceStartup+150;oldBackground=Application.runInBackground;Application.runInBackground=true;foreach(string n in new[]{"save_v1.json","save_v1.json.bak","save_v1.json.tmp"}){string p=Path.Combine(Application.persistentDataPath,n);personal[p]=Hash(p);}Application.logMessageReceived+=Log;StartCoroutine(Run());}
    void Log(string t,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)report.errors.Add(t+"\n"+stack);else if(type==LogType.Warning)report.warnings.Add(t);}
    void Update(){if(!finished&&Time.realtimeSinceStartup>deadline){Check(false,"Native interaction probe timeout");Finish();}}
    void Check(bool b,string n){(b?report.checks:report.failures).Add(n);}
    IEnumerator Wait(Func<bool> f,string n){float end=Time.realtimeSinceStartup+15;while(!f()&&Time.realtimeSinceStartup<end)yield return null;Check(f(),n);}
    IEnumerator AimAndE(Chapter05P1Interaction target,Collider body)
    {
        var gameView=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));gameView.Focus();yield return Wait(()=>AppRoot.Instance.Input.GameplayActive,"Real Game View focus permits Gameplay input");
        for(int i=0;i<35;i++){var d=body.bounds.center-Camera.main.transform.position;var e=Quaternion.LookRotation(d).eulerAngles;cameraController.SetAngles(e.y,Mathf.DeltaAngle(0,e.x));InputSystem.QueueStateEvent(mouse,new MouseState());yield return null;}
        var scanner=player.GetComponent<InteractionScanner>();Check(Field<IInteractable>(scanner,"currentTarget")==target,"Existing InteractionScanner selects "+target.name+" through authored collider");
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));yield return null;yield return null;InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;yield return null;
    }
    IEnumerator Capture(string name)
    {
        yield return new WaitForSecondsRealtime(.25f);yield return new WaitForEndOfFrame();
        var screenshot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Dir+"/"+name+".png",screenshot.EncodeToPNG());
        if(name=="P1_Quiz_RealE")
        {
            var quiz=FindObjectsByType<QuizPanel>(FindObjectsInactive.Include).Single();var rt=Field<Button[]>(quiz,"optionButtons")[0].GetComponent<RectTransform>();
            Vector3 center=rt.TransformPoint(rt.rect.center),left=rt.TransformPoint(rt.rect.min);
            int x=Mathf.Clamp(Mathf.RoundToInt(center.x),0,screenshot.width-1),y=Mathf.Clamp(Mathf.RoundToInt(center.y),0,screenshot.height-1),backgroundX=Mathf.Clamp(Mathf.RoundToInt(left.x)-12,0,screenshot.width-1);
            float contrast=screenshot.GetPixel(x,y).g-screenshot.GetPixel(backgroundX,y).g;
            report.notes.Add("Rendered quiz button green contrast against card="+contrast);
            Check(contrast>.035f,"Rendered quiz button is visible against its card, not an empty modal frame");
        }
        Destroy(screenshot);yield return null;
    }
    IEnumerator Run()
    {
        yield return Wait(()=>AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing,"Existing C5 session starts");
        player=FindAnyObjectByType<PlayerMotor>();cameraController=player.GetComponent<PlayerCameraController>();progress=FindAnyObjectByType<Chapter05P1Progress>();var p1=GameObject.Find("Gameplay/P1").transform;
        Check(progress.ConfigureEditorSaveSlot("P1_Interaction_"+Guid.NewGuid().ToString("N")+".json"),"Unique Editor slot selected before real camp E");
        var enemies=p1.GetComponentsInChildren<EnemyHealth>(true);foreach(var e in enemies)e.gameObject.SetActive(false);
        oldKeyboard=Keyboard.current;oldMouse=Mouse.current;keyboard=InputSystem.AddDevice<Keyboard>("P1InteractionKeyboard");mouse=InputSystem.AddDevice<Mouse>("P1InteractionMouse");keyboard.MakeCurrent();mouse.MakeCurrent();actions=InputSystem.actions;oldDevices=actions.devices;actions.devices=new InputDevice[]{keyboard,mouse};
        player.Teleport(new Vector3(-.5f,.2f,4),Quaternion.identity);yield return AimAndE(p1.Find("CP_C5_Start").GetComponent<Chapter05P1Interaction>(),p1.Find("CP_C5_Start/Camp_StoneBase").GetComponent<Collider>());yield return Wait(()=>progress.IsReady,"Real camp E activates native SaveService");
        player.Teleport(new Vector3(-1,.2f,8.4f),Quaternion.identity);yield return new WaitForSeconds(.35f);yield return AimAndE(p1.Find("Lore_C5_P1").GetComponent<Chapter05P1Interaction>(),p1.Find("Lore_C5_P1/Stele_Interactable").GetComponent<Collider>());
        var cards=FindObjectsByType<StoryCardPanel>(FindObjectsInactive.Include).Single();Check(cards.IsOpen,"Real E opens P1 lore card");yield return Capture("P1_Lore_RealE");cards.CloseFromBack();yield return null;
        player.Teleport(new Vector3(0,.2f,37.5f),Quaternion.identity);yield return AimAndE(p1.Find("QuizPedestal_C5_P1").GetComponent<Chapter05P1Interaction>(),p1.Find("QuizPedestal_C5_P1/Quiz_Interactable").GetComponent<Collider>());
        var quiz=FindObjectsByType<QuizPanel>(FindObjectsInactive.Include).Single();Check(quiz.IsOpen&&quiz.Current.quizId=="c5_qz_p1","Real E opens P1-specific quiz");yield return Capture("P1_Quiz_RealE");
        if(quiz.IsOpen){Field<Button[]>(quiz,"optionButtons")[quiz.Current.correctIndex].onClick.Invoke();yield return null;yield return null;}
        Check(progress.HasReward&&!progress.PendingSave&&FindAnyObjectByType<InventoryService>().Count(InventoryService.ThuocMau)==2,"Existing correct-answer button grants and saves exactly two potions");
        var vitals=player.GetComponent<PlayerVitals>();vitals.TryTakeDamage(new DamageInfo(gameObject,40,DamageTeam.Neutral));float hp=vitals.CurrentHealth;
        EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();yield return Wait(()=>AppRoot.Instance.Input.GameplayActive,"Gameplay input resumes after quiz button");yield return null;yield return null;
        yield return Wait(()=>player.GetComponent<PlayerActionState>().CanInteract,"Native hurt recovery and grounding permit potion use");
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Q));yield return null;yield return null;InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return null;
        Check(Mathf.Approximately(vitals.CurrentHealth-hp,35)&&FindAnyObjectByType<InventoryService>().Count(InventoryService.ThuocMau)==1,"Native PotionUser Q consumes one quiz potion and heals35HP");
        Check(progress.TrySaveCamp(),"Native potion consumption saves with P1 claim retained");FindObjectsByType<SaveService>(FindObjectsInactive.Include).Single().LoadGame();yield return null;
        Check(FindAnyObjectByType<InventoryService>().Count(InventoryService.ThuocMau)==1&&progress.HasReward,"Load after native Q retains one remaining potion without reward replay");

        // Existing agent must navigate beside the newly added physical pedestal.
        var target=Instantiate(enemies.First(e=>e.name=="C5_P1_A_HacAnh_1"),new Vector3(1.5f,.05f,35),Quaternion.identity);target.name="P1_Interaction_Nav_Fixture";target.gameObject.SetActive(true);var agent=target.GetComponent<NavMeshAgent>();var brain=target.GetComponent<EnemyBrain>();
        player.Teleport(new Vector3(2.3f,.2f,39.5f),Quaternion.identity);player.GetComponent<PlayerVitals>().IsInvulnerable=true;Check(agent.Warp(new Vector3(1.5f,.05f,35)),"Existing melee agent binds to original P1 NavMesh for obstacle route fixture");target.transform.rotation=Quaternion.LookRotation(player.transform.position-target.transform.position);
        var solid=p1.Find("QuizPedestal_C5_P1/Quiz_Interactable").GetComponent<Collider>();var body=target.GetComponent<Collider>();Check(body!=null,"Native melee actor has a collider for penetration validation");float penetration=0,finish=Time.time+8,wallEnd=Time.realtimeSinceStartup+25;
        while(Vector3.Distance(target.transform.position,player.transform.position)>1.5f&&Time.time<finish&&Time.realtimeSinceStartup<wallEnd)
        {Vector3 direction;float depth;if(body&&Physics.ComputePenetration(body,body.transform.position,body.transform.rotation,solid,solid.transform.position,solid.transform.rotation,out direction,out depth))penetration=Mathf.Max(penetration,depth);yield return null;}
        report.notes.Add("Existing AI route: position="+target.transform.position+", state="+brain.State+", max pedestal penetration="+penetration);
        Check(Vector3.Distance(target.transform.position,player.transform.position)<1.6f,"Existing melee AI reaches An behind P1 quiz pedestal without getting stuck");Check(penetration<.06f,"Existing AI does not walk through new P1 pedestal collider");Finish();
    }
    void Finish(){if(finished)return;finished=true;if(actions)actions.devices=oldDevices;if(keyboard!=null)InputSystem.RemoveDevice(keyboard);if(mouse!=null)InputSystem.RemoveDevice(mouse);if(oldKeyboard!=null)oldKeyboard.MakeCurrent();if(oldMouse!=null)oldMouse.MakeCurrent();foreach(var p in personal)Check(Hash(p.Key)==p.Value,"Personal save unchanged: "+Path.GetFileName(p.Key));Application.logMessageReceived-=Log;Application.runInBackground=oldBackground;SessionState.SetBool(RequestKey,false);File.WriteAllText(Dir+"/P1InteractionPlayMode.json",JsonUtility.ToJson(report,true));EditorApplication.isPlaying=false;}
    void OnDestroy(){if(!finished)Finish();}
}
#endif
