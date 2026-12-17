using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-150)]
public sealed class Chapter05P5Arena : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private Chapter05P5Progress progress;
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private GameObject gateBehind, gateNorth, retryInteraction;
    [SerializeField] private GameObject[] supportMarkers;
    [SerializeField] private GameObject statusCanvas;
    [SerializeField] private TMP_Text statusText;
    private uint restoreVersion;
    public bool IsEngaged { get; private set; }
    public bool PreparePending { get; private set; }
    public bool SavePending => PreparePending || (boss && boss.Flow.SavePending);
    public bool ResumeInProgress { get; private set; }
    private static readonly string[] Spirits = { "Kim Quy", "Chim Lạc", "Sơn Tinh", "Thủy Tinh" };
    private void Awake()
    {
        if (!worldState || !progress || !boss || !gateBehind || !gateNorth || !retryInteraction ||
            supportMarkers == null || supportMarkers.Length != 4 || System.Array.Exists(supportMarkers, m => !m))
        { Debug.LogError($"{name}: thiếu cấu hình đấu trường P5.", this); enabled = false; }
    }
    private void OnEnable()
    {
        if (!enabled || !worldState || !boss) return;
        worldState.Changed += ApplyWorld;
        boss.Flow.Changed += Present;
        ApplyWorld();
    }
    private void OnDisable()
    {
        if (worldState) worldState.Changed -= ApplyWorld;
        if (boss) boss.Flow.Changed -= Present;
    }
    private void Start() => Present();
    public bool PrepareCheckpoint()
    {
        if (!isActiveAndEnabled || !AppRoot.Instance || AppRoot.Instance.Session.State != GameSession.SessionState.Playing ||
            Time.timeScale <= 0 || !progress.CanEnter || progress.IsDefeated) return false;
        progress.EnsureServices();
        PreparePending = !progress.PrepareCheckpoint(); Present();
        return !PreparePending;
    }
    public bool TryEnter()
    {
        if (!boss || !boss.isActiveAndEnabled || IsEngaged || !PrepareCheckpoint()) return false;
        boss.Activate();
        IsEngaged = boss.IsActive; Present();
        return IsEngaged;
    }
    public bool RetrySave()
    {
        bool result = PreparePending ? PrepareCheckpoint() : boss.RetryPendingSave();
        Present(); return result;
    }
    private void ApplyWorld()
    {
        if (progress.IsCommitting) { restoreVersion = worldState.RestoreVersion; return; }
        if (restoreVersion != worldState.RestoreVersion)
        { restoreVersion = worldState.RestoreVersion; IsEngaged = false; PreparePending = false; }
        Present();
    }
    private void Present()
    {
        if (!enabled || !progress || !boss) return;
        bool defeated = progress.IsDefeated;
        if (defeated) { IsEngaged = false; boss.RestoreDefeatedState(); }
        if (!boss.IsActive && boss.Flow.State == HacSuongPhaseFlow.PhaseState.Dormant) IsEngaged = false;
        bool showBoss = progress.CanEnter && !defeated;
        if (boss.gameObject.activeSelf != showBoss) boss.gameObject.SetActive(showBoss);
        gateBehind.SetActive(IsEngaged && !defeated);
        gateNorth.SetActive(!defeated);
        retryInteraction.SetActive(SavePending);
        int phase = progress.SavedPhase;
        for (int i = 0; i < supportMarkers.Length; i++) supportMarkers[i].SetActive(phase > i);
        if (statusCanvas) statusCanvas.SetActive(IsEngaged || SavePending);
    }
    private void LateUpdate()
    {
        if (!statusText || !statusCanvas || !statusCanvas.activeSelf) return;
        var flow = boss.Flow;
        string text = flow.State == HacSuongPhaseFlow.PhaseState.Transition
            ? $"{Spirits[Mathf.Min(flow.Phase, 3)]} trợ lực!"
            : SavePending ? "Chưa lưu được tiến trình. Đọc dấu sáng ở cửa vào để thử lại."
            : $"Hắc Sương Vương · Pha {boss.Phase}/4\n{Mathf.CeilToInt(boss.Health.Current)}/120";
        if (statusText.text != text) statusText.text = text;
    }
}
