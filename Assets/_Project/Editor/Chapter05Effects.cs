using UnityEditor;
using UnityEngine;
using static C34FolkSetup;

// Hiệu ứng chương 5: tà khí tím #8A4FFF, linh quang vàng #F2B84B, sóng địa chấn, vũng ăn mòn, nước thanh tẩy. Dùng chung bộ hàm và texture của C3/C4.
static partial class C34FolkEffects
{
    static Color v0, v1, g0, g1;
    static Material five_dust, five_glow, five_crack, five_drop, five_smoke, five_stone, five_ring, five_claw;

    static void Five()
    {
        chip = Load<Mesh>(Fx + "ME_DaVun.asset");
        v0 = C("#C9A6FF", 1); v1 = C("#8A4FFF", .7f); g0 = C("#FFE7A8", 1); g1 = C("#F2B84B", .7f);
        five_dust = Old("M_FX_Bui"); five_glow = Old("M_FX_Sang"); five_crack = Old("M_FX_VetNut"); five_drop = Old("M_FX_GiotNuoc"); five_stone = Old("M_DaVun"); five_ring = Old("M_FX_VongNuoc"); five_claw = Old("M_FX_VuotDa");
        five_smoke = FxMat("KhoiTrang", "Dust", false, Color.white);
    }

    static void Save5(GameObject g, bool loop = false)
    {
        foreach (var p in g.GetComponentsInChildren<ParticleSystem>()) { var m = p.main; m.stopAction = ParticleSystemStopAction.None; m.playOnAwake = true; if (loop) m.loop = true; }
        PrefabUtility.SaveAsPrefabAsset(g, Chapter05Assets.Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    static void Dim(GameObject q, Material m) { Object.DestroyImmediate(q.GetComponent<Collider>()); var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }

    internal static void BuildC5()
    {
        Five(); ParticleSystem p; Color s0 = C("#6B4AA0", .62f), s1 = C("#1E122A", .4f), d0 = C("#E6DDF0", .5f), d1 = C("#9C8BB0", .25f);

        var g = Root("FX5_Smoke", 1.6f);     // khói tím bung ra khi tách bóng
        Shape(Ps(g, "Khoi", five_smoke, 1.4f, 2.2f, 2.4f, 30, 0, s0, s1, .5f, 1.5f, -.03f), ParticleSystemShapeType.Sphere, 1.1f).At(0, 2f, 0);
        p = Shape(Ps(g, "Tan", five_glow, 1.1f, .12f, 3.4f, 40, 0, v0, v1, 1, .1f, -.1f), ParticleSystemShapeType.Sphere, 1f).At(0, 2.2f, 0); Brake(p, .5f, .08f); Save5(g);

        g = Root("FX5_Quake", 2f);           // sóng địa chấn chạy tới R 14 m trong 12 khung: tường bụi đá, vết nứt sáng
        p = Shape(Ps(g, "TuongBui", five_smoke, .62f, 1.9f, 33f, 90, 0, C("#B59BE0", .6f), C("#4A3366", .3f), .5f, 1.6f), ParticleSystemShapeType.Circle, .9f, 0, null, Up).At(0, .5f, 0); Brake(p, 14f, .05f);
        p = Shape(Ps(g, "TiaVang", five_glow, .5f, .22f, 34f, 70, 0, g0, v1, 1, .4f), ParticleSystemShapeType.Circle, .9f, 0, null, Up).At(0, .3f, 0); Stretch(p, 3.2f);
        Shape(Ps(g, "BuiDung", five_dust, 1.6f, 2.4f, 3f, 20, 0, d0, d1, .5f, 1.6f, -.02f), ParticleSystemShapeType.Hemisphere, 1.2f, 0, null, Up);
        Flat(g, "VetNut", five_crack, 1.7f, 9f, g0, v1, .3f, 1f, 0, .05f); Flat(g, "VetNut2", five_crack, 1.5f, 14f, v0, v1, .3f, 1f, .06f, .06f); Chips(g, 44, .34f, 11f, 1.6f, five_stone); Save5(g);

        g = Root("FX5_Corrode", 1.6f);       // áo choàng hất tà khí
        Shape(Ps(g, "Khoi", five_smoke, 1.2f, 1.6f, 5f, 34, 0, s0, s1, .5f, 1.6f, .05f), ParticleSystemShapeType.Cone, 1f, 46, null, new Vector3(-20, 0, 0)).At(0, 1.8f, .6f);
        Shape(Ps(g, "Giot", five_glow, .9f, .16f, 7f, 40, 0, v0, v1, 1, .4f, 1.4f), ParticleSystemShapeType.Cone, .8f, 40, null, new Vector3(-25, 0, 0)).At(0, 1.9f, .7f); Save5(g);

        g = Root("FX5_GoldDust", 4.5f);      // vỡ tan thành bụi vàng
        p = Shape(Ps(g, "BuiVang", five_glow, 4.2f, .11f, 2.6f, 100, 14, g0, g1, 1, .2f, -.04f, 1.4f), ParticleSystemShapeType.Sphere, 1.1f); Brake(p, .5f, .05f); var n = p.noise; n.enabled = true; n.strength = .5f; n.frequency = .4f;
        p = Ps(g, "Loe", five_glow, .5f, 7f, 0, 1, 0, C("#FFE9B0", .9f), g1, .4f, 1.1f); Single(p, .5f, 7f);
        Shape(Ps(g, "KhoiTan", five_smoke, 2.4f, 2f, 1.2f, 22, 0, s0, s1, .6f, 1.7f, -.06f), ParticleSystemShapeType.Sphere, 1.2f); Save5(g);

        g = Root("FX5_Vanish", 2f);          // quái tan
        Shape(Ps(g, "Khoi", five_smoke, 1.2f, 1.1f, 1.4f, 14, 0, s0, s1, .5f, 1.5f, -.05f), ParticleSystemShapeType.Sphere, .45f);
        Shape(Ps(g, "Tan", five_glow, 1.4f, .09f, 1.8f, 26, 0, g0, v1, 1, .1f, -.12f), ParticleSystemShapeType.Sphere, .4f); Save5(g);

        g = Root("FX5_HoTruc_Slash", .9f);
        Sweep(g, "Cung", five_claw, .30f, 4.6f, new Vector3(70, 0, 24), 80, -150, C("#E6D2FF", 1), C("#8A4FFF", .7f), new Vector3(0, 1.15f, .35f));
        p = Shape(Ps(g, "Tia", five_glow, .4f, .08f, 5f, 14, 0, v0, v1, 1, .2f, 1f), ParticleSystemShapeType.Cone, .3f, 40).At(0, 1.1f, 1.4f); Stretch(p, 2.2f); Save5(g);

        g = Root("FX5_HoTruc_Chop", 1.5f);   // bổ dọc phá đất
        Flat(g, "VetNut", five_crack, 1.2f, 3.4f, g0, v1, .4f, 1f); g.transform.GetChild(0).localPosition = new Vector3(0, .05f, 1.7f); Chips(g, 20, .22f, 6f, .5f, five_stone).At(0, .05f, 1.7f);
        Shape(Ps(g, "Bui", five_dust, 1f, 1.2f, 2.6f, 18, 0, d0, d1, .5f, 1.5f), ParticleSystemShapeType.Hemisphere, .5f, 0, null, Up).At(0, .15f, 1.7f); Save5(g);

        g = Root("FX5_Block", .7f);          // chạm giáp tay đồng
        p = Ps(g, "Loe", five_glow, .16f, 1.5f, 0, 1, 0, C("#FFF2CC", 1), g1, .5f, 1.1f); Single(p, .16f, 1.5f);
        p = Shape(Ps(g, "Tia", five_glow, .4f, .07f, 7f, 24, 0, g0, g1, 1, .2f, 1.2f), ParticleSystemShapeType.Cone, .1f, 50); Stretch(p, 2.8f); Save5(g);

        g = Root("FX5_TanAnh_Slash", .7f);
        Sweep(g, "Cung", five_claw, .28f, 3.4f, new Vector3(82, 0, 0), 110, -220, C("#E6D2FF", .95f), C("#8A4FFF", .6f), new Vector3(0, .95f, .1f)); Save5(g);

        Pool(); Bolt(); Wash(); Mist();
        AssetDatabase.SaveAssets();
    }

    // Vũng tà khí: hình tròn bán kính 1, phủ bọt tím và khói bốc; CorrosivePool phóng theo bán kính thật.
    static void Pool()
    {
        var g = new GameObject("PF_VungTaKhi"); var vis = new GameObject("Hinh").transform; vis.SetParent(g.transform, false);
        var disc = GameObject.CreatePrimitive(PrimitiveType.Quad); Dim(disc, FxMat("VungTaKhi", "Dust", false, C("#5A2E96", .95f)));
        disc.name = "MatVung"; disc.transform.SetParent(vis, false); disc.transform.localRotation = Quaternion.Euler(90, 0, 0); disc.transform.localScale = Vector3.one * 2.5f; disc.transform.localPosition = Vector3.up * .02f;
        var fx = Root("Boc", 1f, true); fx.transform.SetParent(vis, false);
        var p = Shape(Ps(fx, "Khoi", five_smoke, 1.6f, .9f, .5f, 0, 16, C("#7A4FC4", .42f), C("#1E122A", .25f), .5f, 1.5f, -.06f, 1, true), ParticleSystemShapeType.Circle, .8f, 0, null, Up); var mm = p.main; mm.scalingMode = ParticleSystemScalingMode.Shape;
        p = Shape(Ps(fx, "Bot", five_glow, 1f, .17f, .35f, 0, 26, v0, v1, .4f, 1.2f, -.05f, 1, true), ParticleSystemShapeType.Circle, .85f, 0, null, Up); mm = p.main; mm.scalingMode = ParticleSystemScalingMode.Shape;
        var lg = new GameObject("Den").AddComponent<Light>(); lg.transform.SetParent(g.transform, false); lg.transform.localPosition = Vector3.up * .8f; lg.type = LightType.Point; lg.color = Hex("#8A4FFF"); lg.intensity = 3; lg.range = 4.5f;
        var so = new SerializedObject(g.AddComponent<CorrosivePool>()); so.FindProperty("visual").objectReferenceValue = vis; so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(g, Chapter05Assets.Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    // Tia linh lực của Tàn Ảnh.
    static void Bolt()
    {
        var g = new GameObject("PF_TiaLinhLuc") { layer = 2 }; var core = Root("Loi", 1f, true); core.transform.SetParent(g.transform, false);
        Still(Ps(core, "Sang", five_glow, .25f, .75f, 0, 0, 14, v0, v1, .8f, 1.1f, 0, 1, true)); Still(Ps(core, "Nhan", five_glow, .2f, .3f, 0, 0, 16, Color.white, g0, .8f, 1f, 0, 1, true));
        Shape(Ps(core, "Duoi", five_glow, .5f, .22f, .3f, 0, 60, v0, v1, 1, .1f, 0, 1, true), ParticleSystemShapeType.Sphere, .08f);
        var t = g.AddComponent<TrailRenderer>(); t.time = .28f; t.sharedMaterial = five_glow; t.widthCurve = new AnimationCurve(new Keyframe(0, .34f), new Keyframe(1, 0)); t.startColor = v0; t.endColor = C("#8A4FFF", 0); t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var lg = new GameObject("Den").AddComponent<Light>(); lg.transform.SetParent(g.transform, false); lg.type = LightType.Point; lg.color = Hex("#8A4FFF"); lg.intensity = 4; lg.range = 4;
        g.AddComponent<EnemyProjectile>(); PrefabUtility.SaveAsPrefabAsset(g, Chapter05Assets.Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    // Vòng nước lan 1 m (CleansingShrine phóng theo bán kính) và làn nước trào của bệ.
    static void Wash()
    {
        var g = new GameObject("FX5_WashWave"); Color w0 = C("#E4FCFF", .9f), w1 = C("#6FD6E8", .5f);
        for (int i = 0; i < 2; i++)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Dim(q, five_ring); q.name = "Vong" + i;
            q.transform.SetParent(g.transform, false); q.transform.localRotation = Quaternion.Euler(90, 0, 40 * i); q.transform.localScale = Vector3.one * (2.05f - .35f * i); q.transform.localPosition = Vector3.up * (.04f + .03f * i);
        }
        PrefabUtility.SaveAsPrefabAsset(g, Chapter05Assets.Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
        g = Root("FX5_ShrineFlow", 1.6f); Shape(Ps(g, "Trao", five_drop, 1f, .16f, 4.6f, 40, 60, w0, w1, 1, .6f, 1.3f, .9f), ParticleSystemShapeType.Cone, .35f, 24, null, Up);
        Shape(Ps(g, "Suong", five_dust, 1.2f, 1.1f, 1.6f, 12, 12, C("#F0FFFF", .4f), C("#C8F2F8", .2f), .5f, 1.5f, 0, .9f), ParticleSystemShapeType.Hemisphere, .5f, 0, null, Up); Flat(g, "Vong", five_ring, 1.2f, 4.5f, w0, w1, .2f, 1f);
        foreach (var p in g.GetComponentsInChildren<ParticleSystem>()) { var m = p.main; m.playOnAwake = false; m.loop = false; }
        PrefabUtility.SaveAsPrefabAsset(g, Chapter05Assets.Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    // Màn sương tím đặc chắn lối ở Khu 2 cho tới khi dòng Thủy Tinh rửa trôi (5 m × 4 m).
    static void Mist()
    {
        var g = Root("FX5_SuongChanLoi", 1f, true);
        Shape(Ps(g, "Day", five_smoke, 4.5f, 2.6f, .18f, 0, 13, C("#6B3FB0", .6f), C("#2A1740", .5f), .7f, 1.3f, 0, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(5.6f, 3.6f, .8f), Vector3.zero).At(0, 1.8f, 0);
        Shape(Ps(g, "Dom", five_glow, 2.4f, .1f, .25f, 0, 14, v0, v1, .4f, 1f, -.02f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(5f, 3.4f, 1f), Vector3.zero).At(0, 1.7f, 0);
        foreach (var p in g.GetComponentsInChildren<ParticleSystem>()) { var m = p.main; if (p.gameObject != g) m.prewarm = true; }
        Save5(g, true);
    }

    // Hiệu ứng gắn sẵn trên thân trùm và quái.
    internal static ParticleSystem Held5(string id, Transform parent, Vector3 at)
    {
        Five(); ParticleSystem p; var g = Held("FX_" + id, parent, at, Quaternion.identity);
        switch (id)
        {
            case "Gather":   // tà khí hút về ngực
                p = Shape(Ps(g, "Hut", five_glow, .6f, .13f, -4f, 0, 80, v0, v1, .3f, 1f, 0, 1, true), ParticleSystemShapeType.Sphere, 2.4f); LocalSpace(p);
                Still(Ps(g, "Loi", five_glow, .25f, 1.5f, 0, 0, 10, C("#C9A6FF", .8f), v1, .6f, 1.2f, 0, 1, true)); break;
            case "Core":     // lõi Trống Đồng hở khi choáng
                Still(Ps(g, "Loi", five_glow, .4f, 1.7f, 0, 0, 7, C("#FFE7A8", .8f), g1, .55f, 1.15f, 0, 1, true));
                p = Shape(Ps(g, "Tia", five_glow, .55f, .07f, 2.4f, 0, 36, g0, g1, 1, .1f, .3f, 1, true), ParticleSystemShapeType.Sphere, .25f); Stretch(p, 2.4f); break;
            case "Shield":   // 3 giây miễn nhiễm choáng
                p = Shape(Ps(g, "Vo", five_glow, .8f, .2f, 0, 0, 70, v0, v1, .3f, 1f, 0, 1, true), ParticleSystemShapeType.Sphere, 1.7f); var s = p.shape; s.radiusThickness = 0; LocalSpace(p);
                var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.Local; v.x = v.y = v.z = 0; v.orbitalX = v.orbitalZ = 0; v.orbitalY = 2.2f; break;
            case "Trail":    // sương đen quấn chân, chạy suốt
                Shape(Ps(g, "Suong", five_smoke, 1.7f, 1.1f, .35f, 0, 9, C("#4A3366", .5f), C("#1E122A", .3f), .5f, 1.5f, -.03f, 1, true), ParticleSystemShapeType.Sphere, .45f);
                foreach (var q in g.GetComponentsInChildren<ParticleSystem>()) { var m = q.main; m.playOnAwake = true; m.loop = true; }
                return g.GetComponent<ParticleSystem>();
        }
        return Done(g);
    }

    internal static BossBeam Beam5(Transform parent)
    {
        Five(); var beam = Beam(parent); beam.name = "TiaHuyDiet"; var so = new SerializedObject(beam);
        Material core = BossMat("TiaLoiVang", "Tia", true, new Color(2.4f, 1.7f, .9f, 1)), jet = BossMat("TiaVoTim", "Tia", true, new Color(1.1f, .5f, 2.2f, 1));
        foreach (var l in beam.GetComponentsInChildren<LineRenderer>(true)) l.sharedMaterial = l.name == "Loi" ? core : jet;
        foreach (string n in new[] { "impact", "spray" })
            foreach (var p in ((ParticleSystem)so.FindProperty(n).objectReferenceValue).GetComponentsInChildren<ParticleSystem>(true))
            {
                var r = p.GetComponent<ParticleSystemRenderer>(); if (!r.enabled) continue;
                bool foam = p.name == "Bot"; r.sharedMaterial = foam ? five_smoke : five_glow; var c = p.colorOverLifetime; c.color = foam ? Grad(C("#8A5FD0", .6f), C("#2A1740", .3f)) : Grad(v0, g1);
            }
        var lg = (Light)so.FindProperty("glow").objectReferenceValue; lg.color = Hex("#A06BFF"); return beam;
    }
}
