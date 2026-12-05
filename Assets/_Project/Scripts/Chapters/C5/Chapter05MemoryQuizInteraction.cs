using UnityEngine;

// Collider lives on this revealed child, so the hidden surface has no interaction hint.
public sealed class Chapter05MemoryQuizInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private MemoryStele stele;
    public string Prompt => "Đọc chữ vừa hiện trên bia";
    public bool CanInteract(GameObject interactor) => stele && stele.CanRead && AppRoot.Instance &&
        AppRoot.Instance.Session.State == GameSession.SessionState.Playing;
    public void Interact(GameObject interactor) { if (CanInteract(interactor)) stele.Read(interactor); }
}
