using System.Collections.Generic;
using UnityEngine;

// Scene-local adapter; SaveService remains the only reader/writer of JSON.
public sealed class Chapter05P5Progress : MonoBehaviour
{
    public const string PhaseKey = "c5_boss_phase", BossId = "c5_boss_hac_suong";
    public const string BossCheckpoint = "c5_cp_boss", EscapeCheckpoint = "c5_cp_escape";
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private SaveService saveService;
    [SerializeField] private Chapter05AltarState p4Services;
    [SerializeField] private BossHacSuongVuong boss;
    public bool IsCommitting { get; private set; }
    public bool LastCommitFailed { get; private set; }
    public bool IsReady => enabled && saveService && saveService.IsReady;
    public int SavedPhase => worldState ? worldState.GetInt(PhaseKey, 0) : 0;
    public bool IsDefeated => worldState && worldState.Has(StateSet.Bosses, BossId);
    public bool CanEnter => worldState && worldState.Has(StateSet.Puzzles, "c5_pz_trong_bon_vanh");
#if UNITY_EDITOR
    public string EditorSaveSlot { get; private set; } = "C5_P4_Editor.json";
    public bool ConfigureEditorSaveSlot(string fileName)
    {
        if (!p4Services || !p4Services.ConfigureEditorSaveSlot(fileName)) return false;
        EditorSaveSlot = fileName;
        return true;
    }
#endif
    private void Awake()
    {
        if (!worldState || !saveService || !p4Services || !boss || !WorldIds.IsKnownIntKey(PhaseKey) ||
            !WorldIds.IsKnown(StateSet.Bosses, BossId) || !WorldIds.IsKnownCheckpoint(BossCheckpoint) || !WorldIds.IsKnownCheckpoint(EscapeCheckpoint))
        { Debug.LogError($"{name}: thiếu tham chiếu hoặc catalog P5.", this); enabled = false; }
    }
    public void EnsureServices() { if (enabled && p4Services) p4Services.EnterP4(); }
    public bool PrepareCheckpoint()
    {
        if (!IsReady || !CanEnter || IsDefeated || IsCommitting) return false;
        if (SavedPhase == 0) return CommitPhase(1);
        LastCommitFailed = !saveService.SaveAt(BossCheckpoint);
        return !LastCommitFailed;
    }
    public bool SaveNextPhase(int nextPhase)
    {
        if (!IsReady || !CanEnter || IsDefeated || IsCommitting || SavedPhase < 1 || SavedPhase >= 4 || nextPhase != SavedPhase + 1 ||
            !boss.Health || !boss.Health.IsDead || boss.Phase != SavedPhase || boss.Flow.State != HacSuongPhaseFlow.PhaseState.AwaitingPhaseSave) return false;
        return CommitPhase(nextPhase);
    }
    private bool CommitPhase(int phase)
    {
        var before = worldState.Export(); IsCommitting = true;
        try
        {
            if (!worldState.TrySetInt(PhaseKey, phase, out bool changed)) return false;
            if (!saveService.SaveAt(BossCheckpoint))
            { worldState.Restore(before); LastCommitFailed = true; return false; }
            LastCommitFailed = false;
            if (changed) worldState.PublishChange();
            return true;
        }
        finally { IsCommitting = false; }
    }
    public bool SaveVictory()
    {
        if (!IsReady || !CanEnter || SavedPhase != 4 || IsDefeated || IsCommitting || !boss.Health || !boss.Health.IsDead ||
            boss.Phase != 4 || boss.Flow.State != HacSuongPhaseFlow.PhaseState.AwaitingVictorySave) return false;
        var before = worldState.Export(); IsCommitting = true;
        try
        {
            var entries = new List<StateRequirement> { new StateRequirement { set = StateSet.Bosses, id = BossId } };
            if (!worldState.TryAddBatch(entries, out bool changed)) return false;
            if (!saveService.SaveAt(EscapeCheckpoint))
            { worldState.Restore(before); LastCommitFailed = true; return false; }
            LastCommitFailed = false;
            if (changed) worldState.PublishChange();
            return true;
        }
        finally { IsCommitting = false; }
    }
    public bool LoadSavedCheckpoint()
    {
        if (!IsReady || IsCommitting) return false;
        uint version = worldState.RestoreVersion;
        saveService.LoadGame();
        return worldState.RestoreVersion != version;
    }
}
