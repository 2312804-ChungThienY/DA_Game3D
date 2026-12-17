using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed class EndingController : MonoBehaviour
{
    public const string Ending1Flag = "ending_1_seen", Ending2Flag = "ending_2_seen";
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private Chapter05P5Progress progress;
    [SerializeField] private SaveService save;
    [SerializeField] private EscapeSequence escape;
    [SerializeField] private StoryCardPanel panel;
    [SerializeField] private StoryCard[] ending1, ending2;
    [SerializeField] private LoreDefinition[] allLore;
    [SerializeField] private GameObject shrineRoot;
    private uint restoreVersion;
    private int generation;
    private bool running, ownsPanel, creditsShown;
    public bool IsCommitting { get; private set; }
    public bool SavePending { get; private set; }
    public bool IsRunning => running;
    public int SelectedEnding { get; private set; }
    public int CardsClosed { get; private set; }
    public bool HasSeenEnding => worldState && (worldState.Has(StateSet.Flags, Ending1Flag) || worldState.Has(StateSet.Flags, Ending2Flag));
    public bool CanReplay => isActiveAndEnabled && !running && escape.BossDefeated && HasSeenEnding && CanAct && !panel.IsOpen;
    private bool CanAct => AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing && Time.timeScale > 0;
    private void Awake()
    {
        if (!worldState || !progress || !save || !escape || !panel || !shrineRoot || allLore == null ||
            ending1 == null || ending1.Length != 4 || ending2 == null || ending2.Length != 6 || ending1.Any(c => !c) || ending2.Any(c => !c))
        { Debug.LogError($"{name}: thiếu dữ liệu hai kết C5.", this); enabled = false; }
    }
    private void OnEnable() { if (worldState) { worldState.Changed += ApplyWorld; ApplyWorld(); } }
    private void OnDisable()
    { if (worldState) worldState.Changed -= ApplyWorld; CancelPresentation(); }
    private void Start() => ApplyWorld();
    public bool Play()
    {
        if (!escape.ExitValidated || !escape.BossDefeated) return false;
        return Begin();
    }
    public bool Replay()
    { return CanReplay && Begin(); }
    private bool Begin()
    {
        if (!isActiveAndEnabled || running || !CanAct || panel.IsOpen || !progress.IsReady || !WorldIds.IsKnown(StateSet.Flags, Ending1Flag) || !WorldIds.IsKnown(StateSet.Flags, Ending2Flag)) return false;
        SelectedEnding = worldState.Has(StateSet.Flags, "hidden_memory_ring") ? 2 : 1;
        CardsClosed = 0; creditsShown = SavePending = false; running = true; generation++;
        ShowNext(generation); return panel.IsOpen;
    }
    private void ShowNext(int token)
    {
        if (!running || token != generation) return;
        var cards = SelectedEnding == 2 ? ending2 : ending1;
        if (CardsClosed < cards.Length)
        {
            ownsPanel = true;
            panel.Show(cards[CardsClosed], () => { if (!running || token != generation) return; ownsPanel = false; CardsClosed++; ShowNext(token); });
        }
        else if (SelectedEnding == 2 && !creditsShown)
        {
            creditsShown = true; ownsPanel = true;
            panel.Show("Nhật ký của An — Tri thức đã thu thập", BuildKnowledgeCredits(), () => { if (!running || token != generation) return; ownsPanel = false; TryCommit(); });
        }
        else TryCommit();
    }
    public string BuildKnowledgeCredits()
    {
        var text = new StringBuilder("Những điều An đã ghi nhớ trên hành trình:\n\n");
        var found = new HashSet<string>();
        foreach (var lore in allLore)
            if (lore && worldState.Has(StateSet.Lore, lore.loreId) && found.Add(lore.loreId)) text.Append("• ").Append(lore.title).Append('\n');
        if (found.Count == 0) text.Append("Nhật ký chưa ghi lại bia tri thức nào.\n");
        text.Append("\nĐiểm Tri Thức: ").Append(worldState.Count(StateSet.QuizFirstTry)); return text.ToString();
    }
    public bool TryCommit()
    {
        if (!running || IsCommitting || !CanAct || panel.IsOpen || !escape.BossDefeated ||
            CardsClosed != (SelectedEnding == 2 ? 6 : 4) || (SelectedEnding == 2 && (!creditsShown || !worldState.Has(StateSet.Flags, "hidden_memory_ring")))) return false;
        var before = worldState.Export(); IsCommitting = true; bool success = false;
        try
        {
            var additions = new List<StateRequirement> { new StateRequirement { set = StateSet.Flags, id = SelectedEnding == 2 ? Ending2Flag : Ending1Flag } };
            if (worldState.TryAddBatch(additions, out bool changed) && save.SaveAt("c5_cp_altar"))
            { success = true; if (changed) worldState.PublishChange(); }
            else worldState.Restore(before);
        }
        finally { IsCommitting = false; }
        SavePending = !success;
        if (success) { running = false; AppRoot.Instance.Session.ReturnToMainMenu(); }
        else
        {
            int token = generation; ownsPanel = true;
            panel.Show("Chưa lưu được kết thúc", "Tiến trình trước đó vẫn được giữ. Tiếp tục để thử lưu lại kết thúc trước khi về menu.", () => { if (token != generation || !running) return; ownsPanel = false; TryCommit(); });
        }
        return success;
    }
    private void ApplyWorld()
    {
        if (restoreVersion != worldState.RestoreVersion)
        {
            restoreVersion = worldState.RestoreVersion;
            if (!IsCommitting)
            {
                CancelPresentation();
            }
        }
        if (shrineRoot && escape) shrineRoot.SetActive(escape.BossDefeated);
    }
    private void CancelPresentation()
    {
        // Invalidate callbacks before closing: CloseFromBack invokes onClosed synchronously.
        generation++; running = SavePending = false; CardsClosed = SelectedEnding = 0;
        bool closeOwnedPanel = ownsPanel && panel && panel.IsOpen;
        ownsPanel = false;
        if (closeOwnedPanel) panel.CloseFromBack();
    }
}
