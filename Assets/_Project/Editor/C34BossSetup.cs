using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.InferenceEngine;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using static C34FolkSetup;
using Object = UnityEngine.Object;

// Hai trùm cuối C3/C4 theo hồ sơ hoạt ảnh trùm + Hybrid AI. BuildAssets: importer, material, controller, VFX, prefab thân.
// Install: thay phần hình và nối bộ não trong scene đang mở, giữ nguyên object trùm, ID, cổng, HUD và save.
public static class C34BossSetup
{
    internal const string Art = "Assets/_Project/Art/Chapter03_04/Boss/", MatDir = Art + "Materials/", Pf = "Assets/_Project/Prefabs/Chapter03_04/Boss/", Policies = "Assets/_Project/Data/Policies/";

    [MenuItem("Tools/Chapter 3-4/Boss/1. Build assets")]
    public static string BuildAssets()
    {
        foreach (string d in new[] { MatDir, Pf, Art + "Animators/", Policies }) Directory.CreateDirectory(d);
        AssetDatabase.Refresh();
        Textures(); Models(); C34FolkEffects.BuildBoss();
        Body("RetDa", 1.2f); Body("ThuongLuong", 1.4f);
        AssetDatabase.SaveAssets();
        return "ok";
    }

    static void Textures()
    {
        foreach (string p in Directory.GetFiles(Art, "*.png", SearchOption.AllDirectories).Select(s => s.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            bool fx = p.Contains("/FX/"), n = p.EndsWith("_N.png"), m = p.EndsWith("_M.png");
            ti.textureType = n ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = !n && !m; ti.maxTextureSize = 2048; ti.anisoLevel = fx ? 1 : 4; ti.alphaIsTransparency = fx;
            ti.alphaSource = fx || m ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None; ti.wrapMode = p.EndsWith("Tia.png") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.mipmapEnabled = true;
            ti.SaveAndReimport();
        }
    }

    // Khung hình 30 FPS; on/off = mở/đóng hitbox, còn lại là AE_Cue(tên).
    static readonly Dictionary<string, (float at, string what)[]> Events = new Dictionary<string, (float, string)[]>
    {
        ["RetDa_Slam"] = new[] { (3f, "SlamRear"), (29f, "on"), (29f, "SlamImpact"), (36.5f, "off") },
        ["RetDa_Sweep"] = new[] { (19f, "on"), (19f, "SweepGo"), (28.5f, "off") },
        ["RetDa_Dive"] = new[] { (15f, "Dig") },
        ["RetDa_Death"] = new[] { (24f, "DeathFall") },
        ["ThuongLuong_Strike"] = new[] { (1f, "on"), (4f, "Strike"), (12.5f, "off") },
        ["ThuongLuong_Cannon"] = new[] { (1f, "Charge"), (25f, "on"), (25f, "Beam"), (42.5f, "off"), (44f, "Exhaust"), (63f, "ExhaustEnd") },
        ["ThuongLuong_Bite"] = new[] { (21f, "on"), (21f, "Bite"), (29.8f, "off") },
        ["ThuongLuong_Dive"] = new[] { (9f, "DiveSplash") },
    };
    static readonly string[] Loops = { "Idle", "Turn", "Move", "Swim", "HoleRumble", "ChargeLoop", "StunLoop", "StrandedLoop" };

    static void Models()
    {
        foreach (string n in new[] { "RetDa", "ThuongLuong" })
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(Art + "Models/" + n + ".fbx");
            mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importCameras = mi.importLights = false; mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk;
            mi.animationType = ModelImporterAnimationType.Generic; mi.importAnimation = true; mi.isReadable = false; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.optimizeGameObjects = false;
            mi.animationCompression = ModelImporterAnimationCompression.Off; mi.SaveAndReimport();
            var clips = new List<ModelImporterClipAnimation>();
            foreach (var c in mi.defaultClipAnimations)
            {
                string id = c.takeName.Substring(c.takeName.LastIndexOf('|') + 1);
                if (!id.StartsWith(n + "_") || clips.Any(q => q.name == id)) continue;
                c.name = id; c.loopTime = Loops.Any(l => id == n + "_" + l); c.loopPose = false; float len = c.lastFrame - c.firstFrame;
                if (Events.TryGetValue(id, out var ev))
                    c.events = ev.Select(e => new AnimationEvent
                    {
                        functionName = e.what == "on" ? "AE_HitboxOn" : e.what == "off" ? "AE_HitboxOff" : "AE_Cue",
                        stringParameter = e.what == "on" || e.what == "off" ? "" : e.what, time = Mathf.Min(e.at / len, .995f)
                    }).ToArray();
                clips.Add(c);
            }
            mi.clipAnimations = clips.ToArray(); mi.SaveAndReimport();
        }
    }

