using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.MLAgents;
using UnityEngine;

// Một sân huấn luyện: dựng lại trùm, bot và sân ở đầu mỗi lượt; đổi kết quả trận thành thưởng phạt theo hồ sơ.
// Cũng dùng để đo KPI của hai bộ chọn chiêu (PPO/FSM) trên cùng một sân và cùng một bot.
[DefaultExecutionOrder(-900)]
public class BossTrainingArena : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private BossRetDa retDa;
    [SerializeField] private BossThuongLuong thuongLuong;
    [SerializeField] private TrainingTide tide;
    [SerializeField] private BossTrainingBot bot;
    [SerializeField] private float episodeSeconds = 90f;

    [Header("Đo KPI (không huấn luyện)")]
    [Tooltip("Lớn hơn 0: chạy đủ số trận cho tới khi trùm gục rồi ghi báo cáo; An được hồi máu khi hết máu và đếm số lần.")]
    [SerializeField] private int evaluateMatches;
    [SerializeField] private string reportPath;

    private const float Hit = 1f, GoodPlace = 0.25f, Miss = -0.35f, HurtWhileOpen = -0.5f, Defeat = -1f, StepCost = -0.002f;
    private static readonly List<BossTrainingArena> Arenas = new List<BossTrainingArena>();

    private BossBase boss;
    private BossHybridBrain brain;
    private EnemyHealth health;
    private float began, lastHealth, stepTimer, openedAt = -1f;
    private bool open, running, finished;

    // Số liệu.
    private readonly int[] uses = new int[4];
    private readonly List<float> opens = new List<float>(), lengths = new List<float>();
    private int hits, attacks, botDown, stuckTriggers;
    private float worstDecision;

    private void Awake()
    {
        // Cảnh huấn luyện không có phiên chơi, menu hay âm thanh.
        if (AppRoot.Instance != null) DestroyImmediate(AppRoot.Instance.gameObject);
        Arenas.RemoveAll(a => a == null);
        Arenas.Add(this);
        worldState.TryAdd(StateSet.Abilities, WorldIds.AbilityEarth);
        worldState.TryAdd(StateSet.BossTools, WorldIds.ToolAnNuiLon);
        boss = retDa != null ? (BossBase)retDa : thuongLuong;
        brain = retDa != null ? retDa.Brain : thuongLuong.Brain;
        health = boss.GetComponent<EnemyHealth>();
        // Mỗi khung hình tiến đúng 1/30 giây game, chạy nhanh bao nhiêu máy cho phép.
        Time.captureFramerate = 30;
        Application.runInBackground = true;
    }

    private void OnDestroy() { Arenas.Remove(this); if (Arenas.Count == 0) Time.captureFramerate = 0; }

    private void Start()
    {
        if (retDa != null)
        {
            retDa.AttackEnded += OnAttack;
            retDa.HoleChosen += OnHole;
            retDa.StateChanged += s => { if (s == BossRetDa.RetState.Stuck || s == BossRetDa.RetState.Recovery) Window(s == BossRetDa.RetState.Stuck); };
        }
        else
        {
            thuongLuong.AttackEnded += OnAttack;
            thuongLuong.PointChosen += OnPoint;
            thuongLuong.StateChanged += s => { if (s == BossThuongLuong.LuongState.Recovery) { open = false; opens.Add(thuongLuong.LastStrandedTime); } };
        }
        health.Changed += OnBossHealth;
        health.Died += OnBossDied;
        bot.Vitals.Died += OnBotDied;
        if (brain.Training) brain.Agent.EpisodeBegan += Begin; else Begin();
    }

    private void Begin()
    {
        if (tide != null) tide.ResetTide();
        if (retDa != null) for (int i = 0; i < 4; i++) retDa.Tile(i).Lower();
        bot.ResetBot();
        open = false;
        openedAt = -1f;
        boss.BeginTraining(bot.Vitals);
        lastHealth = health.Current;
        began = Time.time;
        stepTimer = 0f;
        running = true;
    }

    private void Reward(float value) { if (brain.Training) brain.Agent.AddReward(value); }

    private void FixedUpdate()
    {
        if (!running) return;
        stepTimer += Time.fixedDeltaTime;
        if (stepTimer >= brain.DecisionInterval) { stepTimer -= brain.DecisionInterval; Reward(StepCost); }
        if (thuongLuong != null && thuongLuong.IsVulnerable && !open) { open = true; stuckTriggers++; }
        if (evaluateMatches > 0) { worstDecision = Mathf.Max(worstDecision, brain.LastDecisionMs); if (Time.time - began > 600f) Finish(false); return; }
        if (Time.time - began >= episodeSeconds) { running = false; brain.Agent.EpisodeInterrupted(); }
    }

    private void Window(bool on)
    {
        if (on) { openedAt = Time.time; stuckTriggers++; }
        else if (openedAt >= 0f) { opens.Add(Time.time - openedAt); openedAt = -1f; }
    }

    private void OnAttack(int action, bool hit)
    {
        uses[action]++;
        attacks++;
        if (hit) hits++;
        Reward(hit ? Hit : Miss);
        if (!brain.Training) return;
        StatsRecorder stats = Academy.Instance.StatsRecorder;
        stats.Add("Boss/HitRate", hit ? 1f : 0f);
        for (int i = 1; i < 4; i++) stats.Add("Boss/Use" + i, action == i ? 1f : 0f);
    }

    // Hang tốt: làn lao đi qua gần An và ô đất trước hang chưa nâng.
    private void OnHole(int hole)
    {
        Vector3 d = bot.transform.position - retDa.HolePosition(hole);
        if (Mathf.Abs(Vector3.Dot(d, Vector3.Cross(Vector3.up, retDa.HoleForward(hole)))) < 2.5f && retDa.TileLevel(hole) == 0) Reward(GoodPlace);
    }

    // Điểm trồi tốt: gần An hơn điểm còn lại có thể chọn, tức là đón đầu An trên lối vòng.
    private void OnPoint(int point)
    {
        float chosen = Distance(point);
        for (int i = 0; i < thuongLuong.PointCount; i++) if (i != point && thuongLuong.CanPoint(i) && Distance(i) < chosen) return;
        Reward(GoodPlace);
    }

    private float Distance(int point)
    {
        Vector3 d = bot.transform.position - thuongLuong.PointPosition(point);
        d.y = 0f;
        return d.magnitude;
    }

    private void OnBossHealth()
    {
        if (running && health.Current < lastHealth) Reward(HurtWhileOpen);
        lastHealth = health.Current;
    }

    private void OnBossDied(EnemyHealth _)
    {
        if (!running) return;
        Reward(Defeat);
        if (evaluateMatches > 0) { Finish(true); return; }
        running = false;
        brain.Agent.EndEpisode();
    }

    private void OnBotDied()
    {
        if (!running) return;
        botDown++;
        if (evaluateMatches > 0) { StartCoroutine(Revive()); return; }
        running = false;
        // An gục thì lớp điều khiển dừng giữa đòn, không kịp báo AttackEnded: thưởng cho cú trúng cuối ở đây.
        Reward(Hit);
        StartCoroutine(EndLater());
    }

    private System.Collections.IEnumerator EndLater() { yield return null; brain.Agent.EndEpisode(); }
    private System.Collections.IEnumerator Revive() { yield return null; bot.Vitals.RestoreFull(); }

    // ------------------------------------------------------------ báo cáo KPI
    private void Finish(bool won)
    {
        running = false;
        lengths.Add(won ? Time.time - began : -1f);
        int total = 0;
        foreach (BossTrainingArena a in Arenas) total += a.lengths.Count;
        if (total >= evaluateMatches) { if (!finished) Report(); foreach (BossTrainingArena a in Arenas) a.finished = true; return; }
        StartCoroutine(Again());
    }

    private System.Collections.IEnumerator Again() { yield return new WaitForSeconds(1f); if (!finished) Begin(); }

    private void Report()
    {
        int h = 0, n = 0, down = 0, ml = 0, fsm = 0, lost = 0, matches = 0, triggers = 0; int[] u = new int[4]; float sum = 0f, min = 999f, max = 0f, o0 = 99f, o1 = 0f, worst = 0f; int windows = 0;
        foreach (BossTrainingArena a in Arenas)
        {
            h += a.hits; n += a.attacks; down += a.botDown; ml += a.brain.MlDecisions; fsm += a.brain.FallbackDecisions; worst = Mathf.Max(worst, a.worstDecision); triggers += a.stuckTriggers;
            for (int i = 0; i < 4; i++) u[i] += a.uses[i];
            foreach (float s in a.lengths) { matches++; if (s < 0f) { lost++; continue; } sum += s; min = Mathf.Min(min, s); max = Mathf.Max(max, s); }
            foreach (float s in a.opens) { windows++; o0 = Mathf.Min(o0, s); o1 = Mathf.Max(o1, s); }
        }
        var c = CultureInfo.InvariantCulture; var b = new StringBuilder();
        b.AppendLine($"tran={matches} khong_xong={lost} thoi_gian_tb={(sum / Mathf.Max(1, matches - lost)).ToString("0.0", c)} min={min.ToString("0.0", c)} max={max.ToString("0.0", c)}");
        b.AppendLine($"don={n} trung={h} ti_le_trung={(100f * h / Mathf.Max(1, n)).ToString("0.0", c)}% chieu1={(100f * u[1] / Mathf.Max(1, n)).ToString("0.0", c)}% chieu2={(100f * u[2] / Mathf.Max(1, n)).ToString("0.0", c)}% chieu3={(100f * u[3] / Mathf.Max(1, n)).ToString("0.0", c)}%");
        b.AppendLine($"cua_so_ho={windows}/{triggers} ngan_nhat={o0.ToString("0.000", c)} dai_nhat={o1.ToString("0.000", c)} an_het_mau={down} quyet_dinh_ml={ml} quyet_dinh_fsm={fsm} quyet_dinh_cham_nhat_ms={worst.ToString("0.00", c)}");
        Debug.Log("KPI " + b);
        if (!string.IsNullOrEmpty(reportPath)) File.WriteAllText(reportPath, b.ToString());
    }
}
