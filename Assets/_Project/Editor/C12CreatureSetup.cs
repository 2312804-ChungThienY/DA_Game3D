using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static C34FolkSetup;
using Object = UnityEngine.Object;

// Bốn sinh vật C1–C2 theo hồ sơ PDF. BuildAssets: importer, vật liệu URP Lit, Animator, hiệu ứng, prefab.
// Install: chỉ thay lớp hình và chỉnh số theo PDF trong scene 02/03 đang mở; giữ tên, ID, vị trí, collider, FSM, NavMesh.
public static class C12CreatureSetup
{
    internal const string Art = "Assets/_Project/Art/Chapter01_02/Creatures/", Mdl = Art + "Models/", Tex = Art + "Textures/", MatDir = Art + "Materials/", Pf = "Assets/_Project/Prefabs/Chapter01_02/Creatures/", Data = "Assets/_Project/Data/Chapter01_02/";
    static readonly string[] Rigs = { "HacAnh", "HoVeDa", "HacAnhNem", "ChimLac" };

    [MenuItem("Tools/Chapter 1-2/Creatures/1. Build assets")]
    public static string BuildAssets()
    {
        foreach (string d in new[] { MatDir, Pf, Art + "Animators/", Data }) Directory.CreateDirectory(d);
        AssetDatabase.Refresh(); Textures(); Models(); return BuildPrefabs();
    }

    public static string BuildPrefabs()
    {
        Materials(); C34FolkEffects.Build12(); C34FolkEffects.Build12Elite(); Debris("HoVeDa_Manh", "M_HoVeDa", 2.6f, 2.1f, 2.2f, .16f); Debris("HacAnh_ManhMatNa", "M_HacAnhMask", 1.8f, 1.2f, 1.6f, .04f);
        foreach (string r in Rigs) Controller(r);
        HacAnh(); HoVe(); Nem(); Chim(); AssetDatabase.SaveAssets(); return Directory.GetFiles(Pf, "*.prefab").Length + " prefab";
    }

    // ------------------------------------------------------------------ nhập
    static void Textures()
    {
        foreach (string p in Directory.GetFiles(Tex, "*.png").Select(s => s.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p); bool n = p.EndsWith("_N.png"), m = p.EndsWith("_M.png"), smoke = p.EndsWith("T_HacSuong_D.png") || p.EndsWith("T_HacSuongTim_D.png");
            ti.textureType = n ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = !n && !m; ti.maxTextureSize = 2048; ti.anisoLevel = 4; ti.mipmapEnabled = true;
            ti.alphaSource = smoke || m ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None; ti.alphaIsTransparency = smoke; ti.wrapMode = smoke ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.SaveAndReimport();
        }
    }

