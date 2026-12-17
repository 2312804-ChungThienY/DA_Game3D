using UnityEngine;

// Hiện/ẩn vật trang trí theo một trạng thái đã lưu (ví dụ ánh sáng của vật đã nhặt). Chỉ là phần hình.
public class StateVisual : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private StateSet set;
    [SerializeField] private string id;
    [SerializeField] private GameObject[] hideWhenSet;
    [SerializeField] private GameObject[] showWhenSet;

    private void Awake()
    {
        if (worldState != null && WorldIds.IsKnown(set, id)) return;
        Debug.LogError($"{name}: StateVisual thiếu WorldState hoặc ID sai.", this);
        enabled = false;
    }

    private void OnEnable() { if (worldState != null) worldState.Changed += Apply; }
    private void OnDisable() { if (worldState != null) worldState.Changed -= Apply; }
    private void Start() => Apply();

    private void Apply()
    {
        bool has = worldState.Has(set, id);
        foreach (GameObject go in hideWhenSet) if (go != null) go.SetActive(!has);
        foreach (GameObject go in showWhenSet) if (go != null) go.SetActive(has);
    }
}
