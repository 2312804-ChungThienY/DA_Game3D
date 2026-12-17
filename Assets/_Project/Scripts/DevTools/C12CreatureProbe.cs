#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Kiểm hình, nhịp khung và sát thương của bốn sinh vật C1–C2 khi Play thẳng scene 02/03 (chỉ trong Editor). C12CreatureProbe.Run().
public sealed class C12CreatureProbe : MonoBehaviour
{
    public static string Report => log.ToString();
    public static bool Finished { get; private set; }
    static readonly StringBuilder log = new StringBuilder();
    const string Dir = "docs/qa/c1c2_pdf/play/";
    PlayerVitals vitals; PlayerMotor motor; Camera cam; RenderTexture target; int fails;

    public static void Run() { log.Clear(); Finished = false; Application.runInBackground = true; new GameObject("C12CreatureProbe").AddComponent<C12CreatureProbe>(); }

    IEnumerator Start()
    {
        Directory.CreateDirectory(Dir); yield return new WaitForSeconds(1f);
        vitals = FindAnyObjectByType<PlayerVitals>(); motor = vitals.GetComponent<PlayerMotor>(); cam = new GameObject("ProbeCam").AddComponent<Camera>(); cam.enabled = false; cam.allowHDR = true;
        var main = Camera.main; cam.cullingMask = main.cullingMask & ~(1 << 5); cam.clearFlags = main.clearFlags; cam.backgroundColor = main.backgroundColor; cam.farClipPlane = 160; cam.nearClipPlane = .05f;
        var data = cam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); data.renderPostProcessing = true; data.requiresDepthTexture = data.requiresColorTexture = true;
        target = new RenderTexture(720, 480, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Time.captureFramerate = 60;
        bool c1 = gameObject.scene.name.StartsWith("02") || FindAnyObjectByType<StoneGuardian>(FindObjectsInactive.Include);
        if (c1) { yield return Ghost("HacAnh_02"); yield return Guardian(); } else { PlaytestBot.FinishedChapter1(FindAnyObjectByType<WorldStateStore>()); yield return Thrower("HacAnhNem_L"); yield return Boss(); }
        log.AppendLine(fails == 0 ? "KẾT THÚC: ĐẠT" : $"KẾT THÚC: {fails} LỖI"); Time.captureFramerate = 0; File.WriteAllText(Dir + (c1 ? "probe_c1.txt" : "probe_c2.txt"), log.ToString()); Finished = true;
    }

    void Check(bool ok, string what) { if (!ok) fails++; log.AppendLine((ok ? "OK  " : "LỖI ") + what); }

