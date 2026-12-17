using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Dựng các clip hành động của An từ Universal Animation Library 1 và 2 [Standard] của Quaternius (CC0).
// Clip gốc chỉ cần khi dựng lại: giải nén hai FBX vào SourceFolder (xem SourceAssets/AnMotion/README.md), Humanoid, Hips = pelvis.
// Nhịp gameplay không đổi: chém gây sát thương 0,15–0,30 giây, lộn 0,45 giây. Clip được giãn thời gian cho khớp nhịp đó,
// phần sau 0,65 giây chỉ là động tác thu người khi An đứng yên. Ghi đè tại chỗ nên GUID và controller giữ nguyên.
public static class AnMotionSetup
{
    public const string SourceFolder = "Assets/_Project/Animations/UALImport";
    private const string Folder = "Assets/_Project/Animations/";
    private const string ControllerPath = Folder + "AC_An.controller";
    public const string LotusPrefab = "Assets/_Project/Prefabs/Player/PF_LotusLanternHand.prefab";
    private const float Fps = 60f;

    private sealed class Source
    {
        public readonly float Length;
        private readonly Dictionary<string, AnimationCurve> curves = new Dictionary<string, AnimationCurve>();
        public Source(AnimationClip clip)
        {
            Length = clip.length;
            foreach (EditorCurveBinding b in AnimationUtility.GetCurveBindings(clip))
                if (b.type == typeof(Animator)) curves[b.propertyName] = AnimationUtility.GetEditorCurve(clip, b);
        }
        public Dictionary<string, float> At(float t) => curves.ToDictionary(p => p.Key, p => p.Value.Evaluate(t));
    }

