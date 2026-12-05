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

// Opt-in only. Stages 1/2 cross a real Stop Play boundary; stage 3 uses isolated fixtures.
public sealed class Chapter05P0Probe : MonoBehaviour
{
    public const string StageKey = "SonDoong.C5.P0ProbeStage";
    const string Dir = "docs/reports/C5_P0_2026-11-15";
    [Serializable] public sealed class FileHash { public string path, hash; }
    [Serializable] public sealed class Report
    {
        public string mode;
        public List<string> checks = new List<string>(), failures = new List<string>(), errors = new List<string>(),
            warnings = new List<string>(), expectedLogs = new List<string>(), notes = new List<string>();
        public List<FileHash> protectedFiles = new List<FileHash>();
    }
    Report report;
    SaveService save;
    WorldStateStore world;
    InventoryService inventory;
    PlayerMotor motor;
    PlayerVitals vitals;
    Chapter05P5Progress progress;
    int stage;
    string file, slot;
    bool finished, expectedFailure, oldBackground;
    float lastProgress;
    Keyboard keyboard, previousKeyboard;
    InputActionAsset actions;
    UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? previousDevices;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        int stage = SessionState.GetInt(StageKey, 0);
        string scene = SceneManager.GetActiveScene().name;
        if (stage < 1 || stage > 3 || (stage == 2 ? scene != GameSession.MainMenuScene : scene != "06_TrucLinhMach")) return;
        var go = new GameObject("C5_P0_OptIn_Probe"); DontDestroyOnLoad(go); go.AddComponent<Chapter05P0Probe>();
    }
    void Awake()
    {
        stage = SessionState.GetInt(StageKey, 0); oldBackground = Application.runInBackground; Application.runInBackground = true;
        Directory.CreateDirectory(Dir);
        report = stage == 2 ? JsonUtility.FromJson<Report>(File.ReadAllText(Dir + "/ColdEditorChain.json")) : new Report();
        report.mode = stage == 3 ? "Editor Play Mode isolated native checkpoint/Continue/F9/death; C3/C4, P4 secret, phase3 and victory/ending progress are explicit save fixtures, not full-route gameplay" :
            "Normal C5 Editor slot, no prior completion fixture: Save -> GameSession.QuitGame/Stop Play -> new MainMenu Play -> Continue -> lethal PlayerVitals.Kill -> native Respawn; not Windows process exit";
        if (stage != 2)
        {
            foreach (string name in new[] { "save_v1.json", "save_v1.json.bak", "save_v1.json.tmp" }) Protect(Path.Combine(Application.persistentDataPath, name));
            if (stage == 3)
            {
                string normal = Path.GetFullPath("SourceAssets/EditorSaves/C5/C5_Editor.json");
                Protect(normal); Protect(normal + ".bak");
                Bind(); file = "P0_" + Guid.NewGuid().ToString("N") + ".json";
                if (!progress.ConfigureEditorSaveSlot(file)) throw new InvalidOperationException("P0 fixture cannot isolate writer before Start");
                slot = Path.GetFullPath("SourceAssets/TestSaves/C5_P4/" + file);
                report.notes.Add("Only synthetic progress file: " + slot);
            }
        }
        lastProgress = Time.realtimeSinceStartup; Application.logMessageReceived += Log; StartCoroutine(Run());
    }
    void Protect(string path) { report.protectedFiles.Add(new FileHash { path = path, hash = Hash(path) }); }
    static string Hash(string path)
    { if (!File.Exists(path)) return string.Empty; using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path))); }
    void Bind()
    {
        save = FindObjectsByType<SaveService>(FindObjectsInactive.Include).Single();
        world = FindAnyObjectByType<WorldStateStore>(); inventory = FindObjectsByType<InventoryService>(FindObjectsInactive.Include).Single();
        motor = FindAnyObjectByType<PlayerMotor>(); vitals = motor.GetComponent<PlayerVitals>(); progress = FindAnyObjectByType<Chapter05P5Progress>();
    }
    void Log(string message, string stack, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert && type != LogType.Warning) return;
        if (expectedFailure) { report.expectedLogs.Add(message); if (EditorApplication.isPaused) EditorApplication.isPaused = false; return; }
        (type == LogType.Warning ? report.warnings : report.errors).Add(message + "\n" + stack);
    }
    void Check(bool value, string label)
    { lastProgress = Time.realtimeSinceStartup; (value ? report.checks : report.failures).Add(label); SaveReport(); }
    void SaveReport() { File.WriteAllText(Dir + (stage == 3 ? "/CheckpointPlayMode.json" : "/ColdEditorChain.json"), JsonUtility.ToJson(report, true)); }
    IEnumerator Wait(Func<bool> ready, string label)
    { float end = Time.realtimeSinceStartup + 25; while (!ready() && Time.realtimeSinceStartup < end) yield return null; Check(ready(), label); }
    IEnumerator Playing()
    { yield return Wait(() => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing, "Session reaches Playing"); }
    IEnumerator SettledRestore(WorldStateStore oldWorld)
    {
        yield return Wait(() => oldWorld == null && SceneManager.GetActiveScene().name == "06_TrucLinhMach" &&
            AppRoot.Instance.Session.State == GameSession.SessionState.Playing && FindAnyObjectByType<SaveService>() &&
            FindAnyObjectByType<SaveService>().IsReady && FindAnyObjectByType<WorldStateStore>().RestoreVersion > 0,
            "New C5 scene applies native checkpoint snapshot before Playing");
        Bind(); yield return null; yield return null;
    }
    IEnumerator ContinueCheckpoint(string id, Vector3 expectedPosition)
    {
        Check(SaveService.TryReadSaved(out SaveData data) && data.chapterId == "c5" && data.checkpointId == id && data.schemaVersion == 4,
            id + ": writer and static Continue reader agree");
        var old = world; AppRoot.Instance.Session.ReturnToMainMenu();
        yield return Wait(() => SceneManager.GetActiveScene().name == GameSession.MainMenuScene && AppRoot.Instance.Session.State == GameSession.SessionState.MainMenu, id + ": native MainMenu entry");
        Check(SaveService.HasValidSave(), id + ": Continue available in menu without a read-hook ticket");
        AppRoot.Instance.Session.Continue(); yield return SettledRestore(old);
        Check(Vector3.Distance(motor.transform.position, expectedPosition) < .35f, id + ": Continue restores exact registered spawn");
    }
    IEnumerator DieAt(Vector3 position, string label)
    {
        var old = world; motor.Teleport(position, Quaternion.identity); vitals.IsInvulnerable = false; vitals.Kill();
        yield return SettledRestore(old);
        Check(!vitals.IsDead && vitals.CurrentHealth == vitals.MaxHealth && AppRoot.Instance.Input.GameplayEnabled,
            label + ": lethal health API -> native reload/restore/full health/input");
    }
    IEnumerator F9()
    {
        previousKeyboard = Keyboard.current; keyboard = InputSystem.AddDevice<Keyboard>("C5P0Keyboard"); keyboard.MakeCurrent();
        actions = InputSystem.actions; previousDevices = actions.devices; actions.devices = new InputDevice[] { keyboard };
        var view = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")); view.Focus();
        yield return Wait(() => AppRoot.Instance.Input.GameplayActive, "Game View has production input focus");
        var old = world; InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F9)); yield return null; yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState()); yield return SettledRestore(old);
        Check(world.RestoreVersion > 0, "Actual F9 input uses the same C5 checkpoint slot");
        actions.devices = previousDevices; InputSystem.RemoveDevice(keyboard); keyboard = null; if (previousKeyboard != null) previousKeyboard.MakeCurrent();
    }
    static void Add(WorldSnapshot snapshot, StateSet set, params string[] ids)
    {
        var target = snapshot.sets.FirstOrDefault(s => s.set == set.ToString());
        if (target == null) { target = new StringSetDto { set = set.ToString() }; snapshot.sets.Add(target); }
        target.ids.AddRange(ids);
    }
    static WorldSnapshot Fixture(int phase = 0, bool victory = false, bool ending = false)
    {
        var snapshot = (WorldSnapshot)typeof(Chapter05P4Probe).GetMethod("RelicFixture", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
        Add(snapshot, StateSet.Puzzles, "c5_relics_placed", "c5_dai_van_dap", "c5_pz_trong_bon_vanh", "c5_qz_coi_nguon");
        Add(snapshot, StateSet.Flags, "hidden_memory_ring");
        if (phase > 0) snapshot.ints.Add(new IntEntryDto { key = Chapter05P5Progress.PhaseKey, value = phase });
        if (victory) Add(snapshot, StateSet.Bosses, Chapter05P5Progress.BossId);
        if (ending) Add(snapshot, StateSet.Flags, "ending_2_seen");
        return snapshot;
    }
    IEnumerator Run()
    {
        if (stage == 2)
        {
            yield return Wait(() => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.MainMenu, "New Play session starts in MainMenu after QuitGame");
            Check(SaveService.TryReadSaved(out SaveData cold) && cold.sceneName == "06_TrucLinhMach" && cold.checkpointId == "c5_cp_start", "Continue remembers normal C5 slot across Stop Play without fixture hook");
            AppRoot.Instance.Session.Continue();
            yield return Wait(() => SceneManager.GetActiveScene().name == "06_TrucLinhMach" && FindAnyObjectByType<WorldStateStore>() && FindAnyObjectByType<WorldStateStore>().RestoreVersion > 0 && AppRoot.Instance.Session.State == GameSession.SessionState.Playing, "Cold Editor Continue applies saved C5 snapshot");
            Bind(); yield return DieAt(new Vector3(0,.2f,8), "Cold-chain P1 death");
            Check(Vector3.Distance(motor.transform.position, new Vector3(0,.2f,2)) < .35f && !world.Has(StateSet.Puzzles,"c3_relic_restored") && !world.Has(StateSet.Puzzles,"c4_relic_restored"), "Cold chain returns to P1 without synthetic prior completion");
            yield return F9(); Finish(); yield break;
        }
        yield return Playing(); Bind();
        if (stage == 1)
        {
            yield return Wait(() => save.IsReady && SaveService.HasValidSave(), "Normal C5 startup creates/restores a valid checkpoint using existing SaveService");
            Check(!world.Has(StateSet.Puzzles,"c3_relic_restored") && !world.Has(StateSet.Puzzles,"c4_relic_restored") && !world.Has(StateSet.Flags,"hidden_memory_ring"), "Normal startup grants no C3/C4/secret progress");
            Check(FindObjectsByType<SaveService>(FindObjectsInactive.Include).Length == 1, "One SaveService only");
            Check(FindAnyObjectByType<Chapter05P1Progress>().TrySaveCamp(), "Native P1 camp SaveAt succeeds in normal Editor slot");
            string bound = (string)typeof(SaveService).GetProperty("SlotPath", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(save);
            Check(bound == Path.GetFullPath("SourceAssets/EditorSaves/C5/C5_Editor.json"), "Normal writer uses EditorSaves/C5, separate from fixtures/personal saves");
            foreach (var hash in report.protectedFiles) Check(Hash(hash.path) == hash.hash, "Personal file unchanged before QuitGame: " + Path.GetFileName(hash.path));
            report.notes.Add("Stage1 calls real GameSession.QuitGame; stage2 must be launched as a new Play session in MainMenu.");
            SaveReport(); SessionState.SetInt(StageKey, 2); finished = true;
            Application.logMessageReceived -= Log; Application.runInBackground = oldBackground; AppRoot.Instance.Session.QuitGame(); yield break;
        }

        progress.EnsureServices(); yield return Wait(() => save.IsReady, "Isolated fixture uses the existing ready SaveService");
        var checkpoints = new[] { "c5_cp_start", "c5_cp_bridge", "c5_cp_altar", "c5_cp_boss", "c5_cp_escape" };
        var positions = new[] { new Vector3(0,.2f,2), new Vector3(0,7.2f,68.8f), new Vector3(0,7.2f,89.5f), new Vector3(0,7.2f,105.5f), new Vector3(0,7.2f,130.5f) };
        for (int index = 0; index < checkpoints.Length; index++)
        {
            world.Restore(index < 2 ? new WorldSnapshot { sets = new List<StringSetDto> { new StringSetDto { set="Flags", ids=new List<string>{WorldIds.FlagLantern} } } } : Fixture(index == 3 ? 3 : index == 4 ? 4 : 0, index == 4));
            yield return null;
            Check(WorldIds.IsKnownCheckpoint(checkpoints[index]) && save.SaveAt(checkpoints[index]), checkpoints[index] + ": registered native checkpoint saves");
            yield return ContinueCheckpoint(checkpoints[index], positions[index]);
            if (index == 0)
            {
                yield return DieAt(new Vector3(0,.2f,8), "P1");
                yield return DieAt(new Vector3(0,7.2f,48), "P2 isolated death (bridge mechanisms missing)");
                Check(!world.Has(StateSet.Puzzles,"c3_relic_restored") && !world.Has(StateSet.Abilities,WorldIds.AbilityEarth), "P1/P2 respawn does not fabricate Earth/C3 progress");
            }
            else if (index == 1)
            {
                motor.Teleport(new Vector3(0,7.2f,71), Quaternion.identity); yield return new WaitForFixedUpdate(); yield return null;
                Check(FindAnyObjectByType<Chapter05WaveArena>().ActiveWave == 1, "P3 actual entry trigger starts wave one");
                yield return DieAt(new Vector3(0,7.2f,73), "P3");
                var arena = FindAnyObjectByType<Chapter05WaveArena>();
                Check(arena.State == Chapter05WaveArena.ArenaState.Ready && arena.LivingEnemies == 0 && !arena.GatesLocked, "P3 checkpoint respawn clears wave actors and opens gates");
            }
            else if (index == 2)
            {
                world.TryAdd(StateSet.Lore, Chapter05P1Progress.LoreId);
                inventory.TryAdd(InventoryService.ThuocMau, 1);
                yield return DieAt(new Vector3(2,7.2f,98), "P4");
                var altar = FindAnyObjectByType<Chapter05AltarState>();
                Check(altar.RingsSolved && altar.HasMemoryRing && !world.Has(StateSet.Lore,Chapter05P1Progress.LoreId) && inventory.Count(InventoryService.ThuocMau)==0, "P4 restores rings/secret while discarding unsaved lore/item changes");
                var so = new SerializedObject(altar);
                Check(!((GameObject)so.FindProperty("bossGate").objectReferenceValue).activeSelf, "P4 restored rings open the actual P5 gate");
                yield return F9();
            }
            else if (index == 3)
            {
                var boss = FindObjectsByType<BossHacSuongVuong>(FindObjectsInactive.Include).Single();
                Check(boss.Phase == 3 && boss.Health.Current == 120 && !boss.HasCurrentMechanic, "Phase3 fixture restores 120HP and honestly retains missing Earth mechanic");
                yield return DieAt(new Vector3(0,7.2f,115), "P5 phase3");
                boss = FindObjectsByType<BossHacSuongVuong>(FindObjectsInactive.Include).Single();
                Check(boss.Phase == 3 && boss.Health.Current == 120 && !world.Has(StateSet.Bosses,Chapter05P5Progress.BossId), "Phase3 respawn preserves phase/full HP without boss victory");
            }
            else
            {
                var escape = FindAnyObjectByType<EscapeSequence>();
                yield return new WaitForSeconds(1.5f);
                Check(escape.Flow.Remaining < 90, "P6 timer actually advances after victory-fixture restore");
                yield return DieAt(new Vector3(0,7.2f,140), "P6");
                escape = FindAnyObjectByType<EscapeSequence>();
                Check(escape.Flow.Remaining > 88 && escape.Flow.Completed == 0 && world.Has(StateSet.Bosses,Chapter05P5Progress.BossId), "Escape respawn resets timer/proofs while keeping committed victory");
            }
        }
        world.Restore(Fixture(4,true,true)); yield return null;
        Check(save.SaveAt("c5_cp_altar"), "Ending2/secret fixture saves at altar");
        yield return ContinueCheckpoint("c5_cp_altar",positions[2]); yield return DieAt(new Vector3(2,7.2f,98),"Post-ending P4");
        Check(world.Has(StateSet.Flags,"ending_2_seen") && world.Has(StateSet.Flags,"hidden_memory_ring") && FindAnyObjectByType<Chapter05AltarState>().RingsSolved, "Ending seen, hidden ring and drum restore together");

        // P1 atomic claim and inventory are restored from the same file, never reapplied as rewards.
        var reward = new WorldSnapshot(); Add(reward,StateSet.Flags,WorldIds.FlagLantern); Add(reward,StateSet.QuizAnswered,Chapter05P1Progress.QuizId); Add(reward,StateSet.Pickups,Chapter05P1Progress.RewardId);
        world.Restore(reward); inventory.Restore(new List<InventorySlotDto> { new InventorySlotDto {slot=0,itemId=InventoryService.ThuocMau,quantity=2} });
        Check(save.SaveAt("c5_cp_start"),"P1 claim/two-potion fixture saves atomically");
        inventory.TryRemove(InventoryService.ThuocMau,1); yield return DieAt(new Vector3(0,.2f,8),"P1 reward rollback");
        Check(inventory.Count(InventoryService.ThuocMau)==2 && world.Has(StateSet.Pickups,Chapter05P1Progress.RewardId),"Respawn restores item/claim snapshot without a repeated grant");

        // Corruption/foreign chapter/IO are confined to this probe's unique files.
        Check(save.SaveAt("c5_cp_start"),"Second native save supplies a valid atomic backup");
        byte[] valid = File.ReadAllBytes(slot); File.WriteAllText(slot,"{broken"); expectedFailure=true;
        Check(SaveService.TryReadSaved(out SaveData recovered) && recovered.checkpointId=="c5_cp_start", "Corrupt main falls back to valid C5 backup");
        yield return ContinueCheckpoint("c5_cp_start",positions[0]); File.WriteAllBytes(slot,valid); expectedFailure=false;
        File.WriteAllText(slot,"{broken"); File.WriteAllText(slot+".bak","{broken");
        var before = world; expectedFailure=true; vitals.Kill(); yield return null; yield return null; yield return null;
        AppRoot.Instance.Session.Respawn();
        Check(world==before && vitals.IsDead && AppRoot.Instance.Session.State==GameSession.SessionState.Dead && !SaveService.HasValidSave(), "Both corrupt files fail closed: no fresh reload or personal-save fallback");
        expectedFailure=false; File.WriteAllBytes(slot,valid); AppRoot.Instance.Session.Respawn(); yield return SettledRestore(before);
        var foreign = save.Capture("cp_trai",GameSession.FirstChapterScene); foreign.chapterId="c1";
        File.WriteAllText(slot,JsonUtility.ToJson(foreign)); File.WriteAllText(slot+".bak","{broken");
        expectedFailure=true; before=world; AppRoot.Instance.Session.Respawn();
        Check(world==before && SceneManager.GetActiveScene().name=="06_TrucLinhMach" && !SaveService.HasValidSave(),"Selected C5 slot containing C1 data is rejected without entering C1");
        expectedFailure=false; File.WriteAllBytes(slot,valid);

        world.Restore(Fixture()); yield return null; string oldHash=Hash(slot); expectedFailure=true;
        bool prepared;
        using(var locked=new FileStream(slot+".tmp",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)) prepared=progress.PrepareCheckpoint();
        expectedFailure=false; EditorApplication.isPaused=false;
        Check(!prepared && progress.SavedPhase==0 && Hash(slot)==oldHash && progress.LastCommitFailed, "Write error rolls back proposed phase1 and preserves committed checkpoint bytes");
        Check(progress.LoadSavedCheckpoint() && world.Has(StateSet.Pickups,Chapter05P1Progress.RewardId), "After IO rollback the previous native item/claim snapshot remains loadable");
        report.notes.Add("P2 Earth/Water, armored P3 enemy and boss phase3/4 mechanics remain missing. Teleport/health API death checks and prior-progress fixtures do not prove traversal or combat completion.");
        Finish();
    }
    void Update() { if (!finished && Time.realtimeSinceStartup-lastProgress>60) { Check(false,"P0 probe stalled"); Finish(); } }
    void Finish()
    {
        if(finished)return; finished=true;
        if(actions)actions.devices=previousDevices; if(keyboard!=null)InputSystem.RemoveDevice(keyboard); if(previousKeyboard!=null)previousKeyboard.MakeCurrent();
        foreach(var hash in report.protectedFiles)Check(Hash(hash.path)==hash.hash,"Protected save unchanged: "+hash.path);
        Application.logMessageReceived-=Log; Application.runInBackground=oldBackground; SessionState.SetInt(StageKey,0); SaveReport(); EditorApplication.isPlaying=false;
    }
    void OnDestroy() { if(!finished)Finish(); }
}
#endif
