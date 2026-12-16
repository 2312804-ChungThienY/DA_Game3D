using System.Collections.Generic;
using UnityEngine;

// Đưa sự kiện gameplay vào Animator của An. Animator chỉ hiển thị: không quyết định sát thương hay dịch chuyển
// (Apply Root Motion tắt). Tham số thiếu trong controller thì bỏ qua.
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private float comboWindow = 0.9f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int AttackIndexHash = Animator.StringToHash("AttackIndex");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeadHash = Animator.StringToHash("Dead");
    private static readonly int InteractHash = Animator.StringToHash("Interact");

    private Animator animator;
    private PlayerVitals vitals;
    private CombatController combat;
    private InteractionScanner scanner;
    private float lastHealth;
    private float lastAttackTime = float.NegativeInfinity;
    private int attackIndex;
    private bool recovering;
    private DodgeController dodge;
    private LanternController lantern;
    private int lanternLayer = -1;
    private int meleeLayer = -1;
    private int fullBodyLayer = -1;
    private readonly Dictionary<int, AnimatorControllerParameterType> parameters = new Dictionary<int, AnimatorControllerParameterType>();

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        vitals = GetComponent<PlayerVitals>();
        combat = GetComponent<CombatController>();
        scanner = GetComponent<InteractionScanner>();
        dodge = GetComponent<DodgeController>();
        lantern = GetComponent<LanternController>();
        lanternLayer = animator.GetLayerIndex("LanternArm");
        meleeLayer = animator.GetLayerIndex("Melee");
        fullBodyLayer = animator.GetLayerIndex("FullBody");
        foreach (var parameter in animator.parameters) parameters[parameter.nameHash] = parameter.type;
    }

    // Chỉ pha trộn các layer; thân người hoàn toàn do clip quyết định, không xoay thêm bằng code.
    private void LateUpdate()
    {
        bool dead = vitals != null && vitals.IsDead;
        bool rolling = dodge != null && dodge.IsDodging;
        float dt = dead ? Time.unscaledDeltaTime : Time.deltaTime;
        animator.updateMode = dead ? AnimatorUpdateMode.UnscaledTime : AnimatorUpdateMode.Normal;
        if (meleeLayer >= 0)
        {
            bool attacking = !dead && !rolling && combat != null && combat.IsAttacking;
            // Chém xong mà vẫn đứng yên thì để An thu người về tự nhiên; bước đi thì nhả layer ngay.
            if (attacking) recovering = true;
            else if (dead || rolling || animator.GetFloat(SpeedHash) > 0.5f) recovering = false;
            Fade(meleeLayer, recovering ? 1f : 0f, dt * (attacking ? 14f : 7f));
        }
        if (lantern != null && lanternLayer >= 0)
            Fade(lanternLayer, lantern.IsLanternOn && !dead && !rolling ? 1f : 0f, dt * (rolling ? 16f : 5f));
    }

    private void Fade(int layer, float target, float step) =>
        animator.SetLayerWeight(layer, Mathf.MoveTowards(animator.GetLayerWeight(layer), target, step));

    private void OnEnable()
    {
        if (vitals != null) { vitals.Changed += OnHealthChanged; vitals.Died += OnDied; lastHealth = vitals.CurrentHealth; }
        if (combat != null) combat.AttackStarted += OnAttack;
        if (scanner != null) scanner.Interacted += OnInteract;
    }

    private void OnDisable()
    {
        if (vitals != null) { vitals.Changed -= OnHealthChanged; vitals.Died -= OnDied; }
        if (combat != null) combat.AttackStarted -= OnAttack;
        if (scanner != null) scanner.Interacted -= OnInteract;
    }

    public void ResetPose()
    {
        lastAttackTime = float.NegativeInfinity; recovering = false;
        animator.updateMode = AnimatorUpdateMode.Normal;
        foreach (var parameter in parameters)
            if (parameter.Value == AnimatorControllerParameterType.Trigger) animator.ResetTrigger(parameter.Key);
        if (animator.runtimeAnimatorController != null) { animator.Rebind(); animator.Update(0f); }
        GetComponent<PlayerMeleeVisual>()?.ResetTrail();
        SetBool(DeadHash, vitals != null && vitals.IsDead);
    }

    private void OnAttack(bool lunge)
    {
        // Chuỗi 2 nhát: bấm tiếp trong cửa sổ combo thì đổi clip.
        attackIndex = Time.time - lastAttackTime <= comboWindow ? 1 - attackIndex : 0;
        lastAttackTime = Time.time;
        if (meleeLayer >= 0)
        {
            int state = Animator.StringToHash(lunge ? "Melee.Lunge" : attackIndex == 0 ? "Melee.Slash1" : "Melee.Slash2");
            // Layer đang rảnh thì bật thẳng (chưa có hình để giật), nếu đang thu nhát trước thì để Fade nâng dần.
            if (!animator.IsInTransition(meleeLayer) && animator.GetCurrentAnimatorStateInfo(meleeLayer).IsName("Melee.Empty"))
                animator.SetLayerWeight(meleeLayer, 1f);
            animator.CrossFadeInFixedTime(state, .08f, meleeLayer, 0f);
            // Đâm ngay sau khi lộn: nhường thân cho cú đâm, không chờ hết động tác đứng dậy.
            if (fullBodyLayer >= 0 && !animator.GetCurrentAnimatorStateInfo(fullBodyLayer).IsName("FullBody.Empty"))
                animator.CrossFadeInFixedTime("FullBody.Empty", .10f, fullBodyLayer);
            return;
        }
        SetInt(AttackIndexHash, lunge ? 1 : attackIndex);
        SetTrigger(AttackHash);
    }

    private void OnHealthChanged()
    {
        float health = vitals.CurrentHealth;
        if (health < lastHealth && health > 0f) SetTrigger(HitHash);
        if (health > 0f) SetBool(DeadHash, false);
        lastHealth = health;
    }

    private void OnDied() => SetBool(DeadHash, true);

    private void OnInteract() => SetTrigger(InteractHash);

    private bool Has(int hash, AnimatorControllerParameterType type)
    {
        if (animator.runtimeAnimatorController == null) return false;
        return parameters.TryGetValue(hash, out var actual) && actual == type;
    }

    private void SetTrigger(int hash) { if (Has(hash, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(hash); }
    private void SetBool(int hash, bool v) { if (Has(hash, AnimatorControllerParameterType.Bool)) animator.SetBool(hash, v); }
    private void SetInt(int hash, int v) { if (Has(hash, AnimatorControllerParameterType.Int)) animator.SetInteger(hash, v); }
}
