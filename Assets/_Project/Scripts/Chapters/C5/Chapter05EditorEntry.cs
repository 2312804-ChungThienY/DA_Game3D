using System.Collections;
using UnityEngine;

// C5-only lifecycle. The existing GameSession/SaveService own reload and snapshots.
[DefaultExecutionOrder(100)]
public sealed class Chapter05EditorEntry : MonoBehaviour
{
    public const string ScenePath = "Assets/_Project/Scenes/06_TrucLinhMach.unity";
    [SerializeField] private Transform spawn;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private PlayerCameraController playerCamera;
    [SerializeField] private LanternController lantern;
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private GameObject gameplayHud;
    private GameSession session;
    private Chapter05P5Progress progress;
    private SaveService save;
    private bool restarting;

    private void Awake()
    {
        if (gameObject.scene.path != ScenePath || !spawn || !player || !playerCamera ||
            !lantern || !worldState || !gameplayHud || !AppRoot.Instance || !AppRoot.Instance.Session)
        { Debug.LogError($"{name}: thiếu tham chiếu khởi động C5.", this); enabled = false; return; }
        foreach (var candidate in FindObjectsByType<SaveService>(FindObjectsInactive.Include))
            if (candidate.gameObject.scene == gameObject.scene)
            {
                if (save) { Debug.LogError("C5: có nhiều hơn một SaveService.", this); enabled = false; return; }
                save = candidate;
            }
        progress = FindAnyObjectByType<Chapter05P5Progress>();
        if (!save || !progress) { Debug.LogError("C5: thiếu dịch vụ checkpoint hiện có.", this); enabled = false; }
    }
    private void OnEnable()
    {
        if (!enabled || !AppRoot.Instance) return;
        session = AppRoot.Instance.Session;
        session.StateChanged += OnSessionStateChanged;
    }
    private void OnDisable() { if (session) session.StateChanged -= OnSessionStateChanged; }
    private IEnumerator Start()
    {
        gameplayHud.SetActive(true);
#if UNITY_EDITOR
        if (worldState.RestoreVersion == 0)
        {
            worldState.TryAdd(StateSet.Flags, WorldIds.FlagLantern);
            lantern.ApplySavedState(true);
            player.Teleport(spawn.position, spawn.rotation);
            playerCamera.SetAngles(spawn.eulerAngles.y, 0f);
        }
        // Explicit probes can bind their own slot before normal entry initialization.
        while (session && session.State != GameSession.SessionState.Playing) yield return null;
        yield return null;
        var altar = FindAnyObjectByType<Chapter05AltarState>();
        if (altar && altar.EditorFixtureConfigured) yield break;
#endif
        progress.EnsureServices();
        float deadline = Time.realtimeSinceStartup + 15f;
        while ((!save.IsReady || session.State != GameSession.SessionState.Playing) && Time.realtimeSinceStartup < deadline)
            yield return null;
        if (!save.IsReady) { Debug.LogWarning("C5: dịch vụ checkpoint chưa sẵn sàng.", this); yield break; }
        if (worldState.RestoreVersion > 0) yield break;
        if (SaveService.TryReadSaved(out SaveData snapshot) && snapshot.sceneName == "06_TrucLinhMach")
        {
            if (!progress.LoadSavedCheckpoint()) Debug.LogWarning("C5: chưa khôi phục được checkpoint.", this);
            yield break;
        }
#if UNITY_EDITOR
        // Existence metadata only; SaveService remains the only JSON reader/writer.
        string normal = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,
            "../SourceAssets/EditorSaves/C5/C5_Editor.json"));
        if (System.IO.File.Exists(normal) || System.IO.File.Exists(normal + ".bak"))
            Debug.LogWarning("C5: slot Editor không hợp lệ; không ghi đè. Hồi sinh cần snapshot hợp lệ.", this);
        else if (!save.SaveAt(Chapter05P1Progress.CheckpointId))
            Debug.LogWarning("C5: chưa lưu được checkpoint mở đầu; hồi sinh đang bị chặn.", this);
#endif
    }
    private void OnSessionStateChanged(GameSession.SessionState state)
    {
        if (state != GameSession.SessionState.Dead || restarting) return;
        restarting = true;
        StartCoroutine(RespawnCheckpoint());
    }
    private IEnumerator RespawnCheckpoint()
    {
        yield return null;
        if (session && session.State == GameSession.SessionState.Dead)
        {
            if (SaveService.TryReadSaved(out SaveData snapshot) && snapshot.sceneName == "06_TrucLinhMach")
                session.Respawn();
            else Debug.LogWarning("C5: không có snapshot checkpoint hợp lệ; giữ màn hình chết để thử lại.", this);
        }
        restarting = false;
    }
}
