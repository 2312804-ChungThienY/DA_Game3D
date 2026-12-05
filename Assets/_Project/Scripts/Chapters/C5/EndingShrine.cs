using UnityEngine;

// Replay only: boss victory alone must not bypass an unfinished first escape.
public sealed class EndingShrine : MonoBehaviour, IInteractable, IInteractRange
{
    [SerializeField] private EndingController ending;
    [SerializeField] private PlayerMotor player;
    public string Prompt => "Gõ trống kết thúc";
    public float MaxInteractDistance => 2.5f;
    private void Awake()
    { if (!ending || !player) { Debug.LogError($"{name}: thiếu đàn xem lại kết thúc.", this); enabled = false; } }
    public bool CanInteract(GameObject interactor) => enabled && ending.CanReplay && interactor && interactor.GetComponentInParent<PlayerMotor>() == player && Vector3.Distance(player.transform.position, transform.position) <= MaxInteractDistance;
    public void Interact(GameObject interactor) { if (CanInteract(interactor)) ending.Replay(); }
}
