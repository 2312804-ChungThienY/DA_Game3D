using System.Collections;
using UnityEngine;

public sealed class HacSuongAirPhase : HacSuongCombatPhase
{
    public enum AirState { Waiting, Ascending, Hover, SlamTelegraph, Diving, SlamActive, Landed, FallingToStun, Stunned, Returning }
    [SerializeField] private WindColumn column;
    [SerializeField] private Collider columnVolume;
    [SerializeField] private Transform airPoint, stunLandingMarker;
    [SerializeField] private GameObject stunVisual;
    private float damageUntil;
    private bool stunRequested;
    private int serial;
    private HacSuongBodyCollisionGuard bodyCollision;
    private readonly string attackOwner = System.Guid.NewGuid().ToString("N");
    protected override int PhaseNumber => 2;
    public AirState State { get; private set; }
    public override bool IsReady => base.IsReady && column && columnVolume && airPoint && stunLandingMarker;
    public override bool CanReceiveDamage => CanTick && (State == AirState.Landed || State == AirState.Stunned) && Time.time < damageUntil;
    public bool CanBeFocused => CanTick && State == AirState.Hover && !stunRequested && column.IsActive && target.IsHovering &&
        WindColumn.PlayerInActiveColumn && columnVolume.bounds.Contains(target.transform.position + Vector3.up * .2f);
    public int SlamsLaunched { get; private set; }
    public int StunsTriggered { get; private set; }
    protected override void Awake()
    {
        base.Awake();
        if (!enabled || !boss || !target) return;
        var body = boss.GetComponent<CapsuleCollider>();
        var actor = target.GetComponent<CharacterController>();
        bodyCollision = boss.GetComponent<HacSuongBodyCollisionGuard>();
        if (!bodyCollision) bodyCollision = boss.gameObject.AddComponent<HacSuongBodyCollisionGuard>();
        if (!bodyCollision.Bind(body, actor))
        { Debug.LogError($"{name}: thiếu cặp collider thân boss/An C5.", this); enabled = false; }
    }
    public void RequestFocusStun() { if (CanBeFocused) { stunRequested = true; StunsTriggered++; } }
    protected override IEnumerator Run()
    {
        State = AirState.Ascending; yield return FlyTo(airPoint.position, 1);
        while (Running)
        {
            State = AirState.Hover; stunRequested = false; float hover = 0;
            while (hover < 4 && !stunRequested) { if (CanTick) { hover += Time.deltaTime; Face(target.transform.position); } yield return null; }
            if (stunRequested)
            {
                State = AirState.FallingToStun;
                Vector3 radial = target.transform.position - arenaCenter.position; radial.y = 0; if (radial.sqrMagnitude < .01f) radial = Vector3.forward;
                radial.Normalize(); Vector3 tangent = new Vector3(-radial.z, 0, radial.x);
                Vector3 landing = arenaCenter.position + radial * 5 + tangent * 2.5f; landing = GroundPoint(landing);
                stunLandingMarker.position = landing; stunLandingMarker.gameObject.SetActive(true);
                bodyCollision.BeginDescent();
                yield return FlyTo(landing, .5f); bodyCollision.EndDescent(); State = AirState.Stunned; damageUntil = Time.time + 4; boss.BeginPhaseStun(4, 60);
                if (stunVisual) { stunVisual.transform.position = boss.transform.position + Vector3.up * 5.25f; stunVisual.SetActive(true); }
                yield return WaitActive(4); boss.ClearPhaseStun(); stunLandingMarker.gameObject.SetActive(false); if (stunVisual) stunVisual.SetActive(false);
            }
            else
            {
                State = AirState.SlamTelegraph; Vector3 landing = GroundPoint(target.transform.position); attacks.ShowCircle(landing);
                yield return WaitActive(1.2f); State = AirState.Diving; bodyCollision.BeginDescent(); yield return FlyTo(landing, .4f); bodyCollision.EndDescent();
                attacks.FireSlam(landing, $"c5_slam_{attackOwner}_{++serial}"); SlamsLaunched++; State = AirState.SlamActive;
                yield return WaitActive(.25f); State = AirState.Landed; damageUntil = Time.time + 1.5f;
                yield return WaitActive(1.5f);
            }
            damageUntil = 0; State = AirState.Returning; yield return FlyTo(airPoint.position, 1);
        }
    }
    protected override void Cleanup()
    {
        if (bodyCollision) bodyCollision.EndDescent();
        damageUntil = 0; stunRequested = false; State = AirState.Waiting;
        if (boss) boss.ClearPhaseStun(); if (stunLandingMarker) stunLandingMarker.gameObject.SetActive(false); if (stunVisual) stunVisual.SetActive(false);
    }
}
