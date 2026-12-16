using UnityEngine;

// Lớp hình của Khối Đá Nâng: đọc EarthTile, không đổi vị trí, va chạm hay trạng thái của ô.
// Rune sáng lên khi khối chuyển động và đứng yên khi câu đố đã khóa; đỉnh Ấn Núi chỉ nhô lên từ mức 1 đến mức 2 khi mặt ô trống.
public sealed class EarthTileVisual : MonoBehaviour
{
    [SerializeField] private EarthTile tile;
    [SerializeField] private float baseY;
    [SerializeField] private Renderer[] runes;
    [SerializeField] private int runeMaterialIndex = 1;
    [SerializeField] private Transform peaks;
    [SerializeField] private float peaksHidden = 1.02f;
    [SerializeField] private ParticleSystem moveFx;

    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
    private static readonly Color Amber = new Color(0.9131f, 0.3419f, 0.0033f);   // #F59E0B tuyến tính
    private MaterialPropertyBlock rune, stone;
    private Renderer[] peakRenderers;
    private Transform player;
    private float power = -1f, peak = -1f, phase;
    private bool moving;

    private void Awake()
    {
        rune = new MaterialPropertyBlock();
        stone = new MaterialPropertyBlock();
        phase = Mathf.Repeat(transform.position.x * 0.37f + transform.position.z * 0.21f, 1f) * 6.28f;
        if (peaks) peakRenderers = peaks.GetComponentsInChildren<Renderer>(true);
    }

    private void Start()
    {
        PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
        if (motor) player = motor.transform;
        if (peaks) SetPeak(PeakTarget());
    }

    private void LateUpdate()
    {
        if (!tile) return;
        bool now = tile.IsMoving;
        if (now != moving)
        {
            moving = now;
            if (moveFx) { if (now) moveFx.Play(true); else moveFx.Stop(true, ParticleSystemStopBehavior.StopEmitting); }
        }
        if (moveFx && (now || moveFx.IsAlive(true)))   // chân khối nằm ở sàn, không chạy theo mặt ô
        {
            Vector3 p = transform.position;
            p.y = baseY + 0.02f;
            moveFx.transform.position = p;
        }

        float target = now ? 2.6f : tile.IsLocked ? 1.5f : 1.25f + 0.25f * Mathf.Sin(Time.time * 1.7f + phase);
        float next = power < 0f ? target : Mathf.Lerp(power, target, 1f - Mathf.Exp(-(now ? 14f : 4f) * Time.deltaTime));
        if (Mathf.Abs(next - power) > 0.002f) Light(next);

        if (!peaks) return;
        float k = PeakTarget();
        if (!Mathf.Approximately(k, peak)) SetPeak(Mathf.MoveTowards(peak, k, (now || k < peak ? 4f : 1.8f) * Time.deltaTime));
    }

    private void Light(float value)
    {
        power = value;
        rune.SetColor(EmissionId, Amber * power);
        stone.SetColor(EmissionId, Color.white * (0.75f * power));
        foreach (Renderer r in runes)
        {
            if (!r) continue;
            int slots = r.sharedMaterials.Length;
            for (int i = 0; i < slots; i++) r.SetPropertyBlock(i == runeMaterialIndex ? rune : stone, i);
        }
    }

    private float PeakTarget()
    {
        float height = transform.position.y - baseY;
        if (height < 1.2f || PlayerOnTop()) return 0f;
        return Mathf.SmoothStep(0f, 1f, (height - 1.2f) / 0.78f);
    }

    // An đứng (hoặc sắp đáp) trên mặt ô thì đỉnh núi rút xuống để không xuyên người.
    private bool PlayerOnTop()
    {
        if (!player) return false;
        Vector3 local = Quaternion.Inverse(tile.transform.rotation) * (player.position - tile.transform.position);
        return local.y > -0.6f && local.y < 3f && Mathf.Abs(local.x) < tile.Footprint.x * 0.5f + 0.35f && Mathf.Abs(local.z) < tile.Footprint.y * 0.5f + 0.35f;
    }

    private void SetPeak(float k)
    {
        peak = k;
        peaks.localPosition = new Vector3(0f, -peaksHidden * (1f - k), 0f);
        foreach (Renderer r in peakRenderers) r.enabled = k > 0.01f;
    }
}
