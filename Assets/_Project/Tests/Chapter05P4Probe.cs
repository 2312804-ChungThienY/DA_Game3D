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

// Opt-in fixture only. Never installed in a production scene or prefab.
public sealed class Chapter05P4Probe : MonoBehaviour
{
    public const string RequestKey = "SonDoong.C5.P4Probe";
    const string ReportPath = "docs/reports/C5_P4_2026-11-11/P4PlayMode.json";
    [Serializable] sealed class Report
    {
        public string mode = "Unity 6000.4.8f1 Editor Play Mode; real reused APIs/UI and input; four-relic branch uses isolated RAM/save fixtures only; no build or manual play claim";
        public List<string> checks = new List<string>(), failures = new List<string>(), errors = new List<string>(), warnings = new List<string>(), expectedErrors = new List<string>(), notes = new List<string>();
    }
    readonly Report report = new Report();
    readonly Dictionary<string, string> personal = new Dictionary<string, string>();
    SaveService save;
    WorldStateStore world;
    PlayerMotor motor;
    Chapter05AltarState state;
    MemoryStele memory;
    QuizPanel panel;
    QuizSequence grand;
    SequencePuzzleController rings;
    Keyboard keyboard, oldKeyboard;
    Mouse mouse, oldMouse;
    InputActionAsset actions;
    UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices;
    bool finished, oldBackground, expectingSaveError;
    float lastProgress;
    string fileName, slot;
    float previousCaptureDelta;
    static T Get<T>(object o, string field) => (T)o.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o);
    static string Hash(string p) { if (!File.Exists(p)) return null; using (var h = SHA256.Create()) return Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p))); }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!SessionState.GetBool(RequestKey, false) || SceneManager.GetActiveScene().path != Chapter05EditorEntry.ScenePath) return;
        SessionState.SetBool(RequestKey, false); var go = new GameObject("C5_P4_OptIn_FixtureProbe"); DontDestroyOnLoad(go); go.AddComponent<Chapter05P4Probe>();
    }
    void Awake()
    {
        oldBackground = Application.runInBackground; previousCaptureDelta=Time.captureDeltaTime; Application.runInBackground = true; lastProgress = Time.realtimeSinceStartup;
        fileName = "P4_" + Guid.NewGuid().ToString("N") + ".json"; slot = Path.GetFullPath(Path.Combine(Application.dataPath, "../SourceAssets/TestSaves/C5_P4/", fileName));
        foreach (string n in new[] { "save_v1.json", "save_v1.json.bak", "save_v1.json.tmp" }) { string p = Path.Combine(Application.persistentDataPath, n); personal[p] = Hash(p); }
        Application.logMessageReceived += Log;
        StartCoroutine(Run());
    }
    void Log(string text, string trace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        { if (expectingSaveError && text.StartsWith("Không lưu được")) report.expectedErrors.Add(text); else report.errors.Add(text + "\n" + trace); }
        else if (type == LogType.Warning) report.warnings.Add(text);
    }
    void Update() { if (!finished && Time.realtimeSinceStartup - lastProgress > 75) { Check(false, "Probe stalled"); Finish(); } }
    void Check(bool b, string label) { lastProgress = Time.realtimeSinceStartup; (b ? report.checks : report.failures).Add(label); }
    IEnumerator Wait(Func<bool> condition, float timeout, string label)
    { float end = Time.realtimeSinceStartup + timeout; while (!condition() && Time.realtimeSinceStartup < end) yield return null; Check(condition(), label); }
    IEnumerator Focus()
    {
        float end = Time.realtimeSinceStartup + 20, next = 0;
        while ((!Application.isFocused || !AppRoot.Instance.Input.GameplayActive) && Time.realtimeSinceStartup < end)
        { if (Time.realtimeSinceStartup > next) { EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus(); next = Time.realtimeSinceStartup + 1; } yield return null; }
        Check(AppRoot.Instance.Input.GameplayActive, "InputReader production focus guards active");
    }
    void Bind()
    {
        save = FindObjectsByType<SaveService>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
        world = FindAnyObjectByType<WorldStateStore>(); motor = FindAnyObjectByType<PlayerMotor>(); state = FindAnyObjectByType<Chapter05AltarState>(); memory = FindAnyObjectByType<MemoryStele>();
        panel = FindObjectsByType<QuizPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
        grand = Get<GameObject>(state, "grandQuizRoot").GetComponent<QuizSequence>(); rings = Get<GameObject>(state, "ringControllerRoot").GetComponent<SequencePuzzleController>();
    }
    static WorldSnapshot RelicFixture()
    {
        // This complete C1/C2 prerequisite chain exists ONLY in the opt-in test fixture.
        var s = new WorldSnapshot();
        s.sets.Add(new StringSetDto { set = "Flags", ids = new List<string> { WorldIds.FlagLantern } });
        s.sets.Add(new StringSetDto { set = "Seals", ids = new List<string> { WorldIds.SealGarden } });
        s.sets.Add(new StringSetDto { set = "Fragments", ids = new List<string> { WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC } });
        s.sets.Add(new StringSetDto { set = "Puzzles", ids = new List<string> { WorldStateStore.DrumPuzzleId, WorldStateStore.MirrorPuzzleId, WorldIds.RelicRestoredC1, "c2_relic_restored", "c2_linhthan_done", "c3_relic_restored", "c4_relic_restored" } });
        s.sets.Add(new StringSetDto { set = "Doors", ids = new List<string> { WorldIds.DoorKimQuy } });
        s.sets.Add(new StringSetDto { set = "Bosses", ids = new List<string> { WorldIds.GuardianBoss, "c2_boss_chim_lac" } });
        s.sets.Add(new StringSetDto { set = "Abilities", ids = new List<string> { WorldIds.MovementKit } }); return s;
    }
    IEnumerator Aim(Vector3 target)
    {
        var cam = Camera.main; var controller = motor.GetComponent<PlayerCameraController>();
        for (int i = 0; i < 35; i++)
        {
            Vector3 d = target - cam.transform.position; var angles = Quaternion.LookRotation(d).eulerAngles;
            controller.SetAngles(angles.y, Mathf.DeltaAngle(0, angles.x)); yield return null;
        }
    }
    IEnumerator PressE()
    {
        yield return Focus(); InputSystem.QueueStateEvent(keyboard, new KeyboardState()); InputSystem.QueueStateEvent(mouse, new MouseState());
        yield return null; yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E)); yield return null; yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null; yield return null;
    }
    IEnumerator AnswerSequence(int count, bool wrongFirst)
    {
        for (int i = 0; i < count; i++)
        {
            Check(panel.IsOpen && panel.Current != null, "Quiz presents question " + (i + 1) + "/" + count);
            if (!panel.IsOpen || panel.Current == null) yield break;
            var q = panel.Current;
            if (i == 0 && wrongFirst)
            {
                panel.Choose((q.correctIndex + 1) % 4);
                Check(panel.IsOpen && world.Has(StateSet.Flags, WorldIds.QuizMistakeFlag(q.quizId)), "Wrong answer retained; explanation/retry displayed");
                Check(Get<UnityEngine.UI.Button>(panel, "retryButton").gameObject.activeSelf, "Existing retry button visible");
                Get<UnityEngine.UI.Button>(panel, "retryButton").onClick.Invoke();
            }
            var buttons = Get<UnityEngine.UI.Button[]>(panel, "optionButtons");
            if(count==5 && i==4)
            {
                string hash=Hash(slot); expectingSaveError=true;
                using(var locked=new FileStream(slot+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)) buttons[q.correctIndex].onClick.Invoke();
                expectingSaveError=false; EditorApplication.isPaused=false;
                Check(!grand.IsDone&&grand.IsAwaitingSave&&!rings.gameObject.activeSelf,"Grand commit IO failure rolls back completion; rings remain locked");
                Check(Hash(slot)==hash,"Grand commit IO failure preserves previous slot");
                grand.Interact(motor.gameObject);
                Check(grand.IsDone&&!grand.IsAwaitingSave,"Grand save retry succeeds without reanswering questions");
            }
            else buttons[q.correctIndex].onClick.Invoke();
            Check(world.Has(StateSet.QuizAnswered, q.quizId), "Actual QuizPanel commits " + q.quizId);
            if (i == 0 && wrongFirst) Check(!world.Has(StateSet.QuizFirstTry, q.quizId), "Retry never grants first-try point");
            yield return null;
        }
    }
    IEnumerator Run()
    {
        yield return Wait(() => AppRoot.Instance && AppRoot.Instance.Input.IsReady && AppRoot.Instance.Session.State == GameSession.SessionState.Playing, 20, "C5 Editor entry reaches Playing");
        Bind(); Check(!save.gameObject.activeInHierarchy && !save.IsReady, "P4 services inactive at P1 entry");
        Check(state.ConfigureEditorSaveSlot(fileName), "Isolated save slot selected before P4 activation");
        oldKeyboard = Keyboard.current; oldMouse = Mouse.current; keyboard = InputSystem.AddDevice<Keyboard>("C5P4Keyboard"); mouse = InputSystem.AddDevice<Mouse>("C5P4Mouse"); keyboard.MakeCurrent(); mouse.MakeCurrent();
        actions = InputSystem.actions; oldDevices = actions.devices; actions.devices = new InputDevice[] { keyboard, mouse };
        Check(!world.Has(StateSet.Puzzles, "c3_relic_restored") && !world.Has(StateSet.Puzzles, "c4_relic_restored"), "Production entry never grants C3/C4 completions");
        motor.Teleport(new Vector3(2,7.2f,90), Quaternion.identity); yield return new WaitForSeconds(.35f);
        yield return Wait(() => save.IsReady, 10, "Real P4 entry trigger activates valid SaveService");
        var altar = FindAnyObjectByType<RelicPlacementAltar>(); var gate = Get<GameObject>(state, "bossGate"); var beams = Get<GameObject[]>(state, "beams");
        altar.Interact(motor.gameObject); Check(!state.RelicsPlaced && !grand.gameObject.activeSelf && gate.activeSelf, "Zero relics: altar fails closed");
        var fixture = RelicFixture(); fixture.Get(StateSet.Puzzles).Remove("c3_relic_restored"); fixture.Get(StateSet.Puzzles).Remove("c4_relic_restored"); world.Restore(fixture); altar.Interact(motor.gameObject);
        Check(!state.RelicsPlaced && !world.Has(StateSet.Puzzles,"c3_relic_restored"), "Only C1/C2: no fake relics or shortcut");
        fixture.Get(StateSet.Puzzles).Add("c3_relic_restored"); world.Restore(fixture); altar.Interact(motor.gameObject); Check(!state.RelicsPlaced, "Three relics: fourth still required");
        world.Restore(RelicFixture()); report.notes.Add("Four-relic progress supplied only by opt-in test fixture, persisted only in " + slot);
        motor.Teleport(new Vector3(0,7.2f,94.2f), Quaternion.identity); yield return Aim(new Vector3(0,8.2f,96)); yield return PressE();
        Check(state.RelicsPlaced, "Real E through InteractionScanner places all four relics");
        if (!state.RelicsPlaced) { Finish(); yield break; }
        Check(Get<GameObject[]>(state,"placedSymbols").All(x=>x.activeSelf), "Four blockout relic symbols displayed");
        Check(grand.gameObject.activeSelf && !rings.gameObject.activeSelf && beams.All(x=>!x.activeSelf) && gate.activeSelf, "Relics unlock only grand quiz; rings/gate remain locked");
        Check(save.SaveAt("c5_cp_altar"),"Placed relic snapshot saved into isolated slot");
        grand.Interact(motor.gameObject); Check(panel.IsOpen, "Existing QuizSequence opens shared quiz UI");
        panel.CloseFromBack(); yield return null; Check(!panel.IsOpen && !grand.IsDone, "Cancel does not complete grand quiz");
        grand.Interact(motor.gameObject); yield return AnswerSequence(5,true);
        Check(grand.IsDone && rings.gameObject.activeSelf, "Five answers commit grand quiz and enable four rings");
        Check(File.Exists(slot) && JsonUtility.FromJson<SaveData>(File.ReadAllText(slot)).schemaVersion==4, "Grand quiz saved natively in schema 4 fixture slot");
        var beforeRings = world.Export();
        Check(rings.TryInput("ring_wave"), "Wrong ring accepted for evaluation"); yield return new WaitForSeconds(1.1f);
        Check(rings.Progress==0 && !rings.IsSolved && gate.activeSelf, "Wrong order resets sequence without opening gate");
        Check(rings.TryInput("ring_sun") && !rings.TryInput("ring_sun"), "Shared input debounce prevents duplicate press"); yield return new WaitForSeconds(.3f);
        Check(rings.Progress==1, "Correct first ring progresses"); world.Restore(beforeRings); Check(rings.Progress==0, "Snapshot restore clears partial ring sequence");
        var nodes=Get<GameObject[]>(state,"ringInputs").Select(x=>x.GetComponent<SequenceInputNode>()).ToArray();
        motor.Teleport(new Vector3(-1.6f,7.2f,99),Quaternion.Euler(0,90,0)); yield return Aim(new Vector3(0,7.6f,99)); yield return PressE(); yield return new WaitForSeconds(.3f);
        Check(rings.Progress==1,"Real E through InteractionScanner hits lowered Chim Lac ring pedestal");
        for(int i=1;i<4;i++) { Check(nodes[i].CanInteract(motor.gameObject),"Ring input enabled "+i); nodes[i].Interact(motor.gameObject); yield return new WaitForSeconds(.3f); }
        Check(rings.IsSolved && state.RingsSolved, "Chim Lac, Son Tinh, Thuy Tinh, Kim Quy solves reused controller");
        Check(beams.Length==4 && beams.All(x=>x.activeSelf && !x.GetComponent<Collider>()), "Four active beams have no collider");
        foreach(var b in beams) { Vector3 end=b.transform.position+b.transform.up*b.transform.localScale.y; Check(Vector3.Distance(end,new Vector3(0,7.05f,101))<.01f,"Beam converges at MemoryPoint: "+b.name); }
        Check(!gate.activeInHierarchy, "P5 barrier removed by solved state");
        var solved=world.Export();
        motor.Teleport(new Vector3(1,7.2f,101),Quaternion.identity); yield return null;
        Check(!memory.CanReceiveFocus && !memory.IsRevealed && !Get<GameObject>(memory,"quizInteraction").activeSelf,"Outside 0.8m: hidden stele has no prompt or focus");
        memory.ReceiveFocus(3); Check(!memory.IsRevealed,"Out-of-radius focus cannot reveal");
        motor.Teleport(new Vector3(0,7.2f,101),Quaternion.identity); yield return null;
        Check(memory.CanReceiveFocus,"Inside 0.8m with solved rings accepts focus");
        memory.ReceiveFocus(1); yield return new WaitForSeconds(.35f); Check(memory.FocusProgress==0 && !memory.IsRevealed,"Focus gap over 0.25s resets progress");
        memory.ReceiveFocus(float.NaN); memory.ReceiveFocus(-1); Check(memory.FocusProgress==0,"Invalid focus deltas rejected");
        memory.ReceiveFocus(.5f); AppRoot.Instance.Session.Pause(); float progress=memory.FocusProgress; memory.ReceiveFocus(2); yield return new WaitForSecondsRealtime(.3f); Check(Mathf.Approximately(progress,memory.FocusProgress)&&!memory.IsRevealed,"Pause freezes focus progress"); AppRoot.Instance.Session.Resume();
        yield return new WaitForSeconds(.35f); yield return Focus(); yield return Aim(memory.AimPoint.position);
        if(!motor.GetComponent<LanternController>().IsLanternOn) { InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F)); yield return null; InputSystem.QueueStateEvent(keyboard,new KeyboardState()); yield return null; }
        Time.captureDeltaTime=.3f; // Deliberate simulated slow frames exceeding the 0.25s grace.
        float endTime=Time.time+3.7f;
        while(Time.time<endTime) { InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Right)); yield return null; }
        Time.captureDeltaTime=previousCaptureDelta;
        InputSystem.QueueStateEvent(mouse,new MouseState()); yield return null;
        Check(memory.IsRevealed,"Real RMB through LanternController and FocusScanner reveals after 3s with simulated 0.3s frames");
        if(!memory.IsRevealed) { Finish(); yield break; }
        Check(!world.Has(StateSet.Flags,"hidden_memory_ring")&&Get<GameObject>(memory,"quizInteraction").activeSelf,"Reveal only exposes origin quiz; no premature ring reward");
        world.Restore(beforeRings); Check(!memory.IsRevealed&&!memory.CanReceiveFocus&&gate.activeSelf,"Restore unsolved state hides memory and closes gate");
        world.Restore(solved); motor.Teleport(new Vector3(0,7.2f,101),Quaternion.identity); motor.GetComponent<LanternController>().RefillEnergy(); yield return Aim(memory.AimPoint.position); yield return Focus();
        InputSystem.QueueStateEvent(mouse,new MouseState()); yield return null; yield return null;
        int focusFrames=0,missingFrames=0; float maxDelta=0;
        endTime=Time.time+3.8f; while(Time.time<endTime) { InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Right)); yield return null; focusFrames++; if(!motor.GetComponent<LanternController>().IsFocusing)missingFrames++; maxDelta=Mathf.Max(maxDelta,Time.deltaTime); } InputSystem.QueueStateEvent(mouse,new MouseState()); yield return null;
        report.notes.Add("Second focus frames="+focusFrames+" nonfocusing="+missingFrames+" maxDelta="+maxDelta+" energy="+motor.GetComponent<LanternController>().Energy);
        Check(memory.IsRevealed,"Second continuous focus reveals after snapshot restore");
        yield return Aim(memory.AimPoint.position);
        yield return PressE(); Check(panel.IsOpen && panel.Current.quizId=="c5_qz_coi_nguon_1","Real E reads newly revealed origin quiz");
        if(!panel.IsOpen)
        {
            var cam=Camera.main; var hits=Physics.RaycastAll(cam.ViewportPointToRay(new Vector3(.5f,.5f,0)),25,~0,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance).Select(h=>h.collider.name+":"+h.collider.gameObject.layer+":"+h.distance).ToArray();
            report.notes.Add("Origin interaction diagnosis: revealed="+memory.IsRevealed+" canRead="+memory.CanRead+" session="+AppRoot.Instance.Session.State+" camera="+cam.transform.position+" hits="+string.Join(",",hits));
            Finish(); yield break;
        }
        yield return AnswerSequence(2,false);
        Check(world.Has(StateSet.Flags,"hidden_memory_ring")&&state.HasMemoryRing,"Two origin answers grant saved hidden_memory_ring");
        var story=FindAnyObjectByType<StoryCardPanel>(); if(story) story.CloseFromBack(); yield return null;
        var disk=JsonUtility.FromJson<SaveData>(File.ReadAllText(slot));
        Check(disk.schemaVersion==4&&disk.chapterId=="c5"&&disk.checkpointId=="c5_cp_altar"&&disk.world.Get(StateSet.Flags).Contains("hidden_memory_ring"),"Native C5 slot contains hidden ring, chapter and checkpoint");
        Check(Get<GameObject>(state,"memoryRingVisual").activeSelf&&!memory.CanReceiveFocus&&!Get<GameObject>(memory,"quizInteraction").activeSelf,"Claimed ring visible; hidden reward cannot be repeated");
        int points=world.Count(StateSet.QuizFirstTry); memory.ClaimMemoryRing(); Check(points==world.Count(StateSet.QuizFirstTry),"Repeated claim does not duplicate points/reward");
        world.Restore(new WorldSnapshot()); save.LoadGame(); yield return null;
        Check(state.HasMemoryRing&&beams.All(x=>x.activeSelf)&&!gate.activeSelf&&memory.IsRevealed,"Native LoadGame restores altar, beams, gate and memory letters");
        Check(Vector3.Distance(motor.transform.position,new Vector3(0,7.2f,89.5f))<.15f,"Native LoadGame teleports to C5 altar checkpoint");
        var originWithoutRing=world.Export(); originWithoutRing.Get(StateSet.Flags).Remove("hidden_memory_ring"); world.Restore(originWithoutRing);
        Check(memory.CanRead,"Completed origin quiz can retry ring claim after restore without reanswering");
        string ringHash=Hash(slot); expectingSaveError=true;
        using(var locked=new FileStream(slot+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)) memory.ClaimMemoryRing();
        expectingSaveError=false; EditorApplication.isPaused=false;
        Check(!state.HasMemoryRing&&!world.Has(StateSet.Flags,"hidden_memory_ring")&&memory.CanRead,"Ring reward IO failure rolls back hidden flag and leaves retry interaction");
        Check(Hash(slot)==ringHash,"Failed hidden reward commit preserves native save");
        memory.ClaimMemoryRing(); Check(state.HasMemoryRing,"Ring reward commit retries successfully"); if(story)story.CloseFromBack(); yield return null;
        // Failure fixture locks only the isolated temporary file; personal save is never touched.
        string previousHash=Hash(slot); expectingSaveError=true;
        using(var locked=new FileStream(slot+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)) Check(!save.SaveAt("c5_cp_altar"),"Native write failure returns false");
        EditorApplication.isPaused=false;
        expectingSaveError=false; Check(Hash(slot)==previousHash,"Failed isolated write preserves previous native save");
        Check(save.SaveAt("c5_cp_altar"),"Isolated save retries successfully after IO failure");
        var journal=FindAnyObjectByType<JournalPanel>(); journal.Open(); yield return null; yield return null;
        string journalText=Get<TMPro.TMP_Text>(journal,"knowledgeText").text;
        Check(journal.IsOpen&&journalText.Contains("Ghi chú bên lề")&&journalText.Contains("Trống còn một vành"),"Existing JournalPanel displays C5 clue at earned point threshold");
        string same=journalText; yield return null; Check(same==Get<TMPro.TMP_Text>(journal,"knowledgeText").text,"Journal clues do not append repeatedly"); journal.Close();
        foreach(string id in new[]{"c2_qz_p1","c2_qz_p2","c2_qz_p3","c2_qz_p4"}) { world.TryAdd(StateSet.QuizAnswered,id); world.TryAdd(StateSet.QuizFirstTry,id); }
        journal.Open(); yield return null; yield return null;
        Check(Get<TMPro.TMP_Text>(journal,"knowledgeText").text.Contains("Vành ấy chỉ hiện"),"Journal threshold 10 displays second clue with valid C2 question fixture"); journal.Close(); save.LoadGame();
        report.notes.Add("Thresholds 15/20 use pure-function EditMode tests; current registered quiz catalog has 14 distinct questions total.");
        // Full scene recreation tests native disk restore rather than retained scene objects.
        EditorSceneManager.LoadSceneInPlayMode(Chapter05EditorEntry.ScenePath,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
        Bind(); Check(state.ConfigureEditorSaveSlot(fileName),"Fresh C5 scene selects same isolated slot before services Start"); state.EnterP4();
        yield return Wait(()=>save.IsReady,10,"Fresh P4 SaveService ready"); save.LoadGame(); yield return null;
        Check(state.HasMemoryRing&&memory.IsRevealed&&!Get<GameObject>(state,"bossGate").activeSelf&&Get<GameObject[]>(state,"beams").All(x=>x.activeSelf),"Fresh scene plus native LoadGame restores full P4 hidden reward");
        EditorSceneManager.LoadSceneInPlayMode(Chapter05EditorEntry.ScenePath,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
        Bind(); state.EnterP4(); yield return Wait(()=>save.IsReady,10,"Fresh C5 P4 services activate using the selected Editor route");
        string defaultPath=(string)typeof(SaveService).GetProperty("SlotPath",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(save);
        string selectedPath=(string)typeof(SaveService).GetField("editorContinueTestPath",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
        Check(defaultPath==selectedPath&&defaultPath.StartsWith(Path.GetFullPath(Path.Combine(Application.dataPath,"../SourceAssets/TestSaves/C5_P4/"))),"Fresh P4 writer and Continue reader share the explicitly selected fixture route; never personal slot");
        report.notes.Add("Normal manual Editor routing and Stop Play/Continue are verified separately by Chapter05P0Probe; this P4 probe stays in its opt-in fixture context.");
        Finish();
    }
    void Finish()
    {
        if(finished)return; finished=true;
        foreach(var p in personal) Check(Hash(p.Key)==p.Value,"Personal save unchanged: "+Path.GetFileName(p.Key));
        if(actions)actions.devices=oldDevices; if(keyboard!=null)InputSystem.RemoveDevice(keyboard); if(mouse!=null)InputSystem.RemoveDevice(mouse); if(oldKeyboard!=null)oldKeyboard.MakeCurrent(); if(oldMouse!=null)oldMouse.MakeCurrent();
        Application.runInBackground=oldBackground; Time.captureDeltaTime=previousCaptureDelta; Application.logMessageReceived-=Log; SessionState.SetBool(RequestKey,false);
        File.WriteAllText(ReportPath,JsonUtility.ToJson(report,true)); EditorApplication.isPlaying=false;
    }
    void OnDestroy(){if(!finished)Finish();}
}
#endif
