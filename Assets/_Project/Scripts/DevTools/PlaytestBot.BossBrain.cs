#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using Unity.MLAgents.Policies;
using UnityEngine;

// Bộ não lai của hai trùm trong scene thật: ONNX chạy được, và từng đường hỏng đều rơi về FSM ngay trong lần hỏi đó.
public partial class PlaytestBot
{
    // Luật giả làm mọi câu trả lời của mạng thành sai, còn FSM vẫn hỏi được luật thật.
    private sealed class BrokenRules : IBossRules
    {
        private readonly IBossRules real;
        public BrokenRules(IBossRules rules) => real = rules;
        public int ActionCount => 0;
        public int PointCount => real.PointCount;
        public bool CanAction(int action) => real.CanAction(action);
        public bool CanPoint(int point) => real.CanPoint(point);
    }

    private IEnumerator BossBrain(bool chapter4)
    {
        chapterTag = chapter4 ? "c4" : "c3";
        if (chapter4) WriteChapter4Save("c4_cp_arena", true); else WriteChapter3Save("c3_cp_arena", true);
        yield return WaitUntil(() => AppRoot.Instance != null && Session.State == GameSession.SessionState.MainMenu, 20f, "Main Menu");
        ClickButton("BTN_Continue");
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        BossHybridBrain brain = Find<BossHybridBrain>();
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        FieldInfo rulesField = typeof(BossHybridBrain).GetField("rules", hidden), idle = typeof(BossHybridBrain).GetField("sinceAttack", hidden),
            agentBoss = brain.Agent.GetType().GetField("boss", hidden);
        BehaviorParameters behavior = brain.Agent.GetComponent<BehaviorParameters>();
        IBossRules rules = (IBossRules)rulesField.GetValue(brain);
        var model = behavior.Model;
        object boss = agentBoss.GetValue(brain.Agent);
        Check(brain.Current == BossHybridBrain.Source.MachineLearning && behavior.BehaviorType == BehaviorType.InferenceOnly && model != null, $"Dùng ONNX {(model ? model.name : "—")}, Inference Only");

        bool Valid() => rules.CanAction(brain.Answer.Action) && rules.CanPoint(brain.Answer.Point);
        int fsm = brain.FallbackDecisions;
        brain.Ask();
        Check(brain.FallbackDecisions == fsm && Valid(), $"Suy luận đúng luật trong {brain.LastDecisionMs:0.00} ms");

        // 1. Lỗi trong lúc suy luận.
        agentBoss.SetValue(brain.Agent, null);
        brain.Ask();
        agentBoss.SetValue(brain.Agent, boss);
        Check(brain.Current == BossHybridBrain.Source.Fallback && brain.FallbackDecisions == ++fsm && Valid(), $"Lỗi suy luận: FSM trả lời ngay trong lần hỏi đó ({brain.LastDecisionMs:0.00} ms)");
        brain.ResetBrain();
        Check(brain.Current == BossHybridBrain.Source.MachineLearning, "Vào trận lại thì dùng lại ONNX");

        // 2. Trả lời sai hai lần liền.
        rulesField.SetValue(brain, new BrokenRules(rules));
        brain.Ask();
        bool once = brain.Current == BossHybridBrain.Source.MachineLearning && brain.FallbackDecisions == ++fsm && Valid();
        brain.Ask();
        rulesField.SetValue(brain, rules);
        Check(once && brain.Current == BossHybridBrain.Source.Fallback && brain.FallbackDecisions == ++fsm && Valid(), "Sai lần 1: FSM thay riêng lượt đó; sai lần 2 liên tiếp: chuyển hẳn FSM");
        brain.ResetBrain();

        // 3. Đồng hồ canh.
        idle.SetValue(brain, 9.99f);
        brain.Tick(0.02f, false);
        Check(brain.Current == BossHybridBrain.Source.Fallback, "Quá 10 giây không ra đòn thì chuyển FSM");
        brain.ResetBrain();

        // 4. Mất tệp ONNX, rồi đánh thật bằng FSM.
        // Gán thẳng trường dữ liệu: setter của ML-Agents tự báo lỗi khi Inference Only mà thiếu model.
        FieldInfo modelField = typeof(BehaviorParameters).GetField("m_Model", hidden);
        modelField.SetValue(behavior, null);
        brain.Ask();
        Check(brain.Current == BossHybridBrain.Source.Fallback && brain.FallbackDecisions == ++fsm && Valid(), "Model null: FSM trả lời ngay trong lần hỏi đó");
        if (chapter4) yield return C4EnterArena(); else yield return EnterArena();
        Vitals.RestoreFull();
        float hp = Vitals.CurrentHealth;
        int asked = brain.FallbackDecisions;
        yield return WaitUntil(() => Vitals.CurrentHealth < hp, 40f, "trùm dùng FSM vẫn đánh trúng An đứng yên");
        Check(brain.FallbackDecisions > asked, $"FSM đang đánh thay ({brain.FallbackReason})");

        // 5. Trả ONNX lại và đánh tiếp 40 giây: không được rơi về FSM.
        modelField.SetValue(behavior, model);
        brain.ResetBrain();
        int ml = brain.MlDecisions; fsm = brain.FallbackDecisions;
        float end = Time.time + 40f, slowest = 0f, frames = 0f, time = 0f;
        while (Time.time < end) { Vitals.RestoreFull(); slowest = Mathf.Max(slowest, brain.LastDecisionMs); frames++; time += Time.unscaledDeltaTime; yield return null; }
        Check(brain.MlDecisions - ml >= 6 && brain.FallbackDecisions == fsm, $"40 giây với ONNX: {brain.MlDecisions - ml} quyết định ML, {brain.FallbackDecisions - fsm} FSM, chậm nhất {slowest:0.00} ms, khung hình trung bình {time / frames * 1000f:0.0} ms");
    }

