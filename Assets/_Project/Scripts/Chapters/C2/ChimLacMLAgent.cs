using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.InputSystem;

// Chim Lạc (ChimLacElite): đúng 15 quan sát, một nhánh 5 hành động {bay cột 0, 1, 2, quạt gió, lao}.
// Chỉ được hỏi sau khi đậu hoặc phục xong trên sàn, không hỏi theo nhịp đều.
public class ChimLacMLAgent : BossPolicyAgent
{
    private const float Span = 18f;
    [SerializeField] private BossChimLac boss;

    protected override IBossRules Rules => boss;
    protected override bool HasPointBranch => false;

    public override void CollectObservations(VectorSensor sensor)
    {
        if (Closing(sensor, 15)) return;
        IBossFoe foe = boss.Foe;
        Vector3 an = boss.Target != null ? boss.Target.transform.position : boss.transform.position;
        Vector3 to = an - boss.transform.position;
        // 1–3 vị trí tương đối của An.
        sensor.AddObservation(Finite(Mathf.Clamp(to.x / Span, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp(to.y / Span, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp(to.z / Span, -1f, 1f)));
        // 4–6 An trên Cột Gió, tiến độ soi đèn, đang lộn.
        sensor.AddObservation(foe != null && foe.OnWindColumn ? 1f : 0f);
        sensor.AddObservation(Finite(boss.FocusRatio));
        sensor.AddObservation(foe != null && foe.Dodging ? 1f : 0f);
        // 7–9 góc lệch giữa hướng nhìn của An và từng cột đậu.
        for (int i = 0; i < 3; i++) sensor.AddObservation(Finite(LookAngle(foe, an, boss.PerchPosition(i)) / 180f));
        // 10–12 cột đang đậu; 13–15 máu, pha hai, thời gian hồi.
        for (int i = 0; i < 3; i++) sensor.AddObservation(boss.PerchIndex == i ? 1f : 0f);
        sensor.AddObservation(Finite(boss.HealthRatio));
        sensor.AddObservation(boss.Enraged ? 1f : 0f);
        sensor.AddObservation(Finite(boss.CooldownCode));
    }

    public static float LookAngle(IBossFoe foe, Vector3 from, Vector3 perch)
    {
        if (foe == null) return 180f;
        Vector3 d = perch - from;
        d.y = 0f;
        return d.sqrMagnitude < 0.01f ? 0f : Vector3.Angle(foe.LookDirection, d);
    }

    // Lái tay để thử luật: phím 1–3 bay cột, 4 quạt gió, 5 lao. Không bấm thì chọn việc đầu tiên hợp lệ.
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<int> act = actionsOut.DiscreteActions;
        for (int i = 0; i < 5; i++) if (boss.CanAction(i)) { act[0] = i; break; }
        Keyboard k = Keyboard.current;
        if (k == null) return;
        var keys = new[] { k.digit1Key, k.digit2Key, k.digit3Key, k.digit4Key, k.digit5Key };
        for (int i = 0; i < 5; i++) if (keys[i].isPressed && boss.CanAction(i)) act[0] = i;
    }
}
