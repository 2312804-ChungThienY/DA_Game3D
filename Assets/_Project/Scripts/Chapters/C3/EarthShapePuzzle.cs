using UnityEngine;

// Câu đố dáng núi (spec C3 P3): 4 ô đúng mức theo phù điêu thì mở cổng và khóa ô. Không có trạng thái thua.
public class EarthShapePuzzle : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string puzzleId = WorldIds.PuzzleDangNui;
    [SerializeField] private EarthTile[] tiles;
    [SerializeField] private int[] targetLevels = { 2, 0, 1, 2 };
    [SerializeField] private DoubleLeafGate gate;

    private uint restoreVersion;

    public bool IsSolved => worldState != null && worldState.Has(StateSet.Puzzles, puzzleId);

    private void Awake()
    {
        bool ok = worldState != null && gate != null && tiles != null && targetLevels != null && tiles.Length > 0 &&
                  tiles.Length == targetLevels.Length && WorldIds.IsKnown(StateSet.Puzzles, puzzleId);
        if (ok) foreach (EarthTile tile in tiles) ok &= tile != null;
        if (ok) return;
        Debug.LogError($"{name}: EarthShapePuzzle thiếu ô đất, cổng hoặc ID sai.", this);
        enabled = false;
    }

    private void OnEnable()
    {
        worldState.Changed += Apply;
        foreach (EarthTile tile in tiles) tile.LevelChanged += OnTileChanged;
    }

    private void OnDisable()
    {
        if (worldState != null) worldState.Changed -= Apply;
        if (tiles == null) return;
        foreach (EarthTile tile in tiles) if (tile != null) tile.LevelChanged -= OnTileChanged;
    }

    private void Start()
    {
        restoreVersion = worldState.RestoreVersion;
        gate.SetOpen(IsSolved, true);
    }

    private void OnTileChanged(EarthTile _)
    {
        if (IsSolved) return;
        for (int i = 0; i < tiles.Length; i++)
            if (tiles[i].IsMoving || tiles[i].Level != targetLevels[i]) return;
        worldState.TryAdd(StateSet.Puzzles, puzzleId);
    }

    private void Apply()
    {
        bool restored = worldState.RestoreVersion != restoreVersion;
        restoreVersion = worldState.RestoreVersion;
        gate.SetOpen(IsSolved, restored);
    }
}
