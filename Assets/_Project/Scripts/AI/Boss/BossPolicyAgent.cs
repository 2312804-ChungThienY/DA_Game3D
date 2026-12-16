using Unity.MLAgents;
using Unity.MLAgents.Actuators;

// Phần chung của hai Agent trùm: hai nhánh hành động rời rạc (chiêu, điểm), mặt nạ lấy từ luật của lớp điều khiển.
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
        for (int i = 0; i < rules.PointCount; i++) mask.SetActionEnabled(1, i, rules.CanPoint(i));
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        if (!waiting) return;
        waiting = false;
        Choice = new BossChoice(actions.DiscreteActions[0], actions.DiscreteActions[1]);
        HasChoice = true;
    }

    protected static float Finite(float v) => float.IsNaN(v) || float.IsInfinity(v) ? 0f : v;
}
