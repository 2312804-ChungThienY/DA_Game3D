#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Đánh quái thường bằng đúng đường người chơi dùng: đòn Attack của CombatController và tia Focus của LanternFocusScanner.
// Không gọi thẳng TryTakeDamage/ReceiveFocus như các ca kiểm trạng thái.
public partial class PlaytestBot
{
    private static void Press(string action) => InputReader.AutoPlay.Press(action);

    private static void HoldAction(string action, bool on)
    {
        if (on) InputReader.AutoPlay.Held.Add(action); else InputReader.AutoPlay.Held.Remove(action);
    }

    private IEnumerator OpenChapter4Walkway()
    {
        chapterTag = "c4";
        WriteChapter4Save();
        yield return WaitUntil(() => AppRoot.Instance != null && Session.State == GameSession.SessionState.MainMenu, 20f, "Main Menu");
        ClickButton("BTN_Continue");
        yield return WaitPlaying(25f);
        yield return SkipTo(4);
        foreach (string n in new[] { "HacAnhNuoc_C4_1", "HacAnhNuoc_C4_2", "HacAnhNuoc_C4_3" }) if (FindByName(n) is Transform t) t.gameObject.SetActive(false);
        InputReader.AutoPlay = new InputReader.VirtualPad();
    }

    // Hai Ma Trảo Vỏ Đá ở lối đi P4: chém khi còn giáp, rọi vỡ giáp, chém tới chết. Cả hai địch đều hoạt động.
    private IEnumerator ShellFight()
    {
        yield return OpenChapter4Walkway();
        Player.GetComponent<PlayerMotor>().Teleport(new Vector3(-4f, 0.05f, 60.5f), Quaternion.identity);
        yield return WaitSeconds(0.3f);
        var shells = new List<ArmorShellReceiver> { FindByName("HacAnhVoDa_C4_1").GetComponent<ArmorShellReceiver>(), FindByName("HacAnhVoDa_C4_2").GetComponent<ArmorShellReceiver>() };
        foreach (ArmorShellReceiver shell in shells)
        {
            EnemyHealth h = shell.GetComponent<EnemyHealth>();
            EnemyBrain brain = shell.GetComponent<EnemyBrain>();
            PlayerVitals v = Vitals;
            if (h.IsDead) { Check(!shell.ShellIntact, $"{shell.name}: đã vỡ giáp và chết cùng loạt chém vào con trước"); continue; }
            float start = Time.time, focusTime = 0f, brokeAt = -1f, hurtCount = 0f, lastHp = v.CurrentHealth, next = 0f, stunStart = -1f, distSum = 0f;
            int swings = 0, hits = 0, stuns = 0;
            float hp = h.Current;
            string stunLog = "";
            while (shell != null && !h.IsDead && Time.time - start < 45f)
            {
                Vector3 to = h.transform.position - Player.transform.position; to.y = 0f;
                FaceYaw(Player.transform.position, h.transform.position);
                if (v.CurrentHealth < lastHp) hurtCount++;
                if (v.CurrentHealth < 50f) v.RestoreFull();
                lastHp = v.CurrentHealth;
                if (shell.Flinch.Active && stunStart < 0f) { stunStart = Time.time; stuns++; }
                if (!shell.Flinch.Active && stunStart >= 0f) { stunLog += $"{Time.time - stunStart:0.00}@{stunStart - start:0.0}s "; stunStart = -1f; }
                bool armoured = shell.ShellIntact;
                if (!armoured && brokeAt < 0f) { brokeAt = Time.time - start; yield return Shot("20_shell_broken_real", h.transform.position + Vector3.up); }
                // Một nhát thử khi còn giáp, sau đó giữ đèn như gợi ý của game.
                bool test = armoured && swings < 1 && to.magnitude < 2f;
                if (test || (!armoured && to.magnitude < 2f && Time.time >= next)) { HoldAction("Focus", false); yield return null; Press("Attack"); swings++; next = Time.time + 0.75f; if (test) yield return WaitSeconds(0.7f); }
                else HoldAction("Focus", armoured && swings > 0);
                InputReader.AutoPlay.Move = !armoured && to.magnitude > 1.6f ? Vector2.up : Vector2.zero;
                if (InputReader.AutoPlay.Held.Contains("Focus")) { focusTime += Time.deltaTime; distSum += to.magnitude * Time.deltaTime; }
                if (h.Current < hp) { hits++; hp = h.Current; Log($"   {shell.name} trúng dao, còn {hp:0}/{h.Max:0}, trạng thái {brain.State}"); }
                yield return null;
            }
            HoldAction("Focus", false);
            InputReader.AutoPlay.Move = Vector2.zero;
            Log($"   {h.name}: vỡ giáp sau {brokeAt:0.0}s, giữ đèn {focusTime:0.0}s (xa trung bình {(focusTime > 0f ? distSum / focusTime : 0f):0.0} m), chém {swings} trúng {hits}, An bị đánh {hurtCount:0} lần, khựng {stuns}: {stunLog}");
            Check(brokeAt >= 0f, "Rọi đèn thật làm vỡ giáp");
            Check(h == null || h.IsDead, "Dao thật hạ được Ma Trảo Vỏ Đá");
        }
    }

