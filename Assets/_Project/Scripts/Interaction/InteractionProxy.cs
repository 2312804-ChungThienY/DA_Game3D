using UnityEngine;

// Cho phép bấm E ngay trên vật trưng bày đặt tách khỏi bệ của nó (Ấn Núi Lớn ở C3 P4).
// Chỉ chuyển tiếp: điều kiện, câu hỏi, trao thưởng và lưu vẫn do vật đích xử lý.
public sealed class InteractionProxy : MonoBehaviour, IInteractable
{
    [SerializeField] private MonoBehaviour target;
    [SerializeField] private string label;

    private IInteractable Target => target as IInteractable;

    public string Prompt => string.IsNullOrEmpty(label) ? Target.Prompt : label;

    private void Awake()
    {
        if (Target != null) return;
        Debug.LogError($"{name}: InteractionProxy thiếu vật đích.", this);
        enabled = false;
    }

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && target != null && Target.CanInteract(interactor);

    public void Interact(GameObject interactor)
    {
        if (CanInteract(interactor)) Target.Interact(interactor);
    }
}
