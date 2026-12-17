using UnityEngine;

// Đủ hai cần gạt thì ghi nhận giải xong; StateGate lo phần nâng cửa.
public class SluiceGatePuzzle : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string[] leverIds = { WorldIds.LeverA, WorldIds.LeverB };
    [SerializeField] private string puzzleId = WorldIds.PuzzleCuaVan;

    private void Awake()
    {
        bool ok = worldState != null && leverIds != null && leverIds.Length > 0 && WorldIds.IsKnown(StateSet.Puzzles, puzzleId);
        if (ok) foreach (string id in leverIds) ok &= WorldIds.IsKnown(StateSet.Puzzles, id);
        if (ok) return;
        Debug.LogError($"{name}: SluiceGatePuzzle thiếu tham chiếu hoặc ID sai.", this);
        enabled = false;
    }

    private void OnEnable() { if (worldState != null) worldState.Changed += Check; }
    private void OnDisable() { if (worldState != null) worldState.Changed -= Check; }
    private void Start() => Check();

    private void Check()
    {
        foreach (string id in leverIds) if (!worldState.Has(StateSet.Puzzles, id)) return;
        if (!worldState.Has(StateSet.Puzzles, puzzleId)) worldState.TryAdd(StateSet.Puzzles, puzzleId);
    }
}
