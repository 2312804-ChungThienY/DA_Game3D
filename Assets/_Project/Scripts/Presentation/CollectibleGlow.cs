using UnityEngine;

// Linh quang quanh vật cần thu thập: đèn nhịp thở, quầng sáng và hạt lấp lánh để An dễ nhận ra.
// Chỉ là lớp hình; tự tắt khi vật đã được nhận (renderer của vật ẩn) và không đổi trạng thái lưu.
public sealed class CollectibleGlow : MonoBehaviour
{
    [Tooltip("Renderer của vật: ẩn hoặc tắt thì linh quang tắt theo.")]
    [SerializeField] private Renderer probe;
    [SerializeField] private Light glow;
    [SerializeField] private ParticleSystem sparkle;
    [SerializeField] private Transform halo;
    [SerializeField] private float lightDistance = 24f;

    private float baseIntensity;
    private Vector3 baseHalo;
    private Transform view;
    private bool shown = true;

    public bool IsShown => shown;

    private void Awake()
    {
        if (glow) baseIntensity = glow.intensity;
        if (halo) baseHalo = halo.localScale;
    }

    private void LateUpdate()
    {
        bool on = probe && probe.enabled && probe.gameObject.activeInHierarchy;
        if (on != shown)
        {
            shown = on;
            if (halo) halo.gameObject.SetActive(on);
            if (sparkle) { if (on) sparkle.Play(true); else sparkle.Stop(true, ParticleSystemStopBehavior.StopEmitting); }
        }
        if (!view) { Camera cam = Camera.main; if (!cam) return; view = cam.transform; }
        float pulse = 0.78f + 0.22f * Mathf.Sin(Time.time * 2.4f) + 0.08f * Mathf.Sin(Time.time * 6.1f);
        if (glow)
        {
            glow.enabled = on && (view.position - transform.position).sqrMagnitude < lightDistance * lightDistance;
            glow.intensity = baseIntensity * pulse;
        }
        if (halo && on)
        {
            halo.rotation = view.rotation;
            halo.localScale = baseHalo * (0.9f + 0.14f * pulse);
        }
    }
}
