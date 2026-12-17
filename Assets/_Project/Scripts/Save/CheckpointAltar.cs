using UnityEngine;

// Mốc lưu tương tác bằng E (lửa trại, bàn thờ). Hồi sinh tại spawnPoint.
public class CheckpointAltar : MonoBehaviour, IInteractable, ICheckpoint
{
    [SerializeField] private SaveService saveService;
    [SerializeField] private string checkpointId = SaveService.CampCheckpointId;
    [SerializeField] private string displayName = "lửa trại";
    [SerializeField] private Transform spawnPoint;

    [Header("Tùy chọn")]
    [SerializeField] private WorldStateStore worldState;
    [Tooltip("Chỉ dùng được khi trùm này đã bị đánh bại (để trống nếu không cần).")]
    [SerializeField] private string requiredBossId;
    [SerializeField, HideInInspector] private CraftingPanel craftingPanel;

    public string CheckpointId => checkpointId;
    public Transform SpawnPoint => spawnPoint;
    private bool IsCampfire => displayName.StartsWith("lửa trại", System.StringComparison.OrdinalIgnoreCase);
    public string Prompt => IsCampfire && saveService.HasUsedCampfire(checkpointId)
        ? "Bạn đã sử dụng lửa trại này" : $"Lưu tiến trình tại {displayName}";

    private void Awake()
    {
        if (saveService == null || spawnPoint == null || !SaveService.IsKnownCheckpoint(checkpointId) ||
            (!string.IsNullOrEmpty(requiredBossId) && worldState == null))
        {
            Debug.LogError($"{name}: CheckpointAltar thiếu SaveService, Spawn Point, World State hoặc ID mốc sai.", this);
            enabled = false;
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        return isActiveAndEnabled && saveService != null && saveService.isActiveAndEnabled &&
               (string.IsNullOrEmpty(requiredBossId) || worldState.Has(StateSet.Bosses, requiredBossId));
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;

        if (IsCampfire && saveService.HasUsedCampfire(checkpointId))
        {
            AppRoot.Instance?.UI?.ShowToast("Bạn đã sử dụng lửa trại này");
            return;
        }

        if (!(IsCampfire ? saveService.SaveAtCampfire(checkpointId) : saveService.SaveAt(checkpointId))) return;
        SoundscapeRuntime.Play(SoundCue.Checkpoint);
        if (IsCampfire) JourneyGuidance.ShowCampfire(interactor);
    }

    // Dành cho các bảng chế tạo thử nghiệm ngoài tuyến chơi chính.
    public bool SaveAfterCraft() => saveService.SaveAt(checkpointId);
}
