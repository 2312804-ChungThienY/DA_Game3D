using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using static C34FolkSetup;
using static C34BossSetup;
using Object = UnityEngine.Object;

// Nhập và lắp asset chương 5: texture, material, clip + Animation Event, controller, hiệu ứng, prefab trùm, ba quái, đạo cụ. Chạy lại được.
public static class Chapter05Assets
{
    const string Cr = "Assets/_Project/Art/Chapter05/Creatures/", Env = "Assets/_Project/Art/Chapter05/Env/", M12 = "Assets/_Project/Materials/Chapter01_02/", Enemies = "Assets/_Project/Data/Enemies/", FolkMat = "Assets/_Project/Art/Chapter03_04/Folk/Materials/";
    internal const string Mats = "Assets/_Project/Materials/Chapter05/", Pf5 = "Assets/_Project/Prefabs/Chapter05/";
    internal const string Pf = Pf5;
    static readonly string[] Rigs = { "HacSuongVuong", "HacAnhHoTruc", "TanAnhKhacCo", "VuAnhLinhMach" };

    [MenuItem("Tools/Son Doong/C5/1. Build assets")]
    public static string BuildAll()
    {
        foreach (string d in new[] { Mats, Pf5, Pf5 + "Props/", Cr + "Animators/" }) Directory.CreateDirectory(d);
        AssetDatabase.Refresh(); Textures(); EnvMaterials(); EnvModels(); Rig(); C34FolkEffects.BuildC5(); Definitions(); Debris();
        Boss(); HoTruc(); TanAnh(); VuAnh(); Props(); AssetDatabase.SaveAssets();
        return "ok";
    }

