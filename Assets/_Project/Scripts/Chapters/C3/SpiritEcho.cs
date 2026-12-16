using System;
using System.Collections.Generic;
using UnityEngine;

// Lời vọng của Linh Thần và lời thầm của An: hiện chữ, không dừng game, mỗi câu một lần trong phiên.
// Câu theo trạng thái chỉ phát khi vừa đạt trạng thái, không phát lại khi tải bản lưu.
public class SpiritEcho : MonoBehaviour
{
    [Serializable]
    public class StateLine
    {
        public StateSet set;
        public string id;
        [TextArea(2, 4)] public string text;
        public float seconds = 5f;
        [NonSerialized] public bool seen;
    }

    [Serializable]
    public class ZoneLine
    {
        public Vector3 center;
        public Vector3 size = Vector3.one * 4f;
        [TextArea(2, 4)] public string text;
        public float seconds = 5f;
        [Tooltip("Đã có trạng thái này thì bỏ qua câu.")]
        public StateSet skipSet;
        public string skipId;
        [NonSerialized] public bool seen;
    }

    private struct Line { public string text; public float seconds; }

    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private List<StateLine> stateLines = new List<StateLine>();
    [SerializeField] private List<ZoneLine> zoneLines = new List<ZoneLine>();
    [Tooltip("Chờ thông báo nhận thưởng hiện xong rồi mới phát lời vọng.")]
    [SerializeField] private float afterRewardDelay = 2.2f;

    private static SpiritEcho instance;
    private readonly Queue<Line> queue = new Queue<Line>();
    private Transform player;
    private uint restoreVersion;
    private float nextAllowed;

    public static string LastLine { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        LastLine = null;
    }

    private void Awake()
    {
        if (worldState == null)
        {
            Debug.LogError($"{name}: SpiritEcho thiếu WorldState.", this);
            enabled = false;
            return;
        }
        instance = this;
    }

    private void OnEnable() { if (worldState != null) worldState.Changed += OnWorld; }

    private void OnDisable() { if (worldState != null) worldState.Changed -= OnWorld; }

    private void OnDestroy() { if (instance == this) instance = null; }

    private void Start()
    {
        restoreVersion = worldState.RestoreVersion;
        PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
        player = motor != null ? motor.transform : null;
        foreach (StateLine line in stateLines) line.seen = worldState.Has(line.set, line.id);
    }

    // Câu trong trận: thay ngay câu đang chờ để không nói trễ nhịp.
    public static void Say(string text, float seconds = 3.5f)
    {
        if (instance == null || !instance.isActiveAndEnabled) return;
        instance.queue.Clear();
        instance.Show(text, seconds);
    }

    private void OnWorld()
    {
        bool restored = worldState.RestoreVersion != restoreVersion;
        restoreVersion = worldState.RestoreVersion;
        if (restored) queue.Clear();
        foreach (StateLine line in stateLines)
        {
            bool has = worldState.Has(line.set, line.id);
            if (restored) { line.seen = has; continue; }
            if (!has || line.seen) continue;
            line.seen = true;
            nextAllowed = Mathf.Max(nextAllowed, Time.time + afterRewardDelay);
            queue.Enqueue(new Line { text = line.text, seconds = line.seconds });
        }
    }

    private void Update()
    {
        if (player == null || AppRoot.Instance == null || AppRoot.Instance.Session.State != GameSession.SessionState.Playing) return;
        foreach (ZoneLine line in zoneLines)
        {
            if (line.seen || !new Bounds(line.center, line.size).Contains(player.position)) continue;
            line.seen = true;
            if (!string.IsNullOrEmpty(line.skipId) && worldState.Has(line.skipSet, line.skipId)) continue;
            queue.Enqueue(new Line { text = line.text, seconds = line.seconds });
        }
        if (queue.Count == 0 || Time.time < nextAllowed) return;
        Line next = queue.Dequeue();
        Show(next.text, next.seconds);
    }

    private void Show(string text, float seconds)
    {
        LastLine = text;
        nextAllowed = Time.time + seconds + 0.3f;
        if (AppRoot.Instance != null && AppRoot.Instance.UI != null) AppRoot.Instance.UI.ShowToast(text, seconds);
    }
}
