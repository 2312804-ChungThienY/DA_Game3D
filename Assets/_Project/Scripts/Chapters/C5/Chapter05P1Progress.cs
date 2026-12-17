using UnityEngine;

// P1 adapters reuse the native checkpoint, quiz and atomic inventory/claim transaction.
// SaveService remains the only serializer and file writer.
public sealed class Chapter05P1Progress : MonoBehaviour
{
    public const string CheckpointId = "c5_cp_start", LoreId = "c5_lore_p1";
    public const string QuizId = "c5_qz_p1", RewardId = "c5_ped_p1";
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private Chapter05P5Progress services;
    [SerializeField] private SaveService saveService;
    [SerializeField] private CheckpointAltar camp;
    [SerializeField] private QuizPanel quizPanel;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private GameObject objectiveRoot;
    private uint restoreVersion;
    private bool observedClaim, saving;
    public bool PendingSave { get; private set; }
    public bool IsReady => isActiveAndEnabled && saveService && saveService.IsReady;
    public uint RestoreVersion => worldState ? worldState.RestoreVersion : 0;
    public bool HasReward => worldState && worldState.Has(StateSet.Pickups, RewardId);
    public string Objective => GetComponent<ChapterQuestTracker>().CurrentObjective;

#if UNITY_EDITOR
    public bool ConfigureEditorSaveSlot(string fileName) => services && services.ConfigureEditorSaveSlot(fileName);
#endif
    private void Awake()
    {
        if (!worldState || !services || !saveService || !camp || !quizPanel || !player || !objectiveRoot ||
            !WorldIds.IsKnownCheckpoint(CheckpointId) || !WorldIds.IsKnown(StateSet.Pickups, RewardId))
        { Debug.LogError($"{name}: thiếu tham chiếu hoặc ID P1.", this); enabled = false; return; }
        restoreVersion = worldState.RestoreVersion;
        observedClaim = HasReward;
    }
    private void OnEnable()
    { if (worldState) { worldState.Changed += OnWorldChanged; OnWorldChanged(); } }
    private void OnDisable()
    {
        if (worldState) worldState.Changed -= OnWorldChanged;
        CloseOwnQuiz();
        if (objectiveRoot) objectiveRoot.SetActive(false);
    }
    public void EnsureServices() { if (isActiveAndEnabled) services.EnsureServices(); }
    private bool CanAct => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing &&
        Time.timeScale > 0 && player && player.TryGetComponent<PlayerVitals>(out var vitals) && !vitals.IsDead;
    private bool InP1 => player && player.transform.position.z >= -1 && player.transform.position.z <= 41;
    private void LateUpdate()
    {
        bool showObjective = InP1;
        if (objectiveRoot && objectiveRoot.activeSelf != showObjective) objectiveRoot.SetActive(showObjective);
        // One attempt after native RewardService has committed both inventory and claim.
        // Failure keeps the complete transaction in RAM; E retries only persistence.
        if (saveRequested && IsReady && CanAct)
        { saveRequested = false; TrySaveCamp(); }
    }
    private bool saveRequested;
    private void OnWorldChanged()
    {
        if (restoreVersion != worldState.RestoreVersion)
        {
            restoreVersion = worldState.RestoreVersion;
            CloseOwnQuiz(); PendingSave = false; saveRequested = false;
            observedClaim = HasReward;
            return;
        }
        bool claim = HasReward;
        if (claim && !observedClaim) { PendingSave = true; saveRequested = true; EnsureServices(); }
        observedClaim = claim;
    }
    public bool TrySaveCamp()
    {
        if (!IsReady || !CanAct || saving) return false;
        saving = true;
        try
        {
            bool saved = camp.SaveAfterCraft(); // Native checkpoint SaveAt; no crafting is invoked.
            if (saved) PendingSave = false;
            return saved;
        }
        finally { saving = false; }
    }
    private void CloseOwnQuiz()
    {
        if (quizPanel && quizPanel.IsOpen && quizPanel.Current && quizPanel.Current.quizId == QuizId)
            quizPanel.CloseFromBack();
    }
}
