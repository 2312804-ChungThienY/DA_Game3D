#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using Unity.MLAgents.Policies;
using UnityEngine;

// Kiểm riêng bộ não lai của trùm C1/C2: "c1fsm"/"c2fsm" gỡ mạng rồi đánh hết trận bằng FSM,
// "c1die"/"c2die" để An gục giữa trận rồi hồi sinh. Ghi đè save: sao lưu trước khi chạy.
public partial class PlaytestBot
{
    private static bool loseModel, dieInArena, standStill;

    private IEnumerator BossCase(bool second, bool noModel, bool die, bool still = false)
    {
        loseModel = noModel; dieInArena = die; standStill = still;
        yield return second ? Route2Tail() : Route1Tail();
        loseModel = dieInArena = standStill = false;
    }

    // Gọi ngay sau khi cổng đấu trường khóa.
    private IEnumerator BeforeBoss(BossBase boss)
    {
        BossHybridBrain brain = boss.GetComponentInChildren<BossHybridBrain>();
        BehaviorParameters bp = brain.GetComponentInChildren<BehaviorParameters>(true);
        if (loseModel && bp.Model == null) Check(brain.Current == BossHybridBrain.Source.Fallback, $"Cảnh nạp không có ONNX: vào trận bằng FSM ({brain.FallbackReason})");
        else Check(brain.Current == BossHybridBrain.Source.MachineLearning, "Trùm vào trận bằng mạng PPO");
        if (loseModel && bp.Model != null)
        {
            // Setter của ML-Agents tự ném lỗi khi gán null, nên gỡ thẳng ở trường dữ liệu.
            typeof(BehaviorParameters).GetField("m_Model", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(bp, null);
            Log("Gỡ ONNX giữa trận");
        }
        if (standStill)
        {
            // An đứng yên 40 giây: trùm phải tự tìm tới và ra đòn đều.
            int hits = 0; float last = Vitals.CurrentHealth, far = 0f, t0 = Time.time, firstHit = -1f;
            while (Time.time - t0 < 40f)
            {
                if (Vitals.CurrentHealth < last) { hits++; if (firstHit < 0f) firstHit = Time.time - t0; Vitals.RestoreFull(); }
                last = Vitals.CurrentHealth;
                Vector3 d = boss.transform.position - Player.transform.position; d.y = 0f; far = Mathf.Max(far, d.magnitude);
                yield return null;
            }
            Log($"An đứng yên 40 giây: trúng {hits} đòn, đòn đầu sau {firstHit:0.0} giây, trùm xa nhất {far:0.0} m; não {brain.Current} {brain.FallbackReason}, ML {brain.MlDecisions}, FSM {brain.FallbackDecisions}");
            Check(hits >= 4, "Trùm chủ động tấn công khi An đứng yên");
            stopRoute = true; yield break;
        }
        if (!dieInArena) yield break;
        yield return WaitSeconds(6f);
        EnemyHealth hp = boss.GetComponent<EnemyHealth>();
        hp.TryTakeDamage(new DamageInfo(Player.gameObject, 30f, DamageTeam.Player));
        Log($"Trước khi gục: máu trùm {hp.Current:0}, ML {brain.MlDecisions}");
        Vitals.Kill();
        yield return WaitUntil(() => Session.State == GameSession.SessionState.Dead, 8f, "màn hình gục ngã"); if (Failed) yield break;
        yield return WaitSeconds(1f);
        Session.Respawn();
        yield return WaitSeconds(1f);
        yield return WaitPlaying(25f); yield return WaitSeconds(1f);
        boss = FindObjectsByType<BossBase>().First(b => b is StoneGuardian || b is BossChimLac); hp = boss.GetComponent<EnemyHealth>();
        Check(!boss.IsActive && Mathf.Approximately(hp.Current, hp.Max), $"Hồi sinh: trùm ngủ lại, đầy máu {hp.Current:0}/{hp.Max:0}");
        Check(!Find<ArenaGate>().IsLocked, "Hồi sinh: cổng đấu trường mở lại");
        Check(!Vitals.IsDead && Vitals.CurrentHealth > 0f, $"An sống lại tại {Player.transform.position}, máu {Vitals.CurrentHealth:0}");
        stopRoute = true;
    }
    private static bool stopRoute;

    private void BrainReport(BossBase boss)
    {
        BossHybridBrain b = boss.GetComponentInChildren<BossHybridBrain>(true);
        Log($"Bộ não: {b.Current} {b.FallbackReason}; quyết định ML {b.MlDecisions}, FSM {b.FallbackDecisions}, lần cuối {b.LastDecisionMs:0.00} ms");
        if (loseModel) Check(b.FallbackDecisions > 0, "Mất ONNX: FSM dự phòng đánh hết trận");
        else Check(b.MlDecisions > 0 && b.FallbackDecisions == 0, "Cả trận do mạng PPO quyết định");
    }

    private void CheckGlow(string pickup)
    {
        Transform t = FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(x => x.name == pickup);
        CollectibleGlow glow = t != null ? t.GetComponentInChildren<CollectibleGlow>() : null;
        Check(t != null && (glow == null || !glow.isActiveAndEnabled || !glow.IsShown), $"{pickup}: nhặt xong thì tắt linh quang");
    }

    private void CheckDoor(Vector3 closedL, Vector3 closedR)
    {
        Transform l = FindByName("Leaf_Left"), r = FindByName("Leaf_Right");
        float a = Vector3.Angle(closedL, l.right), b = Vector3.Angle(closedR, r.right);
        bool shown = l.GetComponentsInChildren<Renderer>().Any(x => x.enabled) && r.GetComponentsInChildren<Renderer>().Any(x => x.enabled);
        Check(a > 45f && b > 45f && shown, $"Cửa Đỉnh Tổ Chim xoay mở {a:0}° và {b:0}°, cánh cửa còn hiện");
    }
}
#endif