    // ------------------------------------------------------------------ nhập
    static void Textures()
    {
        foreach (string p in Directory.GetFiles(Cr + "Textures", "*.png").Concat(Directory.GetFiles(Env + "Textures", "*.png")).Select(s => s.Replace('\\', '/')))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p); if (ti.userData == "c5") continue;
            string f = Path.GetFileNameWithoutExtension(p); bool smoke = f.StartsWith("T_C5_Ha") || f.StartsWith("T_C5_Vu");
            bool n = f.EndsWith("_N"), m = f.EndsWith("_M"), alpha = smoke || f == "T_HSV_Cloth_D" || f == "T_C5_Rift" || f.StartsWith("T_C5_Seal"), tile = smoke || f == "T_C5_SealRing";
            ti.userData = "c5"; ti.textureType = n ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = !n && !m; ti.maxTextureSize = 2048; ti.anisoLevel = 4; ti.mipmapEnabled = true;
            ti.alphaSource = alpha || m ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None; ti.alphaIsTransparency = alpha; ti.wrapMode = tile ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            if (f == "T_HSV_Cloth_D") { ti.mipMapsPreserveCoverage = true; ti.alphaTestReferenceValue = .4f; }
            ti.SaveAndReimport();
        }
    }

    static Texture2D ET(string n) => Load<Texture2D>(Env + "Textures/T_C5_" + n + ".png");

    static Material New(string n, string shader = "Universal Render Pipeline/Lit")
    {
        string p = Mats + n + ".mat"; var m = Load<Material>(p); if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, p); }
        EditorUtility.SetDirty(m); return m;
    }

    internal static Material Lit(string n, string tint, float smooth, float metal, Texture2D d = null, Texture2D nm = null, Texture2D e = null, string glow = null, float k = 1f)
    {
        var m = New(n); m.SetColor("_BaseColor", Hex(tint)); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal); m.SetTexture("_BaseMap", d);
        if (nm) { m.SetTexture("_BumpMap", nm); m.SetFloat("_BumpScale", 1.4f); m.EnableKeyword("_NORMALMAP"); }
        if (glow != null) { m.SetTexture("_EmissionMap", e); m.SetColor("_EmissionColor", Hex(glow) * k); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
        return m;
    }

    static Material Glass(string n, Texture2D t, Color c, bool additive)
    {
        var m = New(n, "Universal Render Pipeline/Unlit"); Transparent(m, additive, false); m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", c); m.SetFloat("_Cull", 0); m.doubleSidedGI = true; return m;
    }

    static void EnvMaterials()
    {
        Texture2D S(string f) => Load<Texture2D>("Assets/_Project/Art/Chapter03_04/Textures/T_C34_" + f + ".png");
        Lit("M5_ArenaDrum", "#E8E0CC", .34f, .15f, ET("ArenaDrum_D"), ET("ArenaDrum_N"), ET("ArenaDrum_E"), "#FFC65A", 1.1f);
        Lit("M5_PlatformSun", "#E4DCC4", .28f, 0, ET("PlatformSun_D"), ET("PlatformSun_N")); Lit("M5_Rune", "#DAD2BC", .28f, 0, ET("Rune_D"), ET("Rune_N"), ET("Rune_E"), "#FFC25A", 1.6f);
        Lit("M5_Jade", "#4FA88E", .72f, .05f, S("Stone_D"), S("Stone_N"), null, "#2FC7B0", .35f); Lit("M5_DrumGold", "#C99D52", .55f, .85f, S("Bronze_2K_D"), S("Bronze_2K_N"));
        Lit("M5_SealGold", "#E2AE4A", .6f, .7f, null, null, null, "#FFC04A", 2.1f); Lit("M5_RiftCore", "#0A0512", .35f, 0, null, null, null, "#3A1278", 1.2f);
        Glass("M5_Rift", ET("Rift"), new Color(1.7f, 1.5f, 2f, 1), false); Glass("M5_SealRing", ET("SealRing"), new Color(2.2f, 1.8f, 1.1f, 1), true); Glass("M5_Seal", ET("Seal"), new Color(2.4f, 1.9f, 1.1f, 1), true);
        Glass("M5_VeilWind", Load<Material>(M12 + "M12_WindRibbon.mat").GetTexture("_BaseMap") as Texture2D, new Color(.72f, .95f, 1f, .22f), false);
        var v = New("M5_Abyss", "Universal Render Pipeline/Unlit"); v.SetColor("_BaseColor", Hex("#0B0612")); v.SetFloat("_Cull", 0);
        foreach (string n in new[] { "SonTinh", "ThuyTinh", "TuongDa" }) Skin(n, 1f, false);
        AssetDatabase.SaveAssets();
    }

    static Material Skin(string tex, float emission, bool cut)
    {
        Texture2D T(string s) => Load<Texture2D>(Cr + "Textures/T_" + tex + s + ".png");
        var m = New("M_" + tex); m.SetColor("_BaseColor", Color.white); m.SetTexture("_BaseMap", T("_D"));
        if (T("_N")) { m.SetTexture("_BumpMap", T("_N")); m.EnableKeyword("_NORMALMAP"); }
        if (T("_M")) { m.SetTexture("_MetallicGlossMap", T("_M")); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1); } else m.SetFloat("_Smoothness", .16f);
        if (T("_E")) { m.SetTexture("_EmissionMap", T("_E")); m.SetColor("_EmissionColor", Color.white * emission); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
        if (cut) { m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", .4f); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cull", 0); m.doubleSidedGI = true; m.renderQueue = (int)RenderQueue.AlphaTest; m.SetOverrideTag("RenderType", "TransparentCutout"); }
        return m;
    }

    static Material Smoke(string tex, string name)
    {
        var m = New(name); m.SetTexture("_BaseMap", Load<Texture2D>(Cr + "Textures/" + tex + ".png")); m.SetColor("_BaseColor", Color.white); Transparent(m, false, false);
        m.SetFloat("_Cull", 0); m.doubleSidedGI = true; m.SetFloat("_Smoothness", .05f); m.SetFloat("_SpecularHighlights", 0); m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF"); return m;
    }

    static Material MatOf(string r)
    {
        r = r.Replace("_LOD1", "");
        if (r == "HSV_Core") return Lit("M_HSV_Core", "#F2B84B", .5f, .2f, null, null, null, "#F2B84B", 3.2f);
        if (r.EndsWith("_Smoke")) return r.StartsWith("HSV") ? Smoke("T_C5_HacSuong_D", "M_HSV_Smoke") : r.StartsWith("VuAnh") ? Smoke("T_C5_VuAnh_D", "M_VuAnh_Smoke") : Smoke("T_C5_HacAnh_D", "M_C5_HacAnh_Smoke");
        return Skin(r, r.EndsWith("Body") ? 1.2f : 1f, r == "HSV_Cloth");
    }

    static void EnvModels()
    {
        var map = new Dictionary<string, Material>();
        foreach (string d in new[] { M12, Mats }) foreach (string p in Directory.GetFiles(d, "*.mat")) map[Path.GetFileNameWithoutExtension(p)] = Load<Material>(p.Replace('\\', '/'));
        foreach (string n in new[] { "M_LongVu", "M_ChimLac", "M_KimQuy" })
        {
            string id = AssetDatabase.FindAssets(n + " t:Material").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == n);
            if (id != null) map[n] = Load<Material>(id);
        }
        var missing = new HashSet<string>();
        foreach (string p in Directory.GetFiles(Env + "Models", "*.fbx").Select(x => x.Replace('\\', '/')))
        {
            string f = Path.GetFileName(p); bool room = f.StartsWith("E_"), spirit = f.StartsWith("L_"), col = f == "E_C5_Col.fbx"; var mi = (ModelImporter)AssetImporter.GetAtPath(p);
            mi.importAnimation = false; mi.animationType = ModelImporterAnimationType.None; mi.importCameras = mi.importLights = mi.importBlendShapes = false; mi.addCollider = false;
            mi.importNormals = spirit ? ModelImporterNormals.Import : ModelImporterNormals.Calculate; mi.normalSmoothingAngle = room ? 42 : 38; mi.normalCalculationMode = ModelImporterNormalCalculationMode.AreaAndAngleWeighted; mi.importTangents = ModelImporterTangents.CalculateMikk;
            mi.meshCompression = col ? ModelImporterMeshCompression.Off : room ? ModelImporterMeshCompression.Medium : ModelImporterMeshCompression.Low; mi.isReadable = col; mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            foreach (var id in mi.GetExternalObjectMap().Keys.ToArray()) mi.RemoveRemap(id);
            mi.SaveAndReimport();
            var used = Load<GameObject>(p).GetComponentsInChildren<Renderer>().SelectMany(r => r.sharedMaterials).Where(m => m).Select(m => m.name).Distinct().ToArray();
            foreach (string n in used) if (map.TryGetValue(n, out var m)) mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), n), m); else missing.Add(n);
            mi.SaveAndReimport();
        }
        if (missing.Count > 0) Debug.LogWarning("[C5] thiếu material: " + string.Join(", ", missing));
    }

    // Khung F01 = khung 0 của clip; on/off mở và đóng hitbox.
    static readonly Dictionary<string, (float at, string what)[]> Events = new Dictionary<string, (float, string)[]>
    {
        ["HSV_Awaken"] = new[] { (1f, "Awaken"), (34f, "RingJoin"), (50f, "Roar") },
        ["HSV_SongDiaChan"] = new[] { (2f, "Charge"), (23f, "on"), (23f, "QuakeHit"), (34.5f, "off") },
        ["HSV_TiaHuyDiet"] = new[] { (2f, "Charge"), (25f, "on"), (25f, "BeamGo"), (44.5f, "off") },
        ["HSV_TaKhiAnMon"] = new[] { (19f, "on"), (19f, "Corrode"), (32.5f, "off") },
        ["HSV_BaoVong"] = new[] { (20f, "on"), (20f, "StormGo"), (38.5f, "off") },
        ["HSV_StunRecover"] = new[] { (12f, "Roar") },
        ["HSV_Death"] = new[] { (27f, "Shatter") },
        ["HoTruc_ChemXeo"] = new[] { (17f, "on"), (17f, "Slash"), (24.5f, "off") },
        ["HoTruc_BoDoc"] = new[] { (21f, "on"), (23f, "Chop"), (28.5f, "off") },
        ["HoTruc_Counter"] = new[] { (15f, "on"), (15f, "Slash"), (20.5f, "off") },
        ["HoTruc_Death"] = new[] { (15f, "Shatter") },
        ["TanAnh_PhongTia"] = new[] { (13f, "on"), (20.5f, "off") },
        ["TanAnh_Melee"] = new[] { (8f, "on"), (8f, "Slash"), (12.5f, "off") },
        ["TanAnh_Death"] = new[] { (14f, "Shatter") },
        ["VuAnh_Dash"] = new[] { (5f, "on"), (18f, "off") },
        ["VuAnh_Death"] = new[] { (14f, "Shatter") },
    };
    static readonly string[] LoopClips = { "HoverIdle", "StrafeL", "StrafeR", "_Idle", "_Move" };

    static void Rig()
    {
        foreach (string n in Rigs)
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(Cr + "Models/" + n + ".fbx");
            mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importCameras = mi.importLights = false; mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk; mi.animationType = ModelImporterAnimationType.Generic; mi.importAnimation = true;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.optimizeGameObjects = false; mi.animationCompression = ModelImporterAnimationCompression.KeyframeReduction; mi.animationPositionError = mi.animationRotationError = mi.animationScaleError = .1f; mi.SaveAndReimport();
            var clips = new List<ModelImporterClipAnimation>();
            foreach (var c in mi.defaultClipAnimations)
            {
                string id = c.takeName.Substring(c.takeName.LastIndexOf('|') + 1); if (clips.Any(q => q.name == id)) continue;
                c.name = id; c.loopTime = LoopClips.Any(l => id.EndsWith(l)); c.loopPose = false; float len = c.lastFrame - c.firstFrame;
                if (Events.TryGetValue(id, out var ev))
                    c.events = ev.Select(e => new AnimationEvent { functionName = e.what == "on" ? "AE_HitboxOn" : e.what == "off" ? "AE_HitboxOff" : "AE_Cue", stringParameter = e.what == "on" || e.what == "off" ? "" : e.what, time = Mathf.Min(e.at / len, .995f) }).ToArray();
                clips.Add(c);
            }
            mi.clipAnimations = clips.ToArray(); mi.SaveAndReimport();
        }
        foreach (string p in Directory.GetFiles(Cr + "Models", "*_Manh*.fbx"))
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(p.Replace('\\', '/')); mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importAnimation = false; mi.animationType = ModelImporterAnimationType.None; mi.SaveAndReimport();
        }
    }

    static AnimatorController Controller(string fbx, string prefix, string idle)
    {
        string path = Cr + "Animators/AC_" + fbx + ".controller"; var old = Load<AnimatorController>(path); if (old) return old;
        var ac = AnimatorController.CreateAnimatorControllerAtPath(path); var sm = ac.layers[0].stateMachine; int i = 0; var st = new Dictionary<string, AnimatorState>();
        foreach (var c in AssetDatabase.LoadAllAssetsAtPath(Cr + "Models/" + fbx + ".fbx").OfType<AnimationClip>().Where(c => c.name.StartsWith(prefix)).OrderBy(c => c.name))
        {
            string n = c.name.Substring(prefix.Length); var s = sm.AddState(n, new Vector3(260 + 220 * (i % 3), 60 * (i / 3))); i++; s.motion = c; st[n] = s;
        }
        sm.defaultState = st[idle];
        if (st.TryGetValue("Hurt", out var h)) { var back = h.AddTransition(st[idle]); back.hasExitTime = true; back.exitTime = .85f; back.hasFixedDuration = true; back.duration = .12f; }
        EditorUtility.SetDirty(ac); return ac;
    }

    static void Definitions()
    {
        void D(string f, string name, float hp, float dmg, float walk, float chase, float sight, float cd, float leash)
        {
            string p = Enemies + f + ".asset"; var d = Load<EnemyDefinition>(p); if (!d) { d = ScriptableObject.CreateInstance<EnemyDefinition>(); AssetDatabase.CreateAsset(d, p); }
            d.enemyName = name; d.maxHealth = hp; d.damage = dmg; d.walkSpeed = walk; d.chaseSpeed = chase; d.detectionRadius = sight; d.viewAngle = 150; d.attackCooldown = cd; d.leashDistance = leash; d.loseSightTime = 4; EditorUtility.SetDirty(d);
        }
        D("ED_HacSuongVuong", "Hắc Sương Vương", 320, 24, 3, 5, 30, 1, 60); D("ED_HacAnhHoTruc", "Hắc Ảnh Hộ Trục", 110, 20, 1.8f, 3.4f, 12, 1.3f, 22);
        D("ED_TanAnhKhacCo", "Tàn Ảnh Khắc Cổ", 65, 14, 2, 3, 15, 1.8f, 20); D("ED_VuAnhLinhMach", "Vụ Ảnh Linh Mạch", 40, 10, 2.2f, 4.2f, 11, 2.2f, 18);
    }
    internal static EnemyDefinition Def(string f) => Load<EnemyDefinition>(Enemies + f + ".asset");

    static void Debris()
    {
        foreach (var (fbx, mat, big) in new[] { ("HSV_ManhMatNa", "HSV_Mask", true), ("HSV_ManhVong", "HSV_Ring", true), ("HoTruc_ManhMatNa", "HoTruc_Mask", false), ("TanAnh_ManhMatNa", "TanAnh_Mask", false), ("VuAnh_ManhMatNa", "VuAnh_Mask", false) })
        {
            var src = Object.Instantiate(Load<GameObject>(Cr + "Models/" + fbx + ".fbx")); var rs = src.GetComponentsInChildren<MeshRenderer>(); var b = rs[0].bounds;
            foreach (var r in rs) { b.Encapsulate(r.bounds); r.sharedMaterials = Enumerable.Range(0, r.GetComponent<MeshFilter>().sharedMesh.subMeshCount).Select(i => i == 1 ? Load<Material>(FolkMat + "M_DaTrong.mat") : MatOf(mat)).ToArray(); }
            var g = new GameObject("PF_" + fbx); g.transform.position = b.center; foreach (var r in rs) r.transform.SetParent(g.transform, true);
            if (src) Object.DestroyImmediate(src);
            var so = new SerializedObject(g.AddComponent<FolkDebris>()); so.FindProperty("life").floatValue = big ? 3.2f : 2.4f; so.FindProperty("outward").floatValue = big ? 2.8f : 1.6f; so.FindProperty("upward").floatValue = big ? 2.6f : 1.8f; so.ApplyModifiedPropertiesWithoutUndo();
            g.transform.position = Vector3.zero; Save(g);
        }
    }

    // ------------------------------------------------------------------ thân chung
    static Transform B(GameObject g, string n) => g.GetComponentsInChildren<Transform>(true).First(t => t.name == n);

    static GameObject Model(string fbx, string prefix, string idle, Transform parent)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Cr + "Models/" + fbx + ".fbx"), parent); g.name = "Than"; g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity;
        var an = g.GetComponent<Animator>(); if (!an) an = g.AddComponent<Animator>();
        an.runtimeAnimatorController = Controller(fbx, prefix, idle); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var all = g.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (var r in all)
        {
            r.sharedMaterials = Enumerable.Repeat(MatOf(r.name), r.sharedMesh.subMeshCount).ToArray(); r.updateWhenOffscreen = true; r.skinnedMotionVectors = false; if (r.name.Contains("_Smoke")) r.shadowCastingMode = ShadowCastingMode.Off;
        }
        // Đưa xương về dáng nghỉ để đo điểm gắn và khung LOD.
        an.runtimeAnimatorController.animationClips.First(c => c.name == prefix + idle).SampleAnimation(g, 0);
        var lod = g.AddComponent<LODGroup>(); lod.SetLODs(new[] { new LOD(.14f, all.Where(r => !r.name.EndsWith("_LOD1")).ToArray()), new LOD(.01f, all.Where(r => r.name.EndsWith("_LOD1")).ToArray()) }); lod.RecalculateBounds();
        g.AddComponent<BossAnimEvents>(); return g;
    }

    static BossVfx Vfx(GameObject body, (string id, string prefab)[] shots, (string id, ParticleSystem fx, Light lamp, float power)[] loops, Func<Renderer, bool> glow)
    {
        var v = body.AddComponent<BossVfx>(); var so = new SerializedObject(v); var ps = so.FindProperty("shots"); ps.arraySize = shots.Length;
        for (int i = 0; i < shots.Length; i++) { var e = ps.GetArrayElementAtIndex(i); e.FindPropertyRelative("id").stringValue = shots[i].id; e.FindPropertyRelative("prefab").objectReferenceValue = Load<GameObject>(Pf5 + shots[i].prefab + ".prefab"); }
        var pl = so.FindProperty("loops"); pl.arraySize = loops.Length;
        for (int i = 0; i < loops.Length; i++)
        {
            var e = pl.GetArrayElementAtIndex(i); e.FindPropertyRelative("id").stringValue = loops[i].id; e.FindPropertyRelative("system").objectReferenceValue = loops[i].fx;
            e.FindPropertyRelative("light").objectReferenceValue = loops[i].lamp; e.FindPropertyRelative("intensity").floatValue = loops[i].power;
        }
        Arr(so, "glowRenderers", body.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r => glow(r)).ToArray()); so.ApplyModifiedPropertiesWithoutUndo(); return v;
    }

    static GameObject Spot(string n, Transform parent, Vector3 at, int layer = 0) { var g = new GameObject(n) { layer = layer }; g.transform.SetParent(parent, false); g.transform.position = at; g.transform.rotation = Quaternion.identity; return g; }
    static Light Lamp(string n, Transform parent, Vector3 at, string hex, float range, float k, bool on = false) { var l = Spot(n, parent, at).AddComponent<Light>(); l.type = LightType.Point; l.color = Hex(hex); l.range = range; l.intensity = k; l.enabled = on; return l; }
    static void Save(GameObject g) { PrefabUtility.SaveAsPrefabAsset(g, Pf5 + g.name + ".prefab"); Object.DestroyImmediate(g); }
    static T Pre<T>(string n) where T : Component => Load<GameObject>(Pf5 + n + ".prefab").GetComponent<T>();

    // ------------------------------------------------------------------ trùm và ảo ảnh
    static void Boss()
    {
        var g = new GameObject("PF_HacSuongVuong") { layer = 7 }; var body = Model("HacSuongVuong", "HSV_", "HoverIdle", g.transform); Transform core = B(body, "Core"), head = B(body, "Head");
        Capsule(g, 4.2f, .75f); Put(g.AddComponent<EnemyHealth>(), "definition", Def("ED_HacSuongVuong"));
        var aim = Spot("AimPoint", core, core.position); Spot("CoreLanternTarget", core, core.position, 10).AddComponent<SphereCollider>().radius = .75f;
        var fx = Vfx(body, new[] { ("Smoke", "FX5_Smoke"), ("Quake", "FX5_Quake"), ("Corrode", "FX5_Corrode"), ("GoldDust", "FX5_GoldDust") }, new[]
        {
            ("Gather", C34FolkEffects.Held5("Gather", core, core.position), Lamp("Den_Tu", core, core.position + Vector3.forward * .5f, "#8A4FFF", 8, 8), 8f),
            ("Core", C34FolkEffects.Held5("Core", core, core.position), Lamp("Den_Loi", core, core.position + Vector3.forward * .6f, "#F2B84B", 7, 9), 9f),
            ("Shield", C34FolkEffects.Held5("Shield", g.transform, new Vector3(0, 2.3f, 0)), (Light)null, 0f)
        }, r => !r.name.Contains("_Smoke") && !r.name.Contains("_Core") && !r.name.Contains("_Cloth"));
        C34FolkEffects.Held5("Trail", g.transform, new Vector3(0, .7f, 0)); Lamp("Den_Nen", core, core.position + new Vector3(0, .3f, 1.1f), "#8A4FFF", 6, 3, true);
        var beam = C34FolkEffects.Beam5(g.transform); var boss = g.AddComponent<BossHacSuongVuong>(); var focus = g.AddComponent<HacSuongFocusReceiver>(); Put(focus, "boss", boss); Put(focus, "aimPoint", aim.transform);
        var so = new SerializedObject(boss); void R(string p, Object o) => so.FindProperty(p).objectReferenceValue = o;
        so.FindProperty("bossId").stringValue = WorldIds.BossHacSuong; so.FindProperty("displayName").stringValue = "Hắc Sương Vương"; so.FindProperty("defeatCheckpointId").stringValue = "c5_cp_fork";
        R("animator", body.GetComponent<Animator>()); R("animEvents", body.GetComponent<BossAnimEvents>()); R("vfx", fx); R("beam", beam); R("core", core); R("focus", focus); R("poolPrefab", Pre<CorrosivePool>("PF_VungTaKhi"));
        Arr(so, "hideOnDeath", body.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r => r.name.Contains("_Mask") || r.name.Contains("_Ring")).Select(r => (Object)r.gameObject).ToArray());
        Arr(so, "deathDebris", new Object[] { Pre<FolkDebris>("PF_HSV_ManhMatNa"), Pre<FolkDebris>("PF_HSV_ManhVong") }); Arr(so, "deathDebrisAt", new Object[] { head, B(body, "RingRoot") });
        so.ApplyModifiedPropertiesWithoutUndo(); Save(g);

        g = new GameObject("PF_HacSuong_AoAnh") { layer = 7 }; body = Model("HacSuongVuong", "HSV_", "HoverIdle", g.transform); core = B(body, "Core");
        Object.DestroyImmediate(body.GetComponent<BossAnimEvents>()); body.GetComponent<Animator>().fireEvents = false; Capsule(g, 4.2f, .75f);
        var eye = Spot("CoreLanternTarget", core, core.position, 10); eye.AddComponent<SphereCollider>().radius = .9f;
        so = new SerializedObject(g.AddComponent<HacSuongIllusion>()); R("animator", body.GetComponent<Animator>()); R("aimPoint", eye.transform); R("smokePrefab", Load<GameObject>(Pf5 + "FX5_Smoke.prefab"));
        Arr(so, "bodies", body.GetComponentsInChildren<SkinnedMeshRenderer>()); so.ApplyModifiedPropertiesWithoutUndo(); g.SetActive(false); Save(g);

        g = new GameObject("PF_HSV_VongBay"); int k = 0;
        foreach (var r in Load<GameObject>(Cr + "Models/HSV_ManhVong.fbx").GetComponentsInChildren<MeshFilter>().OrderBy(q => q.name))
        {
            var h = new GameObject("Manh_" + (++k)); h.transform.SetParent(g.transform, false); var c = new GameObject("Hinh"); c.transform.SetParent(h.transform, false); c.transform.localRotation = r.transform.rotation; c.transform.localScale = r.transform.lossyScale * 1.35f;
            c.AddComponent<MeshFilter>().sharedMesh = r.sharedMesh; c.AddComponent<MeshRenderer>().sharedMaterial = MatOf("HSV_Ring");
            var t = h.AddComponent<TrailRenderer>(); t.time = .22f; t.sharedMaterial = Load<Material>(FolkMat + "M_FX_Sang.mat"); t.widthCurve = new AnimationCurve(new Keyframe(0, .8f), new Keyframe(1, 0)); t.startColor = Hex("#C9A6FF"); t.endColor = new Color(.54f, .31f, 1, 0); t.shadowCastingMode = ShadowCastingMode.Off;
        }
        Save(g);
    }

    static CapsuleCollider Capsule(GameObject g, float height, float radius) { var c = g.AddComponent<CapsuleCollider>(); c.center = new Vector3(0, height / 2 + .05f, 0); c.height = height; c.radius = radius; return c; }

    // ------------------------------------------------------------------ ba quái FSM
    static (GameObject, SerializedObject) Foe<T>(string name, string fbx, string prefix, string def, float height, float radius, float speed, float stun, (string, string)[] shots, string debris, float deathFrames, float eye) where T : C5EnemyBrain
    {
        var g = new GameObject(name) { layer = 7 }; var body = Model(fbx, prefix, "Idle", g.transform); var d = Def(def); var names = body.GetComponentsInChildren<Transform>().Select(t => t.name).ToArray(); Transform chest = B(body, new[] { "Spine_03", "Spine_02", "Chest", "Spine", "Body", "Pelvis", "Head" }.First(q => names.Contains(q))), head = B(body, names.Contains("Head") ? "Head" : "Mask");
        var cap = Capsule(g, height, radius); var ag = g.AddComponent<NavMeshAgent>(); ag.radius = radius; ag.height = height; ag.speed = speed; ag.acceleration = 14; ag.angularSpeed = 420; ag.stoppingDistance = .4f;
        Put(g.AddComponent<EnemyHealth>(), "definition", d); var aim = Spot("AimPoint", chest, chest.position);
        var hit = Spot("LanternHitbox", g.transform, Vector3.zero, 10).AddComponent<CapsuleCollider>(); hit.center = cap.center; hit.height = height; hit.radius = radius + .05f;
        var l = new SerializedObject(g.AddComponent<EnemyLanternReceiver>()); l.FindProperty("definition").objectReferenceValue = d; l.FindProperty("aimPoint").objectReferenceValue = aim.transform; l.FindProperty("enableStun").boolValue = stun > 0; if (stun > 0) l.FindProperty("stunDuration").floatValue = stun; l.ApplyModifiedPropertiesWithoutUndo();
        Vector3 stars = new Vector3(0, height + .35f, 0);
        var fx = Vfx(body, shots.Append(("Vanish", "FX5_Vanish")).ToArray(), new[] { ("Stars", C34FolkEffects.HeldFx("Stars", g.transform, stars, Quaternion.identity), Lamp("Den_Choang", g.transform, stars + Vector3.up * .1f, "#FFD070", 3.5f, 3), 3f) }, r => !r.name.Contains("_Smoke"));
        Lamp("Den_Nen", chest, chest.position + new Vector3(0, .2f, .8f), "#8A4FFF", 3.4f, 1.8f, true);
        var so = new SerializedObject(g.AddComponent<T>()); void R(string p, Object o) => so.FindProperty(p).objectReferenceValue = o;
        R("definition", d); R("animator", body.GetComponent<Animator>()); R("events", body.GetComponent<BossAnimEvents>()); R("vfx", fx); R("maskDebris", Pre<FolkDebris>(debris)); R("maskPoint", head);
        Arr(so, "maskRenderers", body.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r => r.name.Contains("_Mask")).ToArray()); so.FindProperty("deathFrames").floatValue = deathFrames; so.FindProperty("eyeHeight").floatValue = eye; return (g, so);
    }

    static void HoTruc()
    {
        var (g, so) = Foe<HoTrucBrain>("PF_HacAnhHoTruc", "HacAnhHoTruc", "HoTruc_", "ED_HacAnhHoTruc", 2.4f, .5f, 3.4f, 4f, new[] { ("Slash", "FX5_HoTruc_Slash"), ("Chop", "FX5_HoTruc_Chop"), ("Block", "FX5_Block") }, "PF_HoTruc_ManhMatNa", 45, 2f);
        so.ApplyModifiedPropertiesWithoutUndo(); Save(g);
    }

    static void TanAnh()
    {
        var (g, so) = Foe<TanAnhBrain>("PF_TanAnhKhacCo", "TanAnhKhacCo", "TanAnh_", "ED_TanAnhKhacCo", 1.8f, .4f, 3f, 3f, new[] { ("Slash", "FX5_TanAnh_Slash") }, "PF_TanAnh_ManhMatNa", 38, 1.4f);
        so.FindProperty("muzzle").objectReferenceValue = Spot("Muzzle", g.transform, new Vector3(0, 1.25f, .75f)).transform; so.FindProperty("projectile").objectReferenceValue = Pre<EnemyProjectile>("PF_TiaLinhLuc"); so.ApplyModifiedPropertiesWithoutUndo(); Save(g);
    }

    static void VuAnh()
    {
        var (g, so) = Foe<VuAnhBrain>("PF_VuAnhLinhMach", "VuAnhLinhMach", "VuAnh_", "ED_VuAnhLinhMach", 1.15f, .35f, 4.2f, 0, new (string, string)[0], "PF_VuAnh_ManhMatNa", 38, .8f);
        so.ApplyModifiedPropertiesWithoutUndo(); Save(g);
    }

    // ------------------------------------------------------------------ đạo cụ: LODGroup, không collider (collider đặt ở scene)
    static void Props()
    {
        foreach (string p in Directory.GetFiles(Env + "Models", "*.fbx").Select(x => x.Replace('\\', '/')))
        {
            string n = Path.GetFileNameWithoutExtension(p); if (n.StartsWith("E_")) continue;
            var g = new GameObject("PF_C5_" + n.Substring(2)); var c = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(p), g.transform); var rs = c.GetComponentsInChildren<MeshRenderer>();
            foreach (var r in rs) { r.lightProbeUsage = LightProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; if (n.Contains("Rift") || n.Contains("Seal")) r.shadowCastingMode = ShadowCastingMode.Off; }
            var lo = rs.Where(r => r.name.EndsWith("_LOD1")).ToArray();
            if (lo.Length > 0) { var l = g.AddComponent<LODGroup>(); l.SetLODs(new[] { new LOD(.12f, rs.Except(lo).ToArray()), new LOD(.012f, lo) }); l.RecalculateBounds(); }
            PrefabUtility.SaveAsPrefabAsset(g, Pf5 + "Props/" + g.name + ".prefab"); Object.DestroyImmediate(g);
        }
    }
    internal static GameObject Prop(string n) => Load<GameObject>(Pf5 + "Props/PF_C5_" + n + ".prefab");
}
