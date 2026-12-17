using UnityEngine;

// FSM dự phòng của Hộ vệ Đá: giữ lối đánh gốc (sát người thì quét, tầm trung thì nện, xa thì đuổi),
// thêm vòng ngang quanh An trong lúc chờ đòn.
public class StoneGuardianFSM : MonoBehaviour, IBossTactics
{
    [SerializeField] private StoneGuardian guardian;
    private float side = 1f, sideUntil;

    public BossChoice Decide(IBossRules rules, bool mustAttack)
    {
        if (Time.time > sideUntil) { side = Random.value < 0.5f ? -1f : 1f; sideUntil = Time.time + Random.Range(1.2f, 2.6f); }
        Vector3 d = guardian.Target.transform.position - guardian.transform.position;
        d.y = 0f;
        float distance = d.magnitude;
        if (distance <= guardian.SweepRange && rules.CanAction(StoneGuardian.SweepAction)) return new BossChoice(StoneGuardian.SweepAction);
        if (distance <= guardian.SlamRange && rules.CanAction(StoneGuardian.SlamAction)) return new BossChoice(StoneGuardian.SlamAction);
        return new BossChoice(StoneGuardian.Move, 0, distance > guardian.SweepRange * 0.8f ? 1f : 0f, distance < guardian.SlamRange ? side * 0.6f : 0f);
    }
}