    // Giữ đèn liên tục vào con gần nhất trong lúc cả hai cùng đánh An: đo xem giáp có vỡ nổi không.
    private IEnumerator ShellPressure()
    {
        yield return OpenChapter4Walkway();
        const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var shells = new List<ArmorShellReceiver> { FindByName("HacAnhVoDa_C4_1").GetComponent<ArmorShellReceiver>(), FindByName("HacAnhVoDa_C4_2").GetComponent<ArmorShellReceiver>() };
        var progress = typeof(ArmorShellReceiver).GetField("progress", hidden);
        int oldVsync = QualitySettings.vSyncCount, oldRate = Application.targetFrameRate;
        QualitySettings.vSyncCount = 0;
        LanternController lantern = Player.GetComponent<LanternController>();
        foreach (bool flinch in new[] { false, true })
            foreach (int fps in new[] { 20, 30, 60 })
            {
                Application.targetFrameRate = fps;
                foreach (ArmorShellReceiver s in shells)
                {
                    typeof(LanternFlinch).GetField("enabled", hidden).SetValue(s.Flinch, flinch);
                    typeof(ArmorShellReceiver).GetProperty("ShellIntact").SetValue(s, true);
                    progress.SetValue(s, 0f);
                }
                Player.GetComponent<PlayerMotor>().Teleport(new Vector3(-4f, 0.05f, 62f), Quaternion.identity);
                Vitals.RestoreFull(); lantern.RefillEnergy();
                yield return WaitSeconds(2.5f);
                float start = Time.time, last = Vitals.CurrentHealth, best = 0f, lit = 0f;
                int hurt = 0, resets = 0, frames = 0;
                float[] broke = { -1f, -1f }, was = { 0f, 0f };
                HoldAction("Focus", true);
                while (Time.time - start < 14f && (broke[0] < 0f || broke[1] < 0f))
                {
                    frames++;
                    ArmorShellReceiver near = null;
                    foreach (ArmorShellReceiver s in shells)
                        if (s.ShellIntact && (near == null || Vector3.Distance(s.transform.position, Player.transform.position) < Vector3.Distance(near.transform.position, Player.transform.position))) near = s;
                    if (near) FaceYaw(Player.transform.position, near.transform.position);
                    if (lantern.IsFocusing) lit += Time.deltaTime;
                    if (Vitals.CurrentHealth < last) hurt++;
                    if (Vitals.CurrentHealth < 50f) Vitals.RestoreFull();
                    last = Vitals.CurrentHealth;
                    lantern.AddEnergy(1f);
                    for (int i = 0; i < 2; i++)
                    {
                        float now = (float)progress.GetValue(shells[i]);
                        if (!shells[i].ShellIntact) { if (broke[i] < 0f) broke[i] = Time.time - start; continue; }
                        if (now < was[i] - 0.05f) resets++;
                        was[i] = now; best = Mathf.Max(best, now);
                    }
                    yield return null;
                }
                HoldAction("Focus", false);
                Log($"khựng={(flinch ? "bật" : "tắt")} {fps} FPS (thật {frames / Mathf.Max(0.01f, Time.time - start):0}): vỡ {broke[0]:0.0}s / {broke[1]:0.0}s, bị đánh {hurt}, mất tiến độ {resets} lần, cao nhất {best:0.00}s, đèn sáng {lit:0.0}s");
            }
        QualitySettings.vSyncCount = oldVsync; Application.targetFrameRate = oldRate;
    }

