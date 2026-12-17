using System.Collections.Generic;
using UnityEngine;

// Hidden P4 surface. Before discovery it exposes only a lantern target, never an E prompt.
[DefaultExecutionOrder(200)]
public sealed class MemoryStele : MonoBehaviour, ILanternTarget
{
    [SerializeField] private Chapter05AltarState altarState;
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private Transform player;
    [SerializeField] private Transform memoryPoint;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private float standRadius = .8f;
    [SerializeField] private float requiredFocusTime = 3f;
    [SerializeField] private float graceTime = .25f;
    [SerializeField] private GameObject revealContent;
    [SerializeField] private QuizSequence quiz;
    [SerializeField] private GameObject quizInteraction;
    [SerializeField] private SaveService saveService;
    [SerializeField] private StoryCardPanel storyPanel;
    [SerializeField] private StoryCard ringCard;
    private float progress;
    private float lastFocusTime = float.NegativeInfinity;
    private uint restoreVersion;
    private bool revealed, committing;

    public Transform AimPoint => aimPoint;
    public float FocusProgress => progress;
    public bool IsRevealed => revealed;
    public bool CanReceiveFocus
    {
        get
        {
            if (!isActiveAndEnabled || !altarState || !altarState.RingsSolved || !worldState ||
                worldState.Has(StateSet.Flags, "hidden_memory_ring") || !player || !memoryPoint) return false;
            Vector3 d = player.position - memoryPoint.position; d.y = 0;
            return d.sqrMagnitude <= standRadius * standRadius;
        }
    }
    private void OnEnable()
    {
        // A Restore may have happened while disabled. Project it before exposing interaction.
        if (worldState) { worldState.Changed += Apply; Apply(); }
    }
    private void OnDisable()
    {
        if (worldState) worldState.Changed -= Apply;
        ResetFocus();
    }
    private void Start() => Apply();
    // Evaluate gaps after LanternFocusScanner (LateUpdate, order 100). A slow
    // rendered frame is not a lost focus frame when the scanner delivered focus.
    private void LateUpdate()
    {
        if (Time.timeScale <= 0f) return;
        if (!CanReceiveFocus || Time.time - lastFocusTime > graceTime) ResetFocus();
    }
    public void ReceiveFocus(float deltaTime)
    {
        if (!CanReceiveFocus || Time.timeScale <= 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime <= 0f) return;
        if (Time.time - lastFocusTime > graceTime + Time.deltaTime) progress = 0;
        lastFocusTime = Time.time; progress = Mathf.Min(requiredFocusTime, progress + deltaTime);
        if (progress >= requiredFocusTime && !revealed) { revealed = true; RefreshReveal(); }
    }
    private void ResetFocus() { progress = 0; lastFocusTime = float.NegativeInfinity; }
    private void Apply()
    {
        if (!worldState || !altarState) return;
        if (worldState.RestoreVersion != restoreVersion)
        {
            restoreVersion = worldState.RestoreVersion; ResetFocus();
            revealed = altarState.HasMemoryRing || (altarState.RingsSolved && worldState.Has(StateSet.Puzzles, "c5_qz_coi_nguon"));
        }
        if (!altarState.RingsSolved) { revealed = false; ResetFocus(); }
        RefreshReveal();
    }
    private void RefreshReveal()
    {
        bool visible = revealed && altarState && altarState.RingsSolved;
        if (revealContent) revealContent.SetActive(visible);
        if (quizInteraction) quizInteraction.SetActive(visible && !altarState.HasMemoryRing);
        if (quiz) quiz.gameObject.SetActive(visible && !altarState.HasMemoryRing);
    }
    public bool CanRead => isActiveAndEnabled && revealed && altarState && altarState.RingsSolved &&
        !altarState.HasMemoryRing && !committing && saveService && saveService.IsReady &&
        Time.timeScale > 0 && AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing &&
        player && player.TryGetComponent<PlayerVitals>(out var vitals) && !vitals.IsDead;
    public void Read(GameObject interactor)
    {
        if (!CanRead) return;
        if (quiz.IsDone) ClaimMemoryRing();
        else quiz.Interact(interactor);
    }
    public void ClaimMemoryRing()
    {
        if (committing || !CanRead || !quiz.IsDone || !WorldIds.IsKnown(StateSet.Flags, "hidden_memory_ring")) return;
        committing = true;
        try
        {
            var before = worldState.Export();
            var reward = new List<StateRequirement> { new StateRequirement { set = StateSet.Flags, id = "hidden_memory_ring" } };
            if (!worldState.TryAddBatch(reward, out bool changed)) return;
            if (!saveService.SaveAt("c5_cp_altar"))
            {
                worldState.Restore(before);
                AppRoot.Instance?.UI?.ShowToast("Chưa lưu được Vành Ký Ức. Đọc lại bia để thử lưu; không cần trả lời lại trong phiên này.", 5);
                return;
            }
            if (changed) worldState.PublishChange();
            if (storyPanel && ringCard) storyPanel.Show(ringCard);
        }
        finally { committing = false; }
    }
}
