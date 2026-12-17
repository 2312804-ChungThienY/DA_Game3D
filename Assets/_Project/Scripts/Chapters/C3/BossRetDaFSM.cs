using UnityEngine;

// Chiến thuật dự phòng của Rết Đá khi không dùng được mạng PPO: luật viết tay đơn giản, luôn trả lời ngay.
public class BossRetDaFSM : MonoBehaviour, IBossTactics
{
    [SerializeField] private BossRetDa boss;
    [SerializeField, Range(0f, 1f)] private float repositionChance = 0.2f;

    public BossChoice Decide(IBossRules rules, bool mustAttack)
    {
        // Hang: ưu tiên làn lao đi gần An và chưa bị chặn.
        int hole = -1;
        float best = float.MaxValue;
        for (int i = 0; i < rules.PointCount; i++)
        {
            if (!rules.CanPoint(i)) continue;
            float score = Mathf.Abs(boss.HolePosition(i).z - boss.Target.transform.position.z) + boss.TileLevel(i) * 4f + Random.Range(0f, 5f);
            if (score < best) { best = score; hole = i; }
        }
        if (hole < 0) hole = 0;

        bool slam = rules.CanAction(BossRetDa.ActSlam), sweep = rules.CanAction(BossRetDa.ActSweep), move = rules.CanAction(BossRetDa.ActMove);
        int action = BossRetDa.ActDive;
        if (move && !mustAttack && Random.value < repositionChance) action = BossRetDa.ActMove;
        else if (slam && sweep) action = boss.TargetDistance < 3.2f ? BossRetDa.ActSweep : BossRetDa.ActSlam;
        else if (slam) action = BossRetDa.ActSlam;
        else if (sweep) action = BossRetDa.ActSweep;
        else if (move && !mustAttack && boss.TargetDistance > 5f) action = BossRetDa.ActMove;
        else if (!rules.CanAction(BossRetDa.ActDive) && move) action = BossRetDa.ActMove;
        return new BossChoice(action, hole);
    }
}
