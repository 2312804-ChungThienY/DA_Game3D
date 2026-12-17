using UnityEngine;

// Ảo ảnh khói tím của pha 2: bắt chước từng động tác của thể thật, đứng lệch 120° quanh tâm sân, không gây sát thương.
// Đèn Sen soi 0,6 giây hoặc chém trúng thì tan.
public class HacSuongIllusion : MonoBehaviour, IEnemyLanternTarget, IDamageable
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private Renderer[] bodies;
    [SerializeField] private GameObject smokePrefab;
    [SerializeField] private float life = 15f;
    [SerializeField] private float revealTime = 0.6f;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private BossHacSuongVuong boss;
    private MaterialPropertyBlock block;
    private float angle, until, seen, lastSeen = -9f;

    public bool Shown { get; private set; }
    public Transform AimPoint => aimPoint;
    public bool CanReceiveFocus => Shown;

    // Ảo ảnh chỉ diễn lại hình: sự kiện hitbox và hiệu ứng trong clip thuộc về thể thật.
    private void Awake() => animator.fireEvents = false;

    public void Show(BossHacSuongVuong source, float offset)
    {
        boss = source;
        angle = offset;
        seen = 0f;
        until = Time.time + life;
        Shown = true;
        gameObject.SetActive(true);
        Follow();
        Puff();
    }

    public void Mirror(string state, float fade) => animator.CrossFadeInFixedTime(state, fade, 0, 0f);

    private void LateUpdate()
    {
        if (!Shown) return;
        if (boss == null || Time.time > until) { Dissolve(); return; }
        Follow();
        // Bị soi thì lộ ra là khói: sáng tím dần trước khi tan.
        float left = Time.time - lastSeen < 0.2f ? Mathf.Clamp01(1f - seen / revealTime) : 1f;
        block ??= new MaterialPropertyBlock();
        foreach (Renderer r in bodies)
        {
            if (r == null) continue;
            r.GetPropertyBlock(block);
            block.SetColor(BaseColor, Color.Lerp(new Color(2.2f, 1.3f, 3f), Color.white, left));
            r.SetPropertyBlock(block);
        }
    }

    private void Follow()
    {
        Vector3 c = boss.ArenaCenter, d = boss.transform.position - c;
        d.y = 0f;
        Vector3 p = c + Quaternion.Euler(0f, angle, 0f) * d;
        p.y = boss.transform.position.y;
        Vector3 look = boss.Target != null ? boss.Target.transform.position - p : boss.transform.forward;
        look.y = 0f;
        transform.SetPositionAndRotation(p, look.sqrMagnitude > 0.01f ? Quaternion.LookRotation(look) : boss.transform.rotation);
    }

    public void ReceiveFocus(float deltaTime)
    {
        if (!Shown) return;
        if (Time.time - lastSeen > 0.3f) seen = 0f;
        lastSeen = Time.time;
        seen += deltaTime;
        if (seen >= revealTime) Dissolve();
    }

    public bool TryTakeDamage(DamageInfo damage)
    {
        if (!Shown || damage.SourceTeam != DamageTeam.Player) return false;
        Dissolve();
        return true;
    }

    public void Dissolve()
    {
        if (!Shown) return;
        Shown = false;
        Puff();
        SoundscapeRuntime.Play(SoundCue.Ghost, transform.position, 0.7f, 1.2f);
        gameObject.SetActive(false);
    }

    private void Puff() { if (smokePrefab != null) Destroy(Instantiate(smokePrefab, transform.position, transform.rotation), 4f); }
}
