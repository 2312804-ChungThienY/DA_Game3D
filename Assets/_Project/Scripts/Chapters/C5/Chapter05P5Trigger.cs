using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class Chapter05P5Trigger : MonoBehaviour
{
    [SerializeField] private Chapter05P5Arena arena;
    [SerializeField] private bool startsArena;
    private bool prepared;
    private void Awake()
    {
        if (!arena || !GetComponent<Collider>().isTrigger)
        { Debug.LogError($"{name}: thiếu trigger P5.", this); enabled = false; }
    }
    private void OnTriggerEnter(Collider other)
    {
        Process(other);
    }
    private void OnTriggerStay(Collider other)
    {
        if (startsArena) Process(other);
    }
    private void Process(Collider other)
    {
        var player = other.GetComponentInParent<PlayerVitals>();
        if (!enabled || !player || player.IsDead) return;
        // The capsule enters this box before clearing the back gate. Wait until
        // its root reaches the volume center so closing cannot trap it outside.
        if (startsArena) { if (player.transform.position.z >= transform.position.z) arena.TryEnter(); }
        else if (!prepared) prepared = arena.PrepareCheckpoint();
    }
}