    static Material Skin(string tex, bool twoSided)
    {
        string p = MatDir + "M_" + tex + ".mat"; var m = Load<Material>(p);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, p); }
        Texture2D T(string s) => Load<Texture2D>(Art + "Textures/T_" + tex + s + ".png");
        m.SetTexture("_BaseMap", T("_D")); m.SetTexture("_BumpMap", T("_N")); m.EnableKeyword("_NORMALMAP"); m.SetTexture("_MetallicGlossMap", T("_M")); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1);
        m.SetTexture("_EmissionMap", T("_E")); m.SetColor("_EmissionColor", Color.white); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        m.SetFloat("_Cull", twoSided ? 0 : 2); m.doubleSidedGI = twoSided; EditorUtility.SetDirty(m); return m;
    }

    // Lớp điều khiển gọi thẳng tên trạng thái; chỉ Hurt tự quay lại vòng choáng.
    static AnimatorController Controller(string id)
    {
        string path = Art + "Animators/AC_" + id + ".controller"; AssetDatabase.DeleteAsset(path); var ac = AnimatorController.CreateAnimatorControllerAtPath(path); var sm = ac.layers[0].stateMachine; int i = 0;
        var states = new Dictionary<string, AnimatorState>();
        foreach (var c in AssetDatabase.LoadAllAssetsAtPath(Art + "Models/" + id + ".fbx").OfType<AnimationClip>().Where(c => c.name.StartsWith(id + "_")).OrderBy(c => c.name))
        {
            string n = c.name.Substring(id.Length + 1); var s = sm.AddState(n, new Vector3(260 + 220 * (i % 3), 60 * (i / 3))); i++; s.motion = c; states[n] = s;
        }
        sm.defaultState = states["Idle"];
        var back = states["Hurt"].AddTransition(states[id == "RetDa" ? "StunLoop" : "StrandedLoop"]); back.hasExitTime = true; back.exitTime = .85f; back.hasFixedDuration = true; back.duration = .1f;
        EditorUtility.SetDirty(ac); return ac;
    }

    static void Body(string id, float headSize)
    {
        bool tl = id == "ThuongLuong"; var root = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Art + "Models/" + id + ".fbx")); root.name = "PF_" + id + "_Than";
        root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        var an = root.GetComponent<Animator>(); an.runtimeAnimatorController = Controller(id); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (var r in renderers)
        {
            bool fin = r.name.EndsWith("Fins"); r.sharedMaterial = Skin(id + (fin ? "_Vay" : r.name.EndsWith("Head") ? "_Dau" : "_Than"), fin);
            r.updateWhenOffscreen = true; r.skinnedMotionVectors = false;
        }
        // FBX mang dáng của clip cuối; trả xương về dáng gốc trước khi đo đầu và thân.
        foreach (var (bone, pose) in renderers.SelectMany(r => r.bones.Select((b, i) => (b, r.transform.localToWorldMatrix * r.sharedMesh.bindposes[i].inverse))).GroupBy(q => q.b).Select(q => q.First()).OrderBy(q => Depth(q.b)))
            bone.SetPositionAndRotation(pose.GetColumn(3), pose.rotation);
        Transform Bone(string n) => root.GetComponentsInChildren<Transform>().First(t => t.name == n);
        var bones = new[] { "Head" }.Concat(Enumerable.Range(1, tl ? 10 : 8).Select(i => "Seg" + i)).Append("Tail").Select(Bone).ToArray(); Transform head = bones[0];
        root.AddComponent<BossAnimEvents>();

        var so = new SerializedObject(root.AddComponent<BossSpine>());
        so.FindProperty("root").objectReferenceValue = root.transform; so.FindProperty("animator").objectReferenceValue = an; Arr(so, "bones", bones); Arr(so, "renderers", renderers);
        var share = so.FindProperty("share"); share.arraySize = bones.Length;
        for (int i = 0; i < bones.Length; i++) share.GetArrayElementAtIndex(i).floatValue = tl ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.5f, 5f, head.position.z - bones[i].position.z)) : 1;
        so.FindProperty("headRest").quaternionValue = head.rotation; so.ApplyModifiedPropertiesWithoutUndo();

        // Vùng đầu: chỉ bật khi kẹt hoặc mắc cạn.
        Vector3 H(float z, float y) => head.position + new Vector3(0, y, z);
        GameObject Spot(string n, int layer, Vector3 at) { var g = new GameObject(n) { layer = layer }; g.transform.position = at; g.transform.SetParent(head, true); return g; }
        Spot("AimPoint", 0, H(headSize * .42f, .15f));
        foreach (var (n, layer, radius) in new[] { ("HeadHurtbox", 9, tl ? 1.05f : .95f), ("HeadLanternTarget", 10, tl ? .95f : .85f) }) { var c = Spot(n, layer, H(headSize * .42f, 0)).AddComponent<SphereCollider>(); c.radius = radius; c.enabled = false; }

        // Hiệu ứng gắn sẵn và hiệu ứng sinh ra.
        Light Lamp(string n, Vector3 at, string color, float range) { var l = Spot(n, 0, at).AddComponent<Light>(); l.type = LightType.Point; l.color = Hex(color); l.range = range; l.enabled = false; return l; }
        ParticleSystem Held(string n, Vector3 at) => C34FolkEffects.HeldFx(n, head, at, Quaternion.identity);
        var loops = new List<(string id, ParticleSystem fx, Light lamp, float power)>(); string[] shots; string prefix = tl ? "FX_TL_" : "FX_RetDa_";
        if (tl)
        {
            shots = new[] { "Splash", "Wave", "BiteSplash", "BedCrash" };
            loops.Add(("Vortex", Held("Vortex", H(1.45f, -.05f)), Lamp("Den_Mieng", H(1.6f, .2f), "#5FE6FF", 6), 8)); loops.Add(("Drip", Held("Drip", H(.8f, -.3f)), null, 0));
            loops.Add(("Steam", Held("Steam", H(1.2f, 0)), null, 0)); loops.Add(("Gills", Held("Gills", H(.1f, .1f)), Lamp("Den_Mang", H(.1f, .9f), "#C080FF", 5), 5));
        }
        else
        {
            shots = new[] { "Slam", "Sweep", "Dig", "TileCrash" };
            loops.Add(("MouthGlow", Held("MouthGlow", H(1f, -.1f)), Lamp("Den_Mieng", H(1.2f, 0), "#FF8A2A", 5), 7)); loops.Add(("Sparks", Held("Sparks", H(1.15f, -.1f)), null, 0));
            loops.Add(("ChargeDust", C34FolkEffects.HeldFx("ChargeDust", root.transform, new Vector3(0, .15f, -.4f), Quaternion.identity), null, 0)); loops.Add(("Stars", Held("Stars", H(.5f, 1.15f)), Lamp("Den_Choang", H(.5f, 1.3f), "#FFD070", 4), 4));
        }
        so = new SerializedObject(root.AddComponent<BossVfx>()); var ps = so.FindProperty("shots"); ps.arraySize = shots.Length;
        for (int i = 0; i < shots.Length; i++) { var e = ps.GetArrayElementAtIndex(i); e.FindPropertyRelative("id").stringValue = shots[i]; e.FindPropertyRelative("prefab").objectReferenceValue = Load<GameObject>(Pf + prefix + shots[i] + ".prefab"); }
        var pl = so.FindProperty("loops"); pl.arraySize = loops.Count;
        for (int i = 0; i < loops.Count; i++)
        {
            var e = pl.GetArrayElementAtIndex(i); e.FindPropertyRelative("id").stringValue = loops[i].id; e.FindPropertyRelative("system").objectReferenceValue = loops[i].fx;
            e.FindPropertyRelative("light").objectReferenceValue = loops[i].lamp; e.FindPropertyRelative("intensity").floatValue = loops[i].power;
        }
        Arr(so, "glowRenderers", renderers); so.ApplyModifiedPropertiesWithoutUndo();
        if (tl) C34FolkEffects.Beam(root.transform);
        PrefabUtility.SaveAsPrefabAsset(root, Pf + root.name + ".prefab"); Object.DestroyImmediate(root);
    }

    static int Depth(Transform t) { int d = 0; while (t.parent) { t = t.parent; d++; } return d; }

    // ---------------------------------------------------------------- bộ não
    internal static void Put(Object o, string prop, Object v) { var so = new SerializedObject(o); so.FindProperty(prop).objectReferenceValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }
    internal static void Flag(Object o, string prop, bool v) { var so = new SerializedObject(o); so.FindProperty(prop).boolValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }

    internal static BossHybridBrain Brain(BossBase boss, bool training)
    {
        bool tl = boss is BossThuongLuong; Transform old = boss.transform.Find("BoNao"); if (old) Object.DestroyImmediate(old.gameObject);
        var go = new GameObject("BoNao"); go.transform.SetParent(boss.transform, false);
        var mind = new GameObject("PPO"); mind.transform.SetParent(go.transform, false); mind.SetActive(false);
        var bp = mind.AddComponent<BehaviorParameters>(); bp.BehaviorName = tl ? "BossThuongLuong" : "BossRetDa";
        bp.BrainParameters.VectorObservationSize = tl ? 16 : 18; bp.BrainParameters.NumStackedVectorObservations = 1; bp.BrainParameters.ActionSpec = ActionSpec.MakeDiscrete(4, tl ? 3 : 4);
        bp.BehaviorType = training ? BehaviorType.Default : BehaviorType.InferenceOnly; bp.InferenceDevice = InferenceDevice.Burst; bp.UseChildSensors = false;
        bp.Model = training ? null : Load<ModelAsset>(Policies + (tl ? "ThuongLuongPolicy.onnx" : "RetDaPolicy.onnx"));
        var agent = tl ? (BossPolicyAgent)mind.AddComponent<BossThuongLuongMLAgent>() : mind.AddComponent<BossRetDaMLAgent>(); agent.MaxStep = 0; Put(agent, "boss", boss); agent.enabled = training; mind.SetActive(true);
        var fsm = tl ? (MonoBehaviour)go.AddComponent<BossThuongLuongFSM>() : go.AddComponent<BossRetDaFSM>(); Put(fsm, "boss", boss);
        var brain = go.AddComponent<BossHybridBrain>(); Put(brain, "agent", agent); Put(brain, "behavior", bp); Put(brain, "fallbackTactics", fsm); Flag(brain, "training", training); Put(boss, "brain", brain); return brain;
    }

    // ---------------------------------------------------------------- lắp vào scene đang mở
    static void Dress(BossBase boss, string id, Component focus)
    {
        foreach (Transform t in boss.transform.Cast<Transform>().ToArray()) Object.DestroyImmediate(t.gameObject);
        var body = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Pf + "PF_" + id + "_Than.prefab"), boss.transform); body.name = id + "_Than";
        body.transform.localPosition = Vector3.zero; body.transform.localRotation = Quaternion.identity;
        Put(boss, "animator", body.GetComponent<Animator>()); Put(boss, "animEvents", body.GetComponent<BossAnimEvents>()); Put(boss, "spine", body.GetComponent<BossSpine>()); Put(boss, "vfx", body.GetComponent<BossVfx>());
        var so = new SerializedObject(boss); Arr(so, "headColliders", body.GetComponentsInChildren<SphereCollider>(true)); so.ApplyModifiedPropertiesWithoutUndo();
        Put(focus, "aimPoint", body.GetComponentsInChildren<Transform>(true).First(t => t.name == "AimPoint")); Put(boss, "focus", focus); Put(focus, "boss", boss); Brain(boss, false);
        EditorSceneManager.MarkSceneDirty(boss.gameObject.scene);
    }

    [MenuItem("Tools/Chapter 3-4/Boss/2. Install in open scene")]
    public static string Install()
    {
        var rd = Object.FindAnyObjectByType<BossRetDa>(FindObjectsInactive.Include); var tl = Object.FindAnyObjectByType<BossThuongLuong>(FindObjectsInactive.Include);
        if (rd) Dress(rd, "RetDa", rd.GetComponent<RetDaFocusReceiver>());
        if (tl)
        {
            Dress(tl, "ThuongLuong", tl.GetComponent<ThuongLuongFocusReceiver>()); Put(tl, "beam", tl.GetComponentInChildren<BossBeam>(true));
            GameObject arena = GameObject.Find("Arena_ThuongLuong");
            foreach (string n in new[] { "TailWhip", "VFX_TailSlam" }) { Transform o = arena ? arena.transform.Find(n) : null; if (o) Object.DestroyImmediate(o.gameObject); }
        }
        return (rd ? "RetDa " : "") + (tl ? "ThuongLuong" : "");
    }
}
