#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.AI;

// Kiểm hình + nhịp đòn của quái dân gian và Khối Đá Nâng khi Play thẳng scene 04/05 (chỉ trong Editor). FolkVisualProbe.Run().
public sealed class FolkVisualProbe : MonoBehaviour
{
    public static string Report => log.ToString();
    public static bool Finished { get; private set; }
    static readonly StringBuilder log = new StringBuilder();
    const string Dir = "docs/qa/c34_enemy_tile/unity/";
    PlayerVitals vitals; PlayerMotor motor; Camera shotCam; RenderTexture target; int fails;

    static bool quick;
    // quick: C1/C2 đo đòn của địch không có vùng đánh mới; C3 kiểm đỉnh Ấn Núi rút khi An đứng lên.
    public static void RunQuick() { Run(); quick = true; }
    public static void Run() { quick = false; log.Clear(); Finished = false; Application.runInBackground = true; new GameObject("FolkVisualProbe").AddComponent<FolkVisualProbe>(); }

    IEnumerator Start()
    {
        Directory.CreateDirectory(Dir);
        yield return new WaitForSeconds(1f);
        vitals = FindAnyObjectByType<PlayerVitals>(); motor = vitals.GetComponent<PlayerMotor>();
        shotCam = new GameObject("ProbeCam").AddComponent<Camera>(); shotCam.enabled = false; shotCam.allowHDR = true;
        var main = Camera.main; shotCam.cullingMask = main.cullingMask & ~(1 << 5); shotCam.clearFlags = main.clearFlags; shotCam.backgroundColor = main.backgroundColor; shotCam.farClipPlane = 120; shotCam.nearClipPlane = .05f;
        var data = shotCam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); data.renderPostProcessing = true; data.requiresDepthTexture = true; data.requiresColorTexture = true;
        target = new RenderTexture(960, 600, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Time.captureFramerate = 60; var store = FindAnyObjectByType<WorldStateStore>();
        foreach (var a in new[] { WorldIds.AbilityWind, WorldIds.AbilityEarth, WorldIds.AbilityWater }) store.TryAdd(StateSet.Abilities, a);
        if (quick) { yield return Quick(); log.AppendLine(fails == 0 ? "KẾT THÚC: ĐẠT" : $"KẾT THÚC: {fails} LỖI"); Time.captureFramerate = 0; Finished = true; yield break; }
        yield return null; yield return Tiles();
        foreach (var name in new[] { "HoVeDaNho_C3_1", "HacAnh_C3_1", "HacAnhNuoc_C4_1", "HacAnhVoDa_C4_1" })
        {
            var all = Resources.FindObjectsOfTypeAll<EnemyHealth>().Where(h => h.gameObject.scene.isLoaded).ToArray(); var foe = all.FirstOrDefault(h => h.name == name); if (!foe) continue;
            yield return Foe(foe, all);
        }
        log.AppendLine(fails == 0 ? "KẾT THÚC: ĐẠT" : $"KẾT THÚC: {fails} LỖI"); Time.captureFramerate = 0; File.WriteAllText(Dir + "probe_" + gameObject.scene.name + ".txt", log.ToString()); Finished = true;
    }

    void Check(bool ok, string what) { if (!ok) fails++; log.AppendLine((ok ? "OK  " : "LỖI ") + what); }

    void Shot(string name, Vector3 from, Vector3 at, float fov = 42)
    {
        shotCam.transform.position = from; shotCam.transform.rotation = Quaternion.LookRotation(at - from); shotCam.fieldOfView = fov;
        var req = new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest { destination = target }; UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(shotCam, req);
        var old = RenderTexture.active; RenderTexture.active = target; var t = new Texture2D(target.width, target.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); RenderTexture.active = old;
        File.WriteAllBytes(Dir + name + ".png", t.EncodeToPNG()); Destroy(t);
    }

    // Góc nhìn người chơi: sau lưng và trên vai An, nhìn về địch.
    void FoeShot(string name, Transform foe, Vector3 side) 
    {
        Vector3 c = foe.position + Vector3.up * .75f;
        foreach (float a in new[] { 0f, 20, -20, 45, -45, 75, -75, 110, -110, 150 })   // góc đầu tiên không bị cảnh che
        {
            Vector3 d = Quaternion.Euler(0, a, 0) * (foe.rotation * side); if (Physics.SphereCast(c, .18f, d.normalized, out _, d.magnitude + .2f, (1 << 0) | (1 << 3), QueryTriggerInteraction.Ignore)) continue; Shot(name, c + d, c); return;
        }
        Shot(name, c + foe.rotation * side, c);
    }

    void Teleport(Vector3 p, Quaternion r) { var cc = motor.GetComponent<CharacterController>(); cc.enabled = false; motor.transform.SetPositionAndRotation(p, r); cc.enabled = true; Physics.SyncTransforms(); }