    // Người chơi xen kẽ: rọi 0,9 giây, chém một nhát, rọi tiếp. Thử với khoảng ân hạn cũ và khoảng đang đặt trong scene.
    private IEnumerator ShellWeave()
    {
        yield return OpenChapter4Walkway();
        const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var grace = typeof(ArmorShellReceiver).GetField("graceTime", hidden);
        var shells = new List<ArmorShellReceiver> { FindByName("HacAnhVoDa_C4_1").GetComponent<ArmorShellReceiver>(), FindByName("HacAnhVoDa_C4_2").GetComponent<ArmorShellReceiver>() };
        float current = (float)grace.GetValue(shells[0]);
        foreach (float g in new[] { 0.25f, current })
        {
            foreach (ArmorShellReceiver s in shells) { grace.SetValue(s, g); typeof(ArmorShellReceiver).GetProperty("ShellIntact").SetValue(s, true); typeof(ArmorShellReceiver).GetField("progress", hidden).SetValue(s, 0f); }
            Player.GetComponent<PlayerMotor>().Teleport(new Vector3(-4f, 0.05f, 62f), Quaternion.identity);
            Vitals.RestoreFull(); Player.GetComponent<LanternController>().RefillEnergy();
            yield return WaitSeconds(2.5f);
            float start = Time.time, next = start + 0.9f, resume = 0f;
            int swings = 0;
            while (Time.time - start < 16f && (shells[0].ShellIntact || shells[1].ShellIntact))
            {
                ArmorShellReceiver near = null;
                foreach (ArmorShellReceiver s in shells)
                    if (s.ShellIntact && (near == null || Vector3.Distance(s.transform.position, Player.transform.position) < Vector3.Distance(near.transform.position, Player.transform.position))) near = s;
                if (near) FaceYaw(Player.transform.position, near.transform.position);
                if (Vitals.CurrentHealth < 50f) Vitals.RestoreFull();
                if (Time.time >= next) { HoldAction("Focus", false); yield return null; Press("Attack"); swings++; resume = Time.time + 0.75f; next = resume + 0.9f; }
                HoldAction("Focus", Time.time >= resume);
                yield return null;
            }
            HoldAction("Focus", false);
            int broken = (shells[0].ShellIntact ? 0 : 1) + (shells[1].ShellIntact ? 0 : 1);
            Log($"ân hạn {g:0.00}s: {Time.time - start:0.0}s, chém {swings} nhát, vỡ {broken}/2 giáp");
            if (!Mathf.Approximately(g, 0.25f)) Check(broken == 2, "Rọi xen kẽ với chém vẫn làm vỡ giáp cả hai");
        }
    }