    // khung → sự kiện, đúng bảng H14, H15, H28, H30, H31
    static readonly Dictionary<string, (float f, string n)[]> Events = new Dictionary<string, (float, string)[]>
    {
        ["HacAnh_Attack"] = new[] { (13f, "AE_HitboxOn"), (18f, "AE_HitboxOff") }, ["HacAnh_Death"] = new[] { (13f, "AE_MaskBreak") },
        ["HoVe_Slam"] = new[] { (25f, "AE_Slam") }, ["HoVe_Punch"] = new[] { (19f, "AE_Punch"), (27f, "AE_PunchEnd") }, ["HoVe_Walk"] = new[] { (9f, "AE_Step"), (27f, "AE_Step") }, ["HoVe_Death"] = new[] { (24f, "AE_Fall"), (44f, "AE_Shatter") },
        ["Nem_Melee"] = new[] { (10f, "AE_Melee"), (15f, "AE_MeleeEnd") }, ["Nem_Death"] = new[] { (14f, "AE_Dissolve") },
        ["ChimLac_WingSlash"] = new[] { (19f, "AE_Slash") }, ["ChimLac_Fly"] = new[] { (8f, "AE_Wingbeat"), (23f, "AE_Wingbeat") },
        // bộ clip bổ sung cho hai trùm ML-Agents
        ["SG_Awaken"] = new[] { (20f, "AE_CoreIgnite"), (31f, "AE_Step") }, ["SG_Strafe_L"] = new[] { (1f, "AE_Step"), (13f, "AE_Step") }, ["SG_Strafe_R"] = new[] { (1f, "AE_Step"), (13f, "AE_Step") }, ["SG_Backstep"] = new[] { (1f, "AE_Step"), (12f, "AE_Step") }, ["SG_TurnYaw"] = new[] { (11f, "AE_Step"), (19f, "AE_Step") },
        ["SG_Stunned"] = new[] { (10f, "AE_Kneel") }, ["SG_ImmunityRoar"] = new[] { (11f, "AE_Roar") },
        ["CL_Takeoff"] = new[] { (22f, "AE_Takeoff"), (27f, "AE_Wingbeat") }, ["CL_FlyToPerch"] = new[] { (8f, "AE_Wingbeat"), (23f, "AE_Wingbeat") }, ["CL_Gust"] = new[] { (15f, "AE_Gust") }, ["CL_FocusCrash"] = new[] { (17f, "AE_CrashDown") }, ["CL_Phase2Enrage"] = new[] { (12f, "AE_Enrage") }, ["CL_StunRecovery"] = new[] { (19f, "AE_Wingbeat") },
    };
    static readonly string[] Loops = { "_Idle", "_Float", "_Walk", "_StunLoop", "_Perch", "_Perched", "_Fly", "ChimLac_Stunned", "SG_Dormant", "SG_Strafe_L", "SG_Strafe_R", "SG_Backstep", "SG_Weakened_Loop", "CL_Waiting", "CL_FlyToPerch" };

    static void Models()
    {
        foreach (string p in Directory.GetFiles(Mdl, "*.fbx").Select(s => s.Replace('\\', '/')))
        {
            bool rig = Rigs.Contains(Path.GetFileNameWithoutExtension(p)); var mi = (ModelImporter)AssetImporter.GetAtPath(p);
            mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importCameras = mi.importLights = false; mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk; mi.isReadable = false;
            mi.animationType = rig ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None; mi.importAnimation = rig;
            if (rig)
            {
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.optimizeGameObjects = false; mi.animationCompression = ModelImporterAnimationCompression.Off; mi.maxBonesPerVertex = 4; mi.SaveAndReimport();
                var clips = new List<ModelImporterClipAnimation>();
                foreach (var c in mi.defaultClipAnimations)
                {
                    string id = c.takeName.Substring(c.takeName.LastIndexOf('|') + 1); if (!id.Contains("_") || id.StartsWith("Rig") || clips.Any(q => q.name == id)) continue;
                    c.name = id; c.loopTime = Loops.Any(id.EndsWith); c.loopPose = false; float len = c.lastFrame - c.firstFrame;
                    if (Events.TryGetValue(id, out var ev)) c.events = ev.Select(e => new AnimationEvent { functionName = e.n, time = e.f / len, messageOptions = SendMessageOptions.DontRequireReceiver }).ToArray();
                    clips.Add(c);
                }
                mi.clipAnimations = clips.ToArray();
            }
            mi.SaveAndReimport();
        }
    }

    // ------------------------------------------------------------------ vật liệu
    static Material M(string name) => Load<Material>(MatDir + name + ".mat");
    static Texture2D T(string n) => Load<Texture2D>(Tex + n + ".png");

