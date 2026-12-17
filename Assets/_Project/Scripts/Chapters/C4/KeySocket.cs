using UnityEngine;

// Ổ chìa gian trên: đặt chìa thì giải xong Đền Ngập. StateGate mở cổng theo cùng ID.
public class KeySocket : MonoBehaviour, IInteractable
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private GameObject placedKey;

    private bool HasKey => worldState.Has(StateSet.Pickups, WorldIds.KeyDenNgap);
    private bool Solved => worldState.Has(StateSet.Puzzles, WorldIds.PuzzleDenNgap);
    public string Prompt => HasKey ? "Đặt chìa Đền Ngập" : "Ổ chìa trống – cần chìa Đền Ngập";

    private void Awake()
    {
        if (worldState != null && placedKey != null) return;
        Debug.LogError($"{name}: KeySocket thiếu tham chiếu.", this);
        enabled = false;
    }

    private void OnEnable() { if (worldState != null) worldState.Changed += Apply; }
    private void OnDisable() { if (worldState != null) worldState.Changed -= Apply; }
    private void Start() => Apply();

    private void Apply() => placedKey.SetActive(Solved);

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && !Solved;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!HasKey)
        {
            if (AppRoot.Instance != null && AppRoot.Instance.UI != null)
                AppRoot.Instance.UI.ShowToast("Chưa có chìa. Rút nước để xuống gian dưới phía tây.", 3f);
            return;
        }
        if (worldState.TryAdd(StateSet.Puzzles, WorldIds.PuzzleDenNgap)) SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 0.9f, 1.3f);
    }
}
