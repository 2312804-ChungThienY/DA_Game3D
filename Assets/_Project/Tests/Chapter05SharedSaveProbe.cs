#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Compatibility checks load original C1/C2 scenes without saving them. All SaveAt calls
// are redirected by the approved per-instance Editor hook before SaveService.Start.
public sealed class Chapter05SharedSaveProbe : MonoBehaviour
{
    public const string RequestKey = "SonDoong.C5.SharedSaveProbe";
    const string ReportPath = "docs/reports/C5_P4_2026-11-11/SharedSavePlayMode.json";
    [Serializable] sealed class Report
    {
        public string mode = "Unity 6000.4.8f1 Editor; original C1/C2 scenes read-only; real SaveService SaveAt/LoadGame into isolated Editor slots; valid C1/C2 progress is RAM fixture only; no personal Continue/build/full-chapter claim";
        public List<string> checks = new List<string>(), failures = new List<string>(), errors = new List<string>(), warnings = new List<string>(), notes = new List<string>();
    }
    readonly Report report = new Report();
    readonly Dictionary<string, string> personal = new Dictionary<string, string>();
    SaveService save;
    Keyboard keyboard, previousKeyboard;
    InputActionAsset inputAsset;
    UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? previousDevices;
    bool finished, previousBackground, initialValidSave;
    string runId;
    float progress;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!SessionState.GetBool(RequestKey, false) || SceneManager.GetActiveScene().path != Chapter05EditorEntry.ScenePath) return;
        SessionState.SetBool(RequestKey, false); var go = new GameObject("C5_SharedSave_Compatibility_OptIn");
        DontDestroyOnLoad(go); go.AddComponent<Chapter05SharedSaveProbe>();
    }
    void Awake()
    {
        runId = Guid.NewGuid().ToString("N"); previousBackground = Application.runInBackground; Application.runInBackground = true;
        progress = Time.realtimeSinceStartup; Application.logMessageReceived += Log;
        SaveService.ClearEditorContinueTestSlot(); // Compare personal routing, independent of remembered C5 Editor context.
        initialValidSave = SaveService.HasValidSave();
        foreach (string n in new[] { "save_v1.json", "save_v1.json.bak", "save_v1.json.tmp" })
        { string p = Path.Combine(Application.persistentDataPath, n); personal[p] = Hash(p); }
        SceneManager.sceneLoaded += ConfigureSlot; StartCoroutine(Run());
    }
    static string Hash(string p)
    { if (!File.Exists(p)) return null; using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(p))); }
    void Log(string text, string trace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) report.errors.Add(text + "\n" + trace);
        else if (type == LogType.Warning) report.warnings.Add(text);
    }
    void Update() { if (!finished && Time.realtimeSinceStartup - progress > 60) { Check(false, "Compatibility probe stalled"); Finish(); } }
    void Check(bool value, string label) { progress = Time.realtimeSinceStartup; (value ? report.checks : report.failures).Add(label); }
    void ConfigureSlot(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != GameSession.FirstChapterScene && scene.name != GameSession.SecondChapterScene) return;
        save = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SaveService>(true)).Single();
        bool isolated = save.UseEditorTestSlot(scene.name + "_" + runId + ".json");
        Check(isolated && !save.IsReady, scene.name + ": Editor slot configured before Start; personal path untouched");
        if (!isolated) { Finish(); return; }
        report.notes.Add("Native isolated slot: SourceAssets/TestSaves/C5_P4/" + scene.name + "_" + runId + ".json");
    }
    IEnumerator Wait(Func<bool> condition, float seconds, string label)
    { float end = Time.realtimeSinceStartup + seconds; while (!condition() && Time.realtimeSinceStartup < end) yield return null; Check(condition(), label); }
    IEnumerator Focus()
    {
        float end = Time.realtimeSinceStartup + 20, next = 0;
        while ((!Application.isFocused || !AppRoot.Instance.Input.GameplayActive) && Time.realtimeSinceStartup < end)
        {
            if (Time.realtimeSinceStartup >= next) { EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus(); next = Time.realtimeSinceStartup + 1; }
            yield return null;
        }
        Check(AppRoot.Instance.Input.GameplayActive, "Production focus/input guards remain active");
    }
    static WorldSnapshot ValidOldProgress()
    {
        var s = new WorldSnapshot();
        s.sets.Add(new StringSetDto { set = "Flags", ids = new List<string> { WorldIds.FlagLantern } });
        s.sets.Add(new StringSetDto { set = "Seals", ids = new List<string> { WorldIds.SealGarden } });
        s.sets.Add(new StringSetDto { set = "Fragments", ids = new List<string> { WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC } });
        s.sets.Add(new StringSetDto { set = "Puzzles", ids = new List<string> { WorldStateStore.DrumPuzzleId, WorldStateStore.MirrorPuzzleId, WorldIds.RelicRestoredC1, "c2_relic_restored", "c2_linhthan_done" } });
        s.sets.Add(new StringSetDto { set = "Doors", ids = new List<string> { WorldIds.DoorKimQuy } });
        s.sets.Add(new StringSetDto { set = "Bosses", ids = new List<string> { WorldIds.GuardianBoss, "c2_boss_chim_lac" } });
        s.sets.Add(new StringSetDto { set = "Abilities", ids = new List<string> { WorldIds.MovementKit } });
        return s;
    }
    IEnumerator Run()
    {
        yield return Wait(() => AppRoot.Instance && AppRoot.Instance.Input.IsReady, 15, "Existing AppRoot/input ready");
        previousKeyboard = Keyboard.current; keyboard = InputSystem.AddDevice<Keyboard>("C5SaveCompatKeyboard"); keyboard.MakeCurrent();
        inputAsset = InputSystem.actions; previousDevices = inputAsset.devices; inputAsset.devices = new InputDevice[] { keyboard };
        foreach (string sceneName in new[] { GameSession.FirstChapterScene, GameSession.SecondChapterScene })
        {
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/" + sceneName + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return Wait(() => save && save.IsReady && AppRoot.Instance.Session.State == GameSession.SessionState.Playing, 25, sceneName + ": original scene services reach Playing");
            if (!save || !save.IsReady) { Finish(); yield break; }
            var motor = FindAnyObjectByType<PlayerMotor>(); var vitals = FindAnyObjectByType<PlayerVitals>(); var world = FindAnyObjectByType<WorldStateStore>();
            Check(FindObjectsByType<PlayerMotor>(FindObjectsInactive.Exclude).Length == 1 && motor.GetComponent<CombatController>(), sceneName + ": original player motor/combat retained");
            yield return Focus(); Vector3 position = motor.transform.position; float end = Time.time + .4f;
            while (Time.time < end) { InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W)); yield return null; }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return null; yield return null;
            Check(Vector3.Distance(position, motor.transform.position) > .3f, sceneName + ": real W still moves original actor");
            AppRoot.Instance.Session.Pause(); position = motor.transform.position; yield return new WaitForSecondsRealtime(.2f);
            Check(Vector3.Distance(position, motor.transform.position) < .01f, sceneName + ": Pause still freezes motor"); AppRoot.Instance.Session.Resume();
            world.Restore(ValidOldProgress());
            string cp = sceneName == GameSession.FirstChapterScene ? "cp_trai" : "c2_cp_start";
            var captured = save.Capture(cp, sceneName);
            Check(captured.schemaVersion == 4 && captured.chapterId == (sceneName == GameSession.FirstChapterScene ? "c1" : "c2"), sceneName + ": schema and chapter mapping unchanged");
            Check(save.SaveAt(cp), sceneName + ": native SaveAt succeeds in isolated slot");
            world.Restore(new WorldSnapshot()); vitals.TryTakeDamage(new DamageInfo(gameObject, 7, DamageTeam.Neutral));
            save.LoadGame();
            var point = SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MonoBehaviour>(true)).OfType<ICheckpoint>().First(c => c.CheckpointId == cp);
            Check(world.Has(StateSet.Puzzles, WorldIds.RelicRestoredC1) && world.Has(StateSet.Bosses, WorldIds.GuardianBoss) && vitals.CurrentHealth == vitals.MaxHealth && Vector3.Distance(motor.transform.position, point.SpawnPoint.position) < .15f, sceneName + ": native LoadGame restores world, full HP and original checkpoint spawn");
            Check(!world.Has(StateSet.Puzzles, "c3_relic_restored") && !world.Has(StateSet.Puzzles, "c4_relic_restored"), sceneName + ": no C3/C4 completion granted by compatibility changes");
            Check(SaveService.HasValidSave() == initialValidSave, sceneName + ": static personal Continue slot unaffected");
        }
        Finish();
    }
    void Finish()
    {
        if (finished) return; finished = true;
        SceneManager.sceneLoaded -= ConfigureSlot;
        foreach (var p in personal) Check(Hash(p.Key) == p.Value, "Personal save unchanged: " + Path.GetFileName(p.Key));
        if (inputAsset) inputAsset.devices = previousDevices;
        if (keyboard != null) InputSystem.RemoveDevice(keyboard); if (previousKeyboard != null) previousKeyboard.MakeCurrent();
        Application.runInBackground = previousBackground; Application.logMessageReceived -= Log;
        SessionState.SetBool(RequestKey, false); File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true)); EditorApplication.isPlaying = false;
    }
    void OnDestroy() { if (!finished) Finish(); }
}
#endif
