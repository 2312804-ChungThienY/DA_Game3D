using UnityEngine;

// Chiến thuật dự phòng của Hắc Sương Vương khi không dùng được mạng PPO: chấm điểm từng chiêu theo khoảng cách và pha, luôn trả lời ngay.
public class BossHacSuongFSM : MonoBehaviour, IBossTactics
{
    [SerializeField] private BossHacSuongVuong boss;

    public BossChoice Decide(IBossRules rules, bool mustAttack)
    {
        float d = boss.TargetDistance, best = float.MinValue;
        int action = BossHacSuongVuong.ActMove;
        bool strike = false;
        for (int i = 1; i < rules.ActionCount; i++) strike |= rules.CanAction(i);
        for (int i = 0; i < rules.ActionCount; i++)
        {
            if (!rules.CanAction(i) || mustAttack && strike && i == BossHacSuongVuong.ActMove) continue;
            float score = Random.Range(0f, 1.2f);
            switch (i)
            {
                case BossHacSuongVuong.ActMove: score += d > 11f || d < 3f ? 1.2f : 0.2f; break;
                case BossHacSuongVuong.ActQuake: score += d < 6f ? 1.5f : 0.7f; break;
                case BossHacSuongVuong.ActBeam: score += d > 6f ? 1.6f : 0.6f; break;
                case BossHacSuongVuong.ActCorrosion: score += 0.9f; break;
                case BossHacSuongVuong.ActStorm: score += d < 8f ? 1.4f : 0.4f; break;
                case BossHacSuongVuong.ActClones: score += 1.8f; break;
            }
            if (score > best) { best = score; action = i; }
        }
        // Xa thì áp lại, sát quá thì lùi, còn lại lướt ngang để ra khỏi nón sáng của Đèn Sen.
        int point = d > 10f ? BossHacSuongVuong.Approach : d < 3.5f ? BossHacSuongVuong.Backstep : Random.Range(0, 2);
        if (!rules.CanPoint(point)) point = Random.Range(0, 2);
        return new BossChoice(action, point);
    }
}
