using UnityEngine;

public sealed class EscapeWindProof : EscapeChallengeProof
{
    [SerializeField] private EscapeSequence sequence;
    [SerializeField] private WindColumn column;
    [SerializeField] private BoxCollider volume;
    [SerializeField] private PlayerMotor player;
    private bool enteredAtBase, reachedTop;
    public override bool IsReady => isActiveAndEnabled && column && volume && player;
    public override bool IsSatisfied => IsReady && enteredAtBase && reachedTop;
    private void Awake()
    { if (!sequence || !column || !volume || !player) { Debug.LogError($"{name}: thiếu cột gió E4.", this); enabled = false; } }
    private void Update()
    {
        if (!IsReady || !sequence.CanAdvance || sequence.Flow.Completed != 3 || !column.IsActive) return;
        if (!volume.bounds.Contains(player.transform.position + Vector3.up * .2f) || !WindColumn.PlayerInActiveColumn) return;
        if (player.transform.position.y <= 7.6f) enteredAtBase = true;
        if (enteredAtBase && player.IsHovering && player.transform.position.y >= column.HoverTopY - .31f)
        { reachedTop = true; sequence.VerifyStage(4); }
    }
    public override void ResetAttempt() { enteredAtBase = reachedTop = false; }
}
