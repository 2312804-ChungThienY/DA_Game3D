using System.Collections.Generic;
using UnityEngine;

// C5 attack windows; all damage still goes through PlayerVitals/IDamageable.
public sealed class HacSuongAttackZone : MonoBehaviour
{
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private GameObject boxTelegraph, circleTelegraph;
    private readonly HashSet<PlayerVitals> touched = new HashSet<PlayerVitals>();
    private Collider[] hits = new Collider[8];
    private Vector3 center, size;
    private Quaternion rotation;
    private float remaining, amount;
    private string attackId;
    private bool sphere;
    public int ContactCount { get; private set; }
    public int DamageCount { get; private set; }
    public bool IsActive => remaining > 0;
    private void Awake()
    { if (!boss || !boxTelegraph || !circleTelegraph) { Debug.LogError($"{name}: thiếu báo đòn P5.", this); enabled = false; } Cancel(); }
    public void ShowBox(Vector3 feet, Quaternion facing)
    {
        circleTelegraph.SetActive(false); boxTelegraph.transform.SetPositionAndRotation(feet + facing * Vector3.forward * 1.5f + Vector3.up * .04f, facing);
        boxTelegraph.transform.localScale = new Vector3(4, .05f, 3); boxTelegraph.SetActive(true);
    }
    public void ShowCircle(Vector3 feet)
    {
        boxTelegraph.SetActive(false); circleTelegraph.transform.position = feet + Vector3.up * .04f;
        circleTelegraph.transform.localScale = new Vector3(6, .025f, 6); circleTelegraph.SetActive(true);
    }
    public void HideWarning() { if (boxTelegraph) boxTelegraph.SetActive(false); if (circleTelegraph) circleTelegraph.SetActive(false); }
    public void FireBox(Vector3 feet, Quaternion facing, string id)
    { Begin(feet + facing * Vector3.forward * 1.5f + Vector3.up * 1.5f, facing, new Vector3(4, 3, 3), 20, id, false); }
    public void FireSlam(Vector3 feet, string id) => Begin(feet + Vector3.up * .8f, Quaternion.identity, Vector3.one * 3, 25, id, true);
    private void Begin(Vector3 p, Quaternion q, Vector3 dimensions, float damage, string id, bool isSphere)
    { if (!boss.CanRunMechanic) return; center = p; rotation = q; size = dimensions; amount = damage; attackId = id; sphere = isSphere; touched.Clear(); remaining = .25f; HideWarning(); }
    private void Update()
    {
        if (remaining <= 0) return;
        if (!boss || !boss.IsActive || boss.Flow.State != HacSuongPhaseFlow.PhaseState.Active) { Cancel(); return; }
        if (!boss.CanRunMechanic) return;
        int count;
        while ((count = sphere ? Physics.OverlapSphereNonAlloc(center, size.x, hits, 1 << 6, QueryTriggerInteraction.Ignore)
            : Physics.OverlapBoxNonAlloc(center, size * .5f, hits, rotation, 1 << 6, QueryTriggerInteraction.Ignore)) == hits.Length) System.Array.Resize(ref hits, hits.Length * 2);
        for (int i = 0; i < count; i++)
        {
            var player = hits[i].GetComponentInParent<PlayerVitals>(); if (!player || touched.Contains(player)) continue;
            if (Physics.Linecast(center, player.transform.position + Vector3.up * .9f, 1 << 3, QueryTriggerInteraction.Ignore)) continue;
            touched.Add(player); ContactCount++;
            if (player.TryTakeDamage(new DamageInfo(boss.gameObject, amount, DamageTeam.Enemy) { AttackId = attackId })) DamageCount++;
        }
        remaining -= Time.deltaTime;
    }
    public void Cancel() { remaining = 0; touched.Clear(); HideWarning(); }
    private void OnDisable() => Cancel();
}
