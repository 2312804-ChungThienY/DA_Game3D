using UnityEngine;

[DefaultExecutionOrder(50)]
[RequireComponent(typeof(SphereCollider))]
public sealed class HacSuongLightDome : MonoBehaviour
{
    [SerializeField] private LanternController lantern;
    [SerializeField] private PlayerVitals player;
    [SerializeField] private float energyPerSecond = 30;
    private SphereCollider volume;
    public int BlockedProjectiles { get; private set; }
    public Vector3 Center => volume ? transform.TransformPoint(volume.center) : transform.position;
    public float Radius => volume ? volume.radius * Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y), Mathf.Abs(transform.lossyScale.z)) : 0;
    public bool IsProtecting => isActiveAndEnabled && volume && volume.enabled;
    private void Awake()
    {
        volume = GetComponent<SphereCollider>();
        if (!lantern || !player || !volume.isTrigger) { Debug.LogError($"{name}: thiếu vòm/đèn/An.", this); enabled = false; }
    }
    public bool Contains(Vector3 point) => IsProtecting && (point - Center).sqrMagnitude <= Radius * Radius;
    public bool BlocksSegment(Vector3 from, Vector3 to, float projectileRadius)
    {
        if (!IsProtecting) return false;
        Vector3 step = to - from; float t = step.sqrMagnitude > .000001f ? Mathf.Clamp01(Vector3.Dot(Center - from, step) / step.sqrMagnitude) : 0;
        return (from + step * t - Center).sqrMagnitude <= (Radius + projectileRadius) * (Radius + projectileRadius);
    }
    internal void RegisterBlock() => BlockedProjectiles++;
    private void Update()
    {
        if (!IsProtecting || Time.timeScale <= 0 || !player || player.IsDead || !AppRoot.Instance || AppRoot.Instance.Session.State != GameSession.SessionState.Playing) return;
        if (Contains(player.transform.position + Vector3.up * .9f)) lantern.AddEnergy(energyPerSecond * Time.deltaTime);
    }
}
