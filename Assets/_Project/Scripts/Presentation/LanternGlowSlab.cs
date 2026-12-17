using UnityEngine;

// Phiến mũi tên C4 "LanternReveal": đáy rãnh mờ khi ở xa, sáng dần khi An bật Đèn Sen trong bán kính 5 m.
// Chỉ đổi hình, không liên quan câu đố hay bản lưu.
public class LanternGlowSlab : MonoBehaviour
{
    private static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private Renderer[] glowRenderers = new Renderer[0];
    [SerializeField, Min(0)] private int glowSlot = 1;
    [SerializeField, Min(0.5f)] private float range = 5f;
    [SerializeField, ColorUsage(false, true)] private Color idle = Color.black;
    [SerializeField, ColorUsage(false, true)] private Color lit = Color.cyan;
    [SerializeField, Min(0.1f)] private float fadeSpeed = 2.5f;

    private LanternController lantern;
    private MaterialPropertyBlock block;
    private float level = -1f;

    public float Level => Mathf.Max(0f, level);

    private void Start()
    {
        lantern = FindAnyObjectByType<LanternController>();
        block = new MaterialPropertyBlock();
        Apply(0f);
    }

    private void Update()
    {
        bool near = lantern != null && lantern.IsLanternOn && (lantern.transform.position - transform.position).sqrMagnitude <= range * range;
        float next = Mathf.MoveTowards(level, near ? 1f : 0f, fadeSpeed * Time.deltaTime);
        if (!Mathf.Approximately(next, level)) Apply(next);
    }

    private void Apply(float value)
    {
        level = value;
        block.SetColor(Emission, Color.Lerp(idle, lit, value));
        foreach (Renderer r in glowRenderers) if (r) r.SetPropertyBlock(block, glowSlot);
    }
}
