using System.Collections;
using UnityEngine;

// Activate C5's existing services before native GameSession.Continue applies its snapshot.
[DefaultExecutionOrder(-190)]
public sealed class Chapter05P6Entry : MonoBehaviour
{
    [SerializeField] private Chapter05P5Progress progress;
    [SerializeField] private GameObject gameplayHud;
    public bool ResumeInProgress { get; private set; }
#if UNITY_EDITOR
    private static string pendingSlot;
    private static bool pendingResume;
    private bool resume;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetTickets() { pendingSlot = null; pendingResume = false; }
    public static void QueueEditorLoad(string fileName, bool restoreAfterPlaying)
    { pendingSlot = fileName; pendingResume = restoreAfterPlaying; }
#endif
    private void Awake()
    {
        if (!progress || !gameplayHud)
        { Debug.LogError($"{name}: thiếu dịch vụ khởi động C5.", this); enabled = false; return; }
        bool nativeEntry = AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Loading;
#if UNITY_EDITOR
        resume = pendingResume; string slot = pendingSlot; ResetTickets();
        if (!string.IsNullOrEmpty(slot) && !progress.ConfigureEditorSaveSlot(slot))
        { Debug.LogError("C5: không thiết lập được slot Editor riêng.", this); enabled = false; return; }
        ResumeInProgress = resume;
        if (resume) nativeEntry = true;
#endif
#if !UNITY_EDITOR
        nativeEntry = true;
#endif
        if (nativeEntry) { gameplayHud.SetActive(true); progress.EnsureServices(); }
    }
    private IEnumerator Start()
    {
#if UNITY_EDITOR
        if (resume)
        {
            float deadline = Time.realtimeSinceStartup + 20;
            while ((!progress.IsReady || !AppRoot.Instance || AppRoot.Instance.Session.State != GameSession.SessionState.Playing) && Time.realtimeSinceStartup < deadline) yield return null;
            yield return null;
            if (!progress.IsReady || !progress.LoadSavedCheckpoint()) Debug.LogError("C5: không tải được mốc thoát hang từ slot riêng.", this);
            ResumeInProgress = false;
        }
#endif
        yield break;
    }
}
