using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Một hồ nước có ba mức Thấp/Giữa/Cao (spec C4 mục 2). Mức lưu ở WorldStateStore ("water:" + waterId).
// Không dùng collider: vùng ngập tính từ các khung chữ nhật và cao độ mặt nước hiện tại.
public class WaterBody : MonoBehaviour
{
    public static readonly string[] LevelNames = { "Thấp", "Giữa", "Cao" };

    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string waterId;
    [SerializeField] private float[] levels = { -2f, -1f, 0f };
    [SerializeField, Range(0, 2)] private int startLevel = 1;
    [Tooltip("Tắt với nước cố định và nước trong đấu trường.")]
    [SerializeField] private bool saveLevel = true;
    [Tooltip("Mỗi khung: X nhỏ, X lớn, Z nhỏ, Z lớn.")]
    [SerializeField] private Vector4[] areas;
    [Tooltip("Khoảng Z của phòng, để HUD biết An đang ở cạnh hồ nào.")]
    [SerializeField] private Vector2 roomZ;
    [SerializeField] private bool adjustable = true;
    [SerializeField] private Transform[] surfaces;
    [SerializeField] private FloatingPlatform[] rafts;

    private static readonly List<WaterBody> active = new List<WaterBody>();
    public static IReadOnlyList<WaterBody> Active => active;

    private Coroutine motion;
    private uint restoreVersion;

    public int Level { get; private set; }
    public float SurfaceY { get; private set; }
    public bool IsMoving => motion != null;
    public bool IsFalling => motion != null && levels[Level] < SurfaceY;
    public bool Adjustable => adjustable;
    public float HighestY => Mathf.Max(levels[0], Mathf.Max(levels[1], levels[2]));
    // 0 = Thấp, 1 = Giữa, 2 = Cao; số lẻ khi nước đang chuyển mức.
    public float LevelPosition => SurfaceY <= levels[1]
        ? Mathf.InverseLerp(levels[0], levels[1], SurfaceY)
        : 1f + Mathf.InverseLerp(levels[1], levels[2], SurfaceY);

    private string Key => WorldIds.WaterPrefix + waterId;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => active.Clear();

    private void Awake()
    {
        bool ok = worldState != null && levels != null && levels.Length == 3 && areas != null && areas.Length > 0 &&
                  surfaces != null && surfaces.Length > 0 && (!saveLevel || WorldIds.IsKnownInt(Key));
        if (!ok)
        {
            Debug.LogError($"{name}: WaterBody thiếu tham chiếu, mức hoặc ID sai ({waterId}).", this);
            enabled = false;
            return;
        }
        restoreVersion = worldState.RestoreVersion;
        ApplyInstant(startLevel);
    }

    private void OnEnable()
    {
        if (!active.Contains(this)) active.Add(this);
        if (worldState != null) worldState.Changed += OnWorld;
    }

    private void OnDisable()
    {
        active.Remove(this);
        if (worldState != null) worldState.Changed -= OnWorld;
        if (motion == null) return;
        StopCoroutine(motion);
        motion = null;
        ApplyInstant(Level);
    }

    private void Start() => ApplySaved();

    // Chỉ áp mức đã lưu khi tải: lúc chơi, mức Thấp của Triều Ngầm cố ý khác với mức ghi trong bản lưu.
    private void OnWorld()
    {
        if (worldState.RestoreVersion == restoreVersion) return;
        restoreVersion = worldState.RestoreVersion;
        ApplySaved();
    }

    private void ApplySaved()
    {
        if (motion != null) { StopCoroutine(motion); motion = null; }
        ApplyInstant(saveLevel ? worldState.GetInt(Key, startLevel) : startLevel);
    }

    private void ApplyInstant(int level)
    {
        Level = Mathf.Clamp(level, 0, 2);
        SetSurface(levels[Level]);
    }

    public bool Contains(Vector3 p)
    {
        foreach (Vector4 a in areas)
            if (p.x > a.x && p.x < a.y && p.z > a.z && p.z < a.w) return true;
        return false;
    }

    public bool InRoom(Vector3 p) => p.z >= roomZ.x && p.z < roomZ.y;

    // Độ sâu của nước tại điểm đứng; 0 nếu ở trên mặt nước hoặc ngoài hồ.
    public float DepthAt(Vector3 feet) => Contains(feet) ? Mathf.Max(0f, SurfaceY - feet.y) : 0f;

    public bool IsAnyRaftOccupied()
    {
        if (rafts != null)
            foreach (FloatingPlatform raft in rafts)
                if (raft != null && raft.IsOccupied) return true;
        return false;
    }

    // savedLevel: mức ghi vào bản lưu khi khác mức đang chuyển tới (Triều Ngầm không lưu mức Thấp).
    public bool TrySetLevel(int target, float duration, int savedLevel = -1)
    {
        if (!isActiveAndEnabled || IsMoving || target < 0 || target > 2 || IsAnyRaftOccupied()) return false;
        if (duration > 0f) motion = StartCoroutine(Move(target, duration));
        else ApplyInstant(target);
        if (saveLevel) worldState.SetInt(Key, savedLevel >= 0 ? savedLevel : target);
        return true;
    }

    private IEnumerator Move(int target, float duration)
    {
        float from = SurfaceY, to = levels[target];
        Level = target;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            SetSurface(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration)));
            yield return null;
        }
        SetSurface(to);
        motion = null;
    }

    private void SetSurface(float y)
    {
        SurfaceY = y;
        foreach (Transform s in surfaces)
        {
            if (s == null) continue;
            Vector3 p = s.position;
            p.y = y;
            s.position = p;
        }
        if (rafts == null) return;
        foreach (FloatingPlatform raft in rafts) if (raft != null) raft.FollowSurface(y);
    }
}
