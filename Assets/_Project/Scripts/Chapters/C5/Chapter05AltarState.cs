using UnityEngine;

// All P4 presentation derives from world state; callbacks do not grant progression.
public sealed class Chapter05AltarState : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private RelicPlacementAltar altar;
    [SerializeField] private GameObject grandQuizRoot;
    [SerializeField] private GameObject ringControllerRoot;
    [SerializeField] private GameObject[] ringInputs;
    [SerializeField] private GameObject[] placedSymbols;
    [SerializeField] private GameObject[] beams;
    [SerializeField] private GameObject bossGate;
    [SerializeField] private GameObject memoryRingVisual;
    [SerializeField] private GameObject services;

    public bool RelicsPlaced => altar && altar.HasAllRelics && worldState && worldState.Has(StateSet.Puzzles, "c5_relics_placed");
    public bool GrandQuizDone => RelicsPlaced && worldState.Has(StateSet.Puzzles, "c5_dai_van_dap");
    public bool RingsSolved => GrandQuizDone && worldState.Has(StateSet.Puzzles, "c5_pz_trong_bon_vanh");
    public bool HasMemoryRing => RingsSolved && worldState.Has(StateSet.Puzzles, "c5_qz_coi_nguon") && worldState.Has(StateSet.Flags, "hidden_memory_ring");
    public bool ServicesActive => services && services.activeInHierarchy;

#if UNITY_EDITOR
    public bool EditorFixtureConfigured { get; private set; }
    // Fixtures opt in before activation; normal play uses the shared C5 route.
    public bool ConfigureEditorSaveSlot(string fileName)
    {
        var save = services ? services.GetComponent<SaveService>() : null;
        if (ServicesActive || !save || !save.UseEditorTestSlot(fileName)) return false;
        EditorFixtureConfigured = true;
        return true;
    }
#endif

    private void OnEnable() { if (worldState) worldState.Changed += Apply; }
    private void OnDisable() { if (worldState) worldState.Changed -= Apply; }
    private void Start() => Apply();

    // The trigger only enables P4 UI/save services. It never changes world state or relics.
    public void EnterP4()
    {
        if (services && !services.activeSelf)
        {
#if UNITY_EDITOR
            var save = services.GetComponent<SaveService>();
            if (!save || (!EditorFixtureConfigured && !save.UseEditorC5Slot()))
            {
                Debug.LogError("C5 P4: không thiết lập được slot kiểm tra Editor riêng; chưa bật dịch vụ.", this);
                return;
            }
#endif
            services.SetActive(true);
        }
        Apply();
    }
    public void Apply()
    {
        if (!worldState || !altar) return;
        bool placed = RelicsPlaced, grand = GrandQuizDone, solved = RingsSolved;
        Set(placedSymbols, placed);
        if (grandQuizRoot) grandQuizRoot.SetActive(placed && ServicesActive);
        if (ringControllerRoot) ringControllerRoot.SetActive(grand && ServicesActive);
        Set(ringInputs, grand && ServicesActive);
        Set(beams, solved);
        if (bossGate) bossGate.SetActive(!solved);
        if (memoryRingVisual) memoryRingVisual.SetActive(HasMemoryRing);
    }
    private static void Set(GameObject[] objects, bool value)
    {
        if (objects == null) return;
        foreach (var go in objects) if (go && go.activeSelf != value) go.SetActive(value);
    }
}