    // Khựng ngắn khi đèn chạm quái thường: đo thời lượng, khoảng hồi, vật che, ngoài tầm và trở lại FSM.
    private IEnumerator FlinchTest()
    {
        yield return OpenChapter4Walkway();
        foreach (string n in new[] { "HacAnhVoDa_C4_1", "HacAnhVoDa_C4_2" }) FindByName(n).gameObject.SetActive(false);
        EnemyLanternReceiver light = FindByName("HacAnhNuoc_C4_1").GetComponent<EnemyLanternReceiver>();
        light.gameObject.SetActive(true);
        EnemyBrain brain = light.GetComponent<EnemyBrain>();
        Animator anim = light.GetComponentInChildren<Animator>();
        UnityEngine.AI.NavMeshAgent agent = light.GetComponent<UnityEngine.AI.NavMeshAgent>();
        Vector3 an = new Vector3(-4f, 0.05f, 57f), foe = new Vector3(-4f, 0f, 62.5f);
        Player.GetComponent<PlayerMotor>().Teleport(an, Quaternion.identity);
        brain.enabled = true; foreach (Collider c in light.GetComponentsInChildren<Collider>(true)) if (!c.isTrigger) c.enabled = true;
        yield return WaitSeconds(0.5f);
        agent.Warp(foe);
        yield return WaitSeconds(0.4f);

        // Vật che trước đèn.
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.layer = 3; wall.transform.position = new Vector3(-4f, 1.5f, 59f); wall.transform.localScale = new Vector3(6f, 4f, 0.2f);
        HoldAction("Focus", true);
        int before = light.Flinch.Count;
        float end = Time.time + 1f;
        while (Time.time < end) { Vitals.RestoreFull(); agent.Warp(foe); FaceYaw(Player.transform.position, foe); yield return null; }
        Check(light.Flinch.Count == before, "Bị tường che: không khựng");
        Destroy(wall);
        HoldAction("Focus", false);
        yield return null;

        // Ngoài tầm 10 m.
        Player.GetComponent<PlayerMotor>().Teleport(new Vector3(-4f, 0.05f, 51.6f), Quaternion.identity);
        yield return null;
        HoldAction("Focus", true);
        end = Time.time + 0.7f;
        while (Time.time < end) { Vitals.RestoreFull(); agent.Warp(new Vector3(-4f, 0f, 63f)); FaceYaw(Player.transform.position, foe); yield return null; }
        Check(light.Flinch.Count == before, "Ngoài tầm 10 m: không khựng");
        HoldAction("Focus", false);

        // Chiếu nhấp nháy (dưới 1 giây mỗi lần nên không rơi vào choáng dài sẵn có) và đo từng lần khựng.
        Player.GetComponent<PlayerMotor>().Teleport(an, Quaternion.identity);
        agent.Warp(foe);
        yield return WaitSeconds(0.3f);
        float t0 = Time.time, began = -1f, moved = 0f, lastBegan = -1f, gap = 99f, minD = 9f, maxD = 0f;
        Vector3 pos = light.transform.position;
        int count = 0; bool stateOk = true, animOk = true, resumed = true, backToFsm = false;
        while (Time.time - t0 < 12f)
        {
            Vitals.RestoreFull(); Player.GetComponent<LanternController>().AddEnergy(1f);
            FaceYaw(Player.transform.position, light.transform.position);
            HoldAction("Focus", (Time.time - t0) % 1.3f < 0.6f);
            yield return null;
            bool on = light.Flinch.Active;
            if (on && began < 0f) { began = Time.time - (light.Flinch.Duration - light.Flinch.Remaining); pos = light.transform.position; if (lastBegan >= 0f) gap = Mathf.Min(gap, began - lastBegan); lastBegan = began; count++; if (count == 1) StartCoroutine(Shot("21_flinch", light.transform.position + Vector3.up)); }
            else if (on && Time.time - began > 0.1f) { stateOk &= brain.State == EnemyState.Stunned; animOk &= anim.GetBool("IsStunned"); moved = Mathf.Max(moved, Vector3.Distance(pos, light.transform.position)); }
            else if (!on && began >= 0f)
            {
                float d = Time.time - began; minD = Mathf.Min(minD, d); maxD = Mathf.Max(maxD, d); began = -1f;
                yield return null; yield return null;
                resumed &= brain.State == EnemyState.Chase || brain.State == EnemyState.Attack;
            }
            backToFsm |= count > 0 && !on && brain.State == EnemyState.Attack;
        }
        HoldAction("Focus", false);
        Log($"   {count} lần khựng trong 12s, mỗi lần {minD:0.00}–{maxD:0.00}s, cách nhau ít nhất {gap:0.00}s, xê dịch {moved:0.000} m");
        Check(count >= 3 && minD >= 0.25f && maxD <= 0.5f, "Khựng 0,25–0,5 giây");
        Check(gap >= light.Flinch.Cooldown, "Có khoảng hồi giữa hai lần khựng");
        Check(stateOk && animOk && moved < 0.05f, "Khi khựng: FSM ở Stunned, hoạt ảnh choáng bật, đứng yên");
        Check(resumed && backToFsm, "Hết khựng tự về Chase và đánh lại được");
    }

    // Ảnh góc ngoài của trùm (máy quay phụ), để xem thân và hiệu ứng mà không bị lưng An che.
    private static void Outside(string name, Vector3 from, Vector3 look)
    {
        if (string.IsNullOrEmpty(ShotDir)) return;
        Camera cam = new GameObject("QA_Cam").AddComponent<Camera>();
        cam.CopyFrom(Camera.main);
        cam.transform.position = from; cam.transform.LookAt(look); cam.fieldOfView = 55f;
        RenderTexture rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
        RenderTexture.active = null;
        System.IO.File.WriteAllBytes(System.IO.Path.Combine(ShotDir, name + ".png"), tex.EncodeToPNG());
        Destroy(cam.gameObject); Destroy(tex); rt.Release(); Destroy(rt);
    }

    private IEnumerator OutsideAfter(float delay, string name, Transform boss, float distance, float height, System.Func<Vector3> head)
    {
        yield return new WaitForSeconds(delay);
        Vector3 side = Vector3.Cross(Vector3.up, boss.forward), look = Vector3.Lerp(head(), Player.transform.position + Vector3.up, 0.3f);
        Outside(name, look + (side * 0.85f + boss.forward * 0.4f).normalized * distance + Vector3.up * height, look);
    }

