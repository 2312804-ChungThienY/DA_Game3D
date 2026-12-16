using UnityEngine;

// Cần gạt cửa van: gạt một lần, trạng thái lưu trong Puzzles.
public class SluiceLever : MonoBehaviour, IInteractable
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string leverId = WorldIds.LeverA;
    [SerializeField] private Transform handle;
    [SerializeField] private Vector3 turn = new Vector3(0f, 0f, -70f);
    [SerializeField, Min(0.05f)] private float turnTime = 0.5f;

    private Quaternion offPose;
    private float progress;
    private uint restoreVersion;

    public bool IsOn => worldState.Has(StateSet.Puzzles, leverId);
    public string Prompt => "Gạt cần cửa van";

    private void Awake()
    {
        if (worldState == null || handle == null || !WorldIds.IsKnown(StateSet.Puzzles, leverId))
        {
            Debug.LogError($"{name}: SluiceLever thiếu tham chiếu hoặc ID sai.", this);
            enabled = false;
            return;
        }
        offPose = handle.localRotation;
    }

    private void Start() => Snap();

    private void Snap()
    {
        restoreVersion = worldState.RestoreVersion;
        progress = IsOn ? 1f : 0f;
        Pose();
    }

    private void Update()
    {
        if (worldState.RestoreVersion != restoreVersion) { Snap(); return; }
        float goal = IsOn ? 1f : 0f;
        if (progress == goal) return;
        progress = Mathf.MoveTowards(progress, goal, Time.deltaTime / turnTime);
        Pose();
    }

    private void Pose() => handle.localRotation = offPose * Quaternion.Euler(turn * Mathf.SmoothStep(0f, 1f, progress));

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && !IsOn;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor) || !worldState.TryAdd(StateSet.Puzzles, leverId)) return;
        SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 0.9f, 1.2f);
    }
}
