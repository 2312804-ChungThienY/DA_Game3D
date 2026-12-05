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

// Opt-in tests for C5 P1. Runtime isolation/position fixtures never enter the saved scene.
public sealed class Chapter05P1CombatProbe : MonoBehaviour
{
    public const string RequestKey = "SonDoong.C5.P1CombatProbe";
    const string ReportPath = "docs/reports/C5_P1_2026-11-11/PlayMode.json";
    [Serializable] sealed class Report
    {
        public string mode = "Unity 6000.4.8f1 Editor Play Mode; real keyboard/mouse through InputReader; isolated enemy/position fixtures; no full manual chapter or build claim";
        public List<string> checks = new List<string>(), failures = new List<string>(), errors = new List<string>(), warnings = new List<string>(), notes = new List<string>();
        public float lanternOnLuma, lanternOffLuma;
    }
    readonly Report report = new Report();
    readonly Dictionary<string, string> saves = new Dictionary<string, string>();
    Keyboard keyboard, oldKeyboard;
    Mouse mouse, oldMouse;
    InputActionAsset inputAsset;
    UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices;
    PlayerMotor motor;
    PlayerVitals vitals;
    LanternController lantern;
    PlayerCameraController playerCamera;
    GameSession session;
    bool finished, oldBackground;
    int deaths;
    float progress;
    Vector3 lastPosition;
    int driftNotes;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!SessionState.GetBool(RequestKey, false) || SceneManager.GetActiveScene().path != Chapter05EditorEntry.ScenePath) return;
        SessionState.SetBool(RequestKey, false);
        var go = new GameObject("C5_P1_Combat_Probe_OptIn");
        DontDestroyOnLoad(go); go.AddComponent<Chapter05P1CombatProbe>();
    }
    void Awake()
    {
        oldBackground = Application.runInBackground; Application.runInBackground = true;
        progress = Time.realtimeSinceStartup; Application.logMessageReceived += Log;
        foreach (string name in new[] { "save_v1.json", "save_v1.json.bak", "save_v1.json.tmp" })
        {
            string path = Path.Combine(Application.persistentDataPath, name); saves[path] = Hash(path);
        }
        StartCoroutine(Run());
    }
    static string Hash(string path)
    {
        if (!File.Exists(path)) return null;
        using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(path)));
    }
    void Log(string text, string trace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) report.errors.Add(text + "\n" + trace);
        else if (type == LogType.Warning) report.warnings.Add(text);
    }
    void Update()
    {
        if (motor && AppRoot.Instance && AppRoot.Instance.Input && driftNotes < 12 &&
            Vector3.Distance(lastPosition, motor.transform.position) > .5f &&
            AppRoot.Instance.Input.MoveValue.sqrMagnitude < .001f)
        {
            report.notes.Add("Zero-input displacement: " + lastPosition + " -> " + motor.transform.position + "; measured=" + motor.Velocity + "; HP=" + vitals.CurrentHealth);
            driftNotes++;
        }
        if (motor) lastPosition = motor.transform.position;
        if (!finished && Time.realtimeSinceStartup - progress > 90f)
        { report.failures.Add("Probe stalled: " + SceneManager.GetActiveScene().name); Finish(); }
    }
    void Check(bool ok, string label)
    {
        progress = Time.realtimeSinceStartup;
        (ok ? report.checks : report.failures).Add(label);
        Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
        File.WriteAllText("docs/reports/C5_P1_2026-11-11/Progress.json", JsonUtility.ToJson(report, true));
    }
    IEnumerator Wait(Func<bool> ready, float seconds, string label)
    {
        float end = Time.realtimeSinceStartup + seconds;
        while (!ready() && Time.realtimeSinceStartup < end) yield return null;
        Check(ready(), label);
    }
    void Keys(params Key[] keys) { if (keyboard != null) InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys)); }
    void Buttons(bool left = false, bool right = false)
    { if (mouse != null) InputSystem.QueueStateEvent(mouse, new MouseState { buttons = (ushort)((left ? 1 : 0) | (right ? 2 : 0)) }); }
    IEnumerator Frames(int count) { for (int i = 0; i < count; i++) yield return null; }
    IEnumerator Focus()
    {
        float end = Time.realtimeSinceStartup + 25f, next = 0;
        while ((!Application.isFocused || !AppRoot.Instance.Input.GameplayActive) && Time.realtimeSinceStartup < end)
        {
            progress = Time.realtimeSinceStartup;
            if (Time.realtimeSinceStartup >= next)
            { EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus(); next = Time.realtimeSinceStartup + 1; }
            yield return null;
        }
        Check(Application.isFocused && AppRoot.Instance.Input.GameplayActive, "Real Game View focus and production input guards");
    }
    IEnumerator Ready()
    {
        yield return Wait(() => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing && FindAnyObjectByType<PlayerMotor>(), 20, "C5 ready with existing session/player");
        motor = FindAnyObjectByType<PlayerMotor>(); vitals = FindAnyObjectByType<PlayerVitals>();
        lantern = FindAnyObjectByType<LanternController>(); playerCamera = FindAnyObjectByType<PlayerCameraController>();
        yield return new WaitForSeconds(.25f);
    }
    IEnumerator Reload()
    {
        Keys(); Buttons();
        EditorSceneManager.LoadSceneInPlayMode(Chapter05EditorEntry.ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
        yield return Ready(); yield return Focus();
    }
    EnemyHealth Enemy(string suffix) => FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include).FirstOrDefault(e => e.name == "C5_P1_" + suffix);
    EnemyHealth Isolate(string suffix)
    {
        var target = Enemy(suffix);
        foreach (var e in FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude)) if (e != target) e.gameObject.SetActive(false);
        return target;
    }
    void AllOff() { foreach (var e in FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude)) e.gameObject.SetActive(false); }
    IEnumerator Place(Vector3 p, float yaw = 0, float pitch = 0)
    {
        Keys(); Buttons(); motor.Teleport(p, Quaternion.Euler(0, yaw, 0)); playerCamera.SetAngles(yaw, pitch);
        yield return new WaitForSeconds(.25f); yield return Focus();
        report.notes.Add("Place requested=" + p + ", actual=" + motor.transform.position + ", yaw=" + playerCamera.Yaw);
    }
    IEnumerator Hold(float duration, params Key[] keys)
    {
        yield return Focus(); float end = Time.realtimeSinceStartup + duration;
        while (Time.realtimeSinceStartup < end)
        {
            if (!AppRoot.Instance.Input.GameplayActive) { Keys(); yield return Focus(); if (!AppRoot.Instance.Input.GameplayActive) yield break; }
            Keys(keys); yield return null;
        }
        Keys(); yield return Frames(2);
    }
    IEnumerator Tap(Key key) { yield return Hold(.06f, key); yield return Frames(2); }
    IEnumerator Slash()
    {
        yield return Focus(); Buttons(left: true); yield return Frames(2);
        report.notes.Add("LMB accepted=" + motor.GetComponent<CombatController>().IsAttacking + ", position=" + motor.transform.position);
        Buttons(); yield return new WaitForSeconds(.72f);
    }
    IEnumerator FocusTarget(EnemyLanternReceiver receiver, float timeout = 3f)
    {
        yield return Focus(); float end = Time.time + timeout, wallEnd = Time.realtimeSinceStartup + 15f;
        // The receiver charges in game time. Keep a wall-clock bound as a stall guard,
        // and reacquire real focus if Editor tooling temporarily takes the Game View.
        while (!receiver.IsStunned && Time.time < end && Time.realtimeSinceStartup < wallEnd)
        { if (!Application.isFocused) yield return Focus(); Buttons(right: true); yield return null; }
        var scanner = motor.GetComponent<LanternFocusScanner>();
        var source = (Transform)typeof(LanternFocusScanner).GetField("focusSource", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(scanner);
        var aim = receiver.AimPoint.position - source.position;
        var mask = (LayerMask)typeof(LanternFocusScanner).GetField("visibilityMask", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(scanner);
        RaycastHit hit;
        bool blocked = Physics.Raycast(source.position, aim.normalized, out hit, aim.magnitude, mask, QueryTriggerInteraction.Ignore);
        report.notes.Add("Focus diagnostic: focused=" + Application.isFocused + ", lantern=" + lantern.IsFocusing + ", camera=" + Camera.main.name + ", cameraForward=" + Camera.main.transform.forward + ", offset=" + aim + ", blocker=" + (blocked ? hit.collider.name : "none") + ", progress=" + typeof(EnemyLanternReceiver).GetField("focusProgress", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(receiver));
        Buttons(); yield return Frames(2);
        Check(receiver.IsWeakened && receiver.IsStunned, "Real RMB/scanner weakens and stuns " + receiver.name);
    }
    float Capture(string name)
    {
        var camera = Camera.main; var old = camera.targetTexture; var active = RenderTexture.active;
        var rt = new RenderTexture(256, 144, 24); Texture2D texture = null;
        try
        {
            camera.targetTexture = rt; camera.Render(); RenderTexture.active = rt;
            texture = new Texture2D(256, 144, TextureFormat.RGB24, false); texture.ReadPixels(new Rect(0, 0, 256, 144), 0, 0); texture.Apply();
            File.WriteAllBytes("docs/reports/C5_P1_2026-11-11/" + name + ".png", texture.EncodeToPNG());
            var colors = texture.GetPixels(); float sum = 0; int count = 0;
            for (int y = 36; y < 108; y++) for (int x = 64; x < 192; x++) { var c = colors[y * 256 + x]; sum += .2126f * c.r + .7152f * c.g + .0722f * c.b; count++; }
            return sum / count;
        }
        finally
        {
            camera.targetTexture = old; RenderTexture.active = active; rt.Release(); Destroy(rt); if (texture) Destroy(texture);
        }
    }
    IEnumerator Run()
    {
        yield return Ready(); if (!motor) { Finish(); yield break; }
        session = AppRoot.Instance.Session; session.StateChanged += OnState;
        oldKeyboard = Keyboard.current; oldMouse = Mouse.current;
        keyboard = InputSystem.AddDevice<Keyboard>("C5P1Keyboard"); keyboard.MakeCurrent();
        mouse = InputSystem.AddDevice<Mouse>("C5P1Mouse"); mouse.MakeCurrent(); Keys(); Buttons(); yield return Frames(3); yield return Focus();
        inputAsset = InputSystem.actions; oldDevices = inputAsset.devices;
        inputAsset.devices = new InputDevice[] { keyboard, mouse };
        yield return Frames(3);
        report.notes.Add("Runtime action asset restricted to test keyboard/mouse; prior device filter restored on exit. Production focus guards remain active.");
        if (!AppRoot.Instance.Input.GameplayActive) { Finish(); yield break; }
        var all = FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude);
        Check(all.Length == 5 && FindObjectsByType<EnemyBrain>(FindObjectsInactive.Exclude).Length == 4 && FindObjectsByType<ThrowerBrain>(FindObjectsInactive.Exclude).Length == 1, "Exactly four melee enemies and one thrower");
        Check(all.All(e => Mathf.Approximately(e.Max, e.GetComponent<ThrowerBrain>() ? 50 : 60)), "Original 60/50 HP definitions reused");
        Check(FindObjectsByType<NavMeshAgent>(FindObjectsInactive.Exclude).All(a => a.isOnNavMesh), "All four melee agents bind to P1 NavMesh");
        report.notes.Add("Prefab source links are checked on saved Edit Mode instances; runtime instances use the original bound definitions.");
        Check(all.All(e => !e.GetComponent<ThrowerBrain>() || !e.GetComponent<NavMeshAgent>()), "Thrower stays stationary without a second motor");
        var armor = SceneManager.GetActiveScene().GetRootGameObjects().First(g => g.name == "Gameplay").transform.Find("P1/A_HacAnhVoDa");
        Check(armor && armor.GetComponentsInChildren<Collider>(true).Length == 0 && armor.GetComponentsInChildren<MonoBehaviour>(true).Length == 0, "Missing C4 armored enemy remains non-gameplay placeholder");
        Check(FindObjectsByType<EnemyBrain>(FindObjectsInactive.Exclude).All(b => b.State == EnemyState.Idle), "Spawn area remains outside melee detection range");

        yield return Hold(1.2f, Key.W);
        var first = Enemy("A_HacAnh_1").GetComponent<EnemyBrain>();
        yield return Wait(() => first.State == EnemyState.Chase || first.State == EnemyState.Attack, 3, "Real approach from spawn triggers group A aggro");

        yield return Reload(); var target = Isolate("A_HacAnh_1"); var brain = target.GetComponent<EnemyBrain>(); var agent = target.GetComponent<NavMeshAgent>();
        yield return Place(new Vector3(-1.5f, .2f, 19), 180);
        yield return new WaitForSeconds(.5f);
        Check(brain.State == EnemyState.Idle, "Melee FOV does not detect player behind its initial facing");
        agent.Warp(new Vector3(1.5f, .05f, 39));
        yield return Place(new Vector3(4, 2.2f, 31.5f));
        brain.transform.rotation = Quaternion.LookRotation(new Vector3(motor.transform.position.x - brain.transform.position.x, 0, motor.transform.position.z - brain.transform.position.z));
        yield return new WaitForSeconds(.5f);
        Check(Vector3.Distance(brain.transform.position, motor.transform.position) < brain.Definition.detectionRadius && brain.State == EnemyState.Idle, "Existing east wall blocks AI LOS within range");
        agent.Warp(new Vector3(1.5f, .05f, 32)); brain.transform.rotation = Quaternion.LookRotation(new Vector3(1, 0, -.2f));
        yield return Wait(() => brain.State == EnemyState.Chase || brain.State == EnemyState.Attack, 2, "Shelf opening restores AI LOS without a geometry change");

        yield return Reload(); target = Isolate("A_HacAnh_1"); brain = target.GetComponent<EnemyBrain>();
        yield return Place(new Vector3(-1.5f, .2f, 13.7f));
        float hp = vitals.CurrentHealth;
        yield return Wait(() => vitals.CurrentHealth < hp, 3, "Production melee AI hits An");
        Check(Mathf.Approximately(hp - vitals.CurrentHealth, 15), "Melee damage equals original 15 HP");
        hp = vitals.CurrentHealth;
        yield return Wait(() => vitals.CurrentHealth < hp, 5, "Melee cooldown permits a later attack");
        Check(Mathf.Approximately(hp - vitals.CurrentHealth, 15), "Later melee attack deals 15 HP once");

        yield return Reload(); target = Isolate("A_HacAnh_1"); brain = target.GetComponent<EnemyBrain>();
        // Freeze locomotion while keeping EnemyBrain's damage/death subscriptions live.
        target.GetComponent<NavMeshAgent>().enabled = false;
        yield return Place(new Vector3(-1.5f, .2f, 13.8f)); int deadEvents = 0; target.Died += _ => deadEvents++;
        yield return Slash(); Check(Mathf.Approximately(target.Current, 40), "Real LMB deals 20 damage once, not once per overlap/frame");
        yield return Slash(); Check(Mathf.Approximately(target.Current, 20), "Second real LMB deals another 20");
        yield return Slash();
        Check(target && target.IsDead && deadEvents == 1 && !target.GetComponent<NavMeshAgent>().enabled && target.GetComponentsInChildren<Collider>().All(c => !c.enabled), "Third real LMB kills melee enemy once, stopping agent and hitboxes");
        yield return new WaitForSeconds(1.1f); Check(!target, "Killed melee enemy despawns");

        yield return Reload(); target = Isolate("A_HacAnh_1"); brain = target.GetComponent<EnemyBrain>();
        yield return Place(new Vector3(-1.5f, .2f, 18), 180);
        float energy = lantern.Energy; yield return FocusTarget(target.GetComponent<EnemyLanternReceiver>());
        Check(brain.State == EnemyState.Stunned && target.GetComponent<NavMeshAgent>().velocity.sqrMagnitude < .001f, "Real Focus stops the existing melee AI in Stunned");
        Check(lantern.Energy < energy - 5, "Real Focus consumes lantern energy");
        yield return Place(new Vector3(-1.5f, .2f, 16.2f), 180); yield return Slash();
        Check(Mathf.Approximately(target.Current, 30), "Focus weakening multiplies real melee damage by 1.5");
        energy = lantern.Energy; hp = vitals.CurrentHealth; session.Pause(); yield return new WaitForSecondsRealtime(.4f);
        Check(Mathf.Approximately(energy, lantern.Energy) && Mathf.Approximately(hp, vitals.CurrentHealth), "Pause freezes energy/damage during an encounter");
        session.Resume(); yield return Frames(3);

        yield return Reload(); AllOff(); yield return Place(new Vector3(0, .2f, 6));
        Check(RenderSettings.ambientIntensity <= .0501f && FindObjectsByType<Light>(FindObjectsInactive.Exclude).Where(l => l.type == LightType.Directional).All(l => !l.enabled || l.intensity == 0), "P1 keeps ambient 0.05 and no active directional light");
        yield return new WaitForSeconds(.2f); report.lanternOnLuma = Capture("P1_Lantern_On");
        yield return Tap(Key.F); yield return new WaitForSeconds(.2f);
        Check(!lantern.IsLanternOn, "Real F turns the lantern off"); report.lanternOffLuma = Capture("P1_Lantern_Off");
        Check(report.lanternOnLuma > report.lanternOffLuma * 1.15f + .0001f, "Rendered P1 becomes darker when lantern is off");
        yield return Tap(Key.F); Check(lantern.IsLanternOn, "Real F restores the lantern");

        yield return Reload(); target = Isolate("HacAnhNem_Ledge"); var thrower = target.GetComponent<ThrowerBrain>();
        yield return Place(new Vector3(0, .2f, 19.5f)); yield return new WaitForSeconds(.9f);
        Check(Vector3.Distance(motor.transform.position, thrower.transform.position) < 14 && thrower.State == ThrowerBrain.ThrowerState.Idle && FindObjectsByType<EnemyProjectile>(FindObjectsInactive.Exclude).Length == 0, "East wall blocks ranged LOS despite being within 14m");
        yield return Place(new Vector3(0, .2f, 31.5f));
        yield return Wait(() => FindObjectsByType<EnemyProjectile>(FindObjectsInactive.Exclude).Length > 0, 3, "Thrower aims and launches its existing projectile through shelf opening");
        var projectile = FindAnyObjectByType<EnemyProjectile>(); Check(projectile && Mathf.Abs(projectile.Velocity.magnitude - 7) < .01f, "Original projectile speed is 7m/s");
        hp = vitals.CurrentHealth; yield return Wait(() => vitals.CurrentHealth < hp, 2, "Thrown projectile hits An");
        Check(Mathf.Approximately(hp - vitals.CurrentHealth, 12), "Ranged hit deals original 12 HP once");

        yield return Reload(); target = Isolate("HacAnhNem_Ledge");
        yield return Place(new Vector3(0, .2f, 31.5f));
        yield return Wait(() => FindObjectsByType<EnemyProjectile>(FindObjectsInactive.Exclude).Length > 0, 3, "Projectile launched before movement dodge");
        hp = vitals.CurrentHealth; yield return Hold(.65f, Key.W); yield return new WaitForSeconds(.3f);
        Check(Mathf.Approximately(hp, vitals.CurrentHealth), "Real lateral-to-projectile walking avoids the locked throw");

        yield return Reload(); target = Isolate("HacAnhNem_Ledge");
        // At X2.2 the ledge clips the lantern-to-aim ray; step back within the real corridor.
        yield return Place(new Vector3(2f, .2f, 31.5f), 90, -25);
        yield return FocusTarget(target.GetComponent<EnemyLanternReceiver>());
        for (int i = 0; i < 2 && target && !target.IsDead; i++)
        {
            yield return Tap(Key.Space); yield return new WaitForSeconds(.08f); yield return Slash();
            yield return Wait(() => motor.IsGrounded, 2, "Jump attack lands back on corridor floor");
        }
        Check(target && target.IsDead && Mathf.Abs(motor.transform.position.y) < .15f && motor.transform.position.x < 2.8f, "Existing Focus + real jump/LMB can kill shelf thrower from corridor, without a new step or teleport onto ledge");

        yield return Reload(); target = Isolate("A_HacAnh_1");
        yield return Place(new Vector3(-1.5f, .2f, 13.7f));
        int deathsBefore = deaths, receivedHits = 0; float simulationStart = Time.time, lowestHp = vitals.CurrentHealth;
        var deathVitals = vitals; var deathBrain = target.GetComponent<EnemyBrain>();
        Action recordHit = () => { receivedHits++; lowestHp = Mathf.Min(lowestHp, deathVitals.CurrentHealth); };
        deathVitals.Changed += recordHit;
        yield return Wait(() => deaths > deathsBefore, 60, "Production enemy attacks can kill An");
        report.notes.Add("Combat death fixture: hits=" + receivedHits + ", lowestHP=" + lowestHp + ", simulatedSeconds=" + (Time.time - simulationStart) + ", deaths=" + (deaths - deathsBefore) + (deathBrain ? ", lastAI=" + deathBrain.State + ", enemy=" + deathBrain.transform.position + ", player=" + motor.transform.position : ""));
        if (deathVitals) deathVitals.Changed -= recordHit;
        yield return Ready();
        Check(!vitals.IsDead && Mathf.Abs(vitals.CurrentHealth - vitals.MaxHealth) < .01f && Vector3.Distance(motor.transform.position, new Vector3(0, 0, 2)) < .2f, "Combat death restarts C5 at spawn with full health");
        Check(FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude).Length == 5 && FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude).All(e => Mathf.Approximately(e.Current, e.Max)), "Scene restart restores all five enemies without persistent defeat flags");
        Check(FindObjectsByType<NavMeshAgent>(FindObjectsInactive.Exclude).All(a => a.isOnNavMesh), "P1 NavMesh remains valid after combat respawn");
        Finish();
    }
    void OnState(GameSession.SessionState state) { if (state == GameSession.SessionState.Dead) deaths++; }
    void Finish()
    {
        if (finished) return; finished = true; Keys(); Buttons();
        if (session != null) session.StateChanged -= OnState;
        foreach (var save in saves) Check(Hash(save.Key) == save.Value, "Personal save unchanged: " + Path.GetFileName(save.Key));
        if (inputAsset) inputAsset.devices = oldDevices;
        if (mouse != null) InputSystem.RemoveDevice(mouse); if (oldMouse != null) oldMouse.MakeCurrent();
        if (keyboard != null) InputSystem.RemoveDevice(keyboard); if (oldKeyboard != null) oldKeyboard.MakeCurrent();
        Application.runInBackground = oldBackground; Application.logMessageReceived -= Log;
        SessionState.SetBool(RequestKey, false);
        Directory.CreateDirectory(Path.GetDirectoryName(ReportPath)); File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
        EditorApplication.isPlaying = false;
    }
    void OnDestroy() { if (!finished) Finish(); }
}
#endif