    // Chạy nhiều kịch bản trong một lượt Play: xong một kịch bản thì về Main Menu. Báo cáo gộp ở QueuePath.
    public static string QueuePath => System.IO.Path.Combine(Application.temporaryCachePath, "playtest_queue.txt");

    public static void RunQueue(string names)
    {
        System.IO.File.WriteAllText(QueuePath, "");
        GameObject go = new GameObject("PlaytestQueue");
        DontDestroyOnLoad(go);
        go.AddComponent<QueueRunner>().StartCoroutine(Queue(names.Split(','), go));
    }

    private sealed class QueueRunner : MonoBehaviour { }

    private static IEnumerator Queue(string[] names, GameObject owner)
    {
        int errors = 0;
        var seen = new System.Collections.Generic.HashSet<string>();
        Application.LogCallback count = (m, s, k) => { if (k != LogType.Log && k != LogType.Warning) { errors++; if (seen.Add(m)) System.IO.File.AppendAllText(QueuePath, "CONSOLE: " + m + "\n"); } };
        Application.logMessageReceived += count;
        foreach (string name in names)
        {
            errors = 0;
            System.IO.File.AppendAllText(QueuePath, "=== " + name + "\n");
            Run(name);
            while (!Finished) yield return null;
            System.IO.File.AppendAllText(QueuePath, Report + $"Lỗi Console: {errors}\n");
            yield return new WaitForSecondsRealtime(1f);
            InputReader.AutoPlay = null;
            Time.timeScale = 1f;
            if (AppRoot.Instance != null && Session.State != GameSession.SessionState.MainMenu) Session.ReturnToMainMenu();
            float until = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < until && Session.State != GameSession.SessionState.MainMenu) yield return null;
            yield return new WaitForSecondsRealtime(1f);
        }
        Application.logMessageReceived -= count;
        System.IO.File.AppendAllText(QueuePath, "HẾT HÀNG ĐỢI\n");
        Destroy(owner);
    }
}
#endif
