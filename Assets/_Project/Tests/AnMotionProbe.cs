#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Chụp và đo các động tác của An khi game đang chạy thật (gọi AnMotionProbe.Run trong Play Mode, khi đã vào một chương).
// An được đưa lên một sàn trống; đòn chém đi qua CombatController, lộn qua DodgeController, sát thương qua PlayerVitals.
public sealed class AnMotionProbe : MonoBehaviour
{
    const int W = 260, H = 300, Cols = 12;
    string dir;
    readonly List<string> log = new List<string>();
    PlayerMotor motor; Animator animator; CombatController combat; DodgeController dodge; PlayerVitals vitals; PlayerStamina stamina;
    PlayerMeleeVisual knife; LanternHandSocket lamp; Camera cam; RenderTexture rt;
    static readonly Vector3 Home = new Vector3(1000f, 20f, 1000f);

    public static void Run(string folder)
    {
        var go = new GameObject("AnMotionProbe");
        go.AddComponent<AnMotionProbe>().dir = folder;
    }

    void Attack() => typeof(CombatController).GetField("bufferedAttackTime", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(combat, Time.time);
    void Check(bool ok, string what) => log.Add((ok ? "ĐẠT " : "LỖI ") + what);

    IEnumerator Start()
    {
        motor = FindAnyObjectByType<PlayerMotor>(); animator = motor.GetComponent<Animator>();
        combat = motor.GetComponent<CombatController>(); dodge = motor.GetComponent<DodgeController>();
        vitals = motor.GetComponent<PlayerVitals>(); stamina = motor.GetComponent<PlayerStamina>();
        knife = motor.GetComponent<PlayerMeleeVisual>(); lamp = motor.GetComponentInChildren<LanternHandSocket>(true);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.layer = 3; floor.transform.position = Home + Vector3.down * .3f; floor.transform.localScale = new Vector3(60, .6f, 60);
        cam = new GameObject("AnMotionCam").AddComponent<Camera>();
        cam.enabled = false; cam.fieldOfView = 34; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.2f, .25f, .29f);
        var key = new GameObject("AnMotionKey").AddComponent<Light>(); key.type = LightType.Directional; key.intensity = 1.5f; key.transform.rotation = Quaternion.Euler(35, 215, 0);
        rt = new RenderTexture(W, H, 24);
        float capture = Time.captureDeltaTime; Time.captureDeltaTime = 1f / 60f;

        yield return Row("chem_hai_nhat", 90, new[] { 4, 9, 13, 18, 24, 36, 44, 50, 55, 60, 72, 100 }, f => { if (f == 0 || f == 38) Attack(); }, true);
        yield return Row("chem_hai_nhat_truoc", 25, new[] { 4, 9, 13, 18, 24, 36, 44, 50, 55, 60, 72, 100 }, f => { if (f == 0 || f == 38) Attack(); }, true);
        yield return Row("chem_mot_nhat", 60, new[] { 4, 9, 13, 18, 24, 32, 38, 44, 50, 56, 62, 75 }, f => { if (f == 0) Attack(); }, true);
        yield return Row("lon_roi_dam", 90, new[] { 2, 5, 9, 14, 19, 24, 29, 34, 40, 46, 60, 80 }, f => { if (f == 0) dodge.TryStartRoll(); if (f == 24) Attack(); }, false);
        yield return Row("lon", 90, new[] { 2, 5, 9, 13, 17, 21, 25, 29, 33, 38, 44, 60 }, f => { if (f == 0) dodge.TryStartRoll(); }, false);
        yield return Row("tuong_tac", 60, new[] { 2, 6, 9, 12, 15, 18, 21, 25, 30, 35, 40, 50 }, f =>
        {
            if (f == 0) ((Action)typeof(InteractionScanner).GetField("Interacted", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(motor.GetComponent<InteractionScanner>()))?.Invoke();
        }, true);
        yield return Row("trung_don", 90, new[] { 1, 3, 5, 7, 9, 12, 15, 18, 21, 25, 30, 40 }, f => { if (f == 0) vitals.TryTakeDamage(new DamageInfo(null, 1, DamageTeam.Neutral)); }, true);

        Time.captureDeltaTime = capture;
        Destroy(floor); Destroy(cam.gameObject); Destroy(key.gameObject); rt.Release();
        log.Add("KẾT THÚC");
        File.WriteAllLines(Path.Combine(dir, "an_motion.txt"), log);
        Destroy(gameObject);
    }

    IEnumerator Row(string label, float yaw, int[] frames, Action<int> act, bool upright)
    {
        vitals.RestoreFull();
        motor.Teleport(Home, Quaternion.identity); stamina.RestoreFull();
        motor.GetComponent<PlayerCameraController>().SetAngles(0, 0);
        for (int i = 0; i < 50; i++) yield return null;
        var sheet = new Texture2D(W * Cols, H, TextureFormat.RGB24, false);
        float back = 99f, knifeGap = 0f, lampGap = 0f, lowest = 9f, jump = 0f; int at = 0, col = 0;
        Vector3 lastHand = Vector3.zero;
        for (int f = 0; f <= frames[frames.Length - 1]; f++)
        {
            act(f);
            yield return new WaitForEndOfFrame();
            Transform t = motor.transform;
            Vector3 P(HumanBodyBones b) => t.InverseTransformPoint(animator.GetBoneTransform(b).position);
            Vector3 d = P(HumanBodyBones.Neck) - (P(HumanBodyBones.LeftUpperLeg) + P(HumanBodyBones.RightUpperLeg)) * .5f;
            float lean = Mathf.Atan2(d.z, d.y) * Mathf.Rad2Deg;
            if (lean < back) { back = lean; at = f; }
            lowest = Mathf.Min(lowest, P(HumanBodyBones.LeftFoot).y, P(HumanBodyBones.RightFoot).y, P(HumanBodyBones.Head).y);
            knifeGap = Mathf.Max(knifeGap, Vector3.Distance(knife.KnifeGrip.position, animator.GetBoneTransform(HumanBodyBones.RightHand).position));
            if (lamp.gameObject.activeInHierarchy) lampGap = Mathf.Max(lampGap, Vector3.Distance(lamp.transform.position, animator.GetBoneTransform(HumanBodyBones.LeftHand).position));
            Vector3 hand = P(HumanBodyBones.RightHand);
            if (f > 0) jump = Mathf.Max(jump, Vector3.Distance(hand, lastHand));
            lastHand = hand;
            if (Array.IndexOf(frames, f) < 0) continue;
            cam.transform.position = t.position + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 1.2f, 4.2f);
            cam.transform.LookAt(t.position + Vector3.up * .95f);
            RenderPipeline.SubmitRenderRequest(cam, new UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture before = RenderTexture.active; RenderTexture.active = rt;
            sheet.ReadPixels(new Rect(0, 0, W, H), W * col++, 0); RenderTexture.active = before;
        }
        sheet.Apply(); File.WriteAllBytes(Path.Combine(dir, "an_" + label + ".png"), sheet.EncodeToPNG()); Destroy(sheet);
        log.Add($"== {label}: ngửa nhất {back:0}° ở khung {at}, dao cách tay {knifeGap:0.00}, đèn cách tay {lampGap:0.00}, điểm thấp nhất {lowest:0.00}, tay đi nhanh nhất {jump:0.00} m/khung");
        if (upright) Check(back > -12f, label + ": thân không ngửa ra sau quá 12°");
        Check(knifeGap < .12f, label + ": dao nằm trong tay");
        Check(lampGap < .12f, label + ": đèn nằm trong tay");
        Check(lowest > (upright ? .04f : -.02f), label + ": không lún xuống sàn");
    }
}
#endif