    IEnumerator Quick()
    {
        var tile = FindObjectsByType<EarthTile>().FirstOrDefault(t => t.name == "Tile_P4_L1");
        if (tile)
        {
            yield return null; var peaks = new UnityEditor.SerializedObject(tile.GetComponentInChildren<EarthTileVisual>()).FindProperty("peaks").objectReferenceValue as Transform; var r = peaks.GetComponentInChildren<Renderer>();
            for (int i = 0; i < 2; i++) { tile.Interact(motor.gameObject); yield return new WaitForSeconds(1.5f); } Check(r.enabled && peaks.localPosition.y > -.02f, "mức 2, mặt ô trống: đỉnh Ấn Núi nhô hết");
            Teleport(tile.transform.position + new Vector3(0, .15f, .9f), Quaternion.Euler(0, 180, 0)); yield return new WaitForSeconds(.7f); Check(!r.enabled, $"An đứng trên mặt ô (y={motor.transform.position.y - tile.transform.position.y:0.00}): đỉnh rút hết"); Shot("tile_Tile_P4_L1_An_dung", tile.transform.position + new Vector3(2.2f, 2.2f, 4.2f), tile.transform.position + Vector3.up * .5f, 50);
        }
        foreach (var foe in FindObjectsByType<EnemyBrain>().Where(b => !b.GetComponentInChildren<FolkEnemyVisual>()).Take(2))
        {
            foe.gameObject.SetActive(true); yield return null; float hp = vitals.CurrentHealth, want = foe.Definition.damage, end = Time.time + 12, at = -1; bool attacked = false;
            Teleport(foe.transform.position + foe.transform.forward * 1.4f + Vector3.up * .1f, Quaternion.LookRotation(-foe.transform.forward));
            while (Time.time < end && at < 0) { Vector3 d = foe.transform.position - motor.transform.position; d.y = 0; if (d.magnitude > 1.5f) motor.AddExternalVelocity(d.normalized * 3); if (foe.State == EnemyState.Attack) attacked = true; if (vitals.CurrentHealth < hp - .5f) at = foe.StateElapsed; yield return null; }
            Check(attacked && at > 0 && Mathf.Abs(hp - vitals.CurrentHealth - want) < .6f, $"{foe.name} (không có vùng đánh mới): mất {hp - vitals.CurrentHealth:0} máu/{want}, lúc {at:0.00}s, báo đòn {foe.Definition.attackTelegraph:0.00}s");
            var h = foe.GetComponent<EnemyHealth>(); int n = 0; while (!h.IsDead && n++ < 30) h.TryTakeDamage(new DamageInfo(motor.gameObject, 20, DamageTeam.Player)); Check(h.IsDead, $"{foe.name} chết sau {n} nhát 20"); yield return new WaitForSeconds(2.5f); vitals.Heal(100);
        }
    }

    IEnumerator Tiles()
    {
        foreach (var n in new[] { "Tile_P1_1", "Tile_P4_W1", "Tile_P4_L1", "Tile_P3_1" })
        {
            var tile = FindObjectsByType<EarthTile>().FirstOrDefault(t => t.name == n); if (!tile) continue;
            bool c4 = n == "Tile_P3_1" && tile.transform.position.z < 38f; float ground = tile.transform.position.y; Vector3 p = tile.transform.position;
            Vector3 side = n == "Tile_P4_L1" ? new Vector3(-2.4f, 2.4f, -3.4f) : n == "Tile_P4_W1" ? new Vector3(3.6f, 2.3f, -1.4f) : n == "Tile_P1_1" ? new Vector3(-2.4f, 2.6f, -3.8f) : new Vector3(3.6f, 3f, 2.4f);
            if (tile.IsLocked || !tile.CanInteract(motor.gameObject)) { log.AppendLine("bỏ qua " + n); continue; }
            Shot($"tile_{n}_muc0", p + side, p + Vector3.up * .2f, 48);
            for (int l = 1; l <= 2; l++)
            {
                tile.Interact(motor.gameObject); yield return new WaitForSeconds(.22f); Shot($"tile_{n}_gan{l}", p + side * .8f, p + Vector3.up * .35f, 50); yield return new WaitForSeconds(.2f); Shot($"tile_{n}_len{l}", p + side * 1.12f + Vector3.up * .5f, p + Vector3.up * .6f, 52);
                yield return new WaitForSeconds(1.5f); Shot($"tile_{n}_muc{l}", p + side * 1.15f + Vector3.up * (.5f * l), p + Vector3.up * (.5f * l + .2f), 54);
                Check(tile.Level == l && Mathf.Abs(tile.transform.position.y - ground - l) < .01f, $"{n} mức {l}: cao {tile.transform.position.y - ground:0.00} m, khối che hết chân");
            }
            tile.Interact(motor.gameObject); yield return new WaitForSeconds(1.2f); Check(Mathf.Abs(tile.transform.position.y - ground) < .01f, n + " về mức 0");
        }
    }

