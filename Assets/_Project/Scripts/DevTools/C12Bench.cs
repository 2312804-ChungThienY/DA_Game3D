#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Đo khung hình C1/C2 trong bản Development Build: chạy game với tham số -c12bench <tệp kết quả>.
// Mỗi điểm: đặt An tại chỗ, quay camera 360° trong 6 giây; ghi trung vị và P95.
public sealed class C12Bench : MonoBehaviour
{
    static string output;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        string[] a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-c12bench");
        if (i < 0 || i + 1 >= a.Length) return;
        output = a[i + 1]; var go = new GameObject("C12Bench"); DontDestroyOnLoad(go); go.AddComponent<C12Bench>();
    }

    IEnumerator Start()
    {
        QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; Application.runInBackground = true; var log = new StringBuilder();
        log.AppendLine($"{SystemInfo.graphicsDeviceName} | {SystemInfo.processorType} | {Screen.width}x{Screen.height} | {QualitySettings.names[QualitySettings.GetQualityLevel()]} | Development Build");
        yield return new WaitForSecondsRealtime(4);
        // -c12quit <scene>[+tran][+anh]: chỉ nạp một màn rồi thoát, để thử lỗi lúc đóng game.
        string[] args = System.Environment.GetCommandLineArgs(); int q = System.Array.IndexOf(args, "-c12quit");
        if (q > 0)
        {
            string[] w = args[q + 1].Split('+'); SceneManager.LoadScene(w[0]); yield return new WaitForSecondsRealtime(10);
            if (w.Contains("anh")) { ScreenCapture.CaptureScreenshot(output + ".png"); yield return new WaitForSecondsRealtime(1); }
            if (w.Contains("tran")) yield return Fight(w[0], log, FindAnyObjectByType<PlayerMotor>(), false);
            if (w.Contains("menu")) { SceneManager.LoadScene("01_MainMenu"); yield return new WaitForSecondsRealtime(6); }
            if (w.Contains("grd")) { ((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline).gpuResidentDrawerMode = UnityEngine.Rendering.GPUResidentDrawerMode.Disabled; yield return new WaitForSecondsRealtime(.5f); }
            File.WriteAllText(output, log.ToString()); Application.Quit(); yield break;
        }
        yield return Scene("02_HangLinhMach", log, new[] { ("Khu1", new Vector3(0, .1f, 6)), ("Khu2", new Vector3(16, .1f, 62)), ("Khu3", new Vector3(-14, .1f, 138)), ("Khu4", new Vector3(27, .1f, 208)), ("Khu5", new Vector3(0, .1f, 284)), ("Them tho", new Vector3(0, 1.9f, 305)) });
        yield return Scene("03_GiengTroiChimLac", log, new[] { ("P1", new Vector3(0, .1f, 2)), ("P2", new Vector3(20, 5.1f, -1.5f)), ("P3", new Vector3(38, 13.1f, 14.4f)), ("P4", new Vector3(34, 18.1f, 29)), ("San", new Vector3(9, 18.1f, 29)), ("P5", new Vector3(-2, 18.1f, 29)) });
        yield return Scene("04_ThanhDaSonTinh", log, null); yield return Scene("05_SongNgamThuyTinh", log, null);
        File.WriteAllText(output, log.ToString()); Application.Quit();
    }

    IEnumerator Scene(string scene, StringBuilder log, (string, Vector3)[] points)
    {
        SceneManager.LoadScene(scene); yield return new WaitForSecondsRealtime(5);
        PlayerMotor motor; float limit = Time.realtimeSinceStartup + 60; while (!(motor = FindAnyObjectByType<PlayerMotor>()) && Time.realtimeSinceStartup < limit) yield return new WaitForSecondsRealtime(1);
        if (!motor) { log.AppendLine(scene + ": không nạp được"); yield break; }
        var all = new List<float>();
        var agents = FindObjectsByType<UnityEngine.AI.NavMeshAgent>();
        log.AppendLine($"{scene} NavMesh: {agents.Count(x => x.isOnNavMesh)}/{agents.Length} agent dang bat dung tren luoi{string.Concat(agents.Where(x => !x.isOnNavMesh).Select(x => " | " + x.name))}");
        points ??= new[] { ("Dau chuong", motor.transform.position) };
        foreach (var (name, p) in points)
        {
            var cc = motor.GetComponent<CharacterController>(); cc.enabled = false; motor.transform.position = p; cc.enabled = true; var cam = motor.GetComponent<PlayerCameraController>();
            yield return new WaitForSecondsRealtime(1.5f); var t = new List<float>(); float start = Time.realtimeSinceStartup; bool shot = false;
            while (Time.realtimeSinceStartup - start < 6f) { float k = (Time.realtimeSinceStartup - start) / 6f; cam.SetAngles(k * 360f, 8f); yield return null; t.Add(Time.unscaledDeltaTime * 1000f); if (!shot && k > .02f) { shot = true; ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(output), $"build_{scene.Substring(0, 2)}_{name.Replace(" ", "")}.png")); yield return null; yield return null; } }
            all.AddRange(t); log.AppendLine($"{scene} {name}: {Line(t)}");
        }
        log.AppendLine($"{scene} TONG: {Line(all)}"); File.WriteAllText(output, log.ToString());
        if (scene.StartsWith("02") || scene.StartsWith("03")) yield return Fight(scene, log, motor);
    }

    // Trùm chạy ONNX trong bản build: An đứng yên, hồi đầy máu liên tục, đo 25 giây.
    IEnumerator Fight(string scene, StringBuilder log, PlayerMotor motor, bool shots = true)
    {
        bool c1 = scene.StartsWith("02"); BossBase boss = FindObjectsByType<BossBase>().First(b => b is StoneGuardian || b is BossChimLac); var brain = boss.GetComponentInChildren<BossHybridBrain>(true); var an = motor.GetComponent<PlayerVitals>(); an.RestoreFull();
        var cc = motor.GetComponent<CharacterController>(); cc.enabled = false; motor.transform.position = c1 ? new Vector3(0, .1f, 283) : new Vector3(-2, 18.1f, 29); cc.enabled = true;
        Vector3 d = boss.transform.position - motor.transform.position; motor.GetComponent<PlayerCameraController>().SetAngles(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 8f); boss.Activate();
        var t = new List<float>(); float start = Time.realtimeSinceStartup, worst = 0f, hp = an.CurrentHealth; int hits = 0, shot = 0;
        while (Time.realtimeSinceStartup - start < 25f)
        {
            yield return null; t.Add(Time.unscaledDeltaTime * 1000f); worst = Mathf.Max(worst, brain.LastDecisionMs);
            if (an.CurrentHealth < hp) { hits++; an.RestoreFull(); } hp = an.CurrentHealth;
            if (Time.realtimeSinceStartup - start > 5f + shot * 4f && shot < 4 && shots) ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(output), $"build_{scene.Substring(0, 2)}_tran{++shot}.png"));
        }
        log.AppendLine($"{scene} TRAN TRUM: {Line(t)}; nao {brain.Current} {brain.FallbackReason}, ML {brain.MlDecisions}, FSM {brain.FallbackDecisions}, suy luan lau nhat {worst:0.00} ms, trung An {hits} don");
    }

    static string Line(List<float> t) { var s = t.OrderBy(v => v).ToArray(); return $"trung vi {s[s.Length / 2]:0.0} ms ({1000f / s[s.Length / 2]:0} FPS), P95 {s[(int)(s.Length * .95f)]:0.0} ms, {s.Length} khung"; }
}
#endif
