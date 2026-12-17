using UnityEngine;

// Nhận chiếu đèn cho trùm Chim Lạc: chỉ khi đang đậu hoặc còn lấy đà quạt gió; đủ 1,5 s (mất chiếu quá 0,25 s thì về 0) thì báo choáng.
public class ChimLacFocusReceiver : MonoBehaviour, IEnemyLanternTarget
{
    [SerializeField] private BossChimLac boss;
    [SerializeField] private Transform aimPoint;
    [SerializeField] private float requiredTime = 1.5f;
    [SerializeField] private float graceTime = 0.25f;

    private float progress;
    private float lastFocusTime = float.NegativeInfinity;
    private PlayerMotor playerMotor;
    private Collider focusCollider;
    private CharacterController playerCollider;

    public Transform AimPoint => aimPoint;
    public bool CanReceiveFocus => isActiveAndEnabled && aimPoint != null && boss != null && boss.IsActive &&
        (boss.State == BossChimLac.ChimState.Perched || boss.State == BossChimLac.ChimState.Gust && !boss.GustIsActive) &&
        boss.Foe != null && boss.Foe.Hovering && boss.Foe.OnWindColumn;
    public bool StunTriggered { get; private set; }
    public float Progress => progress;
    // Số giây đang soi liền mạch, và tỉ lệ 0..1 tới ngưỡng rơi.
    public float Seconds => Time.time - lastFocusTime > graceTime ? 0f : progress;
    public float Ratio => Mathf.Clamp01(Seconds / requiredTime);

    private void Awake()
    {
        if (boss != null && aimPoint != null && requiredTime > 0f) return;
        Debug.LogError($"{name}: ChimLacFocusReceiver thiếu Boss, AimPoint hoặc thời gian hợp lệ.", this);
        enabled = false;
    }

    private void OnDisable() => ResetProgress();
    private void Start()
    {
        playerMotor=FindAnyObjectByType<PlayerMotor>();focusCollider=GetComponent<Collider>();
        playerCollider=playerMotor?playerMotor.GetComponent<CharacterController>():null;
        IgnorePlayerCollision();
    }
    private void FixedUpdate()=>IgnorePlayerCollision();
    private void IgnorePlayerCollision()
    {
        // Target volume stays raycastable but must not become a floor under An.
        if(focusCollider&&playerCollider&&focusCollider.enabled&&playerCollider.enabled&&!Physics.GetIgnoreCollision(playerCollider,focusCollider))
            Physics.IgnoreCollision(playerCollider,focusCollider,true);
    }

    public void ResetProgress()
    {
        progress = 0f;
        StunTriggered = false;
        lastFocusTime = float.NegativeInfinity;
    }

    public void ReceiveFocus(float deltaTime)
    {
        if (!CanReceiveFocus || Time.timeScale <= 0f || deltaTime <= 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime)) return;
        if (Time.time - lastFocusTime > graceTime) progress = 0f;
        lastFocusTime = Time.time;
        progress += deltaTime;
        if (progress >= requiredTime) StunTriggered = true;
    }
}
