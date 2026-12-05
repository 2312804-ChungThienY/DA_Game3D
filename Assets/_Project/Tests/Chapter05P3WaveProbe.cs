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
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Opt-in C5 P3 integration checks. No fixture is saved in scene/prefab or a player save.
public sealed class Chapter05P3WaveProbe : MonoBehaviour
{
    public const string RequestKey = "SonDoong.C5.P3WaveProbe";
    const string DirectoryPath = "docs/reports/C5_P3_2026-11-11";
    [Serializable] sealed class Report
    {
        public string mode = "Unity 6000.4.8f1 Windows Editor Play Mode; real input, position/damage fixtures; missing armored slot substituted ONLY for sequencing tests; not C4 armor or complete P3 acceptance";
        public List<string> checks = new List<string>(), failures = new List<string>(), errors = new List<string>(), warnings = new List<string>(), notes = new List<string>();
    }
    readonly Report report = new Report();
    readonly Dictionary<string, string> saves = new Dictionary<string, string>();
    Keyboard keyboard, previousKeyboard;
    Mouse mouse, previousMouse;
    InputActionAsset inputAsset;
    UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? previousDevices;
    PlayerMotor motor;
    PlayerCameraController cameraController;
    PlayerVitals vitals;
    WorldStateStore world;
    Chapter05WaveArena arena;
    GameSession session;
    bool finished, previousBackground;
    int deaths;
    float progress;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!SessionState.GetBool(RequestKey, false) || SceneManager.GetActiveScene().path != Chapter05EditorEntry.ScenePath) return;
        SessionState.SetBool(RequestKey, false);
        var go = new GameObject("C5_P3_Wave_Probe_OptIn");
        DontDestroyOnLoad(go); go.AddComponent<Chapter05P3WaveProbe>();
    }
    void Awake()
    {
        previousBackground = Application.runInBackground; Application.runInBackground = true;
        Application.logMessageReceived += Log; progress = Time.realtimeSinceStartup;
        foreach (var name in new[] { "save_v1.json", "save_v1.json.bak", "save_v1.json.tmp" })
        { string p = Path.Combine(Application.persistentDataPath, name); saves[p] = Hash(p); }
        StartCoroutine(Run());
    }
    static string Hash(string p)
    {
        if (!File.Exists(p)) return null;
        using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(p)));
    }
    void Log(string text, string trace, LogType type)
    {
        if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert) report.errors.Add(text + "\n" + trace);
        else if (type == LogType.Warning) report.warnings.Add(text);
    }
    void Update() { if (!finished && Time.realtimeSinceStartup - progress > 90) { Check(false, "P3 probe stalled"); Finish(); } }
    void Check(bool ok, string label)
    {
        progress = Time.realtimeSinceStartup; (ok ? report.checks : report.failures).Add(label);
        Directory.CreateDirectory(DirectoryPath); File.WriteAllText(DirectoryPath + "/Progress.json", JsonUtility.ToJson(report, true));
    }
    IEnumerator Wait(Func<bool> condition, float timeout, string label)
    {
        float end = Time.realtimeSinceStartup + timeout;
        while (!condition() && Time.realtimeSinceStartup < end) yield return null;
        Check(condition(), label);
    }
    IEnumerator Focus()
    {
        float end = Time.realtimeSinceStartup + 25, next = 0;
        while ((!Application.isFocused || !AppRoot.Instance.Input.GameplayActive) && Time.realtimeSinceStartup < end)
        {
            progress = Time.realtimeSinceStartup;
            if (Time.realtimeSinceStartup >= next) { EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus(); next = Time.realtimeSinceStartup + 1; }
            yield return null;
        }
        Check(Application.isFocused && AppRoot.Instance.Input.GameplayActive, "Real Game View focus; production input guards active");
    }
    void Keys(params Key[] keys) { if (keyboard != null) InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys)); }
    void Buttons(bool left = false, bool right = false)
    { if (mouse != null) InputSystem.QueueStateEvent(mouse, new MouseState { buttons = (ushort)((left ? 1 : 0) | (right ? 2 : 0)) }); }
    IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
    IEnumerator Hold(float seconds, params Key[] keys)
    {
        yield return Focus(); float end = Time.time + seconds;
        while (Time.time < end)
        {
            if (!AppRoot.Instance.Input.GameplayActive) { Keys(); yield return Focus(); }
            Keys(keys); yield return null;
        }
        Keys(); yield return Frames(2);
    }
    IEnumerator Place(Vector3 position, float yaw = 0, float pitch = 0)
    {
        Keys(); Buttons(); motor.Teleport(position, Quaternion.Euler(0, yaw, 0)); cameraController.SetAngles(yaw, pitch);
        yield return new WaitForSeconds(.2f); yield return Focus();
    }
    IEnumerator Ready()
    {
        yield return Wait(() => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing && FindAnyObjectByType<PlayerMotor>(), 20, "C5 reaches Playing with existing player/session");
        motor = FindAnyObjectByType<PlayerMotor>(); cameraController = FindAnyObjectByType<PlayerCameraController>(); vitals = FindAnyObjectByType<PlayerVitals>();
        arena = FindAnyObjectByType<Chapter05WaveArena>(); world = FindAnyObjectByType<WorldStateStore>();
        foreach (var e in FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude)) if (e.name.StartsWith("C5_P1_")) e.gameObject.SetActive(false);
        yield return new WaitForSeconds(.25f);
    }
    IEnumerator Reload()
    {
        Keys(); Buttons(); EditorSceneManager.LoadSceneInPlayMode(Chapter05EditorEntry.ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
        yield return Ready(); yield return Focus();
    }
    EnemyHealth[] Actors() => GameObject.Find("Gameplay/P3/Runtime_Waves").GetComponentsInChildren<EnemyHealth>();
    GameObject Gate(string n) => GameObject.Find("Gameplay/P3/" + n).transform.Find("Barrier_Environment").gameObject;
    void Defeat(EnemyHealth enemy)
    { Check(enemy && enemy.TryTakeDamage(new DamageInfo(motor.gameObject, enemy.Max * 10, DamageTeam.Player)), "Health API damage fixture defeats " + (enemy ? enemy.name : "missing enemy")); }
    void FillMissingSlotForSequenceFixture()
    {
        var so = new SerializedObject(arena); var slots = so.FindProperty("waveOne");
        slots.GetArrayElementAtIndex(2).FindPropertyRelative("template").objectReferenceValue = slots.GetArrayElementAtIndex(0).FindPropertyRelative("template").objectReferenceValue;
        so.ApplyModifiedPropertiesWithoutUndo();
        report.notes.Add("Runtime-only sequencing fixture fills the missing required slot with existing melee data. This neither implements nor validates HacAnhVoDa; saved scene keeps null/non-gameplay placeholder.");
    }
    IEnumerator Enter()
    {
        bool keepInvulnerable = vitals.IsInvulnerable;
        yield return Place(new Vector3(0, 7.2f, 69));
        yield return Hold(.9f, Key.W);
        // Native bridge SaveAt restores resources, including the invulnerability flag.
        if (keepInvulnerable) vitals.IsInvulnerable = true;
        yield return Wait(() => arena.State == Chapter05WaveArena.ArenaState.WaveOne, 2, "Real W through P3 trigger starts first wave");
    }
    IEnumerator FixtureWaveTwo()
    {
        FillMissingSlotForSequenceFixture(); vitals.IsInvulnerable = true;
        yield return Enter();
        foreach (var e in Actors()) Defeat(e);
        yield return Wait(() => arena.State == Chapter05WaveArena.ArenaState.WaveTwo, 5, "Sequencing fixture reaches wave two after required deaths and delay");
        yield return Frames(3); vitals.IsInvulnerable = false;
    }
    IEnumerator Slash()
    {
        yield return Focus(); Buttons(left: true); yield return Frames(2); Buttons(); yield return new WaitForSeconds(.72f);
    }
    IEnumerator Run()
    {
        yield return Ready(); if (!arena || !motor) { Check(false, "Missing P3 integration"); Finish(); yield break; }
        session = AppRoot.Instance.Session; session.StateChanged += OnState;
        previousKeyboard = Keyboard.current; previousMouse = Mouse.current;
        keyboard = InputSystem.AddDevice<Keyboard>("C5P3Keyboard"); mouse = InputSystem.AddDevice<Mouse>("C5P3Mouse"); keyboard.MakeCurrent(); mouse.MakeCurrent();
        inputAsset = InputSystem.actions; previousDevices = inputAsset.devices; inputAsset.devices = new InputDevice[] { keyboard, mouse };
        Keys(); Buttons(); yield return Frames(3); yield return Focus();
        Check(arena.State == Chapter05WaveArena.ArenaState.Ready && Actors().Length == 0, "No P3 actor spawns before entry");
        Check(!Gate("Gate_C5_Wave_Back").activeSelf && !Gate("Gate_C5_Wave_Exit").activeSelf, "Ready state has both gates open before crossing full-width entry trigger");
        var armor = GameObject.Find("Gameplay/P3/Wave1_VoDa");
        Check(armor.GetComponentsInChildren<Collider>(true).Length == 0 && armor.GetComponentsInChildren<MonoBehaviour>(true).Length == 0, "Missing armored enemy is strictly non-gameplay");
        vitals.IsInvulnerable = true; yield return Enter();
        Check(arena.GatesLocked && Actors().Length == 2 && arena.MissingEnemies == 1, "Saved configuration spawns two available melee enemies and records one missing requirement");
        Check(Actors().All(e => e.GetComponent<NavMeshAgent>().isOnNavMesh && Mathf.Approximately(e.Max, 60)), "Both wave-one melee agents bind to P3 NavMesh with original 60 HP");
        yield return Wait(() => Actors().All(e => e.GetComponent<EnemyBrain>().State == EnemyState.Chase || e.GetComponent<EnemyBrain>().State == EnemyState.Attack), 3, "Wave-one melee AI naturally sees An approaching from the entry, without injected damage");
        yield return Place(new Vector3(0, 7.2f, 71.5f)); yield return Hold(.7f, Key.S);
        Check(motor.transform.position.z > 70.4f && motor.transform.position.z < 70.6f, "Rear gate physically blocks An instead of allowing retreat");
        yield return Place(new Vector3(0, 7.2f, 84.5f)); yield return Hold(.7f, Key.W);
        Check(motor.transform.position.z > 85.3f && motor.transform.position.z < 85.6f, "Exit gate physically blocks An before victory");
        var alive = Actors(); Defeat(alive[0]); yield return Frames(2);
        Check(arena.LivingEnemies == 1 && arena.GatesLocked, "One surviving enemy keeps both gates locked");
        Defeat(alive[1]); yield return new WaitForSeconds(2.2f);
        Check(arena.State == Chapter05WaveArena.ArenaState.BlockedMissingEnemy && arena.ActiveWave == 1 && arena.GatesLocked, "Missing armor prevents wave-two transition and victory; placeholder is never auto-defeated");
        Check(!world.Has(StateSet.Bosses, WorldIds.GuardianBoss) && !arena.ProgressRegistered, "Incomplete encounter does not write C1 boss or C5 progress");

        yield return Reload(); FillMissingSlotForSequenceFixture(); vitals.IsInvulnerable = true; yield return Enter();
        Check(Actors().Length == 3, "Sequence-only fixture has all three required first-wave slots");
        foreach (var e in Actors()) Defeat(e);
        yield return Frames(2); float delayStart = Time.time;
        Check(arena.State == Chapter05WaveArena.ArenaState.Intermission && arena.GatesLocked, "Clearing wave one enters closed-gate intermission");
        session.Pause(); yield return new WaitForSecondsRealtime(.35f);
        Check(arena.State == Chapter05WaveArena.ArenaState.Intermission && Mathf.Approximately(Time.time, delayStart), "Pause freezes intermission");
        session.Resume(); yield return Focus();
        yield return new WaitForSeconds(1.7f);
        Check(arena.State == Chapter05WaveArena.ArenaState.Intermission, "Second wave does not spawn before two simulated seconds");
        yield return Wait(() => arena.State == Chapter05WaveArena.ArenaState.WaveTwo, 3, "Second wave spawns after two-second intermission");
        Check(Time.time - delayStart >= 1.95f && arena.GatesLocked && Actors().Length == 4, "Wave two contains exactly four enemies behind locked gates");
        var guardian = Actors().Single(e => e.GetComponent<StoneGuardian>());
        var thrower = Actors().Single(e => e.GetComponent<ThrowerBrain>());
        var config = new SerializedObject(guardian.GetComponent<StoneGuardian>());
        Check(!config.FindProperty("persistDefeat").boolValue && config.FindProperty("worldState").objectReferenceValue == null && string.IsNullOrEmpty(config.FindProperty("bossId").stringValue), "P3 guardian has persistence disabled and no world/C1 boss ID reference");
        Check(guardian.Max == 180 && !guardian.GetComponent<NavMeshAgent>() && thrower.Max == 50, "Original 180 HP guardian/50 HP thrower and one motor per actor");
        Check(Vector3.Distance(thrower.transform.position, new Vector3(8, 9, 77.5f)) < .01f, "Thrower spawns on original raised platform");
        var melee = Actors().Where(e => e.GetComponent<EnemyBrain>()).ToArray();
        Check(melee.Length == 2 && melee.All(e => e.GetComponent<NavMeshAgent>().isOnNavMesh), "Both wave-two melee enemies bind to NavMesh");
        yield return Place(new Vector3(8, 7.2f, 81.5f));
        var walker = melee[0]; walker.GetComponent<NavMeshAgent>().Warp(new Vector3(8, 7.05f, 74.5f));
        walker.TryTakeDamage(new DamageInfo(motor.gameObject, 1, DamageTeam.Player));
        yield return Wait(() => walker.transform.position.z > 80 && Vector3.Distance(walker.transform.position, motor.transform.position) < 2, 9, "Real melee AI routes around solid raised platform without getting stuck");
        foreach (var e in melee) Defeat(e); yield return Frames(2);
        Check(arena.LivingEnemies == 2 && arena.GatesLocked, "Guardian and thrower both remain required after melee deaths");
        Defeat(guardian); yield return Frames(2);
        Check(arena.LivingEnemies == 1 && arena.GatesLocked && !world.Has(StateSet.Bosses, WorldIds.GuardianBoss), "Guardian death is nonpersistent and cannot unlock while thrower survives");
        Defeat(thrower); yield return Frames(3);
        Check(arena.State == Chapter05WaveArena.ArenaState.Completed && !Gate("Gate_C5_Wave_Back").activeSelf && !Gate("Gate_C5_Wave_Exit").activeSelf, "All required fixture deaths in both waves open both gates");
        Check(!arena.ProgressRegistered && !world.Has(StateSet.Bosses, WorldIds.GuardianBoss), "Absent C5 puzzle catalog is reported without an unknown-ID write");
        yield return Place(new Vector3(0, 7.2f, 84.5f)); yield return Hold(1.1f, Key.W);
        Check(motor.transform.position.z > 87, "Opened exit allows actual walking to P3 connector");
        yield return Place(new Vector3(0, 7.2f, 71)); yield return Frames(3);
        Check(arena.State == Chapter05WaveArena.ArenaState.Completed && arena.LivingEnemies == 0, "Reentering trigger cannot spawn a duplicate completed encounter");

        yield return Reload(); yield return FixtureWaveTwo();
        thrower = Actors().Single(e => e.GetComponent<ThrowerBrain>());
        foreach (var e in Actors().Where(e => e != thrower)) Defeat(e);
        yield return Place(new Vector3(4, 7.2f, 77.5f), 90); float rangedHp = vitals.CurrentHealth;
        yield return Wait(() => FindObjectsByType<EnemyProjectile>(FindObjectsInactive.Exclude).Length > 0, 3, "P3 platform thrower launches existing projectile");
        var shot = FindAnyObjectByType<EnemyProjectile>();
        Check(shot && Mathf.Abs(shot.Velocity.magnitude - 7) < .01f, "P3 platform projectile keeps 7m/s speed");
        // The first aim may have locked the entry position before this placement fixture.
        yield return Wait(() => vitals.CurrentHealth < rangedHp, 7, "P3 raised-platform projectile actually hits An on floor");
        Check(Mathf.Approximately(rangedHp - vitals.CurrentHealth, 12), "P3 ranged attack deals original 12 HP once");
        yield return Place(new Vector3(6, 7.2f, 77.5f), 90, -25);
        var rangedReceiver = thrower.GetComponent<EnemyLanternReceiver>(); float focusEnd = Time.time + 3;
        while (!rangedReceiver.IsStunned && Time.time < focusEnd) { Buttons(right: true); yield return null; }
        Buttons(); yield return Frames(2);
        Check(rangedReceiver.IsWeakened && rangedReceiver.IsStunned, "Real RMB Focus clears P3 platform lip and stuns thrower");
        for (int i = 0; i < 2 && thrower && !thrower.IsDead; i++)
        {
            yield return Hold(.06f, Key.Space); yield return new WaitForSeconds(.08f); yield return Slash();
            yield return Wait(() => motor.IsGrounded, 2, "P3 jump attack returns to original floor");
        }
        Check(thrower && thrower.IsDead && Mathf.Abs(motor.transform.position.y - 7) < .15f && motor.transform.position.x < 6.8f,
            "Real Focus and jump/LMB kill P3 thrower from floor without a new step or shortcut");

        yield return Reload(); yield return FixtureWaveTwo();
        guardian = Actors().Single(e => e.GetComponent<StoneGuardian>());
        foreach (var e in Actors().Where(e => e != guardian)) Defeat(e);
        var brain = guardian.GetComponent<StoneGuardian>();
        yield return Place(new Vector3(0, 7.2f, 80.2f)); float hp = vitals.CurrentHealth;
        yield return Wait(() => vitals.CurrentHealth < hp, 5, "Production P3 guardian sweep damages An");
        Check(Mathf.Approximately(hp - vitals.CurrentHealth, 20), "Guardian sweep deals original 20 HP once");
        hp = vitals.CurrentHealth; yield return new WaitForSeconds(.25f);
        Check(Mathf.Approximately(hp, vitals.CurrentHealth), "Guardian sweep active window does not damage every frame");
        yield return Place(new Vector3(0, 7.2f, 76.5f)); hp = vitals.CurrentHealth;
        yield return Wait(() => brain.State == StoneGuardian.GuardianState.Slam, 5, "Guardian selects original mid-range slam");
        yield return Wait(() => vitals.CurrentHealth < hp, 3, "Guardian slam lands through original attack window");
        Check(Mathf.Approximately(hp - vitals.CurrentHealth, 25), "Guardian slam deals original 25 HP once");
        yield return Place(new Vector3(0, 7.2f, 79.2f)); var receiver = guardian.GetComponent<EnemyLanternReceiver>();
        float end = Time.time + 3; while (!receiver.IsStunned && Time.time < end) { Buttons(right: true); yield return null; }
        Buttons(); yield return Frames(2);
        Check(receiver.IsWeakened && receiver.IsStunned && brain.State == StoneGuardian.GuardianState.Stunned, "Real RMB Focus weakens/stuns original guardian AI");
        yield return Place(new Vector3(0, 7.2f, 80.2f)); yield return Slash();
        Check(Mathf.Approximately(guardian.Current, 150), "Real LMB deals 30 to weakened 180 HP guardian");
        // Lower player health only as a death fixture; final lethal hit still comes from original AI.
        vitals.TryTakeDamage(new DamageInfo(gameObject, vitals.CurrentHealth - 1, DamageTeam.Neutral)); int oldDeaths = deaths;
        yield return Wait(() => deaths > oldDeaths, 12, "Production guardian attack kills An during wave two");
        yield return Ready();
        Check(Vector3.Distance(motor.transform.position, new Vector3(0, 7, 68.8f)) < .2f && !vitals.IsDead && vitals.CurrentHealth == vitals.MaxHealth && world.RestoreVersion > 0, "Native bridge snapshot respawns P3 with full health");
        Check(arena.State == Chapter05WaveArena.ArenaState.Ready && Actors().Length == 0 && !Gate("Gate_C5_Wave_Back").activeSelf && !Gate("Gate_C5_Wave_Exit").activeSelf, "Wave-two death resets actors/wave and reopens both gates before a fresh attempt");
        yield return FixtureWaveTwo();
        Check(Actors().Single(e => e.GetComponent<StoneGuardian>()).Current == 180 && !world.Has(StateSet.Bosses, WorldIds.GuardianBoss), "Replayed guardian is fully reset and not hidden by a C1 defeat flag");

        yield return Reload(); yield return Enter(); yield return Place(new Vector3(-4, 7.2f, 73.7f)); oldDeaths = deaths;
        yield return Wait(() => deaths > oldDeaths, 45, "Original melee attacks can kill An during wave one");
        yield return Ready();
        Check(arena.State == Chapter05WaveArena.ArenaState.Ready && Vector3.Distance(motor.transform.position, new Vector3(0, 7, 68.8f)) < .2f, "Wave-one death also resets to bridge in Editor");
        vitals.IsInvulnerable = true; yield return Enter();
        Check(Actors().Length == 2 && Actors().All(e => e.Current == 60), "Reentering after death starts fresh wave one, never resumes wave two");

        yield return Reload();
        // Compatibility fixture: run the persistent branch in C5 RAM, never a C1 scene/save.
        var template = new SerializedObject(arena).FindProperty("waveTwo").GetArrayElementAtIndex(3).FindPropertyRelative("template").objectReferenceValue as EnemyHealth;
        var persistent = Instantiate(template.gameObject); var persistentBrain = persistent.GetComponent<StoneGuardian>();
        var persistentConfig = new SerializedObject(persistentBrain);
        persistentConfig.FindProperty("persistDefeat").boolValue = true;
        persistentConfig.FindProperty("worldState").objectReferenceValue = world;
        persistentConfig.FindProperty("bossId").stringValue = WorldIds.GuardianBoss;
        persistentConfig.ApplyModifiedPropertiesWithoutUndo(); persistent.SetActive(true); yield return Frames(2);
        persistent.GetComponent<EnemyHealth>().TryTakeDamage(new DamageInfo(motor.gameObject, 999, DamageTeam.Player));
        Check(world.Has(StateSet.Bosses, WorldIds.GuardianBoss), "Approved guardian option preserves default persistent defeat branch (RAM compatibility fixture)");
        Destroy(persistent); yield return FixtureWaveTwo();
        Check(Actors().Single(e => e.GetComponent<StoneGuardian>()).gameObject.activeInHierarchy, "Nonpersistent P3 guardian still spawns when C1 is already defeated in fixture world");
        report.notes.Add("P3 is NOT complete: armored slot and persistent arena puzzle ID are missing. Full wave sequencing uses a runtime fixture. Native bridge Save/Respawn is covered; P2 puzzle/Windows/manual-play acceptance is not.");
        Finish();
    }
    void OnState(GameSession.SessionState state) { if (state == GameSession.SessionState.Dead) deaths++; }
    void Finish()
    {
        if (finished) return; finished = true; Keys(); Buttons();
        if (session) session.StateChanged -= OnState;
        foreach (var p in saves) Check(Hash(p.Key) == p.Value, "Personal save unchanged: " + Path.GetFileName(p.Key));
        if (inputAsset) inputAsset.devices = previousDevices;
        if (keyboard != null) InputSystem.RemoveDevice(keyboard); if (previousKeyboard != null) previousKeyboard.MakeCurrent();
        if (mouse != null) InputSystem.RemoveDevice(mouse); if (previousMouse != null) previousMouse.MakeCurrent();
        Application.runInBackground = previousBackground; Application.logMessageReceived -= Log;
        SessionState.SetBool(RequestKey, false); File.WriteAllText(DirectoryPath + "/PlayMode.json", JsonUtility.ToJson(report, true));
        EditorApplication.isPlaying = false;
    }
    void OnDestroy() { if (!finished) Finish(); }
}
#endif
