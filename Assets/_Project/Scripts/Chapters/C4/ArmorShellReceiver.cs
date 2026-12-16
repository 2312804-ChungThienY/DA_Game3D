using System.Collections;
using UnityEngine;

// Hắc Ảnh Vỏ Đá (spec C4 mục 3): còn giáp thì không mất máu. Chiếu Focus đủ 1,5 giây thì giáp vỡ;
// sau đó chiếu tiếp thì bị làm yếu như Hắc Ảnh thường.
[RequireComponent(typeof(EnemyHealth))]
public class ArmorShellReceiver : MonoBehaviour, IEnemyLanternTarget, ILanternStunned
{
    [SerializeField] private EnemyDefinition definition;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private Transform[] plates;
    [SerializeField] private float breakTime = 1.5f;
    [Tooltip("Ngắt đèn lâu hơn mức này thì phải rọi lại từ đầu. Phải dài hơn một nhát dao (0,65 s) cộng lúc bấm lại đèn, nếu không người chơi vừa rọi vừa chém không bao giờ phá được giáp.")]
    [SerializeField] private float graceTime = 1.2f;
    [SerializeField] private float hintInterval = 7f;

    [Header("Choáng ngắn khi đèn vừa chạm")]
    [SerializeField] private LanternFlinch flinch = new LanternFlinch();

    private static float nextHint;
    private EnemyHealth health;
    private float progress, lastFocus = float.NegativeInfinity, weakenedUntil = float.NegativeInfinity, nextClang;

    public bool ShellIntact { get; private set; } = true;
    // Phần giáp đã nung (0–1) để lớp hình rực dần lên.
    public float BreakProgress => ShellIntact && Time.time - lastFocus <= graceTime ? Mathf.Clamp01(progress / breakTime) : 0f;
    // Dao chạm giáp còn nguyên: lớp hình tóe đá để người chơi biết là trúng nhưng bị chặn.
    public event System.Action Blocked;
    public bool IsWeakened => Time.time < weakenedUntil;
    public bool IsStunned => flinch.Active && !health.IsDead;
    public LanternFlinch Flinch => flinch;
    public Transform AimPoint => aimPoint;
    public bool CanReceiveFocus => isActiveAndEnabled && health != null && !health.IsDead;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => nextHint = 0f;

    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
        if (definition == null || aimPoint == null)
        {
            Debug.LogError($"{name}: ArmorShellReceiver thiếu Definition hoặc AimPoint.", this);
            enabled = false;
            return;
        }
        health.DamageFilter = Filter;
    }

    private float Filter(float amount)
    {
        if (!ShellIntact) return IsWeakened ? amount * definition.weakenMultiplier : amount;
        if (Time.time >= nextClang)
        {
            nextClang = Time.time + 0.3f;
            SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 0.7f, 1.7f);
            Blocked?.Invoke();
            if (Time.unscaledTime >= nextHint)
            {
                nextHint = Time.unscaledTime + hintInterval;
                SpiritEcho.Say("An: “Không chém thủng... Phải rọi đèn cho vỡ giáp.”");
            }
        }
        return 0f;
    }

    public void ReceiveFocus(float deltaTime)
    {
        if (!CanReceiveFocus || !(deltaTime > 0f) || Time.timeScale <= 0f) return;
        if (Time.time - lastFocus > (ShellIntact ? graceTime : 0.25f)) progress = 0f;
        lastFocus = Time.time;
        progress += deltaTime;
        flinch.Touch(this);
        if (ShellIntact)
        {
            if (progress < breakTime) return;
            ShellIntact = false;
            progress = 0f;
            SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 1f, 1.2f);
            if (plates != null) foreach (Transform plate in plates) if (plate != null) StartCoroutine(Fly(plate));
        }
        else if (progress >= definition.weakenFocusTime) weakenedUntil = Time.time + definition.weakenDuration;
    }

    // Mảnh giáp văng ra rồi biến mất; chỉ là hình.
    private IEnumerator Fly(Transform plate)
    {
        Vector3 away = plate.position - (transform.position + Vector3.up);
        away.y = 0f;
        Vector3 velocity = away.normalized * 2.2f + Vector3.up * 2.5f, spin = new Vector3(260f, 140f, 190f);
        plate.SetParent(transform.parent, true);
        for (float t = 0f; t < 1.1f; t += Time.deltaTime)
        {
            velocity += Vector3.down * (9f * Time.deltaTime);
            plate.position += velocity * Time.deltaTime;
            plate.Rotate(spin * Time.deltaTime, Space.World);
            yield return null;
        }
        plate.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (ShellIntact || plates == null) return;
        foreach (Transform plate in plates) if (plate != null) plate.gameObject.SetActive(false);
    }
}
