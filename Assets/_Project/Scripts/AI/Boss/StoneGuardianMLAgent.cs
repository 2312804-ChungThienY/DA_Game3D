using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.InputSystem;

// Hộ Vệ Đá (StoneGuardianElite): đúng 12 quan sát + RayPerceptionSensor3D 7 tia/140°/15 m.
// Hành động: 2 trục liên tục (tiến–lùi, xoay–bước ngang) và 1 nhánh rời rạc {di chuyển, Quét, Nện}.
public class StoneGuardianMLAgent : BossPolicyAgent
{
    private const float ArenaLength = 46f, Immunity = 3f;
    [SerializeField] private StoneGuardian boss;

    protected override IBossRules Rules => boss;
    protected override bool HasPointBranch => false;
    protected override BossChoice Read(ActionBuffers actions) =>
        new BossChoice(actions.DiscreteActions[0], 0, actions.ContinuousActions[0], actions.ContinuousActions[1]);

    public override void CollectObservations(VectorSensor sensor)
    {
        if (Closing(sensor, 12)) return;
        IBossFoe foe = boss.Foe;
        Vector3 to = boss.Target != null ? boss.Target.transform.position - boss.transform.position : Vector3.zero;
        Vector3 flat = new Vector3(to.x, 0f, to.z);
        // 1–3 hướng tới An trong hệ trục của trùm; 4 khoảng cách; 5 đèn của An có rọi về phía trùm không.
        Vector3 local = boss.transform.InverseTransformDirection(to.normalized);
        sensor.AddObservation(Finite(local.x));
        sensor.AddObservation(Finite(local.y));
        sensor.AddObservation(Finite(local.z));
        sensor.AddObservation(Finite(Mathf.Clamp01(flat.magnitude / ArenaLength)));
        sensor.AddObservation(foe != null ? Finite(Vector3.Dot(foe.LookDirection, -flat.normalized)) : 0f);
        // 6–9 ánh đèn: tiến độ soi, bị yếu, bị choáng, thời gian miễn choáng còn lại.
        EnemyLanternReceiver light = boss.Lantern;
        sensor.AddObservation(Finite(light.FocusProgress));
        sensor.AddObservation(light.IsWeakened ? 1f : 0f);
        sensor.AddObservation(light.IsStunned ? 1f : 0f);
        sensor.AddObservation(Finite(Mathf.Clamp01(light.StunImmunityRemaining / Immunity)));
        // 10–11 trạng thái An gói trong hai số: dao; uống thuốc 1, soi đèn 0,5, không 0.
        sensor.AddObservation(foe != null && foe.Slashing ? 1f : 0f);
        sensor.AddObservation(foe == null ? 0f : foe.Healing ? 1f : foe.Focusing ? 0.5f : 0f);
        sensor.AddObservation(Finite(boss.HealthRatio));
    }

    // Lái tay để thử luật: WASD, phím 2 Quét, phím 3 Nện.
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;
        ActionSegment<float> axes = actionsOut.ContinuousActions;
        ActionSegment<int> act = actionsOut.DiscreteActions;
        axes[0] = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        axes[1] = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        act[0] = k.digit2Key.isPressed && boss.CanAction(1) ? 1 : k.digit3Key.isPressed && boss.CanAction(2) ? 2 : 0;
    }
}