    // Một nhát dao và một nhịp rọi đèn thật vào đầu trùm đang kẹt/mắc cạn.
    private IEnumerator RealKnife(EnemyHealth boss, Vector3 head, string what)
    {
        InputReader.AutoPlay = new InputReader.VirtualPad();
        yield return null;
        float before = boss.Current;
        FaceYaw(Player.transform.position, head);
        yield return null;
        Press("Attack");
        yield return WaitSeconds(0.5f);
        Check(boss.Current < before, $"{what}: nhát dao thật mất {before - boss.Current:0} máu");
        InputReader.AutoPlay = null;
        yield return null;
    }

    // Quái thường chương 1 và 2: rọi nhanh thì khựng rồi trở lại, dao thật vẫn hạ được.
    private IEnumerator EarlyEnemies()
    {
        IEnumerator second = ContinueThenChapter2();
        // Mượn phần ghi save và bấm Tiếp tục của kịch bản chương 2, dừng khi đã vào chơi.
        while (Session == null || Session.State != GameSession.SessionState.Playing) { if (!second.MoveNext()) break; if (second.Current is IEnumerator inner) yield return inner; else yield return second.Current; if (Failed) yield break; }
        yield return WaitSeconds(0.5f);
        yield return EnemiesOf("C1");
        if (Failed) yield break;
        Session.LoadChapter(GameSession.SecondChapterScene, "c2_cp_start");
        yield return WaitSeconds(0.5f);
        yield return WaitPlaying(25f);
        yield return WaitSeconds(0.5f);
        yield return EnemiesOf("C2");
    }

    private IEnumerator EnemiesOf(string tag)
    {
        yield return LanternOn();
        InputReader.AutoPlay = new InputReader.VirtualPad();
        var done = new HashSet<string>();
        foreach (EnemyLanternReceiver light in FindObjectsByType<EnemyLanternReceiver>(FindObjectsInactive.Exclude))
        {
            if (light == null || light.GetComponent<IArenaBoss>() != null) continue;
            EnemyBrain brain = light.GetComponent<EnemyBrain>();
            ThrowerBrain thrower = light.GetComponent<ThrowerBrain>();
            if (!done.Add(brain ? "cận chiến" : thrower ? "ném" : "khác")) continue;
            EnemyHealth h = light.GetComponent<EnemyHealth>();
            Vector3 foe = light.transform.position, stand = foe + light.transform.forward * 1.5f;
            if (UnityEngine.AI.NavMesh.SamplePosition(stand, out UnityEngine.AI.NavMeshHit hit, 2f, UnityEngine.AI.NavMesh.AllAreas)) stand = hit.position;
            Player.GetComponent<PlayerMotor>().Teleport(stand + Vector3.up * 0.05f, Quaternion.LookRotation(foe - stand));
            yield return WaitSeconds(0.4f);
            float began = -1f, length = 0f, end = Time.time + 3f;
            bool state = false, back = false;
            while (Time.time < end && !back)
            {
                Vitals.RestoreFull();
                FaceYaw(Player.transform.position, light.transform.position);
                HoldAction("Focus", light.Flinch.Count == 0);
                yield return null;
                bool on = light.Flinch.Active, stunned = brain ? brain.State == EnemyState.Stunned : thrower && thrower.State == ThrowerBrain.ThrowerState.Stunned;
                if (on && began < 0f) began = Time.time - (light.Flinch.Duration - light.Flinch.Remaining);
                if (on) state |= stunned;
                if (!on && began >= 0f) { if (length == 0f) length = Time.time - began; back = !stunned; }
            }
            HoldAction("Focus", false);
            Check(length >= 0.25f && length <= 0.5f && state && back, $"{tag} {light.name}: khựng {length:0.00}s rồi trở lại FSM");
            int swings = 0;
            while (h != null && !h.IsDead && swings < 14)
            {
                Vitals.RestoreFull();
                Vector3 to = h.transform.position - Player.transform.position; to.y = 0f;
                FaceYaw(Player.transform.position, h.transform.position);
                if (to.magnitude > 1.7f) { InputReader.AutoPlay.Move = Vector2.up; yield return null; if (Time.time > end + 20f) break; continue; }
                InputReader.AutoPlay.Move = Vector2.zero;
                yield return null;
                Press("Attack"); swings++;
                yield return WaitSeconds(0.75f);
            }
            InputReader.AutoPlay.Move = Vector2.zero;
            Check(h == null || h.IsDead, $"{tag}: hạ bằng dao thật sau {swings} nhát");
            if (Failed) yield break;
        }
        InputReader.AutoPlay = null;
        Check(done.Count > 0, $"{tag}: đã thử {string.Join(", ", done)}");
    }
}
#endif
