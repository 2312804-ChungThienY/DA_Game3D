using UnityEngine;

// Cánh cửa van kéo lên khi đã có một trạng thái (câu đố xong, cửa đã mở, trùm đã hạ). Tải bản lưu thì đặt thẳng vị trí.
public class StateGate : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private StateSet set = StateSet.Puzzles;
    [SerializeField] private string id;
    [SerializeField] private Transform panel;
    [SerializeField] private float rise = 4f;
    [SerializeField, Min(0.1f)] private float duration = 2.5f;

    private Vector3 closedPosition;
    private float progress;
    private uint restoreVersion;

    public bool IsFullyOpen => progress >= 1f;

    private void Awake()
    {
        if (worldState == null || panel == null || !WorldIds.IsKnown(set, id))
        {
            Debug.LogError($"{name}: StateGate thiếu tham chiếu hoặc ID sai ({id}).", this);
            enabled = false;
            return;
        }
        closedPosition = panel.position;
    }

    private void Start() => Snap();

    private void Snap()
    {
        restoreVersion = worldState.RestoreVersion;
        progress = worldState.Has(set, id) ? 1f : 0f;
        Pose();
    }

    private void Update()
    {
        if (worldState.RestoreVersion != restoreVersion) { Snap(); return; }
        float goal = worldState.Has(set, id) ? 1f : 0f;
        if (progress == goal) return;
        if (progress <= 0f) SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 1f, 0.7f);
        progress = Mathf.MoveTowards(progress, goal, Time.deltaTime / duration);
        Pose();
    }

    private void Pose() => panel.position = closedPosition + Vector3.up * (rise * Mathf.SmoothStep(0f, 1f, progress));
}
