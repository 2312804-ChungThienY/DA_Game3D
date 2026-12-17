using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static C34FolkSetup;

// Prefab hiệu ứng của Khối Đá Nâng, Nghê, Hổ, Ma Trảo. Texture tự vẽ ở SourceAssets/C3C4/Folk/fx_tex.py.
static partial class C34FolkEffects
{
    static Mesh chip;

    static Material FxMat(string name, string tex, bool additive, Color tint)
    {
        var m = Mat("M_FX_" + name, "Universal Render Pipeline/Particles/Unlit"); Transparent(m, additive, false);
        m.SetTexture("_BaseMap", Load<Texture2D>(Fx + "T_FX_" + tex + ".png")); m.SetColor("_BaseColor", tint); m.SetFloat("_Cull", 0); EditorUtility.SetDirty(m); return m;
    }

    static Mesh Chip()      // viên đá vụn 20 mặt
    {
        string p = Fx + "ME_DaVun.asset"; var old = Load<Mesh>(p);
        float t = 1.618f;
        var v = new[] { new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0), new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t), new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1) };
        int[] f = { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
        var rnd = new System.Random(5); for (int i = 0; i < 12; i++) v[i] = Vector3.Scale(v[i] * (.13f + .26f * (float)rnd.NextDouble()), new Vector3(1.3f, .62f, .95f));
        var V = f.Select(i => v[i]).ToArray();
        var m = new Mesh { name = "ME_DaVun", vertices = V, triangles = Enumerable.Range(0, 60).ToArray(), uv = V.Select(q => new Vector2(q.x + .5f, q.z + .5f)).ToArray() };
        m.RecalculateNormals(); m.RecalculateBounds(); if (old) { EditorUtility.CopySerialized(m, old); EditorUtility.SetDirty(old); return old; } AssetDatabase.CreateAsset(m, p); return m;
    }

    static Color C(string h, float a) { var c = Hex(h); c.a = a; return c; }

    static Gradient Grad(Color a, Color b, float peak = .12f)
    {
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(a, 0), new GradientColorKey(b, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(a.a, peak), new GradientAlphaKey(b.a, .55f), new GradientAlphaKey(0, 1) });
        return g;
    }

    static ParticleSystem Ps(GameObject root, string name, Material mat, float life, float size, float speed, float burst, float rate, Color c0, Color c1, float grow0, float grow1, float gravity = 0, float duration = 1f, bool loop = false)
    {
        var go = name == null ? root : new GameObject(name); if (name != null) go.transform.SetParent(root.transform, false);
        var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main; m.duration = duration; m.loop = loop; m.startLifetime = new ParticleSystem.MinMaxCurve(life * .7f, life); m.startSize = new ParticleSystem.MinMaxCurve(size * .7f, size); m.startSpeed = new ParticleSystem.MinMaxCurve(speed * .5f, speed);
        m.gravityModifier = gravity; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 120; m.startColor = Color.white; m.playOnAwake = true;
        var e = ps.emission; e.rateOverTime = rate; if (burst > 0) e.SetBursts(new[] { new ParticleSystem.Burst(0, (short)burst) });
        var col = ps.colorOverLifetime; col.enabled = true; col.color = Grad(c0, c1);
        var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, grow0, 1, grow1));
        var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
        return ps;
    }

    static ParticleSystem Shape(ParticleSystem p, ParticleSystemShapeType t, float radius, float angle = 0, Vector3? scale = null, Vector3? rot = null)
    { var s = p.shape; s.enabled = true; s.shapeType = t; s.radius = radius; s.angle = angle; s.scale = scale ?? Vector3.one; s.rotation = rot ?? Vector3.zero; return p; }

    static readonly Vector3 Up = new Vector3(-90, 0, 0);

    static void Single(ParticleSystem p, float life, float size) { var m = p.main; m.startLifetime = life; m.startSize = size; m.startSpeed = 0; var s = p.shape; s.enabled = false; }

    static void Flat(GameObject root, string name, Material mat, float life, float size, Color c0, Color c1, float g0, float g1, float delay = 0, float y = .03f)      // một tấm nằm ngang
    {
        var p = Ps(root, name, mat, life, size, 0, 1, 0, c0, c1, g0, g1); Single(p, life, size);
        var m = p.main; m.startDelay = delay; m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f); p.transform.localPosition = Vector3.up * y;
        p.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.HorizontalBillboard;
    }

    static ParticleSystem Chips(GameObject root, int n, float size, float speed, float spread, Material stone)
    {
        var p = Ps(root, "DaVun", stone, .85f, size, speed, n, 0, Color.white, Color.white, 1, .55f, 1.5f); var c = p.colorOverLifetime; c.enabled = false; Shape(p, ParticleSystemShapeType.Cone, spread, 34, null, Up);
        var m = p.main; m.startRotation3D = true; m.startRotationX = m.startRotationY = m.startRotationZ = new ParticleSystem.MinMaxCurve(0, 6.28f);
        var o = p.rotationOverLifetime; o.enabled = true; o.z = new ParticleSystem.MinMaxCurve(-5, 5);
        var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = chip; return p;
    }

    // Cung vuốt: một quad đứng yên theo hướng địch, quét bằng xoay quanh trục của nó.
    static void Sweep(GameObject root, string name, Material mat, float life, float size, Vector3 euler, float from, float turn, Color a, Color b, Vector3 at)
    {
        var p = Ps(root, name, mat, life, size, 0, 1, 0, a, b, .88f, 1.06f); Single(p, life, size); p.transform.localPosition = at; p.transform.localRotation = Quaternion.Euler(euler);
        var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.Local; m.startRotation = from * Mathf.Deg2Rad; var o = p.rotationOverLifetime; o.enabled = true; o.z = turn * Mathf.Deg2Rad / life;
        var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx"); r.alignment = ParticleSystemRenderSpace.Local;
    }

    // Hệ gốc rỗng điều khiển vòng đời cả nhóm.
    static GameObject Root(string n, float duration, bool loop = false) { var g = new GameObject(n); Ps(g, null, null, .1f, .01f, 0, 0, 0, Color.clear, Color.clear, 1, 1, 0, duration, loop); g.GetComponent<ParticleSystemRenderer>().enabled = false; return g; }

    // destroy: sinh ra rồi tự hủy. Ngược lại: gắn sẵn vào vật, chờ gọi Play.
    static void Save(GameObject g, bool destroy = true, bool auto = false)
    {
        foreach (var p in g.GetComponentsInChildren<ParticleSystem>()) { var m = p.main; m.stopAction = destroy && p.gameObject == g ? ParticleSystemStopAction.Destroy : ParticleSystemStopAction.None; m.playOnAwake = destroy || auto; }
        PrefabUtility.SaveAsPrefabAsset(g, Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    internal static void Build()
    {
        chip = Chip();
        Material dust = FxMat("Bui", "Dust", false, Hex("#B9AB92")), glow = FxMat("Sang", "Glow", true, Color.white * 1.6f), crack = FxMat("VetNut", "Crack", true, Color.white * 1.8f), ring = FxMat("VongNuoc", "Ring", false, Hex("#CFF6FF")),
            claw = FxMat("VuotDa", "Claw", true, Color.white * 2f), arc = FxMat("VuotNuoc", "WaterArc", true, Color.white * 1.35f), drop = FxMat("GiotNuoc", "Drop", false, Color.white), splash = FxMat("CotNuoc", "Splash", false, Color.white), wave = FxMat("VongSong", "Ring", true, Hex("#D8FBFF") * 1.5f), strand = FxMat("SoiSang", "Glow", true, Hex("#FFB040") * 2.2f);
        var stone = Mat("M_DaVun", "Universal Render Pipeline/Lit"); stone.SetColor("_BaseColor", Hex("#B9BDB2")); stone.SetTexture("_BaseMap", Load<Texture2D>(Tex + "T_DaTrong_D.png")); stone.SetFloat("_Smoothness", .15f); EditorUtility.SetDirty(stone);
        Color d0 = C("#FFFFFF", .42f), d1 = C("#DDD6C8", .22f), o0 = C("#FFC46A", 1), o1 = C("#F5780B", .6f), w0 = C("#E4FCFF", .9f), w1 = C("#6FD6E8", .5f);
        ParticleSystem p; ParticleSystemRenderer pr;

        // Nghê nện đất: vòng bụi + vết nứt cam + đá văng
        var g = Root("FX_Nghe_Impact", 1.2f);
        p = Shape(Ps(g, "VongBui", dust, .95f, .75f, 3.4f, 26, 0, d0, d1, .5f, 1.35f), ParticleSystemShapeType.Circle, .45f, 0, null, Up); p.transform.localPosition = Vector3.up * .18f;
        var lim = p.limitVelocityOverLifetime; lim.enabled = true; lim.limit = .5f; lim.dampen = .16f;
        Flat(g, "VetNut", crack, 1.05f, 2.9f, o0, o1, .45f, 1f); Flat(g, "Loe", glow, .28f, 2.2f, C("#FFB35A", .85f), C("#F5780B", .2f), .5f, 1.1f, 0, .06f); Chips(g, 12, .16f, 4.2f, .35f, stone); Save(g);

        g = Root("FX_Nghe_Step", .8f); p = Shape(Ps(g, "Bui", dust, .6f, .38f, .7f, 7, 0, C("#FFFFFF", .26f), C("#DDD6C8", .12f), .6f, 1.3f), ParticleSystemShapeType.Circle, .22f, 0, null, Up); p.transform.localPosition = Vector3.up * .08f; Save(g);

        // Hổ cào: ba vệt vuốt cam + tia đá
        g = Root("FX_Ho_Slash", .9f); Sweep(g, "BaVuot", claw, .30f, 2.3f, new Vector3(62, 0, 28), 40, -95, C("#FFFFFF", 1), C("#FFB45A", .8f), new Vector3(0, .70f, .55f));
        p = Shape(Ps(g, "TiaDa", glow, .42f, .075f, 5.5f, 16, 0, o0, o1, 1, .2f, 1.2f), ParticleSystemShapeType.Cone, .18f, 38, null, new Vector3(-38, 0, 0)); p.transform.localPosition = new Vector3(0, .25f, 1.25f);
        pr = p.GetComponent<ParticleSystemRenderer>(); pr.renderMode = ParticleSystemRenderMode.Stretch; pr.lengthScale = 2.2f; pr.velocityScale = .05f;
        Chips(g, 6, .11f, 3f, .2f, stone).transform.localPosition = new Vector3(0, .05f, 1.3f);
        Shape(Ps(g, "Bui", dust, .6f, .5f, 1f, 7, 0, d0, d1, .5f, 1.2f), ParticleSystemShapeType.Hemisphere, .25f).transform.localPosition = new Vector3(0, .1f, 1.3f); Save(g);

        g = Root("FX_Ho_Crumble", 1f, true);
        p = Shape(Ps(g, "DaRoi", stone, .8f, .06f, .25f, 0, 7, Color.white, Color.white, 1, .8f, 1.1f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(.55f, .1f, .35f)); var cc = p.colorOverLifetime; cc.enabled = false;
        pr = p.GetComponent<ParticleSystemRenderer>(); pr.renderMode = ParticleSystemRenderMode.Mesh; pr.mesh = chip;
        Shape(Ps(g, "BuiRoi", dust, .8f, .22f, .1f, 0, 5, C("#FFFFFF", .25f), C("#DDD6C8", .1f), .6f, 1.2f, .12f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(.5f, .1f, .35f)); Save(g, false);

        g = Root("FX_Da_Vo", 1.4f); Shape(Ps(g, "Bui", dust, 1.1f, .85f, 1.5f, 18, 0, d0, d1, .5f, 1.4f), ParticleSystemShapeType.Sphere, .4f).transform.localPosition = Vector3.up * .4f;
        Chips(g, 14, .12f, 3.4f, .4f, stone).transform.localPosition = Vector3.up * .4f; Shape(Ps(g, "Tan", glow, .7f, .07f, 1.6f, 12, 0, o0, o1, 1, 0, -.1f), ParticleSystemShapeType.Sphere, .4f).transform.localPosition = Vector3.up * .5f; Save(g);

        // Nước
        g = Root("FX_MaTrao_Swipe", .9f); Sweep(g, "CungNuoc", arc, .36f, 4.1f, new Vector3(78, 0, 10), 55, -105, C("#FFFFFF", .95f), C("#7FE3F5", .7f), new Vector3(0, .95f, .35f)); Sweep(g, "CungNuoc2", arc, .42f, 3.3f, new Vector3(84, 0, 6), 62, -100, C("#BFF6FF", .6f), C("#59CFE8", .4f), new Vector3(0, .8f, .35f));
        p = Shape(Ps(g, "Giot", drop, .55f, .10f, 2.2f, 22, 0, w0, w1, 1, .4f, 1.1f), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.8f, .3f, .6f)); p.transform.localPosition = new Vector3(0, .95f, 1.5f); Save(g);

        g = Root("FX_MaTrao_Death", 1.4f); p = Ps(g, "CotNuoc", splash, .85f, 2.1f, 0, 1, 0, C("#FFFFFF", 1), C("#CFF6FF", .85f), .35f, 1.08f); Single(p, .85f, 2.1f); var column = p.GetComponent<ParticleSystemRenderer>(); column.renderMode = ParticleSystemRenderMode.VerticalBillboard; column.pivot = new Vector3(0, .5f, 0);   // chân cột dính mặt sàn
       
        Shape(Ps(g, "Giot", drop, 1f, .10f, 5.2f, 46, 0, w0, w1, 1, .5f, 1.5f), ParticleSystemShapeType.Cone, .3f, 24, null, Up); Flat(g, "Vong", ring, 1.1f, 2.6f, w0, w1, .3f, 1f); Flat(g, "Vong2", ring, 1.1f, 1.9f, w0, w1, .3f, 1f, .2f, .035f); Save(g);

        wave.SetFloat("_QueueOffset", 40); wave.renderQueue = 3040; EditorUtility.SetDirty(wave);   // vẽ sau mặt nước kênh
        Color wr = C("#BFFBFF", 1);
        g = Root("FX_MaTrao_WaterRing", 1.2f); Flat(g, "Vong1", wave, .9f, 2.0f, wr, w1, .25f, 1f, 0, .06f); Flat(g, "Vong2", wave, .9f, 2.4f, wr, w1, .25f, 1f, .22f, .07f); Flat(g, "Vong3", wave, .9f, 2.8f, wr, w1, .25f, 1f, .44f, .08f); Flat(g, "SangNuoc", glow, 1f, 2.4f, C("#4FE3F2", .55f), C("#2AA9C4", .3f), .4f, 1f, 0, .02f); Save(g, false);

        g = Root("FX_MaTrao_Drip", 1f, true); Shape(Ps(g, "Giot", drop, .7f, .055f, .1f, 0, 10, w0, w1, 1, .7f, .9f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(.75f, .5f, .3f)); Save(g, false, true);

        g = Root("FX_MaTrao_ArmorBreak", .9f); Chips(g, 12, .10f, 3.6f, .3f, stone); Shape(Ps(g, "Giot", drop, .6f, .09f, 3.2f, 16, 0, w0, w1, 1, .5f, 1.1f), ParticleSystemShapeType.Sphere, .3f); p = Ps(g, "Loe", glow, .25f, 1.5f, 0, 1, 0, C("#9FF3FF", .8f), w1, .5f, 1.1f); Single(p, .25f, 1.5f); Save(g);

        foreach (var (name, w) in new[] { ("FX_KhoiDa_Nang", 2f), ("FX_KhoiDa_Nang_3x2", 3f) }) TileLift(name, w, dust, strand, stone, o0, o1);
    }

    // Khối đá: bụi quanh chân, năm viên đá, sợi sáng cam mảnh uốn quanh viền.
    static void TileLift(string name, float w, Material dust, Material strand, Material stone, Color o0, Color o1)
    {
        var g = Root(name, .65f); float per = 2 * (w + 2); Vector3 Edge(float m) => new Vector3(w + m, .02f, 2 + m);
        Shape(Ps(g, "BuiChan", dust, 1.05f, .62f, .6f, per * 2.6f, per * 3f, C("#FFFFFF", .62f), C("#DDD6C8", .34f), .5f, 1.5f, -.02f, .6f), ParticleSystemShapeType.BoxEdge, 1, 0, Edge(.12f)).transform.localPosition = Vector3.up * .08f;

        var ch = Shape(Chips(g, 6, .20f, .7f, .3f, stone), ParticleSystemShapeType.BoxEdge, 1, 0, Edge(.2f)); var f = ch.velocityOverLifetime; f.enabled = true; f.space = ParticleSystemSimulationSpace.World; f.x = f.z = 0; f.y = 2.6f;

        var p = Shape(Ps(g, "SoiSang", strand, 1.1f, .06f, 0, 10, 12, o0, o1, 1, 1, 0, .6f), ParticleSystemShapeType.BoxEdge, 1, 0, Edge(.16f)); var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.Local; m.startSpeed = 0;
        var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.Local; v.x = v.z = 0; v.y = 1.4f; v.orbitalX = v.orbitalZ = 0; v.orbitalY = .8f;
        var n = p.noise; n.enabled = true; n.strength = .35f; n.frequency = .9f; n.scrollSpeed = .4f;
        var t = p.trails; t.enabled = true; t.lifetime = .6f; t.minVertexDistance = .04f; t.widthOverTrail = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1.2f, 1, 0)); t.colorOverLifetime = Grad(C("#FFFFFF", 1), C("#F59E0B", .8f), .1f); t.inheritParticleColor = true; t.dieWithParticles = true;
        p.GetComponent<ParticleSystemRenderer>().trailMaterial = strand; Save(g, false);
    }
}
