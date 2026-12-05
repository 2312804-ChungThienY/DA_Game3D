using UnityEngine;

// Optional presentation for RequirementDoor. The saved door ID remains authoritative.
public sealed class DoubleLeafGate : MonoBehaviour
{
    [SerializeField] private Transform leftLeaf;
    [SerializeField] private Transform rightLeaf;
    [SerializeField] private Collider blocker;
    [SerializeField, Min(.1f)] private float duration = 2.8f;
    [SerializeField, Min(.1f)] private float travel = 2.2f;
    [SerializeField] private bool swingInward;
    [SerializeField, Range(20f, 120f)] private float inwardAngle = 95f;
    private Vector3 leftClosed, rightClosed;
    private Quaternion leftClosedRotation, rightClosedRotation;
    private bool initialized, targetOpen, requestedOpen, arenaLocked;
    private float progress;

    public bool IsFullyOpen => initialized && progress >= 1f;
    public bool IsArenaLocked => arenaLocked;

    public void SetOpen(bool open, bool immediate = false)
    {
        if (!leftLeaf || !rightLeaf || !blocker) return;
        bool hadPose = initialized;
        bool previousTarget = targetOpen;
        if (!initialized)
        {
            leftClosed = leftLeaf.localPosition;
            rightClosed = rightLeaf.localPosition;
            leftClosedRotation = leftLeaf.localRotation;
            rightClosedRotation = rightLeaf.localRotation;
            progress = open && !arenaLocked ? 1f : 0f; // Continue loads the saved pose without replaying.
            initialized = true;
        }
        requestedOpen = open;
        targetOpen = requestedOpen && !arenaLocked;
        if (hadPose && !immediate && previousTarget != targetOpen)
            DoorSoundCue.PlayMovement(transform.position, targetOpen);
        if (immediate) progress = targetOpen ? 1f : 0f;
        ApplyPose();
    }

    public void SetArenaLocked(bool locked, bool immediate = false)
    {
        arenaLocked = locked;
        SetOpen(requestedOpen, immediate);
    }

    private void Update()
    {
        if (!initialized) return;
        progress = Mathf.MoveTowards(progress, targetOpen ? 1f : 0f, Time.deltaTime / duration);
        ApplyPose();
    }

    private void ApplyPose()
    {
        float eased = Mathf.SmoothStep(0f, 1f, progress);
        if (swingInward)
        {
            leftLeaf.localPosition = leftClosed;
            rightLeaf.localPosition = rightClosed;
            leftLeaf.localRotation = leftClosedRotation * Quaternion.Euler(0, -inwardAngle * eased, 0);
            rightLeaf.localRotation = rightClosedRotation * Quaternion.Euler(0, inwardAngle * eased, 0);
        }
        else
        {
            leftLeaf.localPosition = leftClosed + Vector3.left * (travel * eased);
            rightLeaf.localPosition = rightClosed + Vector3.right * (travel * eased);
        }
        blocker.enabled = progress < 1f;
    }
}