    void Shot(string name, Vector3 c, Quaternion r, Vector3 side, float fov = 46)
    {
        Vector3 from = c + r * side;
        foreach (float a in new[] { 0f, 25, -25, 55, -55, 90, -90, 130, -130, 180 }) { Vector3 d = Quaternion.Euler(0, a, 0) * (r * side); if (!Physics.SphereCast(c, .18f, d.normalized, out _, d.magnitude, (1 << 0) | (1 << 3), QueryTriggerInteraction.Ignore)) { from = c + d; break; } }
        cam.transform.position = from; cam.transform.rotation = Quaternion.LookRotation(c - from); cam.fieldOfView = fov;
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam, new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest { destination = target });
        var old = RenderTexture.active; RenderTexture.active = target; var t = new Texture2D(target.width, target.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); RenderTexture.active = old; File.WriteAllBytes(Dir + name + ".jpg", t.EncodeToJPG(88)); Destroy(t);
    }

    void Teleport(Vector3 p, Vector3 look) { look.y = 0; var cc = motor.GetComponent<CharacterController>(); cc.enabled = false; motor.transform.SetPositionAndRotation(p, Quaternion.LookRotation(look)); cc.enabled = true; Physics.SyncTransforms(); }
    static T F<T>(string n) where T : Component => Resources.FindObjectsOfTypeAll<T>().First(h => h.gameObject.scene.isLoaded && h.name == n);
    void Alone(EnemyHealth foe) { foreach (var h in FindObjectsByType<EnemyHealth>()) if (h != foe) h.gameObject.SetActive(false); foe.gameObject.SetActive(true); }
    void Kill(EnemyHealth h) { int n = 0; while (!h.IsDead && n++ < 60) h.TryTakeDamage(new DamageInfo(motor.gameObject, 20, DamageTeam.Player)); }
    int RingRenderers(Transform t) => t.GetComponentsInChildren<Renderer>().Count(r => r.enabled && r.name.Contains("elegraph"));

    IEnumerator Ghost(string n)
    {
        var foe = F<EnemyHealth>(n); Alone(foe); yield return null; var brain = foe.GetComponent<EnemyBrain>(); var vis = foe.GetComponentInChildren<HacAnhVisual>(); Transform t = foe.transform; Vector3 up = Vector3.up * 1.1f;
        Shot(n + "_dung", t.position + up, t.rotation, new Vector3(1.4f, .3f, 3f)); Teleport(t.position + t.forward * 4f + Vector3.up * .1f, -t.forward);
        for (int a = 0; a < 2; a++)
        {
            float until = Time.time + 14; int moved = 0; while (brain.State != EnemyState.Attack && Time.time < until) { if (vis.Clip == "Float" && ++moved == 20) Shot(n + "_bay", t.position + up, t.rotation, new Vector3(3f, .3f, 1.4f)); yield return null; }
            if (brain.State != EnemyState.Attack) { Check(false, n + " không ra đòn"); yield break; }
            float hp = vitals.CurrentHealth, at = -1; int shot = 0; float[] marks = { 8, 14, 17, 24 };
            float start = Time.time; while (Time.time < start + 1.3f) { float f = (Time.time - start) * 30; if (a == 0 && shot < 4 && f >= marks[shot]) Shot($"{n}_vuot_F{marks[shot++]:00}", t.position + up, t.rotation, new Vector3(2.6f, .4f, 2.2f)); if (at < 0 && vitals.CurrentHealth < hp - .5f) at = f; yield return null; }
            Check(at >= 12.4f && at <= 18.6f, $"{n} vồ {a + 1}: trúng ở F{at:0.0} (PDF F13–18), mất {hp - vitals.CurrentHealth:0} máu (10)"); vitals.Heal(100);
        }
        var lan = foe.GetComponent<EnemyLanternReceiver>(); float b = Time.time; while (!lan.IsWeakened && Time.time < b + 4) { lan.ReceiveFocus(Time.deltaTime); yield return null; } yield return new WaitForSeconds(.8f); Check(lan.IsStunned && vis.Clip.StartsWith("Stun"), n + " choáng, clip " + vis.Clip); Shot(n + "_choang", t.position + up, t.rotation, new Vector3(1.6f, .4f, 2.8f));
        Kill(foe); Vector3 c = t.position + up; Quaternion r = t.rotation; float s = Time.time; int k = 0; float[] m = { 8, 15, 24, 36 }; while (Time.time < s + 1.7f) { if (k < 4 && (Time.time - s) * 30 >= m[k]) Shot($"{n}_tan_F{m[k++]:00}", c, r, new Vector3(1.6f, .4f, 2.9f)); yield return null; }
        Check(!foe && !vis, n + " tan biến xong, không còn vật thừa");
    }

    IEnumerator Guardian()
    {
        var foe = F<EnemyHealth>("HoVeDa_Guardian"); Alone(foe); yield return null; var g = foe.GetComponent<StoneGuardian>(); var vis = foe.GetComponentInChildren<HoVeDaVisual>(); Transform t = foe.transform; Vector3 up = Vector3.up * 1.6f;
        Shot("HoVe_dung", t.position + up, t.rotation, new Vector3(2f, .4f, 5f)); Teleport(t.position + t.forward * 8f + Vector3.up * .1f, -t.forward); g.Activate(); int walk = 0;
        foreach (bool slam in new[] { true, false })
        {
            var want = slam ? StoneGuardian.GuardianState.Slam : StoneGuardian.GuardianState.Sweep; float until = Time.time + 20;
            while (g.State != want && Time.time < until) { vitals.Heal(100); float hold = slam ? 3.6f : 2f; Vector3 d = motor.transform.position - t.position; d.y = 0; if (g.State == StoneGuardian.GuardianState.Chase && d.magnitude < hold - .3f) Teleport(t.position + d.normalized * (hold + .3f) + Vector3.up * .05f, -d); if (vis.Clip == "Walk" && ++walk == 25) Shot("HoVe_di", t.position + up, t.rotation, new Vector3(4.4f, .4f, 2.6f)); yield return null; }
            if (g.State != want) { Check(false, "Hộ Vệ không ra đòn " + want); continue; }
            string n = slam ? "HoVe_dap" : "HoVe_dam"; Teleport(t.position + t.forward * (slam ? 3.4f : 2.2f) + Vector3.up * .05f, -t.forward); float hp = vitals.CurrentHealth, at = -1, start = Time.time; int k = 0; float[] m = slam ? new[] { 12f, 22, 26, 32, 46 } : new[] { 10f, 18, 21, 25, 36 }; int rings = 0;
            while (Time.time < start + (slam ? 2f : 1.55f)) { float f = (Time.time - start) * 30; rings = Mathf.Max(rings, RingRenderers(t)); if (k < 5 && f >= m[k]) Shot($"{n}_F{m[k++]:00}", t.position + up * .9f, t.rotation, new Vector3(4.4f, 1.1f, 3.6f), 52); if (at < 0 && vitals.CurrentHealth < hp - .5f) at = f; yield return null; }
            Check(slam ? at >= 24 && at <= 32.6f : at >= 17.9f && at <= 24.6f, $"{n}: trúng ở F{at:0.0} (PDF {(slam ? "F25–32, 20" : "F19–24, 16")}), mất {hp - vitals.CurrentHealth:0}"); Check(rings == 0, n + ": không vẽ vòng/vệt báo trên nền"); vitals.Heal(100);
        }
        var lan = foe.GetComponent<EnemyLanternReceiver>(); float b = Time.time; while (!lan.IsStunned && Time.time < b + 5) { lan.ReceiveFocus(Time.deltaTime); yield return null; } yield return new WaitForSeconds(.9f); Check(lan.IsStunned && vis.Clip.Contains("Stun"), "Hộ Vệ choáng, clip " + vis.Clip); Shot("HoVe_choang", t.position + up, t.rotation, new Vector3(2.4f, .6f, 4.6f));
        {   // luật: mỗi lượt choáng chỉ mất tối đa 60 máu, nên phải chém tiếp sau khi Hộ Vệ tỉnh
            Kill(foe); Check(Mathf.Abs(foe.Max - foe.Current - 60) < .6f, $"Hộ Vệ mất tối đa 60 máu mỗi lượt choáng (còn {foe.Current:0}/{foe.Max:0})"); float until = Time.time + 25; while (!foe.IsDead && Time.time < until) { vitals.Heal(100); if (Time.frameCount % 20 == 0) foe.TryTakeDamage(new DamageInfo(motor.gameObject, 20, DamageTeam.Player)); yield return null; }
        }
        Vector3 c = t.position + up * .7f; Quaternion r = t.rotation; float s = Time.time; int q = 0; float[] e = { 12, 30, 47, 60 }; while (Time.time < s + 2.8f) { if (q < 4 && (Time.time - s) * 30 >= e[q]) Shot($"HoVe_vo_F{e[q++]:00}", c, r, new Vector3(2.6f, .9f, 4.8f), 52); yield return null; }
        Check(!foe.gameObject.activeSelf && !vis, "Hộ Vệ đổ và vỡ xong");
    }

    IEnumerator Thrower(string n)
    {
        var foe = F<EnemyHealth>(n); Alone(foe); yield return null; var th = foe.GetComponent<ThrowerBrain>(); var vis = foe.GetComponentInChildren<HacAnhNemVisual>(); Transform t = foe.transform; Vector3 up = Vector3.up * 1f;
        Shot(n + "_dung", t.position + up, t.rotation, new Vector3(1.4f, .3f, 2.8f)); Teleport(new Vector3(22.2f, 18.1f, 29f), t.position - new Vector3(22.2f, 18.1f, 29f)); float hp = vitals.CurrentHealth;
        for (int a = 0; a < 2; a++)
        {
            float until = Time.time + 10; while (th.State != ThrowerBrain.ThrowerState.Aim && Time.time < until) yield return null; if (th.State != ThrowerBrain.ThrowerState.Aim) { Check(false, n + " không ném"); break; }
            hp = vitals.CurrentHealth; float start = Time.time, spawn = -1, hit = -1; int k = 0; float[] m = { 6, 16, 20, 26, 34 };
            while (Time.time < start + 2.2f) { float f = (Time.time - start) * 30; var p = FindAnyObjectByType<EnemyProjectile>(); if (spawn < 0 && p) spawn = f; if (hit < 0 && vitals.CurrentHealth < hp - .5f) hit = f; if (a == 0 && k < 5 && f >= m[k]) Shot($"{n}_nem_F{m[k++]:00}", t.position + up, t.rotation, new Vector3(2.4f, .4f, 2.4f), 52); yield return null; }
            Check(spawn >= 17.4f && spawn <= 20.5f, $"{n} ném {a + 1}: khối đá rời tay F{spawn:0.0} (PDF F19)"); Check(hit > 0 && Mathf.Abs(hp - vitals.CurrentHealth - 12) < .6f, $"{n} ném {a + 1}: trúng F{hit:0.0}, mất {hp - vitals.CurrentHealth:0} máu (12)"); vitals.Heal(100);
        }
        // Đứng sát quái ở phía có nền đá (quái ném ngồi trên gờ hẹp).
        Vector3 near = t.position; foreach (float a in new[] { 0f, 90, -90, 180, 45, -45 }) { Vector3 q = t.position + Quaternion.Euler(0, a, 0) * t.forward * 1.2f; if (Physics.Raycast(q + Vector3.up, Vector3.down, out RaycastHit g, 1.6f, 1 << 3 | 1, QueryTriggerInteraction.Ignore) && Mathf.Abs(g.point.y - t.position.y) < .3f) { near = g.point; break; } }
        Check(near != t.position, n + " có chỗ cho An áp sát"); Teleport(near + Vector3.up * .05f, t.position - near); { float until = Time.time + 6; while (th.State != ThrowerBrain.ThrowerState.Melee && Time.time < until) { if (Vector3.Distance(motor.transform.position, t.position) > 1.6f) Teleport(near + Vector3.up * .05f, t.position - near); yield return null; } }
        hp = vitals.CurrentHealth; { float start = Time.time, at = -1; int k = 0; float[] m = { 6, 11, 14 }; while (Time.time < start + .7f) { float f = (Time.time - start) * 30; if (at < 0 && vitals.CurrentHealth < hp - .5f) at = f; if (k < 3 && f >= m[k]) Shot($"{n}_can_F{m[k++]:00}", t.position + up, t.rotation, new Vector3(2.2f, .4f, 2.2f), 52); yield return null; } Check(at >= 9 && at <= 15.6f, $"{n} cận chiến: trúng F{at:0.0} (PDF F10–15), mất {hp - vitals.CurrentHealth:0} (10)"); }
        Kill(foe); Vector3 c = t.position + up; Quaternion r = t.rotation; float s = Time.time; int z = 0; float[] e = { 8, 16, 28 }; while (Time.time < s + 1.7f) { if (z < 3 && (Time.time - s) * 30 >= e[z]) Shot($"{n}_tan_F{e[z++]:00}", c, r, new Vector3(1.6f, .4f, 2.8f)); yield return null; } Check(!foe && !vis, n + " tan biến xong"); vitals.Heal(100);
    }

    IEnumerator Boss()
    {
        var foe = F<EnemyHealth>("Boss_ChimLac"); Alone(foe); yield return null; var boss = foe.GetComponent<BossChimLac>(); var vis = foe.GetComponentInChildren<ChimLacVisual>(); Transform t = foe.transform; Vector3 up = Vector3.up * 1.7f; Vector3 home = new Vector3(-6.2f, 18.1f, 29f);
        // Gỡ mạng để FSM ra đủ bốn kiểu đòn cho phép đo hình và khung chạm; trận đánh bằng PPO do PlaytestBot kiểm.
        typeof(Unity.MLAgents.Policies.BehaviorParameters).GetField("m_Model", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(foe.GetComponentInChildren<Unity.MLAgents.Policies.BehaviorParameters>(true), null);
        Teleport(home, t.position - home); boss.Activate(); var seen = new System.Collections.Generic.HashSet<string>(); float end = Time.time + 75, stateAt = Time.time, hp = vitals.CurrentHealth; var last = boss.State; int k = 0; int slashHit = 0, diveHit = 0; float first = -1;
        var plan = new System.Collections.Generic.Dictionary<BossChimLac.ChimState, float[]> { [BossChimLac.ChimState.Perched] = new[] { 30f, 60 }, [BossChimLac.ChimState.WingSlash] = new[] { 14f, 21, 26, 32 }, [BossChimLac.ChimState.Gust] = new[] { 18f, 30, 50 }, [BossChimLac.ChimState.DiveTelegraph] = new[] { 10f, 18 }, [BossChimLac.ChimState.Dive] = new[] { 4f, 8 }, [BossChimLac.ChimState.Landed] = new[] { 2f, 12, 30 }, [BossChimLac.ChimState.FlyToPerch] = new[] { 6f, 14, 24 } };
        while (Time.time < end && !(seen.Contains("WingSlash3") && seen.Contains("Landed2") && seen.Contains("FlyToPerch2")))
        {
            if (boss.State != last) { if (last == BossChimLac.ChimState.WingSlash && first > 0) { Check(first >= 18, $"Chim chém cánh: trúng F{first:0.0} sau khi phóng F19, mất {hp - vitals.CurrentHealth:0} (18)"); slashHit++; } if (last == BossChimLac.ChimState.Dive) { float lost = hp - vitals.CurrentHealth; if (lost > .5f) { diveHit++; Check(Mathf.Abs(lost - 22) < .6f, $"Chim sà xuống: mất {lost:0} máu (22)"); } } if (boss.State == BossChimLac.ChimState.Perched || vitals.CurrentHealth < 60) { vitals.Heal(100); if (Vector3.Distance(motor.transform.position, home) > 4) Teleport(home, t.position - home); } last = boss.State; stateAt = Time.time; k = 0; hp = vitals.CurrentHealth; first = -1; }
            if (Vector3.Distance(motor.transform.position, home) > 1.5f) Teleport(home, t.position - home);   // ghim An giữa sân, tránh gió đẩy khỏi mép
            float f = (Time.time - stateAt) * 30; if (first < 0 && vitals.CurrentHealth < hp - .5f) first = f;
            if (plan.TryGetValue(boss.State, out var m) && k < m.Length && f >= m[k]) { string id = $"{boss.State}{k}"; if (seen.Add(id)) Shot($"Chim_{boss.State}_F{m[k]:00}", t.position + up, t.rotation, new Vector3(3.4f, .9f, 6f), 56); k++; }
            yield return null;
        }
        Check(seen.Contains("WingSlash3"), $"thấy đòn chém cánh, trúng {slashHit}"); log.AppendLine("     bão gió cần An bay trong Cột Gió: PlaytestBot c2r và bảng KPI kiểm"); Check(seen.Contains("Landed2"), $"thấy đòn sà xuống, trúng {diveHit}");
        // Choáng bằng Focus cần An lơ lửng trong Cột Gió: PlaytestBot "c2r" kiểm bằng phím giả lập.
        float u = Time.time + 60; while (!foe.IsDead && Time.time < u) { if (Time.frameCount % 40 == 0) foe.TryTakeDamage(new DamageInfo(motor.gameObject, 20, DamageTeam.Player)); vitals.Heal(100); yield return null; } Check(foe.IsDead, "hạ được Chim Lạc");
        float s = Time.time; int z = 0; float[] e = { 6, 16, 25, 34, 46, 60, 75 }; var card = FindAnyObjectByType<StoryCardPanel>(); float real = Time.realtimeSinceStartup + 60; while (Time.time < s + 3.4f && Time.realtimeSinceStartup < real) { if (card && card.IsOpen) card.CloseFromBack(); if (z < 7 && (Time.time - s) * 30 >= e[z]) { Vector3 c = vis ? vis.transform.position : t.position; Shot($"Chim_thanhtay_F{e[z++]:00}", c + up, t.rotation, new Vector3(3f, .7f, 5.6f), 50); } yield return null; } Check(!vis, "cảnh thanh tẩy kết thúc");
    }
}
#endif
