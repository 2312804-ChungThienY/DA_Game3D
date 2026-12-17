using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.MLAgents;
using UnityEngine;

// Một sân huấn luyện độc lập cho Hộ Vệ Đá hoặc Chim Lạc: đầu lượt dựng lại trùm và bot, trong lượt đổi kết quả thành
// thưởng phạt đúng bảng của hồ sơ. Đặt Evaluate Matches > 0 để đo PPO và FSM trên cùng sân, cùng bot (không huấn luyện).
// Không ghi save, không chạy cốt truyện.
[DefaultExecutionOrder(-900)]
public class EliteTrainingArena : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private StoneGuardian guardian;
    [SerializeField] private BossChimLac chim;
    [SerializeField] private EliteTrainingBot bot;
    [SerializeField] private float episodeSeconds = 90f;
    [SerializeField] private int evaluateMatches;
    [SerializeField] private string reportPath;

    private static readonly List<EliteTrainingArena> Arenas = new List<EliteTrainingArena>();
    private static bool reported;
    private BossBase boss;
    private BossHybridBrain brain;
    private EnemyHealth health;
    private float began, lastHealth, stepTimer;
    private bool running, whiffPaid, attempt, evadePaid, wasLit;
    private int lastAction = -1, repeats;

    private readonly int[] uses = new int[5];
    private readonly List<float> lengths = new List<float>();
    private int hits, attacks, attempts, evades, stuns, wins, losses, gustCuts;
    private float lateral, travelled;

    private void Awake()
    {
        if (AppRoot.Instance != null) DestroyImmediate(AppRoot.Instance.gameObject);
        Arenas.RemoveAll(a => a == null);
        if (Arenas.Count == 0) reported = false;
        Arenas.Add(this);
        boss = guardian != null ? (BossBase)guardian : chim;
        brain = guardian != null ? guardian.Brain : chim.Brain;
        health = boss.GetComponent<EnemyHealth>();
        Time.captureFramerate = 30;
        Application.runInBackground = true;
    }

    private void OnDestroy() { Arenas.Remove(this); if (Arenas.Count == 0) Time.captureFramerate = 0; }

    private void Start()
    {
        if (guardian != null)
        {
            guardian.AttackResolved += OnStrike;
            guardian.AttackBegan += a => { uses[a]++; whiffPaid = false; };
            guardian.Stunned += () => { stuns++; Reward(-0.5f); };
            guardian.Bumped += () => Reward(-0.05f);
        }
        else
        {
            chim.Chosen += OnChosen;
            chim.DiveResolved += hit => { attacks++; if (hit) { hits++; Reward(1f); } else Reward(-0.4f); Stat("Elite/HitRate", hit ? 1f : 0f); };
            chim.GustHit += seconds => { if (seconds > 0.5f) { gustCuts++; Reward(0.6f); } Stat("Elite/GustCut", seconds > 0.5f ? 1f : 0f); };
            chim.FocusStunned += () => { stuns++; Reward(-1.2f); };
        }
        health.Changed += OnBossHealth;
        health.Died += _ => End(true);
        bot.Vitals.Died += () => End(false);
        if (brain.Training) brain.Agent.EpisodeBegan += Begin; else Begin();
    }

    private void Begin()
    {
        bot.Stage = guardian != null && brain.Training ? Mathf.RoundToInt(Academy.Instance.EnvironmentParameters.GetWithDefault("stone_stage", 1f)) : 1;
        bot.ResetBot();
        boss.BeginTraining(bot.Vitals);
        lastHealth = health.Current;
        began = Time.time;
        stepTimer = 0f;
        attempt = evadePaid = wasLit = false;
        whiffPaid = true;
        lastAction = -1;
        repeats = 0;
        running = true;
    }

    private void Reward(float value) { if (running && brain.Training) brain.Agent.AddReward(value); }
    private void Stat(string name, float value) { if (brain.Training) Academy.Instance.StatsRecorder.Add(name, value); }

    private void FixedUpdate()
    {
        if (!running) return;
        if (guardian != null)
        {
            stepTimer += Time.fixedDeltaTime;
            if (stepTimer >= brain.DecisionInterval) { stepTimer -= brain.DecisionInterval; Reward(-0.001f); }
            lateral += Mathf.Abs(guardian.LocalVelocity.x) * Time.fixedDeltaTime;
            travelled += guardian.LocalVelocity.magnitude * Time.fixedDeltaTime;
        }
        WatchLight();
        if (Time.time - began < (evaluateMatches > 0 ? 300f : episodeSeconds)) return;
        if (evaluateMatches > 0) { Close(-1f); return; }
        running = false;
        Stat("Elite/MatchSeconds", episodeSeconds);
        brain.Agent.EpisodeInterrupted();
    }

    // Thoát đèn: An vẫn đang soi nhưng trùm đã ra khỏi nón 90° hoặc khuất sau trụ khi tiến độ đã quá nửa giây.
    private void WatchLight()
    {
        if (guardian == null) return;
        if (!bot.Focusing) { attempt = evadePaid = wasLit = false; return; }
        EnemyLanternReceiver light = guardian.Lantern;
        Vector3 to = guardian.transform.position - bot.transform.position;
        to.y = 0f;
        bool lit = Vector3.Angle(bot.LookDirection, to) <= 45f &&
                   !Physics.Linecast(bot.transform.position + Vector3.up * 1.3f, light.AimPoint.position, 1 << 3, QueryTriggerInteraction.Ignore);
        if (lit && light.FocusProgress >= 0.5f) { if (!attempt) { attempt = true; attempts++; } wasLit = true; }
        else if (!lit && wasLit && !evadePaid && !light.IsStunned && light.FocusProgress < 1f)
        {
            evadePaid = true;
            evades++;
            Reward(0.25f);
            Stat("Elite/FocusEvade", 1f);
        }
    }

    private void OnStrike(int action, bool hit, bool busy)
    {
        attacks++;
        if (hit) { hits++; Reward(1f); if (busy) Reward(0.15f); }
        Stat("Elite/HitRate", hit ? 1f : 0f);
        Stat("Elite/UseSlam", action == StoneGuardian.SlamAction ? 1f : 0f);
    }

    private void OnChosen(int action, bool stay)
    {
        uses[action]++;
        repeats = action == lastAction ? repeats + 1 : 1;
        lastAction = action;
        if (stay || repeats > 2) Reward(-0.15f);
        else if (action < 3 && bot.OnWindColumn && ChimLacMLAgent.LookAngle(bot, bot.transform.position, chim.PerchPosition(action)) > 45f) { evades++; Reward(0.3f); }
        if (action < 3 && bot.OnWindColumn) attempts++;
        for (int i = 0; i < 5; i++) Stat("Elite/Use" + i, i == action ? 1f : 0f);
    }

    // Bị chém trong lúc hồi thế sau đòn trượt: phạt một lần mỗi đòn.
    private void OnBossHealth()
    {
        if (running && guardian != null && health.Current < lastHealth && guardian.WhiffRecovery && !whiffPaid) { whiffPaid = true; Reward(-0.5f); }
        lastHealth = health.Current;
    }

    private void End(bool bossDown)
    {
        if (!running) return;
        if (bossDown && guardian != null) Reward(-1f);
        if (bossDown) losses++; else wins++;
        Stat("Elite/MatchSeconds", Time.time - began);
        Stat("Elite/BossWins", bossDown ? 0f : 1f);
        if (evaluateMatches > 0) { Close(Time.time - began); return; }
        running = false;
        StartCoroutine(EndLater());
    }

    // Trùm đang ở giữa coroutine: đợi hết khung rồi mới dựng lại lượt.
    private IEnumerator EndLater() { yield return null; brain.Agent.EndEpisode(); }

    // ------------------------------------------------------------ báo cáo so sánh PPO và FSM
    private void Close(float seconds)
    {
        running = false;
        lengths.Add(seconds);
        int total = 0;
        foreach (EliteTrainingArena a in Arenas) total += a.lengths.Count;
        if (total >= evaluateMatches) { if (!reported) { reported = true; Report(); } }
        else StartCoroutine(Again());
    }

    private IEnumerator Again() { yield return new WaitForSeconds(0.5f); if (!reported) Begin(); }

    private void Report()
    {
        int h = 0, n = 0, at = 0, ev = 0, st = 0, w = 0, l = 0, ml = 0, fsm = 0, cut = 0, timeouts = 0; float sum = 0f, lat = 0f, trav = 0f; var u = new int[5]; var times = new List<float>();
        foreach (EliteTrainingArena a in Arenas)
        {
            h += a.hits; n += a.attacks; at += a.attempts; ev += a.evades; st += a.stuns; w += a.wins; l += a.losses; cut += a.gustCuts; lat += a.lateral; trav += a.travelled;
            ml += a.brain.MlDecisions; fsm += a.brain.FallbackDecisions;
            for (int i = 0; i < 5; i++) u[i] += a.uses[i];
            foreach (float s in a.lengths) { if (s < 0f) { timeouts++; continue; } times.Add(s); sum += s; }
        }
        times.Sort();
        CultureInfo c = CultureInfo.InvariantCulture; var b = new StringBuilder();
        string P(float x, float y) => (100f * x / Mathf.Max(1f, y)).ToString("0.0", c) + "%";
        b.AppendLine($"tran={times.Count + timeouts} qua_gio={timeouts} trum_thang={w} an_thang={l} ti_le_an_thang={P(l, w + l)} dai_tb={(sum / Mathf.Max(1, times.Count)).ToString("0.0", c)}s trung_vi={(times.Count > 0 ? times[times.Count / 2] : 0f).ToString("0.0", c)}s");
        b.AppendLine($"don={n} trung={h} ti_le_trung={P(h, n)} soi_den={at} thoat_den={ev} ti_le_thoat={P(ev, at)} choang={st} gio_cat_den={cut} buoc_ngang={P(lat, trav)}");
        b.AppendLine($"chon={string.Join("/", u)} quyet_dinh_ml={ml} quyet_dinh_fsm={fsm}");
        Debug.Log("KPI " + b);
        if (!string.IsNullOrEmpty(reportPath)) File.WriteAllText(reportPath, b.ToString());
    }
}
