using System.Collections;
using Unity.MLAgents;
using UnityEngine;

// Một sân huấn luyện PPO của Hắc Sương Vương: dựng lại trận ở đầu lượt và đổi kết quả đòn thành thưởng phạt.
[DefaultExecutionOrder(-900)]
public class HacSuongTrainingArena : MonoBehaviour
{
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private HacSuongTrainingBot bot;
    [SerializeField] private float episodeSeconds = 90f;

    private const float Hit = 1f, PoolHit = 0.2f, Miss = -0.35f, Stunned = -0.6f, Defeat = -1f, StepCost = -0.002f;
    private EnemyHealth health;
    private BossHybridBrain brain;
    private float began, stepTimer;
    private bool running;

    private void Awake()
    {
        if (AppRoot.Instance != null) DestroyImmediate(AppRoot.Instance.gameObject);
        health = boss.GetComponent<EnemyHealth>();
        brain = boss.Brain;
        // Mỗi khung hình tiến đúng 1/30 giây game, chạy nhanh bao nhiêu máy cho phép.
        Time.captureFramerate = 30;
        Application.runInBackground = true;
    }

    private void Start()
    {
        boss.AttackEnded += OnAttack;
        boss.HitPlayer += OnHit;
        boss.StateChanged += s => { if (running && s == BossHacSuongVuong.VuongState.Stun) Reward(Stunned); };
        health.Died += _ => { if (!running) return; running = false; Reward(Defeat); brain.Agent.EndEpisode(); };
        bot.Vitals.Died += () => { if (!running) return; running = false; Reward(Hit); StartCoroutine(EndLater()); };
        brain.Agent.EpisodeBegan += Begin;
    }

    private void Begin()
    {
        foreach (CorrosivePool p in FindObjectsByType<CorrosivePool>(FindObjectsSortMode.None))
            if ((p.transform.position - transform.position).sqrMagnitude < 400f) Destroy(p.gameObject);
        bot.ResetBot();
        boss.BeginTraining(bot.Vitals);
        began = Time.time;
        stepTimer = 0f;
        running = true;
    }

    private void Reward(float value) => brain.Agent.AddReward(value);

    private void FixedUpdate()
    {
        if (!running) return;
        stepTimer += Time.fixedDeltaTime;
        if (stepTimer >= brain.DecisionInterval) { stepTimer -= brain.DecisionInterval; Reward(StepCost); }
        if (Time.time - began >= episodeSeconds) { running = false; brain.Agent.EpisodeInterrupted(); }
    }

    // Vũng tà khí cắn từng nhịp nên thưởng nhỏ; đòn trúng trực tiếp được thưởng ở AttackEnded.
    private void OnHit()
    {
        if (running && boss.State is not (BossHacSuongVuong.VuongState.Quake or BossHacSuongVuong.VuongState.Beam or BossHacSuongVuong.VuongState.Storm)) Reward(PoolHit);
    }

    private void OnAttack(int action, bool hit)
    {
        StatsRecorder stats = Academy.Instance.StatsRecorder;
        for (int i = 1; i < 6; i++) stats.Add("Boss/Use" + i, action == i ? 1f : 0f);
        if (action is BossHacSuongVuong.ActCorrosion or BossHacSuongVuong.ActClones) return;
        stats.Add("Boss/HitRate", hit ? 1f : 0f);
        Reward(hit ? Hit : Miss);
    }

    private IEnumerator EndLater() { yield return null; brain.Agent.EndEpisode(); }
}
