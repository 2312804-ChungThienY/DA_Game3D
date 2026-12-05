using UnityEngine;

// Registered with existing SaveService; entry initialization is ordered by the C5 director.
public sealed class Chapter05P5Checkpoint : MonoBehaviour, ICheckpoint
{
    [SerializeField] private string checkpointId;
    [SerializeField] private Transform spawnPoint;
    public string CheckpointId => checkpointId;
    public Transform SpawnPoint => spawnPoint;
    private void Awake()
    {
        if (!spawnPoint || !WorldIds.IsKnownCheckpoint(checkpointId))
        { Debug.LogError($"{name}: thiếu checkpoint P5.", this); enabled = false; }
    }
}
