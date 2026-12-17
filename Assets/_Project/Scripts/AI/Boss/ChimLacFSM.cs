using UnityEngine;

// FSM dự phòng của Chim Lạc theo kịch bản gốc: một nửa số lượt quạt gió trước, sau đó lao;
// phục xong thì bay sang cột khác ngẫu nhiên.
public class ChimLacFSM : MonoBehaviour, IBossTactics
{
    [SerializeField] private BossChimLac boss;
    private bool gusted;

    public BossChoice Decide(IBossRules rules, bool mustAttack)
    {
        bool gust = rules.CanAction(BossChimLac.GustAction), dive = rules.CanAction(BossChimLac.DiveAction);
        if (gust && !gusted && Random.value < 0.5f) { gusted = true; return new BossChoice(BossChimLac.GustAction); }
        gusted = false;
        if (dive) return new BossChoice(BossChimLac.DiveAction);
        if (gust && mustAttack) return new BossChoice(BossChimLac.GustAction);
        int next = (boss.PerchIndex + Random.Range(1, 3)) % 3;
        for (int i = 0; i < 3; i++) if (rules.CanAction((next + i) % 3)) return new BossChoice((next + i) % 3);
        return new BossChoice(gust ? BossChimLac.GustAction : boss.PerchIndex);
    }
}
