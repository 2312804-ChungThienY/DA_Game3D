using System.Collections;
using UnityEngine;

// C5-only transform motor shared by the two implemented phases, never An's motor.
public abstract class HacSuongCombatPhase : HacSuongPhaseMechanic
{
    [SerializeField] protected BossHacSuongVuong boss;
    [SerializeField] protected PlayerMotor target;
    [SerializeField] protected Transform arenaCenter;
    [SerializeField] protected HacSuongAttackZone attacks;
    protected abstract int PhaseNumber { get; }
    public bool Running { get; private set; }
    public bool CanTick => Running && boss && boss.Phase == PhaseNumber && boss.CanRunMechanic && target;
    public override bool IsReady => isActiveAndEnabled && boss && target && arenaCenter && attacks;
    protected virtual void Awake()
    { if (!IsReady) { Debug.LogError($"{name}: thiếu tham chiếu cơ chế P5.", this); enabled = false; } }
    public override void EnterPhase(BossHacSuongVuong owner)
    { LeavePhase(); if (!IsReady || owner != boss) return; Running = true; StartCoroutine(Run()); }
    public override void LeavePhase()
    { Running = false; StopAllCoroutines(); if (attacks) attacks.Cancel(); Cleanup(); }
    public override void ResetPhase() => LeavePhase();
    protected virtual void OnDisable() => LeavePhase();
    protected abstract IEnumerator Run();
    protected virtual void Cleanup() { }
    protected IEnumerator WaitActive(float seconds)
    { float t = 0; while (t < seconds) { if (CanTick) t += Time.deltaTime; yield return null; } }
    protected Vector3 ClampArena(Vector3 point)
    {
        Vector3 d = point - arenaCenter.position; d.y = 0;
        if (d.magnitude > 10.9f) { d = d.normalized * 10.9f; point.x = arenaCenter.position.x + d.x; point.z = arenaCenter.position.z + d.z; }
        return point;
    }
    protected Vector3 GroundPoint(Vector3 point)
    {
        point = ClampArena(point);
        if (Physics.Raycast(point + Vector3.up * .4f, Vector3.down, out RaycastHit hit, 25, 1 << 3, QueryTriggerInteraction.Ignore)) point.y = hit.point.y;
        else point.y = arenaCenter.position.y;
        return point;
    }
    protected void Face(Vector3 point)
    { Vector3 d = point - boss.transform.position; d.y = 0; if (d.sqrMagnitude > .001f) boss.transform.rotation = Quaternion.LookRotation(d); }
    protected void WalkTowards(Vector3 point, float speed)
    {
        Vector3 from = boss.transform.position, to = ClampArena(point); to.y = arenaCenter.position.y;
        Vector3 step = Vector3.MoveTowards(from, to, speed * Time.deltaTime) - from; step.y = 0;
        if (step.sqrMagnitude < .00001f) return;
        if (Physics.CapsuleCast(from + Vector3.up * 1.05f, from + Vector3.up * 4.05f, .95f,
            step.normalized, out RaycastHit hit, step.magnitude + .04f, 1 << 3, QueryTriggerInteraction.Ignore))
            step = step.normalized * Mathf.Max(0, hit.distance - .04f);
        boss.transform.position = from + step; Face(point);
    }
    protected IEnumerator FlyTo(Vector3 destination, float seconds)
    {
        Vector3 from = boss.transform.position; float t = 0;
        while (t < seconds)
        {
            if (CanTick) { t += Time.deltaTime; boss.transform.position = Vector3.Lerp(from, destination, Mathf.Clamp01(t / seconds)); }
            yield return null;
        }
        boss.transform.position = destination;
    }
}
