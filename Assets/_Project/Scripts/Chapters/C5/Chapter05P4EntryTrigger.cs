using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class Chapter05P4EntryTrigger : MonoBehaviour
{
    [SerializeField] private Chapter05AltarState altarState;
    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerVitals>();
        if (player && !player.IsDead && altarState) altarState.EnterP4();
    }
}
