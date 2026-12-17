using UnityEngine;

// Dấu báo ô đất nâng được khi ô nằm khuất dưới lớp nước nông: chỏm núi ở bốn góc, viền sáng dâng lên khi An tới gần.
// Chỉ đọc EarthTile và đổi hình; ẩn khi khối đang chạy, đã nâng hoặc đã khóa.
public sealed class EarthTileHint : MonoBehaviour
{
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor"), ColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private EarthTile tile;
    [SerializeField] private Renderer marker;
    [SerializeField] private int glowSlot = 1;
    [SerializeField, ColorUsage(false, true)] private Color glow = Color.yellow;
    [SerializeField] private Renderer ring;
    [SerializeField, ColorUsage(true, true)] private Color ringColor = Color.yellow;
    [SerializeField, Min(0.5f)] private float nearRange = 7f;
    [SerializeField, Min(0.2f)] private float riseHeight = 0.9f;
    [SerializeField, Min(0.5f)] private float risePeriod = 2.4f;

    private MaterialPropertyBlock glowBlock, ringBlock;
    private Transform player;
    private float show = -1f, near, ringBase;

    private void Awake()
    {
        glowBlock = new MaterialPropertyBlock();
        ringBlock = new MaterialPropertyBlock();
        ringBase = ring.transform.localPosition.y;
    }

    private void Start()
    {
        PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
        if (motor) player = motor.transform;
    }

    private void LateUpdate()
    {
        bool idle = tile && tile.isActiveAndEnabled && tile.Level == 0 && !tile.IsMoving && !tile.IsLocked;
        float next = show < 0f ? (idle ? 1f : 0f) : Mathf.MoveTowards(show, idle ? 1f : 0f, (idle ? 2f : 6f) * Time.deltaTime);
        if (!Mathf.Approximately(next, show))
        {
            show = next;
            marker.enabled = show > 0.01f;
            marker.transform.parent.localScale = new Vector3(1f, Mathf.Max(show, 0.01f), 1f);   // lún xuống khi khối bắt đầu chạy
        }
        bool close = player && idle && tile.HasAbility && (player.position - transform.position).sqrMagnitude < nearRange * nearRange;
        near = Mathf.MoveTowards(near, close ? 1f : 0f, 2f * Time.deltaTime);
        ring.enabled = near * show > 0.01f;
        if (!marker.enabled) return;

        glowBlock.SetColor(EmissionId, glow * (0.85f + 0.15f * Mathf.Sin(Time.time * 2.2f) + 0.5f * near));
        marker.SetPropertyBlock(glowBlock, glowSlot);
        if (!ring.enabled) return;
        float t = Mathf.Repeat(Time.time / risePeriod, 1f);
        ring.transform.localPosition = new Vector3(0f, ringBase + riseHeight * (1f - (1f - t) * (1f - t)), 0f);
        Color c = ringColor;
        c.a *= near * show * Mathf.Clamp01(t * 6f) * (1f - t);
        ringBlock.SetColor(ColorId, c);
        ring.SetPropertyBlock(ringBlock);
    }
}
