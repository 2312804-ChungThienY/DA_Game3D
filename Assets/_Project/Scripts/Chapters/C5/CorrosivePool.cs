using System;
using System.Collections.Generic;
using UnityEngine;

// Vũng tà khí ăn mòn của Hắc Sương Vương: 12 sát thương mỗi giây khi An đứng trong vũng. Mạch Ngọc Nước rửa trôi.
public class CorrosivePool : MonoBehaviour
{
    [SerializeField] private float radius = 2.3f;
    [SerializeField] private float damagePerSecond = 12f;
    [SerializeField] private float tick = 0.5f;
    [SerializeField] private float life = 12f;
    [SerializeField] private float growTime = 0.45f;
    [SerializeField] private Transform visual;

    private static readonly List<CorrosivePool> All = new List<CorrosivePool>();
    // Nhiều vũng chồng nhau vẫn chỉ ăn mòn một nhịp: 12 sát thương mỗi giây là trần.
    private static readonly Dictionary<PlayerVitals, float> HurtAt = new Dictionary<PlayerVitals, float>();
    private static int serial;
    private readonly Collider[] hits = new Collider[4];
    private GameObject owner;
    private Action onHit;
    private float born, nextTick, washedAt = -1f;
    private int id;

    public bool Washed => washedAt >= 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { All.Clear(); HurtAt.Clear(); }

    public static int CountNear(Vector3 at, float range)
    {
        int n = 0;
        foreach (CorrosivePool p in All) if (!p.Washed && (p.transform.position - at).sqrMagnitude < range * range) n++;
        return n;
    }

    public static int Wash(Vector3 at, float range)
    {
        int n = 0;
        foreach (CorrosivePool p in All) if (!p.Washed && (p.transform.position - at).sqrMagnitude < range * range) { p.washedAt = Time.time; n++; }
        return n;
    }

    public static bool Covers(Vector3 point, float margin)
    {
        foreach (CorrosivePool p in All)
        {
            Vector3 d = point - p.transform.position;
            if (!p.Washed && Mathf.Abs(d.y) < 1f && new Vector2(d.x, d.z).magnitude < p.radius + margin) return true;
        }
        return false;
    }

    public static void ClearAll() { foreach (CorrosivePool p in All) p.washedAt = Time.time; }

    public void Begin(GameObject source, Action hit)
    {
        owner = source;
        onHit = hit;
        born = Time.time;
        nextTick = born + growTime;
        id = ++serial;
        Size(0f);
    }

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    private void Update()
    {
        if (Washed)
        {
            float k = (Time.time - washedAt) / 0.7f;
            Size(1f - k);
            if (k >= 1f) Destroy(gameObject);
            return;
        }
        float age = Time.time - born;
        if (age > life) { washedAt = Time.time; return; }
        Size(Mathf.SmoothStep(0f, 1f, age / growTime));
        if (Time.time < nextTick || Time.timeScale <= 0f) return;
        nextTick = Time.time + tick;
        int count = Physics.OverlapCapsuleNonAlloc(transform.position, transform.position + Vector3.up * 0.4f, radius * 0.92f, hits, 1 << 6, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            PlayerVitals v = hits[i].GetComponentInParent<PlayerVitals>();
            if (v == null || v.transform.position.y - transform.position.y > 0.6f) continue;
            if (HurtAt.TryGetValue(v, out float last) && Time.time >= last && Time.time - last < tick * 0.9f) break;
            HurtAt[v] = Time.time;
            if (v.TryTakeDamage(new DamageInfo(owner, damagePerSecond * tick, DamageTeam.Enemy) { AttackId = $"hsv_pool_{id}" })) onHit?.Invoke();
            break;
        }
    }

    private void Size(float k) { if (visual != null) visual.localScale = Vector3.one * Mathf.Max(0.001f, radius * k); }
}