    [MenuItem("Tools/Son Doong/Rebuild An Motion (UAL)")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Dừng Play Mode trước khi dựng clip.");
        Dictionary<string, AnimationClip> lib = new[] { "UAL1_Standard.fbx", "UAL2_Standard.fbx" }
            .SelectMany(f => AssetDatabase.LoadAllAssetsAtPath(SourceFolder + "/" + f)).OfType<AnimationClip>()
            .Where(c => !c.name.StartsWith("__")).GroupBy(c => c.name.Replace("Armature|", "")).ToDictionary(g => g.Key, g => g.First());
        if (lib.Count == 0) throw new FileNotFoundException("Thiếu clip nguồn trong " + SourceFolder + " (xem SourceAssets/AnMotion/README.md).");
        Source S(string n) => new Source(lib[n]);

        Dictionary<string, float> calm = S("Idle_Loop").At(0f);
        // Mỗi cặp: (giây trong game, giây trong clip gốc).
        Write("AN_Slash1", new[] { S("Sword_Regular_A"), S("Sword_Regular_A_Rec") },
            new[] { (0f, .07f), (.15f, .205f), (.22f, .265f), (.30f, .345f), (.48f, .433f), (.65f, .60f), (1.10f, 1.15f) },
            (v, t) => { LimitYaw(v, 62f); Mix(v, calm, .28f); });
        Write("AN_Slash2", new[] { S("Sword_Regular_B"), S("Sword_Regular_B_Rec") },
            new[] { (0f, .05f), (.15f, .18f), (.22f, .245f), (.30f, .31f), (.44f, .52f), (.65f, .98f), (1.10f, 1.50f) },
            (v, t) => { LimitYaw(v, 62f); Mix(v, calm, .34f); });
        Write("AN_Lunge", new[] { S("Sword_Dash") },
            new[] { (0f, .10f), (.13f, .25f), (.22f, .36f), (.30f, .45f), (.46f, .85f), (.65f, 1.12f), (1.10f, 1.55f) },
            (v, t) => { LimitYaw(v, 75f); Mix(v, calm, .22f); });
        Write("AN_Roll", new[] { S("Roll") },
            new[] { (0f, .16f), (.10f, .38f), (.28f, .70f), (.45f, 1.0f), (.66f, 1.40f) },
            (v, t) => { if (v["RootT.y"] > .72f) v["RootT.y"] = Mathf.Lerp(.72f + (v["RootT.y"] - .72f) * .35f, v["RootT.y"], Mathf.InverseLerp(.28f, .50f, t)); });
        Write("AN_Death", new[] { S("Death01") }, new[] { (0f, .05f), (2.1f, 2.39f) }, null);
        Write("AN_Interact", new[] { S("PickUp_Table") },
            new[] { (0f, .02f), (.20f, .24f), (.30f, .33f), (.60f, .80f) }, (v, t) => Mirror(v));
        // Trúng đòn: gập người che bụng, cằm thu lại. Layer này chỉ lấy nửa thân trên.
        Write("AN_Hit", new[] { S("Hit_Chest") }, new[] { (0f, 0f), (.09f, .02f), (.42f, .33f) }, (v, t) =>
        {
            float e = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.42f, .10f, t));
            foreach (string k in new[] { "Neck Nod Down-Up", "Head Nod Down-Up" }) v[k] = calm[k] - .22f * e;
            v["Spine Front-Back"] = calm["Spine Front-Back"] - .30f * e;
            v["Chest Front-Back"] = calm["Chest Front-Back"] - .22f * e;
        });
        Write("AN_LanternHold", new[] { S("Idle_Lantern_Loop") }, new[] { (0f, 0f), (lib["Idle_Lantern_Loop"].length, lib["Idle_Lantern_Loop"].length) }, (v, t) => { Mirror(v); Mix(v, calm, .3f); }, true);

        TuneController();
        AssetDatabase.SaveAssets();
        Debug.Log("AnMotionSetup: đã dựng 8 clip hành động của An.");
    }

    // Chương 3 và 4 dùng lại đèn sen của Chương 2 thay cho khối trứng tạm. Chạy trên scene đang mở; không tự lưu.
    [MenuItem("Tools/Son Doong/Attach Lotus Lantern To Open Scene")]
    public static void AttachLotus()
    {
        LanternController lantern = UnityEngine.Object.FindAnyObjectByType<LanternController>(FindObjectsInactive.Include);
        var holder = (GameObject)new SerializedObject(lantern).FindProperty("lanternVisual").objectReferenceValue;
        if (holder.GetComponentInChildren<LotusLanternVisual>(true) != null) return;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LotusPrefab);
        var lotus = (GameObject)PrefabUtility.InstantiatePrefab(prefab, holder.transform);
        var so = new SerializedObject(lotus.GetComponent<LotusLanternVisual>());
        so.FindProperty("actor").objectReferenceValue = lantern.transform;
        so.ApplyModifiedPropertiesWithoutUndo();
        holder.transform.Find("Body").GetComponent<Renderer>().enabled = false;
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lantern.gameObject.scene);
    }

    private static void Write(string name, Source[] sources, (float game, float src)[] map, Action<Dictionary<string, float>, float> edit, bool loop = false)
    {
        var warp = new AnimationCurve(map.Select(m => new Keyframe(m.game, m.src)).ToArray());
        for (int i = 0; i < warp.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(warp, i, AnimationUtility.TangentMode.ClampedAuto);
            AnimationUtility.SetKeyRightTangentMode(warp, i, AnimationUtility.TangentMode.ClampedAuto);
        }
        float length = map[map.Length - 1].game;
        int count = Mathf.RoundToInt(length * Fps) + 1;
        var samples = new List<Dictionary<string, float>>(count);
        for (int f = 0; f < count; f++)
        {
            float t = Mathf.Min(length, f / Fps), s = warp.Evaluate(t);
            int i = 0;
            while (i < sources.Length - 1 && s > sources[i].Length) s -= sources[i++].Length;
            Dictionary<string, float> v = sources[i].At(Mathf.Min(s, sources[i].Length));
            edit?.Invoke(v, t);
            if (f > 0) foreach (string q in new[] { "RootQ", "LeftFootQ", "RightFootQ", "LeftHandQ", "RightHandQ" }) KeepSign(samples[f - 1], v, q);
            samples.Add(v);
        }

        string path = Folder + name + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        clip.ClearCurves();
        clip.frameRate = Fps;
        string[] tracks = samples[0].Keys.ToArray();
        var curves = new AnimationCurve[tracks.Length];
        for (int k = 0; k < tracks.Length; k++)
        {
            float[] y = samples.Select(v => v[tracks[k]]).ToArray();
            if (y.Max() - y.Min() < .0005f) { curves[k] = AnimationCurve.Constant(0f, length, y[0]); continue; }
            var keys = new Keyframe[count];
            for (int f = 0; f < count; f++)
            {
                int a = Mathf.Max(0, f - 1), b = Mathf.Min(count - 1, f + 1);
                float slope = (y[b] - y[a]) * Fps / (b - a);
                keys[f] = new Keyframe(f / Fps, y[f], slope, slope);
            }
            curves[k] = new AnimationCurve(keys);
        }
        AnimationUtility.SetEditorCurves(clip, tracks.Select(p => EditorCurveBinding.FloatCurve("", typeof(Animator), p)).ToArray(), curves);

        // Giữ nguyên tư thế thân đã ghi: động tác tại chỗ, motor mới là thứ dời An.
        AnimationClipSettings set = AnimationUtility.GetAnimationClipSettings(clip);
        set.startTime = 0f; set.stopTime = length; set.loopTime = loop;
        set.loopBlendOrientation = set.loopBlendPositionY = set.loopBlendPositionXZ = true;
        set.keepOriginalOrientation = set.keepOriginalPositionY = set.keepOriginalPositionXZ = true;
        set.heightFromFeet = false; set.orientationOffsetY = 0f; set.level = 0f; set.mirror = false;
        AnimationUtility.SetAnimationClipSettings(clip, set);
        EditorUtility.SetDirty(clip);
    }

    private static void KeepSign(Dictionary<string, float> before, Dictionary<string, float> v, string q)
    {
        if (!v.ContainsKey(q + ".x")) return;
        float dot = 0f;
        foreach (string c in new[] { ".x", ".y", ".z", ".w" }) dot += before[q + c] * v[q + c];
        if (dot < 0f) foreach (string c in new[] { ".x", ".y", ".z", ".w" }) v[q + c] = -v[q + c];
    }

    // Đòn kiếm gốc xoay gần nửa vòng; dao ngắn chỉ cần xoay hông vừa phải để mặt vẫn hướng mục tiêu.
    private static void LimitYaw(Dictionary<string, float> v, float max)
    {
        var q = new Quaternion(v["RootQ.x"], v["RootQ.y"], v["RootQ.z"], v["RootQ.w"]);
        Vector3 f = q * Vector3.forward;
        float yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        float soft = max * (float)Math.Tanh(yaw / max);
        q = Quaternion.AngleAxis(soft - yaw, Vector3.up) * q;
        v["RootQ.x"] = q.x; v["RootQ.y"] = q.y; v["RootQ.z"] = q.z; v["RootQ.w"] = q.w;
    }

    // Pha hai tư thế. Bàn chân được pha theo vị trí so với sàn rồi đổi lại về hệ thân, để IK chân giữ đúng mặt đất.
    private static void Mix(Dictionary<string, float> v, Dictionary<string, float> to, float weight)
    {
        Vector3 T(Dictionary<string, float> d, string n) => new Vector3(d[n + "T.x"], d[n + "T.y"], d[n + "T.z"]);
        Quaternion Q(Dictionary<string, float> d, string n) => new Quaternion(d[n + "Q.x"], d[n + "Q.y"], d[n + "Q.z"], d[n + "Q.w"]).normalized;
        void Put(string n, Vector3 t, Quaternion q)
        {
            v[n + "T.x"] = t.x; v[n + "T.y"] = t.y; v[n + "T.z"] = t.z;
            v[n + "Q.x"] = q.x; v[n + "Q.y"] = q.y; v[n + "Q.z"] = q.z; v[n + "Q.w"] = q.w;
        }
        Vector3 bodyA = T(v, "Root"), bodyB = T(to, "Root"), body = Vector3.Lerp(bodyA, bodyB, weight);
        Quaternion turnA = Q(v, "Root"), turnB = Q(to, "Root"), turn = Quaternion.Slerp(turnA, turnB, weight);
        var feet = new[] { "LeftFoot", "RightFoot" }.Select(n => (n,
            t: Vector3.Lerp(bodyA + turnA * T(v, n), bodyB + turnB * T(to, n), weight),
            q: Quaternion.Slerp(turnA * Q(v, n), turnB * Q(to, n), weight))).ToArray();
        foreach (string k in v.Keys.ToArray()) v[k] = Mathf.Lerp(v[k], to[k], weight);
        Put("Root", body, turn);
        foreach (var foot in feet) Put(foot.n, Quaternion.Inverse(turn) * (foot.t - body), Quaternion.Inverse(turn) * foot.q);
    }

    private static void Mirror(Dictionary<string, float> v)
    {
        var old = new Dictionary<string, float>(v);
        foreach (string k in old.Keys)
        {
            string other = k.StartsWith("Left") ? "Right" + k.Substring(4) : k.StartsWith("Right") ? "Left" + k.Substring(5) : k;
            bool goal = k.Contains("T.") || k.Contains("Q.");
            bool flip = goal ? k.EndsWith("T.x") || k.EndsWith("Q.y") || k.EndsWith("Q.z") : other == k && k.EndsWith("Left-Right");
            v[k] = flip ? -old[other] : old[other];
        }
    }

    public static void TuneController()
    {
        var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        AnimatorStateMachine Layer(string n) => ac.layers.Single(l => l.name == n).stateMachine;
        void Exit(string layer, string state, float start, float blend)
        {
            AnimatorState s = Layer(layer).states.Single(c => c.state.name == state).state;
            AnimatorStateTransition x = s.transitions.Single(t => t.hasExitTime);
            x.exitTime = start / ((AnimationClip)s.motion).length; x.hasFixedDuration = true; x.duration = blend;
            EditorUtility.SetDirty(x);
        }
        void Enter(string layer, string state, float blend)
        {
            AnimatorStateTransition x = Layer(layer).anyStateTransitions.Single(t => t.destinationState.name == state);
            x.hasFixedDuration = true; x.duration = blend;
            EditorUtility.SetDirty(x);
        }
        foreach (ChildAnimatorState c in Layer("Melee").states)
            if (c.state.motion != null) { c.state.iKOnFeet = true; EditorUtility.SetDirty(c.state); }
        Exit("Melee", "Slash1", .92f, .22f);
        Exit("Melee", "Slash2", .92f, .22f);
        Exit("Melee", "Lunge", .88f, .22f);
        Enter("FullBody", "Roll", .06f);
        Exit("FullBody", "Roll", .48f, .16f);
        Enter("FullBody", "Dead", .12f);
        Enter("Actions", "Hit", .05f);
        Exit("Actions", "Hit", .24f, .15f);
        Enter("Actions", "Interact", .10f);
        Exit("Actions", "Interact", .42f, .17f);
        EditorUtility.SetDirty(ac);
    }
}
