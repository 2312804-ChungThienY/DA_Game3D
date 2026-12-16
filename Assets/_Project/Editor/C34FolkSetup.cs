using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Khối Đá Nâng Đông Sơn – Tản Viên và ba quái dân gian (PDF "Kế hoạch thay thế…").
// BuildAssets: importer, material, controller, prefab (VFX ở C34FolkEffects). Install: chỉ thay lớp hình trong scene C3/C4 đang mở;
// giữ tên, ID, vị trí, collider và FSM.
public static class C34FolkSetup
{
    internal const string Art = "Assets/_Project/Art/Chapter03_04/Folk/", Mdl = Art + "Models/", Tex = Art + "Textures/", Fx = Art + "FX/", MatDir = Art + "Materials/", Pf = "Assets/_Project/Prefabs/Chapter03_04/Folk/";
    static readonly string[] TileKinds = { "KhoiDa_TrongDong", "KhoiDa_AnNui", "KhoiDa_AnNui_3x2" };

    [MenuItem("Tools/Chapter 3-4/Folk/1. Build assets")]
    public static string BuildAssets()
    {
        foreach (string d in new[] { MatDir, Pf, Art + "Animators/" }) Directory.CreateDirectory(d);
        AssetDatabase.Refresh();
        Textures(); Models(); C34FolkEffects.Build(); Tiles(); Creatures();
        AssetDatabase.SaveAssets();
        return "đã dựng " + Directory.GetFiles(Pf, "*.prefab").Length + " prefab";
    }

