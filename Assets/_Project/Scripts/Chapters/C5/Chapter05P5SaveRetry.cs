using UnityEngine;

public sealed class Chapter05P5SaveRetry : MonoBehaviour, IInteractable
{
    [SerializeField] private Chapter05P5Arena arena;
    public string Prompt => "Thử lưu tiến trình Lõi Hắc Sương";
    public bool CanInteract(GameObject interactor) => enabled && arena && arena.SavePending && AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing;
    public void Interact(GameObject interactor) { if (CanInteract(interactor)) arena.RetrySave(); }
    private void Awake()
    { if (!arena) { Debug.LogError($"{name}: thiếu đấu trường P5.", this); enabled = false; } }
}
