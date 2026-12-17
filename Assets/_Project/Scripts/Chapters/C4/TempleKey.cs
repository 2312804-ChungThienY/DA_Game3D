using UnityEngine;

// Chìa Đền Ngập: E để nhặt, lưu trong Pickups. Đã nhặt thì giữ luôn, kể cả khi bị nước cuốn.
public class TempleKey : MonoBehaviour, IInteractable
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private GameObject visual;
    [SerializeField] private Collider hitArea;

    public string Prompt => "Nhặt chìa Đền Ngập";
    private bool Taken => worldState.Has(StateSet.Pickups, WorldIds.KeyDenNgap);

    private void Awake()
    {
        if (worldState != null && visual != null && hitArea != null) return;
        Debug.LogError($"{name}: TempleKey thiếu tham chiếu.", this);
        enabled = false;
    }

    private void OnEnable() { if (worldState != null) worldState.Changed += Apply; }
    private void OnDisable() { if (worldState != null) worldState.Changed -= Apply; }
    private void Start() => Apply();

    private void Apply()
    {
        visual.SetActive(!Taken);
        hitArea.enabled = !Taken;
    }

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && !Taken;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor) || !worldState.TryAdd(StateSet.Pickups, WorldIds.KeyDenNgap)) return;
        SoundscapeRuntime.Play(SoundCue.Pickup, transform.position);
        if (AppRoot.Instance != null && AppRoot.Instance.UI != null) AppRoot.Instance.UI.ShowToast("Nhận chìa Đền Ngập");
    }
}
