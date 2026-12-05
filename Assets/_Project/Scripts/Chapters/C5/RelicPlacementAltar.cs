using UnityEngine;

// C5 only: checks restored relic state; never grants another chapter's completion.
public sealed class RelicPlacementAltar : MonoBehaviour, IInteractable
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private Chapter05AltarState altarState;
    public static readonly string[] RequiredRelics =
        { "c1_relic_restored", "c2_relic_restored", "c3_relic_restored", "c4_relic_restored" };
    public bool HasAllRelics
    {
        get
        {
            if (!worldState) return false;
            foreach (string id in RequiredRelics) if (!worldState.Has(StateSet.Puzzles, id)) return false;
            return true;
        }
    }
    public string Prompt => HasAllRelics ? "Đặt bốn cổ vật lên Đàn Đồng Tế" : "Kiểm tra bốn cổ vật";
    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && worldState && altarState &&
        !worldState.Has(StateSet.Puzzles, "c5_relics_placed") && AppRoot.Instance &&
        AppRoot.Instance.Session.State == GameSession.SessionState.Playing;
    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!HasAllRelics)
        {
            AppRoot.Instance.UI?.ShowToast("Cần đủ bốn cổ vật đã phục dựng của Kim Quy, Chim Lạc, Sơn Tinh và Thủy Tinh.");
            return;
        }
        if (!WorldIds.IsKnown(StateSet.Puzzles, "c5_relics_placed")) return;
        worldState.TryAdd(StateSet.Puzzles, "c5_relics_placed");
    }
}
