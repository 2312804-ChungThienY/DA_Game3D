#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Opt-in Editor probe. Never attached to the saved scene or enabled in a build.
public sealed class Chapter05TraversalProbe : MonoBehaviour
{
    public const string RequestKey = "SonDoong.C5.TraversalProbe";
    const string ReportPath = "docs/reports/C5_P1_2026-11-11/ControllerRegression.json";
    [Serializable] sealed class Report
    {
        public string mode = "Unity 6000.4.8f1 Editor Play Mode; real InputReader keyboard events; position fixtures for isolated rooms, no full C5 traversal or Windows claim";
        public List<string> checks = new List<string>();
        public List<string> failures = new List<string>();
        public List<string> errors = new List<string>();
        public List<string> warnings = new List<string>();
        public List<string> notes = new List<string>();
    }
    readonly Report report = new Report();
    readonly Dictionary<string, string> saves = new Dictionary<string, string>();
    Keyboard keyboard, oldKeyboard;
    InputActionAsset inputAsset;
    UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices;
    PlayerMotor motor;
    PlayerCameraController playerCamera;
    GameSession session;
    bool finished, oldBackground;
    int deaths;
    float progress;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!SessionState.GetBool(RequestKey, false) || SceneManager.GetActiveScene().path != Chapter05EditorEntry.ScenePath) return;
        SessionState.SetBool(RequestKey, false);
        var go = new GameObject("C5_Traversal_Probe_OptIn");
        DontDestroyOnLoad(go);
        go.AddComponent<Chapter05TraversalProbe>();
    }

    void Awake()
    {
        oldBackground = Application.runInBackground;
        Application.runInBackground = true;
        progress = Time.realtimeSinceStartup;
        Application.logMessageReceived += Log;
        foreach (string name in new[] { "save_v1.json", "save_v1.json.bak", "save_v1.json.tmp" })
        {
            string path = Path.Combine(Application.persistentDataPath, name);
            saves[path] = Hash(path);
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
        if (!finished && Time.realtimeSinceStartup - progress > 65f)
        {
            report.failures.Add("Probe stalled; scene=" + SceneManager.GetActiveScene().name + ", focused=" + Application.isFocused);
            Finish();
        }
    }
    void Check(bool ok, string label)
    {
        progress = Time.realtimeSinceStartup;
        (ok ? report.checks : report.failures).Add(label);
    }
    IEnumerator Wait(Func<bool> condition, float timeout, string label)
    {
        float end = Time.realtimeSinceStartup + timeout;
        while (!condition() && Time.realtimeSinceStartup < end) yield return null;
        Check(condition(), label);
    }
    void Keys(params Key[] keys)
    {
        if (keyboard != null) InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
    }
    IEnumerator Focus()
    {
        float end = Time.realtimeSinceStartup + 25f, nextFocus = 0f;
        while ((!Application.isFocused || !AppRoot.Instance.Input.GameplayActive) && Time.realtimeSinceStartup < end)
        {
            progress = Time.realtimeSinceStartup;
            if (Time.realtimeSinceStartup >= nextFocus)
            {
                var type = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
                EditorWindow.GetWindow(type).Focus();
                nextFocus = Time.realtimeSinceStartup + 1f;
            }
            yield return null;
        }
        Check(Application.isFocused && AppRoot.Instance.Input.GameplayActive, "Game View really focused; production input guards remain enabled");
    }
    IEnumerator Hold(float duration, params Key[] keys)
    {
        yield return Focus();
        if (!AppRoot.Instance.Input.GameplayActive) { Keys(); yield break; }
        float until = Time.realtimeSinceStartup + duration;
        while (Time.realtimeSinceStartup < until)
        {
            if (!AppRoot.Instance.Input.GameplayActive)
            {
                Keys();
                float before = Time.realtimeSinceStartup;
                yield return Focus();
                until += Time.realtimeSinceStartup - before;
                if (!AppRoot.Instance.Input.GameplayActive) yield break;
            }
            Keys(keys);
            yield return null;
        }
        Keys(); yield return null; yield return null;
    }
    IEnumerator Place(Vector3 position)
    {
        Keys(); motor.Teleport(position, Quaternion.identity); playerCamera.SetAngles(0, 0);
        yield return new WaitForSeconds(.2f);
        yield return Focus();
    }
    T Find<T>() where T : UnityEngine.Object => FindAnyObjectByType<T>();
    IEnumerator Ready()
    {
        yield return Wait(() => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing && Find<PlayerMotor>(), 20, "C5 reaches Playing through existing AppRoot/GameSession");
        motor = Find<PlayerMotor>(); playerCamera = Find<PlayerCameraController>();
        // This probe isolates the controller. P1 encounters have their own combat probe.
        foreach (var enemy in FindObjectsByType<EnemyHealth>(FindObjectsInactive.Exclude))
            enemy.gameObject.SetActive(false);
        report.notes.Add("P1 enemies disabled only in the controller regression fixture; encounter behavior is tested separately.");
    }
    IEnumerator Run()
    {
        yield return Ready();
        if (!motor || !playerCamera) { Finish(); yield break; }
        session = AppRoot.Instance.Session; session.StateChanged += OnState;
        Check(FindObjectsByType<PlayerMotor>(FindObjectsInactive.Include).Length == 1, "Exactly one PlayerMotor");
        Check(FindObjectsByType<CharacterController>(FindObjectsInactive.Include).Length == 1, "Exactly one CharacterController");
        Check(FindObjectsByType<InputReader>(FindObjectsInactive.Include).Length == 1, "Exactly one shared InputReader");
        Check(FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include).Length == 1, "Exactly one AppRoot EventSystem");
        Check(Find<SaveService>() == null, "C5 editor inspection has no SaveService or personal-save reader");
        Check(InputSystem.actions && InputSystem.actions.name == "PlayerControls" && InputSystem.actions.FindActionMap("Gameplay") != null && InputSystem.actions.FindActionMap("UI") != null, "Original PlayerControls Gameplay/UI maps");
        Check(Find<LanternController>().HasLantern, "Existing lantern enabled in scene-local RAM for dark P1");
        Check(!Find<PlayerAbilities>().Has(WorldIds.AbilityEarth) && !Find<PlayerAbilities>().Has(WorldIds.AbilityWater), "No fabricated Earth/Water mechanics or completion state");
        yield return Wait(() => motor.IsGrounded && Vector3.Distance(motor.transform.position, new Vector3(0, 0, 2)) < .15f,
            2f, "An settles on P1 floor below Spawn_C5 (0,0.2,2)");
        Check(Camera.main && FindObjectsByType<Unity.Cinemachine.CinemachineBrain>(FindObjectsInactive.Exclude).Length == 1 && FindObjectsByType<Unity.Cinemachine.CinemachineCamera>(FindObjectsInactive.Exclude).Length == 1, "One MainCamera/Brain/Cinemachine 3 gameplay camera");
        oldKeyboard = Keyboard.current; keyboard = InputSystem.AddDevice<Keyboard>("C5TraversalKeyboard"); keyboard.MakeCurrent();
        inputAsset = InputSystem.actions; oldDevices = inputAsset.devices;
        inputAsset.devices = new InputDevice[] { keyboard };
        report.notes.Add("Runtime action device filter isolates keyboard fixture from physical input; restored on exit.");
        Keys(); yield return null; yield return null; yield return Focus();
        if (!Application.isFocused || !AppRoot.Instance.Input.GameplayActive) { Finish(); yield break; }

        Vector3 beforeMove = motor.transform.position;
        yield return Hold(1.4f, Key.W);
        float walked = motor.transform.position.z - beforeMove.z;
        Check(walked > 3f && walked < 6.5f && Mathf.Abs(motor.transform.position.y) < .15f, "Real W moves An forward on P1 floor");
        report.notes.Add("P1 W displacement=" + walked);
        beforeMove = motor.transform.position;
        yield return Hold(1f, Key.W, Key.LeftShift);
        float sprinted = motor.transform.position.z - beforeMove.z;
        Check(sprinted > 4f && sprinted < 7f, "Real Shift+W uses existing sprint motor");

        yield return Place(new Vector3(0, .2f, 10));
        yield return Hold(1.6f, Key.A);
        Check(motor.transform.position.x > -2.8f && motor.transform.position.x < -2.4f, "P1 west wall blocks CharacterController without penetration");
        yield return Place(new Vector3(0, .2f, 2));
        yield return Hold(1.2f, Key.S);
        Check(motor.transform.position.z >= .2f && motor.transform.position.z < .55f, "P1 closed start wall blocks backward movement");

        yield return Place(new Vector3(0, .2f, 12));
        float baseline = motor.transform.position.y, peak = baseline;
        Keys(Key.Space); yield return null; yield return null; Keys();
        float jumpEnd = Time.realtimeSinceStartup + 1.5f;
        while (Time.realtimeSinceStartup < jumpEnd) { peak = Mathf.Max(peak, motor.transform.position.y); yield return null; }
        Check(peak - baseline > .85f && peak - baseline < 1.5f && motor.IsGrounded && Mathf.Abs(motor.transform.position.y) < .15f, "Real Space jumps and lands on P1 using PlayerMotor");
        report.notes.Add("Jump rise=" + (peak - baseline));

        yield return Place(new Vector3(2.5f, .2f, 10));
        foreach (float yaw in new[] { -90f, 0f, 90f, 180f })
        {
            playerCamera.SetAngles(yaw, 0); yield return new WaitForSeconds(.35f);
            Check(!Physics.CheckSphere(Camera.main.transform.position, .10f, 1 << 3, QueryTriggerInteraction.Ignore), "Gameplay camera clear of P1 walls, yaw=" + yaw);
        }
        yield return Place(new Vector3(0, .2f, 15));
        Vector3 pausedAt = motor.transform.position;
        session.Pause(); Keys(Key.W); yield return new WaitForSecondsRealtime(.3f); Keys();
        Check(session.State == GameSession.SessionState.Paused && Vector3.Distance(motor.transform.position, pausedAt) < .01f, "Pause disables movement and freezes actor");
        session.Resume(); yield return null; yield return null; yield return Focus();
        beforeMove = motor.transform.position; yield return Hold(.4f, Key.W);
        Check(motor.transform.position.z > beforeMove.z + .5f, "Resume restores real Gameplay input");

        yield return Place(new Vector3(0, .2f, 38));
        yield return Hold(1.6f, Key.W);
        Check(motor.transform.position.z > 42.7f && motor.transform.position.z < 45.9f && Mathf.Abs(motor.transform.position.y) < .15f, "Walks P1 connector into P2 entry without jump or shortcut");
        foreach (Vector3 fixture in new[] { new Vector3(-4, 7.2f, 72), new Vector3(5, 7.2f, 90), new Vector3(9, 7.2f, 113), new Vector3(2, 7.2f, 135) })
        {
            yield return Place(fixture); beforeMove = motor.transform.position;
            yield return Hold(1f, Key.W);
            Check(motor.transform.position.z > beforeMove.z + 2f && Mathf.Abs(motor.transform.position.y - 7f) < .15f, "Real walking on isolated floor fixture " + fixture);
        }
        yield return Place(new Vector3(2, 7.2f, 149)); yield return Hold(1.3f, Key.W);
        Check(motor.transform.position.z < 151.6f && motor.transform.position.z > 151f && Mathf.Abs(motor.transform.position.y - 7) < .15f, "P6 two-metre wall remains a real obstacle");

        yield return Place(new Vector3(-15, 1, 85));
        yield return Wait(() => deaths > 0, 6, "Falling through actual C5 KillZone kills An");
        yield return Ready(); yield return new WaitForSeconds(.3f);
        Check(deaths == 1 && SceneManager.GetActiveScene().path == Chapter05EditorEntry.ScenePath && !Find<PlayerVitals>().IsDead && Vector3.Distance(motor.transform.position, new Vector3(0, 0, 2)) < .25f, "Editor death restarts C5 at Spawn, without loading another chapter save");
        Check(FindObjectsByType<AppRoot>(FindObjectsInactive.Include).Length == 1 && FindObjectsByType<InputReader>(FindObjectsInactive.Include).Length == 1, "C5 restart preserves a single AppRoot/InputReader");

        Keys(); session.ReturnToMainMenu();
        yield return Wait(() => session.State == GameSession.SessionState.MainMenu && SceneManager.GetActiveScene().name == GameSession.MainMenuScene, 15, "Existing ReturnToMainMenu still works");
        var menu = Find<MainMenuController>();
        var button = new SerializedObject(menu).FindProperty("continueButton").objectReferenceValue as UnityEngine.UI.Button;
        Check(button != null && button.interactable == SaveService.HasValidSave(), "Main Menu Continue availability still follows existing save validation");
        EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/00_Boot.unity", new LoadSceneParameters(LoadSceneMode.Single));
        yield return Wait(() => SceneManager.GetActiveScene().name == GameSession.MainMenuScene && session.State == GameSession.SessionState.MainMenu, 15, "Actual Boot -> MainMenu route still works");
        Finish();
    }
    void OnState(GameSession.SessionState state) { if (state == GameSession.SessionState.Dead) deaths++; }
    void Finish()
    {
        if (finished) return;
        finished = true; Keys();
        if (session != null) session.StateChanged -= OnState;
        foreach (var save in saves) Check(Hash(save.Key) == save.Value, "Personal save unchanged: " + Path.GetFileName(save.Key));
        if (inputAsset) inputAsset.devices = oldDevices;
        if (keyboard != null) InputSystem.RemoveDevice(keyboard);
        if (oldKeyboard != null) oldKeyboard.MakeCurrent();
        Application.runInBackground = oldBackground;
        Application.logMessageReceived -= Log;
        SessionState.SetBool(RequestKey, false);
        Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
        File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
        EditorApplication.isPlaying = false;
    }
    void OnDestroy() { if (!finished) Finish(); }
}
#endif
