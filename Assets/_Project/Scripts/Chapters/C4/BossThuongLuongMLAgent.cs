using Unity.MLAgents.Sensors;
using UnityEngine;

// Bộ chọn chiêu PPO của Thuồng Luồng: 16 quan sát, nhánh chiêu 4, nhánh điểm trồi 3 (hồ sơ mục Hybrid AI).
public class BossThuongLuongMLAgent : BossPolicyAgent
{
    [SerializeField] private BossThuongLuong boss;

    protected override IBossRules Rules => boss;

    public override void CollectObservations(VectorSensor sensor)
    {
        Vector3 an = boss.Target != null ? boss.Target.transform.position - boss.ArenaCenter : Vector3.forward;
        an.y = 0f;
        Vector3 around = an.sqrMagnitude > 0.01f ? an.normalized : Vector3.forward;
        Vector3 to = boss.ArenaCenter + an - boss.transform.position;
        to.y = 0f;
        sensor.AddObservation(Finite(around.z));
        sensor.AddObservation(Finite(around.x));
        sensor.AddObservation(Finite(Mathf.Clamp01(to.magnitude / 20f)));
        sensor.AddObservation(Finite(Mathf.Clamp01(an.magnitude / 10f)));
        sensor.AddObservation(boss.WaterLow ? 1f : 0f);
        sensor.AddObservation(Finite(Mathf.Clamp01(boss.ShrineCooldown / 10f)));
        sensor.AddObservation(Finite(boss.Health / boss.MaxHealth));
        sensor.AddObservation(boss.Enraged ? 1f : 0f);
        for (int i = 0; i < 3; i++) sensor.AddObservation(boss.Point == i ? 1f : 0f);
        sensor.AddObservation(boss.UnhitRatio);
        for (int i = 1; i <= 3; i++) sensor.AddObservation(boss.CooldownRatio(i));
        sensor.AddObservation(boss.IsSubmerged ? 1f : 0f);
    }
}