    // ------------------------------------------------------------------ nhập
    static void Textures()
    {
        foreach (string p in Directory.GetFiles(Tex, "*.png").Concat(Directory.GetFiles(Fx, "*.png")).Select(s => s.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            bool fx = p.StartsWith(Fx), n = p.EndsWith("_N.png"), m = p.EndsWith("_M.png");
            ti.textureType = n ? TextureImporterType.NormalMap : TextureImporterType.Default;
            ti.sRGBTexture = !n && !m; ti.maxTextureSize = 1024; ti.anisoLevel = fx ? 1 : 4; ti.alphaIsTransparency = fx;
            ti.alphaSource = fx || m ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
            ti.wrapMode = p.Contains("T_DaTrong") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.mipmapEnabled = true;
            ti.SaveAndReimport();
        }
    }

    struct Ev { public float f; public string n; public Ev(float a, string b) { f = a; n = b; } }
    static readonly Dictionary<string, Ev[]> Events = new Dictionary<string, Ev[]>
    {
        ["Nghe_Move"] = new[] { new Ev(14, "AE_Step") },
        ["Nghe_Attack_Slam"] = new[] { new Ev(1, "AE_Windup"), new Ev(23, "AE_HitboxOn"), new Ev(23, "AE_Impact"), new Ev(26, "AE_HitboxOff") },
        ["Nghe_Death"] = new[] { new Ev(10, "AE_Shatter") },
        ["Ho_Move"] = new[] { new Ev(5, "AE_Step"), new Ev(15, "AE_Step") },
        ["Ho_Attack_Slash"] = new[] { new Ev(1, "AE_Windup"), new Ev(17, "AE_HitboxOn"), new Ev(17, "AE_Impact"), new Ev(20, "AE_HitboxOff"), new Ev(23, "AE_Recover") },
        ["Ho_Death"] = new[] { new Ev(16, "AE_Shatter") },
        ["MaTrao_Attack_Swipe"] = new[] { new Ev(1, "AE_Windup"), new Ev(13, "AE_HitboxOn"), new Ev(13, "AE_Impact"), new Ev(17, "AE_HitboxOff") },
        ["MaTrao_Death"] = new[] { new Ev(7, "AE_Shatter") },
    };

    static void Models()
    {
        foreach (string p in Directory.GetFiles(Mdl, "*.fbx").Select(s => s.Replace('\\', '/')))
        {
            string n = Path.GetFileNameWithoutExtension(p);
            bool rig = n == "NgheDa" || n == "HoDa" || n == "MaTrao";
            var mi = (ModelImporter)AssetImporter.GetAtPath(p);
            mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importCameras = mi.importLights = false;
            mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk;
            mi.animationType = rig ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None;
            mi.importAnimation = rig; mi.isReadable = false;
            if (rig)
            {
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.optimizeGameObjects = false;
                mi.animationCompression = ModelImporterAnimationCompression.Off; mi.maxBonesPerVertex = 4;
                mi.SaveAndReimport();
                var clips = new List<ModelImporterClipAnimation>();
                foreach (var c in mi.defaultClipAnimations)
                {
                    string id = c.takeName.Contains("|") ? c.takeName.Substring(c.takeName.LastIndexOf('|') + 1) : c.takeName;
                    if (!id.Contains("_") || id.StartsWith("Rig") || clips.Any(q => q.name == id)) continue;
                    c.name = id; c.loopTime = id.EndsWith("_Move") || id.EndsWith("_Idle") || id.EndsWith("_Stun"); c.loopPose = false;
                    float len = c.lastFrame - c.firstFrame;
                    if (Events.TryGetValue(id, out Ev[] ev))
                        c.events = ev.Select(e => new AnimationEvent { functionName = e.n, time = e.f / len, messageOptions = SendMessageOptions.DontRequireReceiver }).ToArray();
                    clips.Add(c);
                }
                mi.clipAnimations = clips.ToArray();
            }
            mi.SaveAndReimport();
        }
    }

    // ------------------------------------------------------------------ material
    internal static T Load<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);
    internal static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out Color c); return c; }

    internal static Material Mat(string name, string shader)
    {
        string p = MatDir + name + ".mat"; var m = Load<Material>(p);
        if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, p); }
        m.shader = Shader.Find(shader); return m;
    }

    static Material Lit(string name, string tex, float alpha = 1f, string tint = "#FFFFFF")
    {
        var m = Mat(name, "Universal Render Pipeline/Lit"); Color c = Hex(tint); c.a = alpha; m.SetColor("_BaseColor", c); m.SetTexture("_BaseMap", Load<Texture2D>(Tex + tex + "_D.png"));
        m.SetTexture("_BumpMap", Load<Texture2D>(Tex + tex + "_N.png")); m.EnableKeyword("_NORMALMAP");
        m.SetTexture("_MetallicGlossMap", Load<Texture2D>(Tex + tex + "_M.png")); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1f);
        m.SetTexture("_EmissionMap", Load<Texture2D>(Tex + tex + "_E.png")); m.SetColor("_EmissionColor", Color.white); m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        if (alpha < 1f) Transparent(m, false, true);
        EditorUtility.SetDirty(m); return m;
    }

    internal static void Transparent(Material m, bool additive, bool depth)
    {
        m.SetFloat("_Surface", 1); m.SetFloat("_Blend", additive ? 2 : 0); m.SetFloat("_ZWrite", depth ? 1 : 0); m.SetOverrideTag("RenderType", "Transparent");
        float dst = (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", dst); m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", dst);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
    }

    // ------------------------------------------------------------------ khối đá
    static void Tiles()
    {
        var rune = Mat("M_KhoiDa_Rune", "Universal Render Pipeline/Lit"); rune.SetColor("_BaseColor", Hex("#F59E0B")); rune.SetColor("_EmissionColor", Hex("#F59E0B").linear * 1.25f);
        rune.EnableKeyword("_EMISSION"); rune.SetFloat("_Smoothness", .35f); rune.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; EditorUtility.SetDirty(rune);
        foreach (string k in TileKinds)
        {
            bool wide = k.EndsWith("3x2");
            var stone = Lit("M_" + k, "T_" + k); var root = new GameObject("PF_" + k); var lods = new Renderer[2];
            foreach (var mf in Load<GameObject>(Mdl + k + ".fbx").GetComponentsInChildren<MeshFilter>())
            {
                int l = mf.name.EndsWith("_LOD1") ? 1 : 0;
                lods[l] = Part(k + "_LOD" + l, root.transform, mf); lods[l].sharedMaterials = l == 0 ? new[] { stone, rune } : new[] { stone };
            }
            var extra = new List<Renderer>(); Transform peaks = null;
            if (k != TileKinds[0])
            {
                string tn = wide ? "KhoiDaAnNui_Nui3" : "KhoiDaAnNui_Nui2";
                peaks = new GameObject("AnNui").transform; peaks.SetParent(root.transform, false);
                var r = Part("AnNui_Mesh", peaks, Load<GameObject>(Mdl + k + "_Nui.fbx").GetComponentInChildren<MeshFilter>()); r.sharedMaterial = Lit("M_" + tn, "T_" + tn); r.enabled = false; extra.Add(r);   // mức 0: nằm trong khối, EarthTileVisual đưa lên
            }
            var lg = root.AddComponent<LODGroup>();
            lg.SetLODs(new[] { new LOD(.16f, new[] { lods[0] }.Concat(extra).ToArray()), new LOD(.012f, new[] { lods[1] }.Concat(extra).ToArray()) }); lg.RecalculateBounds();
            if (peaks) peaks.localPosition = new Vector3(0, -1.02f, 0);
            var fx = (GameObject)PrefabUtility.InstantiatePrefab(P(wide ? "FX_KhoiDa_Nang_3x2" : "FX_KhoiDa_Nang"), root.transform); fx.name = "FX_Nang";
            var so = new SerializedObject(root.AddComponent<EarthTileVisual>()); Arr(so, "runes", lods.Concat(extra).ToArray());
            so.FindProperty("peaks").objectReferenceValue = peaks; so.FindProperty("moveFx").objectReferenceValue = fx.GetComponent<ParticleSystem>(); so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, Pf + root.name + ".prefab"); Object.DestroyImmediate(root);
        }
    }

    static MeshRenderer Part(string name, Transform parent, MeshFilter src)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.localRotation = src.transform.rotation; go.transform.localScale = src.transform.lossyScale;
        go.AddComponent<MeshFilter>().sharedMesh = src.sharedMesh; return go.AddComponent<MeshRenderer>();
    }

    internal static void Arr(SerializedObject so, string prop, Object[] v) { var p = so.FindProperty(prop); p.arraySize = v.Length; for (int i = 0; i < v.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = v[i]; }

    // ------------------------------------------------------------------ quái
    static AnimatorController Controller(string id, string prefix, string attack, bool water)
    {
        const AnimatorControllerParameterType Trig = AnimatorControllerParameterType.Trigger, Num = AnimatorControllerParameterType.Float;
        string path = Art + "Animators/AC_" + id + ".controller"; AssetDatabase.DeleteAsset(path);
        var ac = AnimatorController.CreateAnimatorControllerAtPath(path);
        ac.AddParameter("Speed", Num); ac.AddParameter("Attack", Trig); ac.AddParameter("IsStunned", AnimatorControllerParameterType.Bool); ac.AddParameter("Die", Trig);
        if (water) { ac.AddParameter("Emerge", Trig); ac.AddParameter("ArmorBreak", Trig); }
        ac.AddParameter("Hurt", Trig);
        foreach (string r in new[] { "MoveRate", "AttackRate" }) ac.AddParameter(new AnimatorControllerParameter { name = r, type = Num, defaultFloat = 1 });
        var clips = AssetDatabase.LoadAllAssetsAtPath(Mdl + id + ".fbx").OfType<AnimationClip>().Where(c => !c.name.StartsWith("__")).ToDictionary(c => c.name);
        var sm = ac.layers[0].stateMachine;

        AnimatorState State(string n, string clip, float x, float y) { var s = sm.AddState(n, new Vector3(x, y)); s.motion = clips[prefix + "_" + clip]; return s; }
        AnimatorStateTransition Go(AnimatorState a, AnimatorState b, float d, float exit = -1) { var t = a.AddTransition(b); t.hasFixedDuration = true; t.duration = d; t.hasExitTime = exit >= 0; if (exit >= 0) t.exitTime = exit; return t; }
        AnimatorStateTransition Any(AnimatorState b, float d, string p) { var t = sm.AddAnyStateTransition(b); t.hasFixedDuration = true; t.duration = d; t.hasExitTime = false; t.canTransitionToSelf = false; t.AddCondition(AnimatorConditionMode.If, 0, p); return t; }

        var idle = State("Idle", "Idle", 260, 0); sm.defaultState = idle;
        var move = State("Move", "Move", 260, 90); move.speedParameterActive = true; move.speedParameter = "MoveRate";
        var atk = State("Attack", attack, 520, 0); atk.tag = "Attack"; atk.speedParameterActive = true; atk.speedParameter = "AttackRate";
        var stun = State("Stun", "Stun", 520, 90); var die = State("Death", "Death", 520, 180); var hurt = State("Hurt", "Hurt", 520, -90);
        Any(die, .05f, "Die"); Any(stun, .10f, "IsStunned"); Any(atk, .06f, "Attack").AddCondition(AnimatorConditionMode.IfNot, 0, "IsStunned");
        Go(idle, move, .14f).AddCondition(AnimatorConditionMode.Greater, .18f, "Speed"); Go(move, idle, .18f).AddCondition(AnimatorConditionMode.Less, .12f, "Speed");
        Go(stun, idle, .18f).AddCondition(AnimatorConditionMode.IfNot, 0, "IsStunned"); Go(atk, idle, .10f, .97f);
        foreach (var s in new[] { idle, move }) Go(s, hurt, .04f).AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        Go(hurt, idle, .10f, .9f);
        if (water)
        {
            var em = State("Emerge", "Emerge", 0, -90); em.speed = .5f; Any(em, 0, "Emerge"); Go(em, idle, .12f, .98f);
            var br = State("ArmorBreak", "ArmorBreak", 260, -90); foreach (var s in new[] { idle, move, hurt }) Go(s, br, .04f).AddCondition(AnimatorConditionMode.If, 0, "ArmorBreak");
            Go(br, idle, .10f, .92f);
        }
        EditorUtility.SetDirty(ac); return ac;
    }

    static GameObject P(string n) => Load<GameObject>(Pf + n + ".prefab");

    static void Creatures()
    {
        Debris("NgheDa_Manh", Lit("M_NgheDa", "T_NgheDa", 1, "#CDC9BC")); Debris("HoDa_Manh", Lit("M_HoDa", "T_HoDa", 1, "#C6C2B5"));
        Lit("M_MaTrao", "T_MaTrao", .86f); Lit("M_MaTraoGiap", "T_MaTraoGiap");
        FallingMask(Lit("M_MaTraoMask", "T_MaTraoMask"), Lit("M_MaTraoMask_Fade", "T_MaTraoMask", .99f));
        Creature("PF_NgheDa_HoVe", "NgheDa", FolkEnemyVisual.Kind.Nghe, Controller("NgheDa", "Nghe", "Attack_Slam", false), false, 23, 42, 1.62f);
        Creature("PF_HoDa_SonThan", "HoDa", FolkEnemyVisual.Kind.Ho, Controller("HoDa", "Ho", "Attack_Slash", false), false, 17, 34, 2.28f);
        var water = Controller("MaTrao", "MaTrao", "Attack_Swipe", true);
        Creature("PF_MaTrao_ThuyNgam", "MaTrao", FolkEnemyVisual.Kind.MaTrao, water, false, 13, 36, 0);
        Creature("PF_MaTrao_VoDa", "MaTrao", FolkEnemyVisual.Kind.MaTrao, water, true, 13, 36, 0);
    }

    // Chỉ dựng lại VFX và hai prefab mảnh vỡ, không đụng prefab quái hay scene.
    public static string BuildDebris()
    {
        AssetDatabase.Refresh(); Textures(); Models(); C34FolkEffects.Build();
        Debris("NgheDa_Manh", Load<Material>(MatDir + "M_NgheDa.mat")); Debris("HoDa_Manh", Load<Material>(MatDir + "M_HoDa.mat")); AssetDatabase.SaveAssets();
        return string.Join(", ", new[] { "PF_NgheDa_HoVe", "PF_HoDa_SonThan" }.Select(n => n + " debris=" + new SerializedObject(P(n).GetComponent<FolkEnemyVisual>()).FindProperty("debris").objectReferenceValue));
    }

    static Material Inner()
    {
        var m = Mat("M_DaTrong", "Universal Render Pipeline/Lit"); m.SetTexture("_BaseMap", Load<Texture2D>(Tex + "T_DaTrong_D.png")); m.SetTexture("_BumpMap", Load<Texture2D>(Tex + "T_DaTrong_N.png")); m.EnableKeyword("_NORMALMAP");
        m.SetColor("_BaseColor", Hex("#C9C5B8")); m.SetFloat("_Smoothness", .12f); EditorUtility.SetDirty(m); return m;
    }

    static void Debris(string fbx, Material m)
    {
        var g = Object.Instantiate(Load<GameObject>(Mdl + fbx + ".fbx")); g.name = "PF_" + fbx;
        foreach (var r in g.GetComponentsInChildren<MeshRenderer>())   // khe 2 = mặt đá gãy
            r.sharedMaterials = Enumerable.Range(0, r.GetComponent<MeshFilter>().sharedMesh.subMeshCount).Select(i => i == 1 ? Inner() : m).ToArray();
        foreach (var a in g.GetComponentsInChildren<Animator>()) Object.DestroyImmediate(a);
        g.AddComponent<FolkDebris>(); PrefabUtility.SaveAsPrefabAsset(g, Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    static void FallingMask(Material mask, Material fade)
    {
        var src = Load<GameObject>(Mdl + "MaTrao.fbx").GetComponentsInChildren<MeshFilter>().First(m => m.name == "Mask");
        var g = new GameObject("PF_MaTrao_MatNaRoi"); var c = new GameObject("Mask"); c.transform.SetParent(g.transform, false); c.transform.localScale = src.transform.lossyScale;
        c.AddComponent<MeshFilter>().sharedMesh = src.sharedMesh; c.AddComponent<MeshRenderer>().sharedMaterial = mask;
        var so = new SerializedObject(g.AddComponent<FolkDebris>());
        foreach (var (n, v) in new[] { ("life", 2.8f), ("outward", .2f), ("upward", 2.6f), ("bounce", .5f), ("spin", 420f), ("pieceRadius", .13f) }) so.FindProperty(n).floatValue = v;
        so.FindProperty("fadeMaterial").objectReferenceValue = fade; so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(g, Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    static void Creature(string name, string fbx, FolkEnemyVisual.Kind kind, AnimatorController ac, bool armor, float impact, float frames, float stride)
    {
        bool nghe = kind == FolkEnemyVisual.Kind.Nghe, ho = kind == FolkEnemyVisual.Kind.Ho;
        var root = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Mdl + fbx + ".fbx")); root.name = name;
        var an = root.GetComponent<Animator>(); an.runtimeAnimatorController = ac; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        foreach (var r in root.GetComponentsInChildren<Renderer>())
        {
            r.sharedMaterial = Load<Material>(MatDir + (r.name == "Mask" ? "M_MaTraoMask" : r.name.StartsWith("Giap") ? "M_MaTraoGiap" : "M_" + fbx) + ".mat");
            if (r is SkinnedMeshRenderer s) s.localBounds = new Bounds(s.localBounds.center, s.localBounds.size * 1.8f);
            if (!armor && r.name.StartsWith("Giap")) r.gameObject.SetActive(false);
        }

        // Vùng đánh: Nghê bán kính 2 m; Hổ rộng 1,2 × dài 1,8 m; Ma Trảo dài 2,5 m. Tính từ gốc địch (đã bù lệch của lớp hình khi gắn).
        var hb = new GameObject("AttackHitbox") { layer = 2 }; hb.transform.SetParent(root.transform, false); Collider shape;
        if (nghe) { var c = hb.AddComponent<SphereCollider>(); c.radius = 2f; c.center = new Vector3(0, .5f, 0); shape = c; }
        else { var c = hb.AddComponent<BoxCollider>(); c.size = ho ? new Vector3(1.2f, 1.6f, 1.8f) : new Vector3(1.8f, 1.6f, 2.5f); c.center = ho ? new Vector3(0, .9f, 1.4f) : new Vector3(0, .7f, 1.35f); shape = c; }
        shape.isTrigger = true; shape.enabled = false; var box = hb.AddComponent<EnemyAttackHitbox>();

        var so = new SerializedObject(root.AddComponent<FolkEnemyVisual>()); var rs = root.GetComponentsInChildren<Renderer>();
        Transform Bone(string n) => root.GetComponentsInChildren<Transform>(true).First(x => x.name == n || x.name == n.Replace('.', '_'));
        void Ref(string p, Object o) => so.FindProperty(p).objectReferenceValue = o;
        GameObject Loop(string n, Transform at, Vector3 off)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(P(n), at); g.transform.SetPositionAndRotation(at.position + off, Quaternion.identity);
            g.transform.localScale = new Vector3(1 / at.lossyScale.x, 1 / at.lossyScale.y, 1 / at.lossyScale.z); return g;
        }
        so.FindProperty("kind").enumValueIndex = (int)kind; Ref("hitbox", box);
        so.FindProperty("impactFrame").floatValue = impact; so.FindProperty("attackFrames").floatValue = frames; so.FindProperty("strideSpeed").floatValue = stride;
        Arr(so, "glow", rs.Where(r => nghe || ho || r.name == "Mask").ToArray()); Arr(so, "body", rs.Where(r => r.name != "Mask").ToArray());
        if (nghe) { Ref("impactFx", P("FX_Nghe_Impact")); Ref("stepFx", P("FX_Nghe_Step")); Ref("deathFx", P("FX_Da_Vo")); Ref("debris", P("PF_NgheDa_Manh").GetComponent<FolkDebris>()); Ref("impactPoint", Bone("Spine2")); }
        else if (ho)
        {
            Ref("impactFx", P("FX_Ho_Slash")); Ref("deathFx", P("FX_Da_Vo")); Ref("debris", P("PF_HoDa_Manh").GetComponent<FolkDebris>());
            Ref("stunFx", Loop("FX_Ho_Crumble", Bone("Spine3"), Vector3.up * .15f).GetComponent<ParticleSystem>());
            var paw = Bone("FPaw.R"); var trails = new List<Object>();
            for (int i = -1; i <= 1; i++)
            {
                var g = new GameObject("VetVuot_" + (i + 2)); g.transform.SetParent(paw, false); g.transform.position = paw.position + new Vector3(i * .05f, -.03f, .17f);
                var t = g.AddComponent<TrailRenderer>(); t.sharedMaterial = Load<Material>(MatDir + "M_FX_SoiSang.mat"); t.time = .20f; t.startWidth = .055f; t.endWidth = 0; t.minVertexDistance = .03f; t.emitting = false; t.shadowCastingMode = ShadowCastingMode.Off;
                var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Hex("#FFD28A"), 0), new GradientColorKey(Hex("#F5780B"), 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); t.colorGradient = gr; trails.Add(t);
            }
            Arr(so, "claws", trails.ToArray());
        }
        else
        {
            Ref("impactFx", P("FX_MaTrao_Swipe")); Ref("deathFx", P("FX_MaTrao_Death")); Ref("breakFx", P("FX_MaTrao_ArmorBreak")); Ref("mask", Bone("Mask")); Ref("maskDebris", P("PF_MaTrao_MatNaRoi").GetComponent<FolkDebris>());
            so.FindProperty("flare").colorValue = new Color(.25f, .85f, 1.3f); Loop("FX_MaTrao_Drip", Bone("Spine2"), Vector3.zero);
        }
        so.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.SaveAsPrefabAsset(root, Pf + name + ".prefab"); Object.DestroyImmediate(root);
    }

    // ------------------------------------------------------------------ gắn vào scene
    [MenuItem("Tools/Chapter 3-4/Folk/2. Install in open C3-C4 scene")]
    public static string Install()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (Application.isPlaying || !scene.name.StartsWith("04_") && !scene.name.StartsWith("05_")) throw new Exception("Chỉ chạy ở scene C3/C4, ngoài Play Mode.");
        int tiles = 0, foes = 0;
        foreach (var tile in Object.FindObjectsByType<EarthTile>(FindObjectsInactive.Include))
        {
            var t = tile.transform;
            foreach (string old in new[] { "Visual_RuneMonolith", "Visual_KhoiDaNang" }) { var o = t.Find(old); if (o) Object.DestroyImmediate(o.gameObject); }
            if (tile.TryGetComponent(out MeshRenderer mr)) mr.enabled = false;
            Vector2 f = tile.Footprint; bool wide = f.x > 2.1f;
            string kind = wide ? TileKinds[2] : t.name.StartsWith("Tile_P4") ? TileKinds[1] : TileKinds[0];
            var go = (GameObject)PrefabUtility.InstantiatePrefab(P("PF_" + kind), t); go.name = "Visual_KhoiDaNang"; go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = new Vector3(f.x / (wide ? 3f : 2f), 1, f.y / 2f);
            var so = new SerializedObject(go.GetComponent<EarthTileVisual>()); so.FindProperty("tile").objectReferenceValue = tile;
            so.FindProperty("baseY").floatValue = new SerializedObject(tile).FindProperty("baseY").floatValue; so.ApplyModifiedPropertiesWithoutUndo(); tiles++;
        }
        bool c3 = scene.name.StartsWith("04_");
        foreach (var h in Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include))
        {
            string pf = h.name.StartsWith("HoVeDaNho_C3") ? "PF_NgheDa_HoVe" : h.name.StartsWith("HacAnh_C3") ? "PF_HoDa_SonThan" : h.name.StartsWith("HacAnhNuoc_C4") ? "PF_MaTrao_ThuyNgam" : h.name.StartsWith("HacAnhVoDa_C4") ? "PF_MaTrao_VoDa" : null;
            if (pf == null) continue;
            foreach (Transform c in h.transform.Cast<Transform>().ToArray())
                if (c.name == "VIS_Folk" || c.GetComponentInChildren<EnemyPresentation>(true)) Object.DestroyImmediate(c.gameObject);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(P(pf), h.transform); go.name = "VIS_Folk"; go.transform.localRotation = Quaternion.identity; go.transform.localScale = Vector3.one;
            go.transform.localPosition = pf == "PF_HoDa_SonThan" ? new Vector3(0, 0, -.2f) : pf.StartsWith("PF_MaTrao") ? new Vector3(0, .2f, 0) : Vector3.zero;
            Edit(h.GetComponent<EnemyBrain>(), s => s.FindProperty("animatedHitbox").objectReferenceValue = go.GetComponent<FolkEnemyVisual>().Hitbox); foes++;
            if (h.TryGetComponent(out ArmorShellReceiver shell)) Edit(shell, s => Arr(s, "plates", go.GetComponentsInChildren<Transform>(true).Where(x => x.name.StartsWith("Giap_")).Cast<Object>().ToArray()));
            if (h.TryGetComponent(out AttackVisualEffects fx)) Edit(fx, s => s.FindProperty("primaryPrefab").objectReferenceValue = null);
            if (c3 && h.TryGetComponent(out EnemyLanternReceiver lan)) Edit(lan, s => { s.FindProperty("enableStun").boolValue = true; s.FindProperty("stunDuration").floatValue = pf == "PF_HoDa_SonThan" ? 3f : 4f; });
        }
        if (c3) Stars();
        var amb = Object.FindAnyObjectByType<WaterShadowAmbush>(FindObjectsInactive.Include);
        if (amb)
        {
            var list = new SerializedObject(amb).FindProperty("splashes");
            for (int i = 0; i < list.arraySize; i++)
            {
                var p = ((ParticleSystem)list.GetArrayElementAtIndex(i).objectReferenceValue).transform; var o = p.Find("FX_VongSong"); if (o) Object.DestroyImmediate(o.gameObject);
                var g = (GameObject)PrefabUtility.InstantiatePrefab(P("FX_MaTrao_WaterRing"), p); g.name = "FX_VongSong"; g.transform.SetPositionAndRotation(p.position, Quaternion.identity);
            }
        }
        EditorSceneManager.MarkSceneDirty(scene); return $"{scene.name}: {tiles} khối đá, {foes} quái";
    }

    static void Edit(Object o, Action<SerializedObject> f) { var s = new SerializedObject(o); f(s); s.ApplyModifiedPropertiesWithoutUndo(); }

    // Sao choáng: Nghê dùng lại bộ sao của địch cùng scene.
    static void Stars()
    {
        var foes = Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include); var src = foes.First(h => h.name.StartsWith("HacAnh_C3")).transform.Find("VIS_StunStars").gameObject;
        foreach (var h in foes.Where(h => h.name.StartsWith("HacAnh_C3"))) Edit(h.GetComponent<EnemyStunIndicator>(), s => s.FindProperty("height").floatValue = 1.65f);
        foreach (var h in foes.Where(h => h.name.StartsWith("HoVeDaNho_C3")))
        {
            if (!h.TryGetComponent(out EnemyStunIndicator ind)) ind = h.gameObject.AddComponent<EnemyStunIndicator>();
            var old = h.transform.Find("VIS_StunStars"); if (old) Object.DestroyImmediate(old.gameObject);
            var g = Object.Instantiate(src, h.transform); g.name = "VIS_StunStars"; g.SetActive(false);
            Edit(ind, s => { s.FindProperty("receiver").objectReferenceValue = h.GetComponent<EnemyLanternReceiver>(); s.FindProperty("indicator").objectReferenceValue = g.transform; s.FindProperty("height").floatValue = 1.75f; Arr(s, "stars", g.transform.Cast<Transform>().Cast<Object>().ToArray()); });
        }
    }
}
