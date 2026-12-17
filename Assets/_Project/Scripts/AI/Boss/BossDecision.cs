// Hợp đồng giữa lớp điều khiển trùm và bộ chọn chiêu (mạng PPO hoặc FSM dự phòng).
public struct BossChoice
{
    public int Action, Point;
    // Chỉ Hộ Vệ Đá dùng: tiến–lùi và xoay–bước ngang, mỗi trục −1..1.
    public float Forward, Yaw;
    public BossChoice(int action, int point = 0, float forward = 0f, float yaw = 0f) { Action = action; Point = point; Forward = forward; Yaw = yaw; }
}

// Luật do lớp điều khiển giữ. Cả ML lẫn FSM chỉ được chọn trong phần luật cho phép.
public interface IBossRules
{
    int ActionCount { get; }
    int PointCount { get; }
    bool CanAction(int action);
    bool CanPoint(int point);
}

// Chiến thuật viết tay: luôn có mặt và luôn trả lời ngay trong frame được hỏi.
public interface IBossTactics
{
    BossChoice Decide(IBossRules rules, bool mustAttack);
}
