using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

// Phần chung của các Agent trùm: nhánh chiêu và (nếu có) nhánh điểm, mặt nạ lấy từ luật của lớp điều khiển.
// Agent chỉ chọn; máu, sát thương, hitbox và các trạng thái bị khóa vẫn do BossBase quyết.
public abstract class BossPolicyAgent : Agent
{
    private bool waiting;

    // Đầu lượt huấn luyện; trong game không ai nghe.
    public event System.Action EpisodeBegan;
    public override void OnEpisodeBegin() => EpisodeBegan?.Invoke();

    public bool HasChoice { get; private set; }
    public BossChoice Choice { get; private set; }
    protected abstract IBossRules Rules { get; }
    // Trùm C1 và C2 chỉ có một nhánh rời rạc.
    protected virtual bool HasPointBranch => true;
    protected virtual BossChoice Read(ActionBuffers actions) => new BossChoice(actions.DiscreteActions[0], HasPointBranch ? actions.DiscreteActions[1] : 0);

    public void Ask()
    {
        HasChoice = false;
        waiting = true;
        RequestDecision();
    }

    public void CancelAsk() => waiting = HasChoice = false;

    public override void WriteDiscreteActionMask(IDiscreteActionMask mask)
    {
        IBossRules rules = Rules;
        for (int i = 0; i < rules.ActionCount; i++) mask.SetActionEnabled(0, i, rules.CanAction(i));
        if (!HasPointBranch) return;
        for (int i = 0; i < rules.PointCount; i++) mask.SetActionEnabled(1, i, rules.CanPoint(i));
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        if (!waiting) return;
        waiting = false;
        Choice = Read(actions);
        HasChoice = true;
    }

    // ML-Agents hỏi quan sát lần cuối khi scene bị dỡ, lúc An và các cột có thể đã bị hủy: trả toàn số 0.
    protected bool Closing(VectorSensor sensor, int size)
    {
        if (gameObject.scene.isLoaded) return false;
        for (int i = 0; i < size; i++) sensor.AddObservation(0f);
        return true;
    }

    protected static float Finite(float v) => float.IsNaN(v) || float.IsInfinity(v) ? 0f : v;
}
