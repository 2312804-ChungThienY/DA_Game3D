#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Armed explicitly; exercises the C2 user feedback without changing personal saves.
public sealed class Chapter02FollowupProbe : MonoBehaviour
{
    [Serializable] sealed class Report
    {
        public string environment = "Unity 6000.4.8f1 Editor Play Mode; actual C2 scene and bell controller, direct world-state fixtures, AI isolated. Not a full manual playthrough or Windows build.";
        public List<string> checks = new List<string>(), failures = new List<string>(), errors = new List<string>();
    }
    readonly Report report = new Report();
    string[] savePaths; byte[][] saveBytes; bool finished, oldBackground; float started;
    static T[] All<T>() where T : Component => FindObjectsByType<T>(FindObjectsInactive.Include);
    static T Find<T>() where T : Component => FindAnyObjectByType<T>();
    static T Field<T>(object o, string name) => (T)o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o);
    static byte[] Bytes(string p) => File.Exists(p) ? File.ReadAllBytes(p) : null;
    static bool Same(byte[] a, byte[] b) => a == null ? b == null : b != null && a.SequenceEqual(b);
    static Bounds Geometry(Transform t)
    {
        var renderers = t.GetComponentsInChildren<Renderer>(true).Where(r => r is MeshRenderer || r is SkinnedMeshRenderer).ToArray();
        if (renderers.Length == 0) throw new InvalidOperationException("No geometry: " + t.name);
        var bounds = renderers[0].bounds; foreach (var r in renderers.Skip(1)) bounds.Encapsulate(r.bounds); return bounds;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Arm()
    {
        if (!SessionState.GetBool("SonDoong.C2FollowupProbe", false)) return;
        SessionState.SetBool("SonDoong.C2FollowupProbe", false);
        var g = new GameObject("C2FollowupProbe"); DontDestroyOnLoad(g); g.AddComponent<Chapter02FollowupProbe>();
    }
    void Awake()
    {
        started = Time.realtimeSinceStartup; oldBackground = Application.runInBackground; Application.runInBackground = true;
        string p = Path.Combine(Application.persistentDataPath, "save_v1.json"); savePaths = new[] { p, p + ".bak", p + ".tmp" }; saveBytes = savePaths.Select(Bytes).ToArray();
        Application.logMessageReceived += Log;
        foreach (var c in All<EnemyBrain>()) c.enabled = false;
        foreach (var c in All<ThrowerBrain>()) c.enabled = false;
        foreach (var c in All<ArenaGate>()) c.enabled = false;
        foreach (var c in All<BossChimLac>()) c.enabled = false;
        foreach (var c in All<CheckpointTrigger>()) c.enabled = false;
    }
    void Log(string message, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) report.errors.Add(message); }
    void Check(bool ok, string name) { if (!ok) throw new InvalidOperationException(name); report.checks.Add(name); }
    void Update() { if (!finished && Time.realtimeSinceStartup - started > 75) { report.failures.Add("Probe timeout 75s"); Finish(); } }
    IEnumerator Wait(Func<bool> condition, float seconds, string name)
    {
        float end = Time.realtimeSinceStartup + seconds; while (!condition() && Time.realtimeSinceStartup < end) yield return null; Check(condition(), name);
    }
    IEnumerator Start()
    {
        var stack = new Stack<IEnumerator>(); stack.Push(Run());
        while (stack.Count > 0)
        {
            bool more = false; object next = null; Exception error = null;
            try { more = stack.Peek().MoveNext(); if (more) next = stack.Peek().Current; } catch (Exception e) { error = e; }
            if (error != null) { report.failures.Add(error.ToString()); break; }
            if (!more) { stack.Pop(); continue; }
            if (next is IEnumerator nested) stack.Push(nested); else yield return next;
        }
        Finish();
    }
    IEnumerator Run()
    {
        yield return Wait(() => SceneManager.GetActiveScene().name == GameSession.SecondChapterScene && AppRoot.Instance &&
            AppRoot.Instance.Session.State == GameSession.SessionState.Playing && Find<SaveService>()?.IsReady == true, 35, "C2 scene and native save service ready");
        var world = Find<WorldStateStore>(); world.Restore(new WorldSnapshot()); yield return null;
        var pickups = All<ItemPickup>();
        Check(pickups.Length == 12, "All historical pickup IDs retained for native save compatibility");
        var leaves = pickups.Where(p => p.gameObject.activeInHierarchy && Field<string>(p, "itemId") == InventoryService.LaCam).ToArray();
        var mushrooms = pickups.Where(p => p.gameObject.activeInHierarchy && Field<string>(p, "itemId") == InventoryService.LinhChi).ToArray();
        Check(leaves.Length == 3 && mushrooms.Length == 3, "Exactly three collectible leaves and three mushrooms are active");
        Check(leaves.All(p => p.GetComponentsInChildren<Renderer>().Any(r => r.enabled)) && leaves.All(p => p.transform.Find("VIS_LaCam_PurpleLeaves")), "All three leaf clusters render green and purple leaf models");
        Check(leaves.Min(p => p.transform.position.y) < 1 && leaves.Max(p => p.transform.position.y) > 18 && mushrooms.Min(p => p.transform.position.y) < 1 && mushrooms.Max(p => p.transform.position.y) > 18, "Both ingredients span the lower, middle and upper route");
        var gate = Find<DoubleLeafGate>(); var left = Field<Transform>(gate, "leftLeaf"); var right = Field<Transform>(gate, "rightLeaf"); var doorBounds = Geometry(left); doorBounds.Encapsulate(Geometry(right));
        Check(Mathf.Abs(doorBounds.min.y - 18f) < .15f && doorBounds.size.y > 3.8f, "Entry doors touch the y=18 floor and fill the 4m tall opening");
        Check(left.GetComponentInChildren<MeshFilter>().sharedMesh.name.Contains("Right") && right.GetComponentInChildren<MeshFilter>().sharedMesh.name.Contains("Left"), "Mirrored arch panels meet correctly at the centre");
        var exit = Find<ChapterExit>(); var portal = Field<GameObject>(exit, "portalVisual"); var altar = Find<RelicAltar>();
        Check(!portal.activeSelf && Vector3.Distance(exit.transform.position, altar.transform.position) < 5f, "Exit stays hidden before restoration and is near the final altar");
        var path = new NavMeshPath(); Check(NavMesh.CalculatePath(altar.transform.position, exit.transform.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete, "Final altar to exit is a complete walkable NavMesh path");
        world.TryAdd(StateSet.Bosses, "c2_boss_chim_lac"); world.TryAdd(StateSet.Puzzles, "c2_relic_restored"); yield return null;
        Check(portal.activeInHierarchy && portal.transform.Find("VIS_Exit_JadeHalo") && !world.Has(StateSet.Puzzles, "c2_linhthan_done"), "Exit arch and jade guide appear immediately after restoration");
        Check(exit.CanInteract(Find<PlayerMotor>().gameObject) && exit.Prompt.Contains("Chim Lạc"), "Exit gives an in-world hint while the final answer is pending");
        exit.Interact(Find<PlayerMotor>().gameObject); Check(SceneManager.GetActiveScene().name == GameSession.SecondChapterScene, "Early exit interaction cannot bypass the Chim Lạc answer");
        world.TryAdd(StateSet.Puzzles, "c2_linhthan_done"); yield return null;
        Check(portal.activeInHierarchy && exit.CanInteract(Find<PlayerMotor>().gameObject) && !exit.Prompt.Contains("Nghe lời"), "Same visible exit becomes usable after final answer");
        var bells = All<SequenceInputNode>().Where(b => b.name.StartsWith("Bell_")).ToArray(); Check(bells.Length == 3 && bells.All(b => b.transform.Find("VIS_Bell_EngravedBronze")) && bells.All(b => b.transform.Find("VIS_WarmBellGlow")), "Three larger sculpted bells keep original interaction roots");
        Physics.SyncTransforms();
        var scanner = Find<InteractionScanner>(); var detectionMask = Field<LayerMask>(scanner, "detectionMask");
        foreach (var bell in bells)
        {
            var collider = bell.GetComponentInChildren<SphereCollider>(true);
            var origin = bell.transform.position + new Vector3(0, -1.3f, 2.2f);
            var direction = (collider.bounds.center - origin).normalized;
            Check(Physics.Raycast(origin, direction, out var hit, 3.5f, detectionMask, QueryTriggerInteraction.Ignore) &&
                hit.collider.GetComponentInParent<SequenceInputNode>() == bell && hit.distance < 3f &&
                bell.CanInteract(Find<PlayerMotor>().gameObject), bell.name + " visible bronze body is interactable in scanner range");
        }
        var checkpointFires = All<CheckpointAltar>().Select(c => c.transform.Find("VIS_C2_Checkpoint_BurningFire")).ToArray();
        Check(checkpointFires.Length == 2 && checkpointFires.All(f => f && f.gameObject.activeInHierarchy &&
            f.GetComponentsInChildren<ParticleSystem>().Count(p => p.isPlaying && p.emission.enabled) == 2),
            "Both C2 checkpoint flames and embers animate in Play Mode");
        var puzzle = Find<SequencePuzzleController>();
        Check(Field<string>(puzzle, "firstMistakeHint").Contains("phù điêu") && Field<string>(puzzle, "repeatedMistakeHint").Contains("2 lông"), "Bell mistakes offer progressive clue, then explicit order");
        Check(puzzle.TryInput("bell_1"), "Wrong bell input accepted for feedback");
        yield return new WaitForSeconds(1.1f); Check(puzzle.Progress == 0 && !puzzle.IsSolved, "Wrong order resets cleanly without solving");
        foreach (var step in new[] { "bell_2", "bell_3", "bell_1" })
        {
            Check(puzzle.TryInput(step), "Correct bell " + step + " accepted");
            yield return new WaitForSeconds(.31f);
        }
        Check(puzzle.IsSolved && world.Has(StateSet.Puzzles, "c2_pz_chuong_gio"), "Bell solution 2-3-1 still activates the original puzzle state");
        var ghost = All<EnemyPresentation>().First(); var animator = Field<Animator>(ghost, "animator");
        Check(animator.runtimeAnimatorController is AnimatorOverrideController, "C2 Ghost uses its own stun animation override");
        var torso = animator.transform.Find("Fit/Ghost/CharacterArmature/Root/Torso"); Check(torso != null, "Ghost torso bone exists on C2 rig");
        var oldCulling = animator.cullingMode; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var actorYaw = ghost.transform.rotation; animator.Play("Stunned", 0, 0); animator.Update(0); animator.Update(.30f); var swayRight = torso.localRotation;
        animator.Update(.60f); var swayLeft = torso.localRotation;
        var swayAngle = Quaternion.Angle(swayRight, swayLeft); var actorAngle = Quaternion.Angle(actorYaw, ghost.transform.rotation);
        Check(swayAngle > 7f && swayAngle < 20f && actorAngle < .1f, "Stunned ghost sways slightly left/right without rotating its actor root (torso=" + swayAngle.ToString("F2") + "°, actor=" + actorAngle.ToString("F2") + "°, state=" + animator.GetCurrentAnimatorStateInfo(0).shortNameHash + ", priorCulling=" + oldCulling + ")");
        Check(savePaths.Select((p, i) => Same(Bytes(p), saveBytes[i])).All(x => x), "Personal save files remain unchanged by the follow-up probe");
    }
    void Finish()
    {
        if (finished) return; finished = true; Time.timeScale = 1;
        try { for (int i = 0; i < savePaths.Length; i++) if (!Same(Bytes(savePaths[i]), saveBytes[i])) { if (saveBytes[i] == null) File.Delete(savePaths[i]); else File.WriteAllBytes(savePaths[i], saveBytes[i]); } }
        catch (Exception e) { report.failures.Add("Save preservation: " + e); }
        Application.runInBackground = oldBackground; Application.logMessageReceived -= Log;
        Directory.CreateDirectory("docs/reports"); File.WriteAllText("docs/reports/C2_Followup_PlayMode_2026-11-09.json", JsonUtility.ToJson(report, true)); EditorApplication.isPlaying = false;
    }
    void OnDestroy() { if (!finished) Finish(); }
}
#endif
