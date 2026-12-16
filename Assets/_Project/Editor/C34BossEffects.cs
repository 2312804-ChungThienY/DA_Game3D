using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static C34FolkSetup;

// Hiệu ứng của hai trùm Rết Đá và Thuồng Luồng (hồ sơ hoạt ảnh trùm); dùng chung bộ hàm và texture của nhóm quái dân gian.
static partial class C34FolkEffects
{
    const string BossFx = C34BossSetup.Art + "FX/";

    static Material BossMat(string name, string tex, bool additive, Color tint)
    {
        string p = C34BossSetup.MatDir + "M_FX_" + name + ".mat"; var m = Load<Material>(p); var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (!m) { m = new Material(sh); AssetDatabase.CreateAsset(m, p); }
        m.shader = sh; Transparent(m, additive, false); m.SetTexture("_BaseMap", Load<Texture2D>(BossFx + "T_FX_" + tex + ".png")); m.SetColor("_BaseColor", tint); m.SetFloat("_Cull", 0); EditorUtility.SetDirty(m); return m;
    }

    static Material Old(string n) => Load<Material>(MatDir + n + ".mat");

    static void SaveShot(GameObject g)
    {
        foreach (var p in g.GetComponentsInChildren<ParticleSystem>()) { var m = p.main; m.stopAction = ParticleSystemStopAction.None; m.playOnAwake = true; }
        PrefabUtility.SaveAsPrefabAsset(g, C34BossSetup.Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    static ParticleSystem At(this ParticleSystem p, float x, float y, float z) { p.transform.localPosition = new Vector3(x, y, z); return p; }
    static void Stretch(ParticleSystem p, float length) { var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = length; r.velocityScale = .05f; }
    static void Brake(ParticleSystem p, float limit, float dampen) { var l = p.limitVelocityOverLifetime; l.enabled = true; l.limit = limit; l.dampen = dampen; }
    static void LocalSpace(ParticleSystem p) { var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.Local; }

    // Tấm đứng của cột nước: chân dính mặt nước.
    static void Column(GameObject g, float size, float life, float delay, Vector3 at)
    {
        var p = Ps(g, "CotNuoc", Old("M_FX_CotNuoc"), life, size, 0, 1, 0, C("#FFFFFF", 1), C("#CFF6FF", .85f), .3f, 1.08f); Single(p, life, size); p.transform.localPosition = at;
        var m = p.main; m.startDelay = delay; var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.VerticalBillboard; r.pivot = new Vector3(0, .5f, 0);
    }

    internal static void BuildBoss()
    {
        chip = Load<Mesh>(Fx + "ME_DaVun.asset");
        Material dust = Old("M_FX_Bui"), glow = Old("M_FX_Sang"), crack = Old("M_FX_VetNut"), claw = Old("M_FX_VuotDa"), drop = Old("M_FX_GiotNuoc"), ring = Old("M_FX_VongNuoc"), stone = Old("M_DaVun");
        Color d0 = C("#FFFFFF", .5f), d1 = C("#D8CFBE", .28f), o0 = C("#FFC46A", 1), o1 = C("#F5780B", .6f), w0 = C("#E4FCFF", .95f), w1 = C("#6FD6E8", .5f);
        ParticleSystem p;

        // ---------------- Rết Đá
        var g = Root("FX_RetDa_Slam", 1.6f);      // vòng sóng đất lan tới 4,5 m
        p = Shape(Ps(g, "VongBui", dust, 1.15f, 1.5f, 11f, 60, 0, d0, d1, .45f, 1.5f), ParticleSystemShapeType.Circle, .8f, 0, null, Up).At(0, .3f, 0); Brake(p, .8f, .13f);
        Shape(Ps(g, "BuiDung", dust, 1.5f, 1.9f, 2.6f, 18, 0, d0, d1, .5f, 1.5f, -.02f), ParticleSystemShapeType.Hemisphere, .8f, 0, null, Up).At(0, .2f, 0);
        Flat(g, "VetNut", crack, 1.5f, 6.4f, o0, o1, .4f, 1f, 0, .05f); Flat(g, "VetNut2", crack, 1.25f, 4.2f, o0, o1, .5f, 1f, .05f, .06f); Flat(g, "Loe", glow, .3f, 4.6f, C("#FFB35A", .8f), C("#F5780B", .2f), .5f, 1.1f, 0, .08f);
        Chips(g, 34, .34f, 7.5f, 1.1f, stone); Chips(g, 26, .16f, 5f, 2.2f, stone).name = "DaVun2";
        p = Shape(Ps(g, "Tia", glow, .6f, .1f, 8f, 26, 0, o0, o1, 1, .2f, 1.3f), ParticleSystemShapeType.Cone, .6f, 46, null, Up); Stretch(p, 2.4f); SaveShot(g);

        g = Root("FX_RetDa_Sweep", 1.2f);         // quét 180° trái sang phải, bán kính 4 m
        Sweep(g, "Cung", claw, .40f, 8.2f, new Vector3(88, 0, 0), 92, -180, C("#FFFFFF", 1), C("#FFB45A", .75f), Vector3.zero);
        Sweep(g, "Cung2", claw, .46f, 6.4f, new Vector3(86, 0, 0), 98, -180, C("#FFD79A", .8f), C("#F5780B", .5f), new Vector3(0, -.25f, 0));
        p = Shape(Ps(g, "BuiQuet", dust, .95f, 1.25f, 4f, 0, 90, d0, d1, .5f, 1.4f, 0, .33f), ParticleSystemShapeType.Circle, 2.6f, 0, null, Up).At(0, -.5f, 0);
        var s = p.shape; s.arc = 180; Brake(p, .7f, .1f); Chips(g, 18, .2f, 4.5f, 2.4f, stone).At(0, -.5f, 1.2f); SaveShot(g);

        g = Root("FX_RetDa_Dig", 2f);             // đào hầm: đất đá bắn ngược quanh miệng hố
        Shape(Ps(g, "Bui", dust, 1.5f, 1.7f, 2.8f, 8, 22, d0, d1, .5f, 1.5f, .02f, 1.1f), ParticleSystemShapeType.Cone, .9f, 40, null, Up).At(0, .1f, 0);
        p = Chips(g, 16, .26f, 5.5f, .9f, stone); var e = p.emission; e.rateOverTime = 26; Flat(g, "VetNut", crack, 1.9f, 3.6f, o0, o1, .6f, 1f, 0, .04f); SaveShot(g);

        g = Root("FX_RetDa_TileCrash", 1.6f);     // đầu đâm khối Ấn Núi
        Shape(Ps(g, "Bui", dust, 1.3f, 1.7f, 4f, 34, 0, d0, d1, .5f, 1.5f), ParticleSystemShapeType.Hemisphere, .7f); Chips(g, 34, .32f, 6.5f, .7f, stone); Chips(g, 24, .15f, 8f, .6f, stone).name = "DaVun2";
        p = Ps(g, "Loe", glow, .26f, 4.2f, 0, 1, 0, C("#FFD08A", 1), o1, .5f, 1.1f); Single(p, .26f, 4.2f);
        p = Shape(Ps(g, "Tia", glow, .6f, .11f, 9f, 34, 0, o0, o1, 1, .2f, 1.1f), ParticleSystemShapeType.Sphere, .4f); Stretch(p, 2.6f); SaveShot(g);

        // ---------------- Thuồng Luồng
        g = Root("FX_TL_Splash", 1.5f); Column(g, 3.6f, .9f, 0, Vector3.zero); Column(g, 2.6f, .85f, .08f, new Vector3(.7f, 0, .4f));
        Shape(Ps(g, "Giot", drop, 1.1f, .16f, 7.5f, 70, 0, w0, w1, 1, .5f, 1.5f), ParticleSystemShapeType.Cone, .8f, 26, null, Up);
        Flat(g, "Vong", ring, 1.4f, 5f, w0, w1, .3f, 1f, 0, .04f); Flat(g, "Vong2", ring, 1.4f, 3.6f, w0, w1, .3f, 1f, .25f, .05f); SaveShot(g);

        g = Root("FX_TL_BiteSplash", 1.5f);
        for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; Column(g, 2.5f, .8f, .03f * i, new Vector3(Mathf.Cos(a) * 1.7f, 0, Mathf.Sin(a) * 1.7f)); }
        p = Shape(Ps(g, "Giot", drop, 1f, .17f, 8f, 90, 0, w0, w1, 1, .5f, 1.5f), ParticleSystemShapeType.Circle, 1.4f, 0, null, Up);
        var v = p.velocityOverLifetime; v.enabled = true; v.x = v.z = 0; v.y = 3.5f; v.space = ParticleSystemSimulationSpace.World;
        Flat(g, "Vong", ring, 1.2f, 6f, w0, w1, .35f, 1f, 0, .05f); Chips(g, 14, .2f, 4.5f, 1f, stone);
        Shape(Ps(g, "Bui", dust, 1f, 1.3f, 3f, 14, 0, C("#E8FBFF", .5f), C("#BFE9EF", .25f), .5f, 1.5f), ParticleSystemShapeType.Hemisphere, 1f, 0, null, Up); SaveShot(g);

        g = Root("FX_TL_BedCrash", 1.8f);
        Shape(Ps(g, "BunNuoc", dust, 1.5f, 2f, 3.4f, 34, 0, C("#CFE5E2", .5f), C("#8FB3B0", .28f), .5f, 1.5f), ParticleSystemShapeType.Circle, 1f, 0, null, Up).At(0, .25f, 0);
        Shape(Ps(g, "Giot", drop, 1f, .15f, 6f, 60, 0, w0, w1, 1, .5f, 1.5f), ParticleSystemShapeType.Cone, 1.2f, 44, null, Up); Chips(g, 16, .2f, 4f, 1.4f, stone); SaveShot(g);

        Wave(drop, dust);
    }

    // Con sóng của cú quất đuôi: lưới đỉnh sóng uốn cong, bọt và giọt bắn theo.
    static void Wave(Material drop, Material dust)
    {
        string path = BossFx + "ME_Song.asset"; var old = Load<Mesh>(path);
        Vector2[] prof = { new Vector2(-2.1f, 0), new Vector2(-1.5f, .18f), new Vector2(-.95f, .5f), new Vector2(-.5f, .95f), new Vector2(-.12f, 1.36f), new Vector2(.22f, 1.6f), new Vector2(.52f, 1.6f),
            new Vector2(.74f, 1.42f), new Vector2(.76f, 1.2f), new Vector2(.55f, 1.12f), new Vector2(.34f, .9f), new Vector2(.28f, .5f), new Vector2(.42f, .16f), new Vector2(.6f, 0) };
        const int Cols = 15; var V = new List<Vector3>(); var U = new List<Vector2>(); var T = new List<int>();
        for (int c = 0; c < Cols; c++)
        {
            float k = c / (Cols - 1f) * 2 - 1, h = Mathf.Pow(Mathf.Clamp01(1 - k * k * .86f), .5f) * (1 + .09f * Mathf.Sin(c * 2.3f)), back = -.55f * k * k + .08f * Mathf.Sin(c * 1.7f);
            for (int i = 0; i < prof.Length; i++) { V.Add(new Vector3(k * 1.15f, prof[i].y * h, prof[i].x * (.55f + .45f * h) + back)); U.Add(new Vector2(c / (Cols - 1f), Mathf.Min(i / 7f, 1 - (i - 7) / 12f))); }
        }
        for (int c = 0; c < Cols - 1; c++) for (int i = 0; i < prof.Length - 1; i++) { int a = c * prof.Length + i, b = a + prof.Length; T.AddRange(new[] { a, a + 1, b, b, a + 1, b + 1 }); }
        var m = new Mesh { name = "ME_Song" }; m.SetVertices(V); m.SetUVs(0, U); m.SetTriangles(T, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
        if (old) { EditorUtility.CopySerialized(m, old); EditorUtility.SetDirty(old); m = old; } else AssetDatabase.CreateAsset(m, path);

        string mp = C34BossSetup.MatDir + "M_FX_Song.mat"; var mat = Load<Material>(mp); if (!mat) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, mp); }
        Transparent(mat, false, true); var tex = Load<Texture2D>(BossFx + "T_FX_Song.png"); mat.SetTexture("_BaseMap", tex); mat.SetFloat("_Cull", 0); mat.SetFloat("_Smoothness", .82f);
        mat.EnableKeyword("_EMISSION"); mat.SetTexture("_EmissionMap", tex); mat.SetColor("_EmissionColor", Color.white * .38f); EditorUtility.SetDirty(mat);

        var g = Root("FX_TL_Wave", 1f); var crest = new GameObject("DinhSong"); crest.transform.SetParent(g.transform, false);
        var body = new GameObject("Luoi"); body.transform.SetParent(crest.transform, false); body.AddComponent<MeshFilter>().sharedMesh = m;
        var r = body.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Shape(Ps(crest, "Giot", drop, .9f, .15f, 4.5f, 0, 190, C("#E4FCFF", .95f), C("#6FD6E8", .5f), 1, .5f, 1.5f, .42f), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.9f, .3f, .3f), new Vector3(-60, 0, 0)).At(0, 1.35f, .4f);
        Shape(Ps(crest, "Bot", dust, .9f, 1f, .8f, 0, 60, C("#F2FFFF", .6f), C("#C8F2F8", .3f), .5f, 1.5f, .05f, .45f), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.9f, .1f, .8f)).At(0, .25f, 0);
        var so = new SerializedObject(g.AddComponent<BossWave>()); so.FindProperty("crest").objectReferenceValue = crest.transform; so.ApplyModifiedPropertiesWithoutUndo(); SaveShot(g);
    }

    // ---------------------------------------------------------------- hiệu ứng gắn sẵn trên thân
    static GameObject Held(string name, Transform parent, Vector3 world, Quaternion rotation)
    {
        var g = Root(name, 1f, true); g.transform.SetPositionAndRotation(world, rotation); g.transform.SetParent(parent, true); return g;
    }

    static ParticleSystem Done(GameObject g) { foreach (var p in g.GetComponentsInChildren<ParticleSystem>()) { var m = p.main; m.playOnAwake = false; } return g.GetComponent<ParticleSystem>(); }
    static ParticleSystem Still(ParticleSystem p) { var s = p.shape; s.enabled = false; LocalSpace(p); return p; }

    internal static ParticleSystem HeldFx(string id, Transform parent, Vector3 at, Quaternion face)
    {
        Material dust = Old("M_FX_Bui"), glow = Old("M_FX_Sang"), drop = Old("M_FX_GiotNuoc"), arc = Old("M_FX_VuotNuoc"), stone = Old("M_DaVun"); chip = Load<Mesh>(Fx + "ME_DaVun.asset");
        Color o0 = C("#FFC46A", 1), o1 = C("#F5780B", .6f), w0 = C("#E4FCFF", .9f), w1 = C("#6FD6E8", .5f); ParticleSystem p; var g = Held("FX_" + id, parent, at, face);
        switch (id)
        {
            case "MouthGlow":
                Shape(Ps(g, "Than", glow, .5f, .16f, .5f, 0, 34, o0, o1, 1, .2f, -.15f, 1, true), ParticleSystemShapeType.Sphere, .28f);
                Still(Ps(g, "Quang", glow, .3f, 1.1f, 0, 0, 9, C("#FFA040", .55f), C("#F5780B", .3f), .8f, 1.1f, 0, 1, true)); break;
            case "Sparks":
                Stretch(Shape(Ps(g, "Tia", glow, .45f, .08f, 4.5f, 0, 60, o0, o1, 1, .2f, 1.2f, 1, true), ParticleSystemShapeType.Cone, .25f, 50), 2.2f); break;
            case "ChargeDust":
                Shape(Ps(g, "Bui", dust, 1.1f, 1.5f, 1.4f, 0, 42, C("#FFFFFF", .5f), C("#D8CFBE", .26f), .5f, 1.5f, 0, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.6f, .8f, .1f), Up);
                p = Chips(g, 0, .2f, 4f, .7f, stone); var e = p.emission; e.rateOverTime = 26; var m = p.main; m.loop = true; break;
            case "Stars":       // sao choáng quay quanh trán
                p = Ps(g, "Sao", BossMat("Sao", "Sao", true, Color.white * 1.7f), 1.6f, .42f, 0, 0, 4.5f, C("#FFE9A0", 1), C("#FFD060", .9f), .7f, 1f, 0, 1, true); Shape(p, ParticleSystemShapeType.Circle, .95f, 0, null, Up); LocalSpace(p);
                var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.Local; v.x = v.y = v.z = 0; v.orbitalX = v.orbitalZ = 0; v.orbitalY = 3.4f;
                var ro = p.rotationOverLifetime; ro.enabled = true; ro.z = 2.4f; break;
            case "Vortex":      // nước cuộn về miệng
                p = Shape(Ps(g, "Hut", drop, .5f, .13f, -3.2f, 0, 80, w0, w1, 1, .3f, 0, 1, true), ParticleSystemShapeType.Sphere, 1.35f); LocalSpace(p);
                var q = p.velocityOverLifetime; q.enabled = true; q.space = ParticleSystemSimulationSpace.Local; q.x = q.y = q.z = 0; q.orbitalX = q.orbitalY = 0; q.orbitalZ = 7f;
                for (int i = 0; i < 2; i++)
                {
                    p = Still(Ps(g, "Xoay" + i, arc, .55f, 1.9f - .6f * i, 0, 0, 4, C("#BFF6FF", .85f), C("#59CFE8", .4f), 1.1f, .35f, 0, 1, true)); var o = p.rotationOverLifetime; o.enabled = true; o.z = i == 0 ? -11 : -15;
                    var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx"); r.alignment = ParticleSystemRenderSpace.Local;
                }
                Still(Ps(g, "Loi", glow, .3f, .9f, 0, 0, 10, C("#7FF3FF", .7f), w1, .6f, 1.2f, 0, 1, true)); break;
            case "Drip": Shape(Ps(g, "Giot", drop, .8f, .09f, .3f, 0, 26, w0, w1, 1, .7f, 1f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(.7f, .1f, .9f)); break;
            case "Steam": Shape(Ps(g, "Hoi", dust, 1.2f, .8f, 1f, 0, 14, C("#F0FFFF", .35f), C("#D0F2F6", .15f), .5f, 1.7f, -.06f, 1, true), ParticleSystemShapeType.Cone, .2f, 22); break;
            case "Gills": Shape(Ps(g, "Mang", glow, .9f, .2f, .25f, 0, 14, C("#D58CFF", .9f), C("#7FE3F5", .5f), .6f, 1.1f, -.04f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.1f, .5f, .5f)); break;
        }
        return Done(g);
    }

    static LineRenderer Line(Transform parent, string n, Material m, float a, float b, float tile)
    {
        var o = new GameObject(n); o.transform.SetParent(parent, false); var l = o.AddComponent<LineRenderer>(); l.sharedMaterial = m; l.useWorldSpace = true; l.widthCurve = new AnimationCurve(new Keyframe(0, a), new Keyframe(1, b));
        l.textureMode = LineTextureMode.Tile; l.textureScale = new Vector2(tile, 1); l.numCapVertices = 4; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.enabled = false; return l;
    }

    internal static BossBeam Beam(Transform parent)
    {
        var g = new GameObject("ThuyPhao"); g.transform.SetParent(parent, false); Transform t = g.transform;
        Material jet = BossMat("Tia", "Tia", false, Color.white), core = BossMat("TiaLoi", "Tia", true, new Color(1.2f, 1.6f, 1.7f, 1)), drop = Old("M_FX_GiotNuoc"), dust = Old("M_FX_Bui");
        var cores = new Object[] { Line(t, "Vo", jet, .62f, 1.15f, .22f), Line(t, "Loi", core, .3f, .62f, .35f) }; var swirls = new Object[] { Line(t, "Xoan1", core, .1f, .22f, .5f), Line(t, "Xoan2", core, .1f, .22f, .5f) };
        Color w0 = C("#E4FCFF", .95f), w1 = C("#6FD6E8", .5f);
        var hit = Held("Cham", t, t.position, Quaternion.identity); Shape(Ps(hit, "Giot", drop, .7f, .16f, 6.5f, 0, 130, w0, w1, 1, .5f, 1.4f, 1, true), ParticleSystemShapeType.Cone, .3f, 52, null, Up);
        Shape(Ps(hit, "Bot", dust, .8f, 1.3f, 2f, 0, 34, C("#F2FFFF", .6f), C("#C8F2F8", .3f), .5f, 1.5f, 0, 1, true), ParticleSystemShapeType.Hemisphere, .3f, 0, null, Up);
        var spray = Held("Phun", t, t.position, Quaternion.identity); Shape(Ps(spray, "Giot", drop, .5f, .11f, 14f, 0, 80, w0, w1, 1, .5f, .4f, 1, true), ParticleSystemShapeType.Cone, .18f, 8);
        var lg = new GameObject("SangTia").AddComponent<Light>(); lg.transform.SetParent(t, false); lg.type = LightType.Point; lg.color = Hex("#6FE6FF"); lg.intensity = 9; lg.range = 7; lg.enabled = false;
        var beam = g.AddComponent<BossBeam>(); var so = new SerializedObject(beam); Arr(so, "cores", cores); Arr(so, "swirls", swirls);
        so.FindProperty("impact").objectReferenceValue = Done(hit); so.FindProperty("spray").objectReferenceValue = Done(spray); so.FindProperty("glow").objectReferenceValue = lg; so.ApplyModifiedPropertiesWithoutUndo(); return beam;
    }
}
