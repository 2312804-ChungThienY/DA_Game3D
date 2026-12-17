using UnityEngine;

// Tường chặn vô hình của đấu trường: giữ An trong sân tới khi trùm bị đánh bại, rồi tự mở (kể cả sau khi tải lại).
[RequireComponent(typeof(Collider))]
public sealed class BossBarrier : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string bossId = WorldIds.GuardianBoss;

    private Collider wall;

    private void Awake()
    {
        wall = GetComponent<Collider>();
        if (worldState != null && WorldIds.IsKnown(StateSet.Bosses, bossId)) return;
        Debug.LogError($"{name}: BossBarrier thiếu WorldState hoặc ID trùm sai.", this);
        wall.enabled = false;   // thiếu tham chiếu thì không được nhốt An
        enabled = false;
    }

    private void OnEnable() { if (worldState != null) worldState.Changed += Apply; }
    private void OnDisable() { if (worldState != null) worldState.Changed -= Apply; }
    private void Start() => Apply();

    private void Apply() => wall.enabled = !worldState.Has(StateSet.Bosses, bossId);
}
