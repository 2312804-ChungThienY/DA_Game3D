using UnityEngine;

// Chiến thuật dự phòng của Thuồng Luồng khi không dùng được mạng PPO: luật viết tay đơn giản, luôn trả lời ngay.
public class BossThuongLuongFSM : MonoBehaviour, IBossTactics
{
    [SerializeField] private BossThuongLuong boss;
    [SerializeField, Range(0f, 1f)] private float diveChance = 0.15f;

    public BossChoice Decide(IBossRules rules, bool mustAttack)
    {
        int point = -1, count = 0;
        for (int i = 0; i < rules.PointCount; i++)
            if (rules.CanPoint(i) && Random.Range(0, ++count) == 0) point = i;
        if (point < 0) point = 0;

        bool tail = rules.CanAction(BossThuongLuong.ActTail), cannon = rules.CanAction(BossThuongLuong.ActCannon), bite = rules.CanAction(BossThuongLuong.ActBite);
        int action = BossThuongLuong.ActDive;
        if (!mustAttack && rules.CanAction(BossThuongLuong.ActDive) && Random.value < diveChance) return new BossChoice(action, point);
        if (bite && (boss.TargetDistance < 5f || !cannon && !tail)) action = BossThuongLuong.ActBite;
        else if (tail && (!cannon || Random.value < 0.45f)) action = BossThuongLuong.ActTail;
        else if (cannon) action = BossThuongLuong.ActCannon;
        else if (tail) action = BossThuongLuong.ActTail;
        return new BossChoice(action, point);
    }
}
