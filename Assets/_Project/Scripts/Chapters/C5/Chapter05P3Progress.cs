using UnityEngine;

// C5 adapter only: observe native world/reward transactions and persist at the current checkpoint.
// Enemy deaths belong to Chapter05WaveArena; quiz/rewards remain in QuizPanel/RewardService.
public sealed class Chapter05P3Progress : MonoBehaviour
{
    public const string LoreId = "c5_lore_p3", QuizId = "c5_qz_p3", RewardId = "c5_ped_p3";
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private Chapter05P5Progress services;
    [SerializeField] private SaveService saveService;
    [SerializeField] private QuizPanel quizPanel;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private GameObject contentRoot, objectiveRoot;
    private uint restoreVersion;
    private int observed;
    private bool saveRequested, saving;
    public bool PendingSave { get; private set; }
    public bool Cleared => worldState && worldState.Has(StateSet.Puzzles, Chapter05WaveArena.ProgressId);
    public bool IsReady => isActiveAndEnabled && saveService && saveService.IsReady;
    public uint RestoreVersion => worldState ? worldState.RestoreVersion : 0;

    private int Signature => (Cleared ? 1 : 0) |
        (worldState.Has(StateSet.Lore, LoreId) ? 2 : 0) |
        (worldState.Has(StateSet.QuizAnswered, QuizId) ? 4 : 0) |
        (worldState.Has(StateSet.Pickups, RewardId) ? 8 : 0) |
        (worldState.Has(StateSet.Flags, WorldIds.QuizMistakeFlag(QuizId)) ? 16 : 0);
    private void Awake()
    {
        if (!worldState || !services || !saveService || !quizPanel || !player || !contentRoot || !objectiveRoot ||
            !WorldIds.IsKnown(StateSet.Puzzles, Chapter05WaveArena.ProgressId) ||
            !WorldIds.IsKnown(StateSet.Lore, LoreId) || !WorldIds.IsKnown(StateSet.QuizAnswered, QuizId) ||
            !WorldIds.IsKnown(StateSet.Pickups, RewardId))
        { Debug.LogError($"{name}: incomplete C5 P3 progress references/IDs.", this); enabled = false; return; }
        restoreVersion = worldState.RestoreVersion; observed = Signature;
    }
    private void OnEnable()
    {
        if (!worldState) return;
        worldState.Changed += ApplyWorld; ApplyWorld();
    }
    private void OnDisable()
    {
        if (worldState) worldState.Changed -= ApplyWorld;
        CloseOwnQuiz();
        if (objectiveRoot) objectiveRoot.SetActive(false);
        if (contentRoot) contentRoot.SetActive(false);
    }
    public void EnsureServices() { if (isActiveAndEnabled) services.EnsureServices(); }
    private void ApplyWorld()
    {
        int current = Signature;
        if (restoreVersion != worldState.RestoreVersion)
        {
            restoreVersion = worldState.RestoreVersion;
            CloseOwnQuiz(); PendingSave = saveRequested = false;
        }
        else if (current != observed)
        { PendingSave = saveRequested = true; EnsureServices(); }
        observed = current; RefreshPresentation();
    }
    private void LateUpdate()
    {
        RefreshPresentation();
        if (saveRequested && IsReady && CanAct)
        { saveRequested = false; TrySave(); }
    }
    private bool CanAct => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing && Time.timeScale > 0;
    public bool TrySave()
    {
        if (!IsReady || !CanAct || saving) return false;
        // C5 validates its own reward invariant; shared SaveService/schema remain untouched.
        if (worldState.Has(StateSet.Pickups, RewardId) && (!Cleared || !worldState.Has(StateSet.QuizAnswered, QuizId))) return false;
        saving = true;
        try
        {
            string checkpoint = Chapter05BridgeCheckpoint.Id;
            if (SaveService.TryReadSaved(out SaveData previous) && previous.chapterId == "c5" &&
                previous.sceneName == "06_TrucLinhMach" && WorldIds.IsKnownCheckpoint(previous.checkpointId))
                checkpoint = previous.checkpointId;
            bool success = saveService.SaveAt(checkpoint);
            PendingSave = !success;
            if (!success) AppRoot.Instance.UI?.ShowToast("Chưa lưu được tiến trình Chiến Lũy. Đọc bia hoặc dùng bệ sau trận để thử lưu lại.", 5);
            return success;
        }
        finally { saving = false; }
    }
    private void RefreshPresentation()
    {
        if (contentRoot && contentRoot.activeSelf != Cleared) contentRoot.SetActive(Cleared);
        bool show = isActiveAndEnabled && player && player.transform.position.z >= 68 && worldState &&
            !worldState.Has(StateSet.Flags, EndingController.Ending1Flag) && !worldState.Has(StateSet.Flags, EndingController.Ending2Flag);
        if (objectiveRoot && objectiveRoot.activeSelf != show) objectiveRoot.SetActive(show);
    }
    private void CloseOwnQuiz()
    {
        if (quizPanel && quizPanel.IsOpen && quizPanel.Current && quizPanel.Current.quizId == QuizId)
            quizPanel.CloseFromBack();
    }
}