    IEnumerator Foe(EnemyHealth foe, EnemyHealth[] all)
    {
        string n = foe.name; foreach (var h in all) if (h != foe && !h.name.StartsWith("Boss")) h.gameObject.SetActive(false);
        var amb = FindAnyObjectByType<WaterShadowAmbush>(); bool wet = n.StartsWith("HacAnhNuoc");
        if (wet && amb)
        {
            foreach (var h in all.Where(h => h.name.StartsWith("HacAnhNuoc") && h != foe)) h.transform.position += Vector3.down * 40;
            Teleport(new Vector3(-4.2f, .1f, 55f), Quaternion.identity); Vector3 land = foe.transform.position; var data = new UnityEditor.SerializedObject(amb); Vector3 up = land;
            for (int i = 0; i < data.FindProperty("enemies").arraySize; i++) if (data.FindProperty("enemies").GetArrayElementAtIndex(i).objectReferenceValue == foe.gameObject) up = ((Transform)data.FindProperty("risePoints").GetArrayElementAtIndex(i).objectReferenceValue).position;
            float e = Time.time + 6, t0w = -1; int wave = 0; while (!foe.gameObject.activeSelf && Time.time < e) { yield return null; if (t0w < 0 && amb.Triggered) t0w = Time.time; if (t0w > 0 && wave < 2 && Time.time > t0w + (wave == 0 ? .25f : .5f)) Shot($"{n}_0_vongsong{wave++}", up + (wave == 1 ? new Vector3(-2.2f, 2.6f, -2.6f) : new Vector3(-2.4f, 2.6f, 4.5f)), up); }
            for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(.22f); Shot($"{n}_0_troi{i}", land + new Vector3(-.6f, 1.9f, -4.4f), foe.transform.position + Vector3.up * .4f, 55); }
            yield return new WaitForSeconds(.5f);
        }
        foe.gameObject.SetActive(true); yield return null;
        var brain = foe.GetComponent<EnemyBrain>(); var vis = foe.GetComponentInChildren<FolkEnemyVisual>(); var box = vis.Hitbox; var an = vis.GetComponent<Animator>(); var agent = foe.GetComponent<NavMeshAgent>();
        Vector3 dir = foe.transform.forward; Vector3 spot = foe.transform.position + dir * 4f; if (NavMesh.SamplePosition(spot, out var hit, 2f, NavMesh.AllAreas)) spot = hit.position;
        FoeShot(n + "_1_dung", foe.transform, new Vector3(1.9f, .55f, 1.9f));
        Teleport(spot + Vector3.up * .05f, Quaternion.LookRotation(-dir)); vitals.enabled = true;

        // Di chuyển
        float until = Time.time + 12; bool moved = false; int frames = 0;
        while (Time.time < until && brain.State != EnemyState.Attack) { yield return null; if (an.GetCurrentAnimatorStateInfo(0).IsName("Move")) { moved = true; if (++frames == 12 || frames == 20) FoeShot($"{n}_2_di{frames}", foe.transform, new Vector3(2.6f, .5f, .8f)); } if (Vector3.Distance(foe.transform.position, motor.transform.position) > 7f) Teleport(foe.transform.position + foe.transform.forward * 3f, Quaternion.identity); }
        Check(moved, n + " chạy clip Move khi agent di chuyển");

        // Ba đòn: mốc mở vùng đánh so với thời gian báo đòn, số lần trúng
        for (int a = 0; a < 3; a++)
        {
            until = Time.time + 10; while (brain.State != EnemyState.Attack && Time.time < until) { Vector3 d = foe.transform.position - motor.transform.position; d.y = 0; if (d.magnitude > 1.6f) motor.AddExternalVelocity(d.normalized * 3); yield return null; }
            if (brain.State != EnemyState.Attack) { Check(false, n + " không ra đòn"); yield break; }
            float open = -1, close = -1, hp = vitals.CurrentHealth; int hits = 0; bool s1 = false, s2 = false, s3 = false; float tel = brain.Definition.attackTelegraph;
            while (brain.State == EnemyState.Attack)
            {
                if (box.IsOpen && open < 0) open = brain.StateElapsed; if (!box.IsOpen && open >= 0 && close < 0) close = brain.StateElapsed;
                if (vitals.CurrentHealth < hp - .5f) { hits++; hp = vitals.CurrentHealth; }
                if (a < 2) { Vector3 side = a == 0 ? new Vector3(2.7f, .7f, 1.1f) : new Vector3(-1.1f, 1.1f, 3.6f); if (!s1 && brain.StateElapsed > tel * .6f) { s1 = true; FoeShot($"{n}_3_danh{a}_a", foe.transform, side); } if (!s2 && open >= 0) { s2 = true; yield return null; FoeShot($"{n}_3_danh{a}_b", foe.transform, side); } if (!s3 && brain.StateElapsed > tel + .14f) { s3 = true; FoeShot($"{n}_3_danh{a}_c", foe.transform, side); } }
                yield return null;
            }
            Check(open > 0 && Mathf.Abs(open - tel) < .07f, $"{n} đòn {a + 1}: vùng đánh mở {open:0.00}s (báo đòn {tel:0.00}s), đóng {close:0.00}s"); Check(hits <= 1, $"{n} đòn {a + 1}: trúng {hits} lần"); Check(!box.IsOpen, n + " hết đòn thì vùng đánh đóng");
            vitals.Heal(100);
        }

