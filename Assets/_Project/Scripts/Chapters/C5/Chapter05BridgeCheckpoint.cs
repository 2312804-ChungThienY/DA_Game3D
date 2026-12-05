using UnityEngine;

// A checkpoint at P2's exit, not evidence that the missing bridge puzzle is solved.
[RequireComponent(typeof(BoxCollider))]
public sealed class Chapter05BridgeCheckpoint : MonoBehaviour, ICheckpoint
{
    public const string Id = "c5_cp_bridge";
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Chapter05P5Progress progress;
    [SerializeField] private SaveService saveService;
    private bool saved;
    public string CheckpointId => Id;
    public Transform SpawnPoint => spawnPoint;
    private void Awake()
    {
        if (!spawnPoint || !progress || !saveService || !WorldIds.IsKnownCheckpoint(Id) || !GetComponent<BoxCollider>().isTrigger)
        { Debug.LogError($"{name}: checkpoint bridge thiếu đăng ký/tham chiếu.", this); enabled = false; }
    }
    private void OnTriggerEnter(Collider other) => TrySave(other);
    private void OnTriggerStay(Collider other) => TrySave(other);
    private void TrySave(Collider other)
    {
        if (saved || !enabled || !AppRoot.Instance || AppRoot.Instance.Session.State != GameSession.SessionState.Playing) return;
        var player = other.GetComponentInParent<PlayerMotor>();
        var vitals = other.GetComponentInParent<PlayerVitals>();
        if (!player || !vitals || vitals.IsDead || !player.IsGrounded) return;
        progress.EnsureServices();
        if (!saveService.IsReady) return;
        if (SaveService.TryReadSaved(out SaveData snapshot) && snapshot.sceneName == "06_TrucLinhMach" && snapshot.checkpointId == Id)
        { saved = true; return; }
        saved = saveService.SaveAt(Id);
    }
}
