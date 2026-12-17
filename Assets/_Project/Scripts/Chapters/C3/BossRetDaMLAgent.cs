using Unity.MLAgents.Sensors;
using UnityEngine;

// Bộ chọn chiêu PPO của Rết Đá: 18 quan sát, nhánh chiêu 4, nhánh hang 4 (hồ sơ mục Hybrid AI).
public class BossRetDaMLAgent : BossPolicyAgent
{
    [SerializeField] private BossRetDa boss;

    protected override IBossRules Rules => boss;

    public override void CollectObservations(VectorSensor sensor)
    {
        Vector3 to = boss.Target != null ? boss.Target.transform.position - boss.transform.position : Vector3.zero;
        to.y = 0f;
        sensor.AddObservation(Finite(Mathf.Clamp(to.x / 18f, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp(to.z / 18f, -1f, 1f)));
        sensor.AddObservation(Finite(Mathf.Clamp01(to.magnitude / 18f)));
        sensor.AddObservation(Finite(to.sqrMagnitude > 0.01f ? Vector3.SignedAngle(boss.transform.forward, to, Vector3.up) / 180f : 0f));
        sensor.AddObservation(Finite(boss.Health / boss.MaxHealth));
        sensor.AddObservation(boss.Enraged ? 1f : 0f);
        for (int i = 0; i < 4; i++) sensor.AddObservation(boss.TileLevel(i) * 0.5f);
        for (int i = 0; i < 4; i++) sensor.AddObservation(boss.ActiveHole == i ? 1f : 0f);
        for (int i = 1; i <= 3; i++) sensor.AddObservation(boss.CooldownRatio(i));
        sensor.AddObservation(boss.IsUnderground ? 1f : 0f);
    }
}