        // Giáp / choáng bằng Focus
        var shell = foe.GetComponent<ArmorShellReceiver>(); var lan = foe.GetComponent<EnemyLanternReceiver>(); var so = new UnityEditor.SerializedObject((Object)shell ?? lan);
        if (shell) { FoeShot(n + "_4_giap", foe.transform, new Vector3(1.4f, .6f, 2f)); float b = Time.time; while (shell.ShellIntact && Time.time < b + 4) { shell.ReceiveFocus(Time.deltaTime); yield return null; } Check(!shell.ShellIntact && Time.time - b < 1.7f, $"{n} vỡ giáp sau {Time.time - b:0.00}s Focus"); yield return new WaitForSeconds(.12f); FoeShot(n + "_4_vogiap", foe.transform, new Vector3(1.4f, .6f, 2.4f)); yield return new WaitForSeconds(1.2f); }
        else if (so.FindProperty("enableStun").boolValue)
        {
            until = Time.time + 8; while (brain.State != EnemyState.Attack && Time.time < until) { Vector3 d = foe.transform.position - motor.transform.position; d.y = 0; if (d.magnitude > 1.6f) motor.AddExternalVelocity(d.normalized * 3); lan.ReceiveFocus(0.0001f); yield return null; }
            float b = Time.time; while (!lan.IsStunned && Time.time < b + 5) { lan.ReceiveFocus(Time.deltaTime); yield return null; } b = Time.time; yield return null; yield return null; Check(brain.State == EnemyState.Stunned && !box.IsOpen, n + " choáng thì ngắt đòn, vùng đánh đóng"); Check(Mathf.Approximately(lan.DamageMultiplier, 1.5f), n + " nhận ×1,5 khi bị soi");
            yield return new WaitForSeconds(.5f); FoeShot(n + "_4_choang1", foe.transform, new Vector3(2.2f, .8f, 1.9f)); yield return new WaitForSeconds(.35f); FoeShot(n + "_4_choang2", foe.transform, new Vector3(2.2f, .8f, 1.9f)); while (lan.IsStunned) yield return null; Check(true, $"{n} choáng {Time.time - b:0.0}s"); yield return new WaitForSeconds(.3f);
        }

        // Chết
        Transform t0 = foe.transform; Vector3 pos = t0.position; Quaternion rot = t0.rotation; Vector3 cam = pos + rot * new Vector3(2.5f, 1.2f, 2.4f), look = pos + Vector3.up * .5f; int guard = 0;
        while (!foe.IsDead && guard++ < 30) foe.TryTakeDamage(new DamageInfo(motor.gameObject, 20, DamageTeam.Player)); Check(foe.IsDead, n + $" chết sau {guard} nhát 20"); Check(!box.IsOpen, n + " chết thì vùng đánh đóng");
        float t1 = Time.time; int wall = (1 << 0) | (1 << 3); if (Physics.Linecast(look, cam, wall)) { cam = pos + rot * new Vector3(-2.5f, 1.2f, 2.4f); if (Physics.Linecast(look, cam, wall)) cam = pos + rot * new Vector3(-2.2f, 1.6f, -2.6f); } Teleport(pos + rot * Vector3.forward * 2.2f + Vector3.up * .1f, rot * Quaternion.Euler(0, 180, 0)); foreach (float at in new[] { .15f, .38f, .62f, .95f, 1.6f, 2.2f }) { while (Time.time - t1 < at) yield return null; Shot($"{n}_5_chet_{at * 100:000}", cam, look, 46); } yield return new WaitForSeconds(1.2f);
        Check(foe == null, n + " được dọn sau khi chết"); Check(FindObjectsByType<FolkDebris>().Length == 0, n + " mảnh vỡ tự dọn");
    }
}
#endif
