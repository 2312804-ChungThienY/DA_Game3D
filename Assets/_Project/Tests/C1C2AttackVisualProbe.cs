#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Opt-in visual runtime check. No combat, puzzle or save mutations.
public sealed class C1C2AttackVisualProbe : MonoBehaviour
{
    private readonly List<string> checks = new List<string>();
    private readonly List<string> errors = new List<string>();
    private GameObject fixture;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartIfRequested()
    {
        if (!SessionState.GetBool("SonDoong.C1C2AttackVisualProbe", false)) return;
        SessionState.SetBool("SonDoong.C1C2AttackVisualProbe", false);
        var probe = new GameObject("C1C2AttackVisualProbe");
        DontDestroyOnLoad(probe);
        probe.AddComponent<C1C2AttackVisualProbe>();
    }

    private void OnEnable() => Application.logMessageReceived += OnLog;
    private void OnDisable() => Application.logMessageReceived -= OnLog;

    private void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message);
    }

    private static void Ref(Object target, string field, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private void Check(bool ok, string label)
    {
        if (!ok) throw new System.Exception(label);
        checks.Add(label);
    }

    private IEnumerator Start()
    {
        string failure = null;
        fixture = new GameObject("VIS_AttackVisual_Fixture");
        DontDestroyOnLoad(fixture);
        yield return null;
        IEnumerator run = Run();
        while (true)
        {
            bool more;
            object current = null;
            try { more = run.MoveNext(); if (more) current = run.Current; }
            catch (System.Exception e) { failure = e.ToString(); break; }
            if (!more) break;
            yield return current;
        }
        Directory.CreateDirectory("docs/reports");
        string path = "docs/reports/C1C2_AttackVisual_PlayMode_2026-11-11.txt";
        File.WriteAllLines(path, new[] { "Unity 6000.4.8f1 Editor Play Mode; opt-in visual fixture; no combat or puzzle simulation.", "checks=" + checks.Count, "failure=" + (failure ?? "none"), "runtimeErrors=" + errors.Count }.Concat(checks).Concat(errors));
        if (fixture != null) Destroy(fixture);
        EditorApplication.isPlaying = false;
    }

    private IEnumerator Run()
    {
        var drum = new GameObject("Drum"); drum.transform.SetParent(fixture.transform); drum.transform.localScale = Vector3.one * 0.1f; drum.SetActive(false);
        var head = new GameObject("EngravedTop").transform; head.SetParent(drum.transform); head.localPosition = Vector3.up;
        var rumble = drum.AddComponent<DrumHeadRumble>(); Ref(rumble, "drumhead", head); drum.SetActive(true);
        Vector3 headRest = head.localPosition; Vector3 headRestWorld = head.position; rumble.Strike();
        yield return new WaitForSeconds(0.07f);
        Check(Mathf.Abs(head.position.y - headRestWorld.y) > 0.008f, "C1 engraved drumhead moves visibly upward/downward despite imported scale");
        yield return new WaitForSeconds(0.7f);
        Check(Vector3.Distance(head.localPosition, headRest) < 0.0001f, "C1 drumhead returns exactly to rest");

        var bell = new GameObject("Bell"); bell.transform.SetParent(fixture.transform); bell.SetActive(false);
        var hanger = new GameObject("Hanger").transform; hanger.SetParent(bell.transform); hanger.localPosition = Vector3.up * 2f;
        var body = new GameObject("BronzeBody").transform; body.SetParent(bell.transform); body.localPosition = Vector3.up;
        var chain = new GameObject("Chain").transform; chain.SetParent(bell.transform); chain.localPosition = Vector3.up * 1.5f;
        var sway = bell.AddComponent<BellSway>(); Ref(sway, "hanger", hanger); Ref(sway, "bellBody", body); Ref(sway, "chain", chain); bell.SetActive(true);
        Vector3 bodyRest = body.localPosition; Quaternion bodyRotation = body.localRotation; sway.Strike();
        yield return new WaitForSeconds(0.1f);
        Check(Quaternion.Angle(body.localRotation, bodyRotation) > 0.2f && Vector3.Distance(body.localPosition, bodyRest) > 0.001f, "C2 bell body swings from hanger");
        yield return new WaitForSeconds(1.3f);
        Check(Quaternion.Angle(body.localRotation, bodyRotation) < 0.01f && Vector3.Distance(body.localPosition, bodyRest) < 0.0001f, "C2 bell body returns exactly to rest");

        var attack = new GameObject("Attack"); attack.transform.SetParent(fixture.transform); attack.SetActive(false);
        var effect = attack.AddComponent<AttackVisualEffects>();
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Vendor/Imported/Eric VFX Studio/Free Game VFX/Prefab/FX_Purple_Hit_02.prefab");
        Check(prefab != null, "Existing A25 URP VFX prefab is available"); Ref(effect, "primaryPrefab", prefab); attack.SetActive(true);
        effect.PlayPrimary(Vector3.up, Quaternion.identity);
        yield return new WaitForSeconds(0.12f);
        var pool = attack.transform.Find("VIS_Attack_FX_Purple_Hit_02");
        Check(pool != null && pool.gameObject.activeSelf && pool.GetComponentsInChildren<ParticleSystem>(true).Length == 9, "Attack starts existing URP particle system");
        Check(pool.GetComponentsInChildren<Collider>(true).Length == 0, "Attack VFX adds no colliders");
        yield return new WaitForSeconds(1.05f);
        Check(!pool.gameObject.activeSelf, "Attack VFX stops after its short window");
        effect.PlayPrimary(Vector3.up, Quaternion.identity);
        Check(attack.transform.childCount == 1 && pool.gameObject.activeSelf, "Repeated attack reuses one VFX instance");
        yield return new WaitForSeconds(1.15f);
        foreach (string name in new[] { "FX_Orange_Slash_1", "FX_Green_Hit", "FX_Greenlight_shrink" })
        {
            var actor = new GameObject(name); actor.transform.SetParent(fixture.transform); actor.SetActive(false);
            var emitter = actor.AddComponent<AttackVisualEffects>();
            var source = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Vendor/Imported/Eric VFX Studio/Free Game VFX/Prefab/" + name + ".prefab");
            Check(source != null, "Existing attack source available: " + name);
            Ref(emitter, "primaryPrefab", source); actor.SetActive(true);
            emitter.PlayPrimary(Vector3.up, Quaternion.identity);
            yield return new WaitForSeconds(0.12f);
            Check(actor.transform.childCount == 1 && actor.transform.GetChild(0).gameObject.activeSelf && actor.GetComponentsInChildren<ParticleSystem>(true).Length > 0, "Attack effect plays in Editor: " + name);
            yield return new WaitForSeconds(1.05f);
            Check(!actor.transform.GetChild(0).gameObject.activeSelf, "Attack effect stops: " + name);
        }
        Check(errors.Count == 0, "No runtime error in visual probe");
    }
}
#endif
