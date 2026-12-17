using Unity.MLAgents.Sensors;
using UnityEngine;

// Bộ chọn chiêu PPO của Hắc Sương Vương: 20 quan sát, nhánh chiêu 6, nhánh hướng lướt 4.
public class BossHacSuongMLAgent : BossPolicyAgent
{
    public const int Size = 20;
    [SerializeField] private BossHacSuongVuong boss;

    protected override IBossRules Rules => boss;

    public override void CollectObservations(VectorSensor sensor)
    {
        if (Closing(sensor, Size)) return;
        Vector3 to = boss.Target != null ? boss.Target.transform.position - boss.transform.position : Vector3.zero;
        float height = to.y;
        to.y = 0f;
        Vector3 mid = boss.transform.position - boss.ArenaCenter;
        sensor.AddObservation(Finite(Mathf.Clamp(to.x / 18f, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp(to.z / 18f, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp01(to.magnitude / 18f)));
        sensor.AddObservation(Finite(to.sqrMagnitude > 0.01f ? Vector3.SignedAngle(boss.transform.forward, to, Vector3.up) / 180f : 0f));
        sensor.AddObservation(Finite(Mathf.Clamp(height / 5f, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp(mid.x / 12f, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp(mid.z / 12f, -1f, 1f)));
        sensor.AddObservation(Finite(boss.Health / boss.MaxHealth));
        sensor.AddObservation(boss.PhaseTwo ? 1f : 0f);
        for (int i = 1; i < 6; i++) sensor.AddObservation(Finite(boss.CooldownRatio(i)));
        IBossFoe foe = boss.Foe;
        sensor.AddObservation(foe != null && foe.Focusing ? 1f : 0f);
        sensor.AddObservation(foe != null && foe.Slashing ? 1f : 0f);
        sensor.AddObservation(foe != null && (foe.OnWindColumn || foe.Hovering) ? 1f : 0f);
        sensor.AddObservation(Finite(boss.FocusProgress));
        sensor.AddObservation(boss.StunImmune ? 1f : 0f);
        sensor.AddObservation(boss.HasClones ? 1f : 0f);
    }
}
