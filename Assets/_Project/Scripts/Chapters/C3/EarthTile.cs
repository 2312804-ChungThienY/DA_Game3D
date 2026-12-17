using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Ô đất Ấn Núi (spec C3 mục 2): E đổi mức 0 → 1 → 2 → 0 m. Mức lưu ở WorldStateStore ("tile:" + tileId).
// Ô đấu trường (remote): bấm từ xa khi có Ấn Núi Lớn, luôn lên mức 2, tự hạ và không lưu.
// Pivot của khối nằm ở mặt trên; thân khối kéo xuống dưới nên không hở khe khi nâng.
public class EarthTile : MonoBehaviour, IInteractable, IInteractRange
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string tileId;
    [SerializeField] private float baseY;
    [SerializeField] private float[] levelHeights = { 0f, 1f, 2f };
    [SerializeField] private int startLevel;
    [SerializeField, Min(0.05f)] private float moveDuration = 0.6f;
    [Tooltip("Kích thước mặt ô theo trục cục bộ (X, Z).")]
    [SerializeField] private Vector2 footprint = new Vector2(2f, 2f);
    [SerializeField, Min(1f)] private float nearRange = 3f;

    [Header("Ô đấu trường")]
    [SerializeField] private bool remote;
    [SerializeField] private float remoteRange = 25f;
    [SerializeField] private float autoLowerAfter;

    [Header("Yêu cầu")]
    [SerializeField] private string requiredAbility = WorldIds.AbilityEarth;
    [SerializeField] private string requiredBossToolForRemote = WorldIds.ToolAnNuiLon;
    [SerializeField] private string lockedByPuzzleId;
    [Tooltip("Ô đấu trường: trùm này đã chết thì ô từ xa nghỉ.")]
    [SerializeField] private string arenaBossId = WorldIds.BossRetDa;

    [Header("Tùy chọn")]
    [SerializeField] private NavMeshObstacle navObstacle;
    [Tooltip("Vùng ngắm giúp chọn ô khi mặt ô nằm thấp hoặc ở xa; không chặn An.")]
    [SerializeField] private BoxCollider aimProxy;

    // Player, Enemy, Hurtbox (đầu Rết Đá đang kẹt).
    private const int ActorMask = (1 << 6) | (1 << 7) | (1 << 9);
    private readonly Collider[] occupants = new Collider[8];
    private Coroutine motion;
    private uint restoreVersion;
    private float raisedAt;
    private Transform playerBody;
    private bool proxyWanted;

    public int Level { get; private set; }
    public bool IsMoving => motion != null;
    public bool IsLocked => !string.IsNullOrEmpty(lockedByPuzzleId) && worldState.Has(StateSet.Puzzles, lockedByPuzzleId);
    public string TileId => tileId;
    public Vector2 Footprint => footprint;
    public int NextLevel => remote ? WorldIds.MaxTileLevel : (Level + 1) % levelHeights.Length;
    public bool HasAbility => worldState.Has(StateSet.Abilities, requiredAbility);
    public event Action<EarthTile> LevelChanged;

    private string Key => WorldIds.TilePrefix + tileId;
    private bool HasRemoteTool => worldState.Has(StateSet.BossTools, requiredBossToolForRemote);

    public float MaxInteractDistance => remote && HasRemoteTool ? remoteRange : nearRange;

    public string Prompt
    {
        get
        {
            if (!HasAbility) return "Ô đất có dấu núi – cần Ấn Núi";
            if (remote && !HasRemoteTool) return "Ô đất xa – cần Ấn Núi Lớn";
            if (IsOccupied(NextLevel)) return "Bước khỏi ô đất rồi thử lại";
            return NextLevel > Level ? $"Nâng khối đất lên mức {NextLevel}" : "Hạ khối đất về mức 0";
        }
    }

    private void Awake()
    {
        bool ok = worldState != null && levelHeights != null && levelHeights.Length == WorldIds.MaxTileLevel + 1 &&
                  startLevel >= 0 && startLevel < levelHeights.Length && !string.IsNullOrEmpty(tileId) &&
                  (remote || WorldIds.IsKnownInt(Key)) &&
                  (string.IsNullOrEmpty(lockedByPuzzleId) || WorldIds.IsKnown(StateSet.Puzzles, lockedByPuzzleId));
        if (!ok)
        {
            Debug.LogError($"{name}: EarthTile thiếu tham chiếu, mức hoặc ID sai ({tileId}).", this);
            enabled = false;
            return;
        }
        restoreVersion = worldState.RestoreVersion;
        Place(startLevel);
    }

    private void OnEnable()
    {
        if (worldState != null) worldState.Changed += ApplyFromState;
    }

    private void OnDisable()
    {
        if (worldState != null) worldState.Changed -= ApplyFromState;
        if (motion != null) { StopCoroutine(motion); motion = null; Place(Level); }
    }

    private void Start()
    {
        PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
        if (motor != null) playerBody = motor.transform;
        if (aimProxy != null && motor != null) Physics.IgnoreCollision(aimProxy, motor.GetComponent<CharacterController>(), true);
        ApplyFromState();
    }

    private void Update()
    {
        if (autoLowerAfter > 0f && Level > 0 && motion == null && Time.time - raisedAt >= autoLowerAfter) Lower();
        // An đứng trong vùng ngắm thì tắt nó, để tia ngắm tới được ô phía trước.
        if (aimProxy != null && proxyWanted && motion == null) aimProxy.enabled = !PlayerInFootprint();
    }

    // Đang di chuyển do chính lần bấm vừa rồi thì không ép lại; tải bản lưu thì đặt ngay, không chạy hiệu ứng.
    private void ApplyFromState()
    {
        bool restored = worldState.RestoreVersion != restoreVersion;
        restoreVersion = worldState.RestoreVersion;
        if (restored && motion != null) { StopCoroutine(motion); motion = null; }
        if (motion == null)
        {
            int target = remote ? (restored ? startLevel : Level) : worldState.GetInt(Key, startLevel);
            if (restored || target != Level) Place(target);
        }
        RefreshProxy();
    }

    public bool CanInteract(GameObject interactor) =>
        isActiveAndEnabled && motion == null && !IsLocked && NextLevel != Level &&
        (AppRoot.Instance == null || AppRoot.Instance.Session.State == GameSession.SessionState.Playing);

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!HasAbility) { Toast("Cần nhận Ấn Núi trước khi gọi đất."); return; }
        if (remote && !HasRemoteTool) { Toast("Cần Ấn Núi Lớn để gọi đất từ xa."); return; }
        int next = NextLevel;
        if (IsOccupied(next)) { Toast("Khối đất đang vướng người. Hãy bước ra rồi thử lại."); return; }

        motion = StartCoroutine(Move(next)); // đặt trước SetInt để ApplyFromState không ép khối nhảy mức
        if (!remote) worldState.SetInt(Key, next);
    }

    // Trùm đâm vào ô hoặc hết thời gian giữ: hạ về 0, kể cả khi đang nâng.
    public void Lower()
    {
        if (Level == 0 || !isActiveAndEnabled) return;
        if (motion != null) StopCoroutine(motion);
        motion = StartCoroutine(Move(0));
    }

    private IEnumerator Move(int next)
    {
        float from = transform.position.y, to = baseY + levelHeights[next];
        Level = next;
        if (aimProxy != null) aimProxy.enabled = false;
        if (navObstacle != null && next > 0) navObstacle.enabled = true;
        SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 0.8f, next > 0 ? 0.85f : 0.7f);
        for (float t = 0f; t < moveDuration; t += Time.deltaTime)
        {
            SetY(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / moveDuration)));
            yield return null;
        }
        motion = null;
        Place(next);
        LevelChanged?.Invoke(this);
    }

    private void Place(int level)
    {
        Level = level;
        raisedAt = Time.time;
        SetY(baseY + levelHeights[level]);
        if (navObstacle != null) navObstacle.enabled = level > 0;
        RefreshProxy();
    }

    private void SetY(float y)
    {
        Vector3 p = transform.position;
        p.y = y;
        transform.position = p;
    }

    // Vùng ngắm lấp phần khối còn có thể nâng lên.
    private void RefreshProxy()
    {
        if (aimProxy == null) return;
        float room = levelHeights[WorldIds.MaxTileLevel] - levelHeights[Level];
        bool show = motion == null && room > 0.1f && !IsLocked && HasAbility &&
                    (!remote || HasRemoteTool && !worldState.Has(StateSet.Bosses, arenaBossId));
        proxyWanted = show;
        aimProxy.enabled = show && !PlayerInFootprint();
        if (!show) return;
        aimProxy.size = new Vector3(footprint.x, room - 0.05f, footprint.y);
        aimProxy.center = new Vector3(0f, room * 0.5f, 0f);
    }

    private bool PlayerInFootprint()
    {
        if (playerBody == null) return false;
        Vector3 local = Quaternion.Inverse(transform.rotation) * (playerBody.position - transform.position);
        return Mathf.Abs(local.x) < footprint.x * 0.5f + 0.3f && Mathf.Abs(local.z) < footprint.y * 0.5f + 0.3f;
    }

    // Không nâng/hạ khi An hoặc địch ở trên hay trong vùng khối sẽ quét qua.
    private bool IsOccupied(int next)
    {
        float current = transform.position.y, target = baseY + levelHeights[next];
        float low = Mathf.Min(current, target) + 0.05f, high = Mathf.Max(current, target) + 0.3f;
        Vector3 center = new Vector3(transform.position.x, (low + high) * 0.5f, transform.position.z);
        Vector3 half = new Vector3(footprint.x * 0.5f - 0.05f, (high - low) * 0.5f, footprint.y * 0.5f - 0.05f);
        return Physics.OverlapBoxNonAlloc(center, half, occupants, transform.rotation, ActorMask, QueryTriggerInteraction.Ignore) > 0;
    }

    private static void Toast(string message)
    {
        if (AppRoot.Instance != null && AppRoot.Instance.UI != null) AppRoot.Instance.UI.ShowToast(message, 2.5f);
    }
}