    static Material Lit(string name, string tex, float emission = 1f, bool twoSided = false, string maps = null)
    {
        string p = MatDir + name + ".mat"; var m = Load<Material>(p); if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, p); }
        maps = maps ?? tex; m.SetColor("_BaseColor", Color.white); m.SetTexture("_BaseMap", T(tex + "_D"));
        if (T(maps + "_N")) { m.SetTexture("_BumpMap", T(maps + "_N")); m.EnableKeyword("_NORMALMAP"); }
        if (T(maps + "_M")) { m.SetTexture("_MetallicGlossMap", T(maps + "_M")); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1f); } else m.SetFloat("_Smoothness", .12f);
        if (emission > 0 && T(tex + "_E")) { m.SetTexture("_EmissionMap", T(tex + "_E")); m.SetColor("_EmissionColor", Color.white * emission); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
        m.SetFloat("_Cull", twoSided ? 0 : 2); m.doubleSidedGI = twoSided; EditorUtility.SetDirty(m); return m;
    }

    static void Materials()
    {
        Lit("M_HacAnh", "T_HacAnh"); Lit("M_HacAnhMask", "T_HacAnhMask", 1.4f); Lit("M_HoVeDa", "T_HoVeDa", 1.3f); Lit("M_HoVeLoi", "T_HoVeLoi", 1.1f); Lit("M_HacAnhNem", "T_HacAnhNem", 1.3f); Lit("M_HacAnhNemVang", "T_HacAnhNemVang"); Lit("M_VayRach", "T_VayRach", 0, true); Lit("M_KhoiDongSon", "T_KhoiDongSon", 1.2f);
        { string q = MatDir + "M_HoVe_Nut.mat"; var m = Load<Material>(q); if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, q); } Transparent(m, true, false); m.SetTexture("_BaseMap", T("T_HoVeDa_Nut")); m.SetColor("_BaseColor", Color.black); EditorUtility.SetDirty(m); }
        Lit("M_ChimLac", "T_ChimLac"); Lit("M_LongVu", "T_LongVu", 0, true); Lit("M_LongVu_HacSuong", "T_LongVu_HacSuong", 1.2f, true, "T_LongVu"); Lit("M_ChimLac_HacSuong", "T_ChimLac_HacSuong", 1.3f, false, "T_ChimLac");
        foreach (string s in new[] { "M_LongVu", "M_LongVu_HacSuong" }) M(s).SetFloat("_Smoothness", .45f);   // lông mờ, không hắt màu trời
        foreach (string s in new[] { "T_HacSuong", "T_HacSuongTim" }) { var m = Lit("M_" + s.Substring(2), s, 0, true); Transparent(m, false, false); m.SetFloat("_Smoothness", .05f); m.SetFloat("_SpecularHighlights", 0); m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF"); EditorUtility.SetDirty(m); }
    }

    static string MatOf(string r)
    {
        switch (r.Replace("_LOD1", ""))
        {
            case "HacAnh_Body": return "M_HacAnh"; case "Mask": case "HacAnh_Mask": return "M_HacAnhMask"; case "HacAnh_Smoke": return "M_HacSuong"; case "HoVe_Body": return "M_HoVeDa"; case "Core": return "M_HoVeLoi"; case "Nem_Body": return "M_HacAnhNem"; case "Nem_Gold": return "M_HacAnhNemVang";
            case "Nem_Smoke": return "M_HacSuongTim"; case "Nem_Skirt": return "M_VayRach"; case "ChimLac_Body": return "M_ChimLac_HacSuong"; case "ChimLac_Feathers": return "M_LongVu_HacSuong";
        }
        throw new Exception("Chưa có vật liệu cho " + r);
    }

    // ------------------------------------------------------------------ Animator: mỗi clip một state, lớp hình chọn theo FSM
    static void Controller(string id)
    {
        string path = Art + "Animators/AC_" + id + ".controller"; var ac = Load<AnimatorController>(path); if (!ac) ac = AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ac.layers[0].stateMachine; foreach (var s in sm.states.ToArray()) sm.RemoveState(s.state);
        var clips = AssetDatabase.LoadAllAssetsAtPath(Mdl + id + ".fbx").OfType<AnimationClip>().Where(c => !c.name.StartsWith("__")).OrderBy(c => c.name).ToArray(); int i = 0;
        foreach (var c in clips) { var s = sm.AddState(c.name, new Vector3(260 + i % 3 * 220, i / 3 * 70)); s.motion = c; i++; if (c.name.EndsWith("_Idle") || c.name.EndsWith("_Perched")) sm.defaultState = s; }
        EditorUtility.SetDirty(ac);
    }

    // ------------------------------------------------------------------ prefab
    static GameObject P(string n) { var g = Load<GameObject>(Pf + n + ".prefab"); if (!g) throw new Exception("Thiếu prefab " + n); return g; }

    internal static GameObject Cube(Transform parent)
    {
        var src = Load<GameObject>(Mdl + "KhoiDongSon.fbx").GetComponentInChildren<MeshFilter>(); var g = new GameObject("KhoiDongSon"); g.transform.SetParent(parent, false); g.transform.localScale = src.transform.lossyScale;
        g.AddComponent<MeshFilter>().sharedMesh = src.sharedMesh; g.AddComponent<MeshRenderer>().sharedMaterial = M("M_KhoiDongSon"); return g;
    }

    static void Debris(string fbx, string mat, float life, float outward, float up, float r)
    {
        var inner = Load<Material>("Assets/_Project/Art/Chapter03_04/Folk/Materials/M_DaTrong.mat"); var g = Object.Instantiate(Load<GameObject>(Mdl + fbx + ".fbx")); g.name = "PF_" + fbx;
        foreach (var q in g.GetComponentsInChildren<MeshRenderer>()) q.sharedMaterials = Enumerable.Range(0, q.GetComponent<MeshFilter>().sharedMesh.subMeshCount).Select(i => i == 1 ? inner : M(mat)).ToArray();
        foreach (var a in g.GetComponentsInChildren<Animator>()) Object.DestroyImmediate(a);
        Edit(g.AddComponent<FolkDebris>(), s => Num(s, ("life", life), ("outward", outward), ("upward", up), ("pieceRadius", r)));
        PrefabUtility.SaveAsPrefabAsset(g, Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    static void Edit(Object o, Action<SerializedObject> f) { var s = new SerializedObject(o); f(s); s.ApplyModifiedPropertiesWithoutUndo(); }

    static GameObject Rig(string name, string fbx)
    {
        var root = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Mdl + fbx + ".fbx")); root.name = name;
        var an = root.GetComponent<Animator>(); an.runtimeAnimatorController = Load<AnimatorController>(Art + "Animators/AC_" + fbx + ".controller"); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var rs = root.GetComponentsInChildren<Renderer>(true);
        foreach (var r in rs)
        {
            r.sharedMaterials = Enumerable.Repeat(M(MatOf(r.name)), r.sharedMaterials.Length).ToArray(); if (r.name.Contains("Smoke")) r.shadowCastingMode = ShadowCastingMode.Off;
            if (r is SkinnedMeshRenderer s) s.localBounds = new Bounds(s.localBounds.center, s.localBounds.size * 1.7f);
        }
        var lg = root.AddComponent<LODGroup>(); lg.SetLODs(new[] { new LOD(.22f, rs.Where(r => !r.name.EndsWith("_LOD1")).ToArray()), new LOD(.01f, rs.Where(r => r.name.EndsWith("_LOD1")).ToArray()) }); lg.RecalculateBounds(); return root;
    }

    static Transform Bone(GameObject g, string n) => g.GetComponentsInChildren<Transform>(true).First(x => x.name == n);
    static void Ref(SerializedObject s, string p, Object o) { var q = s.FindProperty(p); if (q == null) throw new Exception("Thiếu trường " + p); q.objectReferenceValue = o; }
    static Object[] Find(GameObject g, params string[] n) => g.GetComponentsInChildren<Renderer>(true).Where(r => n.Contains(r.name.Replace("_LOD1", ""))).Cast<Object>().ToArray();
    static void SavePf(GameObject g) { PrefabUtility.SaveAsPrefabAsset(g, Pf + g.name + ".prefab"); Object.DestroyImmediate(g); }

    static TrailRenderer Trail(Transform at, Vector3 offset, string a, string b, float time, float width)
    {
        var g = new GameObject("Vet_" + at.name); g.transform.SetParent(at, false); g.transform.position = at.position + offset; var t = g.AddComponent<TrailRenderer>(); t.sharedMaterial = M("M_FX_Sang"); t.time = time; t.startWidth = width; t.endWidth = 0; t.minVertexDistance = .03f; t.emitting = false; t.shadowCastingMode = ShadowCastingMode.Off;
        var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Hex(a), 0), new GradientColorKey(Hex(b), 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); t.colorGradient = gr; return t;
    }

    static ParticleSystem Fx(string n, Transform at, Vector3 off)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(P(n), at); g.transform.SetPositionAndRotation(at.position + off, Quaternion.identity); g.transform.localScale = new Vector3(1 / at.lossyScale.x, 1 / at.lossyScale.y, 1 / at.lossyScale.z); return g.GetComponent<ParticleSystem>();
    }

    static void HacAnh()
    {
        var g = Rig("PF_HacAnh_LinhMach", "HacAnh");
        var hb = new GameObject("AttackHitbox") { layer = 2 }; hb.transform.SetParent(g.transform, false); var c = hb.AddComponent<SphereCollider>(); c.radius = 1.15f; c.center = new Vector3(0, 1.1f, .75f); c.isTrigger = true; c.enabled = false;   // với tới ≈ 1,8 m tính từ gốc địch
        var box = hb.AddComponent<EnemyAttackHitbox>(); var hands = new[] { "Hand_L", "Hand_R" }.Select(n => (Object)Trail(Bone(g, n), Vector3.zero, "#D8FFFF", "#1FA7B0", .22f, .16f)).ToArray();
        Edit(g.AddComponent<HacAnhVisual>(), s => { Ref(s, "hitbox", box); Ref(s, "slashFx", P("FX_HacAnh_Vuot")); Ref(s, "deathFx", P("FX_HacAnh_Tan")); Ref(s, "maskDebris", P("PF_HacAnh_ManhMatNa").GetComponent<FolkDebris>()); Ref(s, "mask", Bone(g, "Mask")); Arr(s, "claws", hands); Arr(s, "glow", Find(g, "Mask", "HacAnh_Mask", "HacAnh_Body")); s.FindProperty("flare").colorValue = new Color(.45f, 1.1f, 1.15f); Num(s, ("deathLife", 1.6f)); }); SavePf(g);
    }

    static void HoVe()
    {
        var g = Rig("PF_HoVeDa_KimQuy", "HoVeDa"); Transform l = Bone(g, "Hand_L"), r = Bone(g, "Hand_R"); var down = new Vector3(0, -.25f, 0);
        Edit(g.AddComponent<HoVeDaVisual>(), s =>
        {
            Ref(s, "slamFx", P("FX_HoVe_DapDat")); Ref(s, "punchFx", P("FX_HoVe_Dam")); Ref(s, "stepFx", P("FX_HoVe_Buoc")); Ref(s, "deathFx", P("FX_HoVe_Vo")); Ref(s, "debris", P("PF_HoVeDa_Manh").GetComponent<FolkDebris>());
            Arr(s, "punchTrails", new Object[] { Trail(r, down, "#FFA545", "#E8600C", .30f, .42f) }); Arr(s, "chargeFx", new Object[] { Fx("FX_HoVe_Gong", l, down), Fx("FX_HoVe_Gong", r, down) });
            Arr(s, "glow", Find(g, "HoVe_Body", "Core")); s.FindProperty("flare").colorValue = new Color(1f, .72f, .3f); Num(s, ("deathLife", 2.6f));
            Ref(s, "coreFx", P("FX_HoVe_BatLoi")); Ref(s, "roarFx", P("FX_HoVe_MienChoang")); Ref(s, "immuneFx", Fx("FX_HoVe_MienChoang_Giu", g.transform, Vector3.zero)); Ref(s, "core", Bone(g, "Chest")); Ref(s, "crackMaterial", M("M_HoVe_Nut")); Arr(s, "cracked", Find(g, "HoVe_Body"));
        }); SavePf(g);
    }

    static void Nem()
    {
        var g = Rig("PF_HacAnhNem_DongSon", "HacAnhNem"); var socket = Bone(g, "StoneAttach_R"); var stone = Cube(socket); stone.name = "KhoiDongSon_TrenTay"; var k = socket.lossyScale; var z = stone.transform.localScale; stone.transform.localScale = new Vector3(z.x / k.x, z.y / k.y, z.z / k.z); stone.SetActive(false);
        var hands = new[] { "Hand_L", "Hand_R" }.Select(n => (Object)Trail(Bone(g, n), Vector3.zero, "#FFE4A0", "#8B4DE8", .2f, .14f)).ToArray();
        Edit(g.AddComponent<HacAnhNemVisual>(), s => { Ref(s, "stone", stone); Ref(s, "releaseFx", P("FX_Nem_RoiTay")); Ref(s, "meleeFx", P("FX_Nem_Vuot")); Ref(s, "deathFx", P("FX_Nem_Tan")); Arr(s, "claws", hands); Arr(s, "glow", Find(g, "Nem_Body")); s.FindProperty("flare").colorValue = new Color(1f, .8f, .35f); Num(s, ("deathLife", 1.5f)); }); SavePf(g);
    }

    static void Chim()
    {
        var g = Rig("PF_ChimLac_HacSuong", "ChimLac"); var smoke = Fx("FX_Chim_KhoiTim", Bone(g, "Chest"), Vector3.zero); var tips = g.GetComponentsInChildren<Transform>().Where(x => (x.name == "WingHand_L" || x.name == "WingHand_R")).Select(x => (Object)Trail(x, Vector3.zero, "#E6D6FF", "#8B4DE8", .28f, .14f)).ToArray();
        Edit(g.AddComponent<ChimLacVisual>(), s =>
        {
            Arr(s, "body", Find(g, "ChimLac_Body")); Arr(s, "feathers", Find(g, "ChimLac_Feathers")); Arr(s, "glow", Find(g, "ChimLac_Body", "ChimLac_Feathers")); Ref(s, "pureBody", M("M_ChimLac")); Ref(s, "pureFeathers", M("M_LongVu")); Ref(s, "corruptSmoke", smoke);
            Ref(s, "slashFx", P("FX_Chim_ChemCanh")); Ref(s, "stormFx", P("FX_Chim_Bao")); Ref(s, "diveFx", P("FX_Chim_LaoXuong")); Ref(s, "burstFx", P("FX_Chim_ChanDat")); Ref(s, "purifyFx", P("FX_Chim_ThanhTay")); Arr(s, "wingTips", tips); Ref(s, "gustFx", P("FX_Chim_GioLoc")); Ref(s, "enrageFx", P("FX_Chim_NoGian")); Ref(s, "takeoffFx", P("FX_Chim_CatCanh")); s.FindProperty("flare").colorValue = new Color(.85f, .55f, 1.2f); Num(s, ("deathLife", 3.2f));
        }); SavePf(g);
    }

    // ------------------------------------------------------------------ gắn vào scene
    static EnemyDefinition Def(string src, string name, Action<EnemyDefinition> f)
    {
        string p = Data + name + ".asset"; var d = Load<EnemyDefinition>(p); if (!d) { d = Object.Instantiate(AssetDatabase.FindAssets(src + " t:EnemyDefinition").Select(a => Load<EnemyDefinition>(AssetDatabase.GUIDToAssetPath(a))).First(x => x.name == src)); AssetDatabase.CreateAsset(d, p); }
        f(d); EditorUtility.SetDirty(d); return d;
    }

    static void Num(SerializedObject s, params (string n, float v)[] v) { foreach (var (n, x) in v) { var p = s.FindProperty(n); if (p == null) throw new Exception(s.targetObject.GetType().Name + " thiếu " + n); p.floatValue = x; } }

    [MenuItem("Tools/Chapter 1-2/Creatures/2. Install in open C1-C2 scene")]
    public static string Install()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (Application.isPlaying || scene.name != "02_HangLinhMach" && scene.name != "03_GiengTroiChimLac") throw new Exception("Chỉ chạy ở scene C1/C2, ngoài Play Mode.");
        const float F = 1 / 30f; var log = new List<string>();
        var ghost = Def("ED_HacAnh", "ED_HacAnh_C12", d => { d.maxHealth = 60; d.damage = 10; d.walkSpeed = 1.6f; d.chaseSpeed = 2.2f; d.attackRange = 1.7f; d.attackTelegraph = 13 * F; d.attackActive = 13 * F; });
        var thrower = Def("ED_HacAnhNem", "ED_HacAnhNem_C2", d => { d.maxHealth = 60; d.damage = 12; d.detectionRadius = 15; });
        var bird = Def("ED_ChimLac", "ED_ChimLac_C2", d => { d.maxHealth = 200; d.damage = 22; });
        foreach (var h in Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include))
        {
            var b = h.GetComponent<EnemyBrain>(); var st = h.GetComponent<StoneGuardian>(); var th = h.GetComponent<ThrowerBrain>(); var bo = h.GetComponent<BossChimLac>();
            string pf = st ? "PF_HoVeDa_KimQuy" : th ? "PF_HacAnhNem_DongSon" : bo ? "PF_ChimLac_HacSuong" : b ? "PF_HacAnh_LinhMach" : null; if (pf == null) continue;
            // lớp hình cũ: ẩn renderer của khối thô, gỡ model cũ; mọi vệt/vòng báo trên nền không còn vẽ
            foreach (Transform c in h.transform.Cast<Transform>().ToArray())
            {
                if (c.name == "VIS_C12" || c.name == "VIS_ImportedEnemy" || c.name == "VIS_ChimLac_Combat") { Object.DestroyImmediate(c.gameObject); continue; }
                if (c.name != "VIS_StunStars") foreach (var r in c.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(P(pf), h.transform); go.name = "VIS_C12"; go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity; go.transform.localScale = Vector3.one;
            if (h.TryGetComponent(out AttackVisualEffects fx)) Edit(fx, s => { Ref(s, "primaryPrefab", null); Ref(s, "secondaryPrefab", th ? P("FX_Nem_DaVo") : null); Num(s, ("secondaryScale", 1)); });
            var def = b ? ghost : th ? thrower : bo ? bird : null; if (def) foreach (var mb in h.GetComponents<MonoBehaviour>()) Edit(mb, s => { var p = s.FindProperty("definition"); if (p != null) p.objectReferenceValue = def; });
            if (b) { Edit(b, s => Ref(s, "animatedHitbox", go.GetComponent<HacAnhVisual>().Hitbox)); Stars(h, 2.45f); }
            if (st) { Defaults(st); Stars(h, 4.15f); }
            if (th)
            {
                // điểm rời tay: vị trí khối đá ở F18 của clip ném, đo trên một bản tạm
                var temp = Object.Instantiate(P(pf)); var clip = AssetDatabase.LoadAllAssetsAtPath(Mdl + "HacAnhNem.fbx").OfType<AnimationClip>().First(x => x.name == "Nem_Throw"); clip.SampleAnimation(temp, 18 * F); var hand = h.transform.Find("Hand"); hand.localPosition = temp.transform.InverseTransformPoint(Bone(temp, "StoneAttach_R").position); Object.DestroyImmediate(temp);
                Edit(th, s => { Num(s, ("aimTime", 18 * F), ("projectileSpeed", 12), ("projectileDamage", 12), ("detectRange", 15), ("meleeTelegraphTime", 10 * F), ("meleeDamage", 10), ("meleeRange", 1.8f)); Ref(s, "projectilePrefab", P("PF_KhoiDongSon_Nem").GetComponent<EnemyProjectile>()); }); Stars(h, 2.2f); log.Add(h.name + " tay " + hand.localPosition);
            }
            if (bo) Defaults(bo);
            if (bo)
                Edit(bo, s =>
                {
                    Ref(s, "windCrescent", P("PF_LuoiGio").GetComponent<EnemyProjectile>());
                    foreach (string q in new[] { "diveTelegraph", "diveLandingMarker" }) { var t = (Transform)s.FindProperty(q).objectReferenceValue; if (t) foreach (var r in t.GetComponentsInChildren<Renderer>(true)) r.enabled = false; }
                });
            log.Add(h.name + "→" + pf);
        }
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); return string.Join("; ", log);
    }

    // Số liệu trùm nằm ở giá trị mặc định trong mã (đã đối chiếu hồ sơ PDF); scene chỉ giữ tham chiếu và vùng sân.
    static void Defaults(MonoBehaviour target)
    {
        var temp = new GameObject("_tam") { hideFlags = HideFlags.HideAndDontSave }; temp.SetActive(false); var src = new SerializedObject(temp.AddComponent(target.GetType()));
        Edit(target, s => { var p = src.GetIterator(); for (bool enter = true; p.NextVisible(enter); enter = false) if (p.propertyType == SerializedPropertyType.Float && p.name != "floorY" || p.name == "slamAtFists") s.CopyFromSerializedProperty(p); });
        Object.DestroyImmediate(temp);
    }

    static void Stars(EnemyHealth h, float y) { if (h.TryGetComponent(out EnemyStunIndicator i)) Edit(i, s => Num(s, ("height", y))); }
}
