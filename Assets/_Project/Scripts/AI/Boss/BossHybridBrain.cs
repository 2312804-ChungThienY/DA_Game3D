using System;
using Unity.MLAgents;
using Unity.MLAgents.Policies;
using UnityEngine;

// Trọng tài giữa mạng PPO (ONNX, chạy offline) và FSM dự phòng của một trùm cuối màn.
// Hỏi và trả lời ngay trong một frame, nên khi mạng hỏng thì FSM thay ngay ở đúng lượt đó.
public class BossHybridBrain : MonoBehaviour
{
    public enum Source { MachineLearning, Fallback }

    [SerializeField] private BossPolicyAgent agent;
    [SerializeField] private BehaviorParameters behavior;
    [Tooltip("Component cài IBossTactics.")]
    [SerializeField] private MonoBehaviour fallbackTactics;
    [SerializeField] private bool useMachineLearning = true;
    [Tooltip("Chỉ bật trong cảnh huấn luyện: quyết định đi qua Python trainer.")]
    [SerializeField] private bool training;
    [Tooltip("Cảnh đo KPI: trùm không có thân hình nhưng bộ não chạy như trong game.")]
    [SerializeField] private bool headless;
    [Tooltip("Số bước vật lý giữa hai lần xét quyết định ở điểm mở.")]
    [SerializeField, Min(1)] private int decisionPeriod = 5;
    [SerializeField, Min(1)] private int invalidLimit = 2;
    [SerializeField, Min(1f)] private float watchdogSeconds = 10f;

    private IBossRules rules;
    private IBossTactics tactics;
    private int invalidInRow;
    private float sinceAttack;
    private bool mustAttack;

    public Source Current { get; private set; }
    public string FallbackReason { get; private set; } = "";
    public int MlDecisions { get; private set; }
    public int FallbackDecisions { get; private set; }
    public float LastDecisionMs { get; private set; }
    public bool Training => training;
    // Sân không có hình: huấn luyện hoặc đo KPI.
    public bool Headless => training || headless;
    public float DecisionInterval => decisionPeriod * Time.fixedDeltaTime;
    public BossPolicyAgent Agent => agent;
    private bool HasModel => behavior != null && behavior.Model != null;

    public void Bind(IBossRules bossRules)
    {
        rules = bossRules;
        tactics = fallbackTactics as IBossTactics;
        if (tactics == null) Debug.LogError($"{name}: BossHybridBrain thiếu FSM dự phòng.", this);
        if (training) { Current = Source.MachineLearning; return; }
        if (agent != null) agent.enabled = false;
        if (!useMachineLearning) { Current = Source.Fallback; FallbackReason = "tắt trong Inspector"; return; }
        if (agent == null || !HasModel) { Fall("không có ONNX"); return; }
        try
        {
            // Bản chơi không nói chuyện với trainer và không để Academy tự bước mỗi nhịp vật lý.
            if (!Academy.IsInitialized) CommunicatorFactory.Enabled = false;
            behavior.BehaviorType = BehaviorType.InferenceOnly;
            agent.enabled = true;
            Academy.Instance.AutomaticSteppingEnabled = false;
            Current = Source.MachineLearning;
        }
        catch (Exception e) { Fall("không khởi tạo được mạng: " + e.Message); }
    }

    // Lần suy luận đầu phải dựng mạng và biên dịch nên tốn vài chục ms: làm sẵn lúc nạp cảnh thay vì giữa trận.
    private void Start()
    {
        if (training || Current != Source.MachineLearning || rules == null) return;
        try { agent.Ask(); Academy.Instance.EnvironmentStep(); }
        catch (Exception e) { Debug.Log($"{name}: chưa khởi động trước được mạng ({e.Message}).", this); }
        agent.CancelAsk();
    }

    // Vào trận lại: thử mạng từ đầu.
    public void ResetBrain()
    {
        invalidInRow = 0;
        sinceAttack = 0f;
        mustAttack = false;
        if (agent != null) agent.CancelAsk();
        if (rules != null && !training && useMachineLearning && HasModel && agent != null && agent.isActiveAndEnabled)
        {
            Current = Source.MachineLearning;
            FallbackReason = "";
        }
    }

    // Sắp hết hạn canh: luật của trùm nên cấm các lựa chọn không ra đòn nếu còn đòn dùng được.
    public bool MustStrikeSoon => !training && sinceAttack >= watchdogSeconds - 4f;

    public void NotifyAttack() { sinceAttack = 0f; mustAttack = false; }

    // locked: trùm đang choáng, mắc cạn hoặc lặn chuyển pha; đồng hồ canh không chạy.
    public void Tick(float deltaTime, bool locked)
    {
        if (training) return;
        // Bị khống chế không phải lỗi của mạng: đếm lại từ đầu khi hết.
        if (locked) { sinceAttack = 0f; return; }
        sinceAttack += deltaTime;
        if (sinceAttack < watchdogSeconds) return;
        mustAttack = true;
        if (Current == Source.MachineLearning) Fall($"quá {watchdogSeconds:0} giây không ra đòn");
    }

    // Huấn luyện: gọi Ask rồi chờ Ready. Trong game: Ready ngay lập tức.
    public bool Ready => !training || agent.HasChoice;
    public BossChoice Answer { get; private set; }

    public void Ask()
    {
        if (training) { agent.Ask(); return; }
        double begin = Time.realtimeSinceStartupAsDouble;
        Answer = Current == Source.MachineLearning && TryPolicy(out BossChoice choice) ? choice : FromFallback();
        LastDecisionMs = (float)((Time.realtimeSinceStartupAsDouble - begin) * 1000.0);
    }

    public BossChoice Take() => training ? agent.Choice : Answer;

    private bool TryPolicy(out BossChoice choice)
    {
        choice = default;
        if (!HasModel || !agent.isActiveAndEnabled) { Fall("mất ONNX"); return false; }
        try
        {
            agent.Ask();
            Academy.Instance.EnvironmentStep();
        }
        catch (Exception e)
        {
            agent.CancelAsk();
            Fall("lỗi suy luận: " + e.Message);
            return false;
        }
        choice = agent.Choice;
        bool valid = agent.HasChoice && choice.Action >= 0 && choice.Action < rules.ActionCount && choice.Point >= 0 && choice.Point < rules.PointCount &&
                     rules.CanAction(choice.Action) && rules.CanPoint(choice.Point) && !float.IsNaN(choice.Forward) && !float.IsNaN(choice.Yaw);
        if (valid) { invalidInRow = 0; MlDecisions++; return true; }
        if (++invalidInRow >= invalidLimit) Fall($"{invalidInRow} quyết định sai liên tiếp");
        return false;
    }

    private BossChoice FromFallback()
    {
        FallbackDecisions++;
        return tactics.Decide(rules, mustAttack);
    }

    private void Fall(string reason)
    {
        if (Current == Source.Fallback && FallbackReason.Length > 0) return;
        Current = Source.Fallback;
        FallbackReason = reason;
        Debug.Log($"{name}: chuyển sang FSM dự phòng ({reason}).", this);
    }
}
