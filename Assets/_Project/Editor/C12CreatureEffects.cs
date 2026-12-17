using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static C34FolkSetup;

// Hiệu ứng riêng của bốn sinh vật C1–C2; dùng chung bộ dựng hạt và texture tự vẽ của C34FolkEffects.
static partial class C34FolkEffects
{
    const string Art12 = "Assets/_Project/Art/Chapter01_02/Creatures/";

    static Material Fx12(string name, string tex, bool additive, Color tint)
    {
        string p = Art12 + "Materials/M_FX_" + name + ".mat"; var m = Load<Material>(p);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, p); }
        Transparent(m, additive, false); m.SetTexture("_BaseMap", Load<Texture2D>(Fx + "T_FX_" + tex + ".png")); m.SetColor("_BaseColor", tint); m.SetFloat("_Cull", 0); EditorUtility.SetDirty(m); return m;
    }

    static void Save12(GameObject g, bool destroy = true, bool auto = false)
    {
        foreach (var p in g.GetComponentsInChildren<ParticleSystem>()) { var m = p.main; m.stopAction = destroy && p.gameObject == g ? ParticleSystemStopAction.Destroy : ParticleSystemStopAction.None; m.playOnAwake = destroy || auto; }
        PrefabUtility.SaveAsPrefabAsset(g, C12CreatureSetup.Pf + g.name + ".prefab"); Object.DestroyImmediate(g);
    }

    static ParticleSystem At(ParticleSystem p, Vector3 at) { p.transform.localPosition = at; return p; }

    static void Streak(ParticleSystem p, float len = 2.4f) { var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = len; r.velocityScale = .05f; }

    internal static void Build12()
    {
        chip = Chip();
        Material dust = Fx12("BuiVang", "Dust", false, Hex("#C9AE7C")), smoke = Fx12("HacSuong", "Dust", false, Hex("#3A2952")), smokeT = Fx12("HacSuongXanh", "Dust", false, Hex("#173A40")), glow = Fx12("Sang", "Glow", true, Color.white * 1.8f),
            crack = Fx12("NutVang", "Crack", true, new Color(2.8f, 1.5f, .35f)), teal = Fx12("VuotXanh", "Claw", true, new Color(.5f, 2.1f, 2.2f)), tealArc = Fx12("CungXanh", "WaterArc", true, new Color(.5f, 1.8f, 1.9f)),
            orange = Fx12("CungCam", "WaterArc", true, new Color(2.5f, 1.45f, .42f)), gold = Fx12("VuotVang", "Claw", true, new Color(2.2f, 1.5f, .9f)), jade = Fx12("GioNgoc", "WaterArc", true, new Color(.8f, 2f, 1.5f));
        var stone = Load<Material>("Assets/_Project/Art/Chapter03_04/Folk/Materials/M_DaVun.mat");
        Color d0 = C("#FFFFFF", .5f), d1 = C("#E6D6B4", .24f), o0 = C("#FFD98A", 1), o1 = C("#F59A1E", .65f), c0 = C("#E0FFFF", 1), c1 = C("#33C9CE", .7f), s0 = C("#FFFFFF", .62f), s1 = C("#8E7BB5", .3f), g0 = C("#FFE9B0", 1), g1 = C("#FFC24A", .6f);
        ParticleSystem p; GameObject g;

        // --- Hắc Ảnh: cung vuốt xanh lam ngọc đúng H14
        g = Root("FX_HacAnh_Vuot", .9f);
        Sweep(g, "CungLon", tealArc, .30f, 3.3f, new Vector3(74, 0, 12), 60, -120, c0, c1, new Vector3(0, 1.25f, .35f)); Sweep(g, "BaVuot", teal, .26f, 2.2f, new Vector3(66, 0, 24), 45, -100, c0, c1, new Vector3(0, 1.2f, .65f));
        p = At(Shape(Ps(g, "TiaSang", glow, .38f, .06f, 4.5f, 18, 0, c0, c1, 1, .2f, .4f), ParticleSystemShapeType.Cone, .35f, 40), new Vector3(0, 1.2f, .9f)); Streak(p);
        At(Shape(Ps(g, "Khoi", smokeT, .6f, .5f, .9f, 8, 0, s0, s1, .5f, 1.3f), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.6f, .3f, .4f)), new Vector3(0, 1.15f, 1.1f)); Save12(g);

        g = Root("FX_HacAnh_Tan", 1.6f);
        Shape(Ps(g, "Khoi", smoke, 1.3f, .95f, .9f, 22, 16, s0, s1, .5f, 1.5f, -.10f), ParticleSystemShapeType.Box, 1, 0, new Vector3(.7f, 1.4f, .5f)); Shape(Ps(g, "KhoiXanh", smokeT, 1.1f, .6f, .7f, 8, 8, s0, s1, .5f, 1.4f, -.14f), ParticleSystemShapeType.Box, 1, 0, new Vector3(.6f, 1.2f, .5f));
        Shape(Ps(g, "Dom", glow, 1.2f, .055f, .9f, 16, 10, c0, c1, 1, .1f, -.12f), ParticleSystemShapeType.Box, 1, 0, new Vector3(.8f, 1.4f, .6f)); Save12(g);

        // --- Hộ Vệ: nền nứt ánh vàng + bụi + đá văng, tuyệt đối không vòng đỏ
        g = Root("FX_HoVe_DapDat", 1.5f);
        Flat(g, "NutVang", crack, 1.35f, 6.4f, g0, o1, .35f, 1f, 0, .035f); Flat(g, "NutTrong", crack, 1.15f, 3.6f, C("#FFF2CC", 1), g1, .45f, 1f, .03f, .045f);
        p = At(Shape(Ps(g, "BuiLan", dust, 1.15f, 1.25f, 6.6f, 38, 0, d0, d1, .45f, 1.5f), ParticleSystemShapeType.Circle, .6f, 0, null, Up), Vector3.up * .25f); var lim = p.limitVelocityOverLifetime; lim.enabled = true; lim.limit = .6f; lim.dampen = .13f;
        At(Shape(Ps(g, "BuiCao", dust, .95f, 1.2f, 2.6f, 14, 0, d0, d1, .5f, 1.5f, .1f), ParticleSystemShapeType.Cone, .8f, 28, null, Up), Vector3.up * .1f); Chips(g, 26, .26f, 7f, 1.1f, stone);
        p = Shape(Ps(g, "TanLua", glow, .75f, .10f, 6.5f, 26, 0, o0, o1, 1, .1f, .9f), ParticleSystemShapeType.Cone, .7f, 52, null, Up); Streak(p, 1.8f); Save12(g);

        g = Root("FX_HoVe_Dam", .9f);
        Sweep(g, "CungDam", orange, .34f, 5.0f, new Vector3(80, 0, 4), 58, -125, C("#FFFFFF", 1), C("#FFA63D", .75f), new Vector3(0, 1.45f, .3f)); Sweep(g, "CungDam2", orange, .40f, 4.0f, new Vector3(84, 0, 8), 66, -118, C("#FFE0A0", .7f), C("#F28C28", .5f), new Vector3(0, 1.3f, .3f));
        p = At(Shape(Ps(g, "Tan", glow, .45f, .09f, 6f, 22, 0, o0, o1, 1, .2f, .6f), ParticleSystemShapeType.Cone, .4f, 42), new Vector3(0, 1.35f, 1.6f)); Streak(p);
        At(Shape(Ps(g, "Bui", dust, .7f, .7f, 1.4f, 10, 0, d0, d1, .5f, 1.4f), ParticleSystemShapeType.Hemisphere, .5f), new Vector3(0, .2f, 1.6f)); Save12(g);

        g = Root("FX_HoVe_Buoc", .9f); At(Shape(Ps(g, "Bui", dust, .75f, .55f, 1f, 9, 0, C("#FFFFFF", .34f), C("#E6D6B4", .15f), .6f, 1.4f), ParticleSystemShapeType.Circle, .35f, 0, null, Up), Vector3.up * .1f); Chips(g, 3, .10f, 1.4f, .3f, stone); Save12(g);

        // đốm cam bị hút về nắm tay lúc gồng
        g = Root("FX_HoVe_Gong", 1f, true); Shape(Ps(g, "Dom", glow, .5f, .08f, -1.1f, 0, 26, o0, o1, .3f, 1f, 0, 1, true), ParticleSystemShapeType.Sphere, .6f); Ps(g, "Quang", glow, .5f, 1.1f, 0, 0, 5, C("#FFB347", .35f), C("#F28C28", .2f), .7f, 1f, 0, 1, true);
        foreach (var q in g.GetComponentsInChildren<ParticleSystem>()) { var m = q.main; m.simulationSpace = ParticleSystemSimulationSpace.Local; }
        Save12(g, false);

        g = Root("FX_HoVe_Vo", 1.9f); At(Shape(Ps(g, "Bui", dust, 1.5f, 1.6f, 2.4f, 34, 0, d0, d1, .5f, 1.6f), ParticleSystemShapeType.Sphere, .9f), Vector3.up * .8f); Chips(g, 30, .24f, 5f, .9f, stone); At(Shape(Ps(g, "Tan", glow, 1.1f, .10f, 2.2f, 30, 0, o0, o1, 1, 0, -.15f), ParticleSystemShapeType.Sphere, .8f), Vector3.up * .9f);
        Flat(g, "NutVang", crack, 1.5f, 4.2f, g0, o1, .4f, 1f); Save12(g);

        // --- Hắc Ảnh Ném
        g = Root("FX_Nem_RoiTay", .6f); Shape(Ps(g, "Tia", glow, .35f, .07f, 2.4f, 14, 0, g0, g1, 1, .2f), ParticleSystemShapeType.Sphere, .15f); Shape(Ps(g, "Khoi", smoke, .55f, .4f, .6f, 7, 0, s0, s1, .5f, 1.3f), ParticleSystemShapeType.Sphere, .15f); Save12(g);

        g = Root("FX_Nem_Vuot", .8f); Sweep(g, "BaVuot", gold, .26f, 2.2f, new Vector3(64, 0, 26), 42, -98, C("#FFFFFF", 1), C("#C08CFF", .75f), new Vector3(0, 1.05f, .55f));
        At(Shape(Ps(g, "Khoi", smoke, .55f, .5f, .8f, 9, 0, s0, s1, .5f, 1.3f), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.3f, .4f, .4f)), new Vector3(0, 1f, 1f)); Save12(g);

        g = Root("FX_Nem_Tan", 1.5f); Shape(Ps(g, "Khoi", smoke, 1.2f, .85f, .9f, 22, 14, s0, s1, .5f, 1.5f, -.1f), ParticleSystemShapeType.Box, 1, 0, new Vector3(.7f, 1.1f, .5f)); Shape(Ps(g, "Vang", glow, 1f, .06f, 1.2f, 18, 8, g0, g1, 1, .1f, .1f), ParticleSystemShapeType.Box, 1, 0, new Vector3(.7f, 1.1f, .5f)); Chips(g, 8, .10f, 2.2f, .3f, stone); Save12(g);

        g = Root("FX_Nem_DaVo", .9f); Chips(g, 12, .13f, 3.6f, .2f, stone); Shape(Ps(g, "Tia", glow, .5f, .08f, 3.4f, 16, 0, g0, g1, 1, .2f, .6f), ParticleSystemShapeType.Sphere, .2f); Shape(Ps(g, "Khoi", smoke, .7f, .65f, 1.1f, 10, 0, s0, s1, .5f, 1.4f), ParticleSystemShapeType.Sphere, .2f); Save12(g);

        // --- Chim Lạc
        g = Root("FX_Chim_ChemCanh", .9f);
        At(Shape(Ps(g, "Bui", dust, .8f, .7f, 5f, 16, 0, d0, d1, .5f, 1.5f), ParticleSystemShapeType.Cone, .8f, 26), new Vector3(0, .9f, 1f)); Sweep(g, "Gio", jade, .36f, 5.4f, new Vector3(76, 0, 0), 62, -124, C("#FFFFFF", .9f), C("#8B4DE8", .5f), new Vector3(0, 1.5f, .4f));
        p = At(Shape(Ps(g, "Tia", glow, .5f, .06f, 8f, 18, 0, C("#E3FFF2", .9f), C("#59D9A8", .5f), 1, .3f), ParticleSystemShapeType.Cone, .9f, 22), new Vector3(0, 1.4f, 1f)); Streak(p, 3.5f); Save12(g);

        g = Root("FX_Chim_Bao", 2.2f);
        p = At(Shape(Ps(g, "SoiGio", glow, .7f, .07f, 12f, 0, 46, C("#E8FFF6", .75f), C("#7FE0BE", .35f), 1, .6f, 0, 1.9f), ParticleSystemShapeType.Cone, 1.5f, 24), new Vector3(0, 1.3f, 1f)); Streak(p, 5f);
        At(Shape(Ps(g, "Suong", smoke, 1.1f, 1.2f, 8f, 0, 18, C("#FFFFFF", .34f), C("#8E7BB5", .14f), .5f, 1.6f, 0, 1.9f), ParticleSystemShapeType.Cone, 1.3f, 26), new Vector3(0, 1.2f, 1f)); At(Shape(Ps(g, "Bui", dust, .9f, .8f, 7f, 0, 16, C("#FFFFFF", .32f), d1, .5f, 1.5f, 0, 1.9f), ParticleSystemShapeType.Cone, 1.4f, 20), new Vector3(0, .4f, 1.2f)); Save12(g);

        g = Root("FX_Chim_LaoXuong", .7f); p = At(Shape(Ps(g, "Vet", glow, .4f, .08f, 1.2f, 26, 0, C("#E9D8FF", .9f), C("#8B4DE8", .5f), 1, .3f), ParticleSystemShapeType.Sphere, 1.2f), Vector3.zero); Streak(p, 5f); Shape(Ps(g, "Suong", smoke, .7f, .9f, .8f, 14, 0, s0, s1, .5f, 1.4f), ParticleSystemShapeType.Sphere, .8f); Save12(g);

        // sóng chấn: bụi lan, đá văng và lốc gió xoáy quanh thân
        g = Root("FX_Chim_ChanDat", 1.5f);
        p = At(Shape(Ps(g, "BuiLan", dust, 1.1f, 1.1f, 6f, 34, 0, d0, d1, .45f, 1.5f), ParticleSystemShapeType.Circle, .6f, 0, null, Up), Vector3.up * .2f); lim = p.limitVelocityOverLifetime; lim.enabled = true; lim.limit = .6f; lim.dampen = .14f;
        Chips(g, 18, .20f, 5.5f, .8f, stone);
        p = At(Shape(Ps(g, "Loc", glow, .95f, .07f, .3f, 34, 30, C("#E8FFF6", .9f), C("#7FE0BE", .45f), 1, .4f, 0, .5f), ParticleSystemShapeType.Circle, 1.7f, 0, null, Up), Vector3.up * .15f); Swirl(p, 2.6f, 5.5f, glow);
        Flat(g, "Nut", crack, 1.1f, 3.4f, C("#D8C2FF", .8f), C("#8B4DE8", .4f), .4f, 1f); Save12(g);

        g = Root("FX_Chim_KhoiTim", 1f, true); Shape(Ps(g, "Khoi", smoke, 1.5f, .75f, .35f, 0, 13, C("#FFFFFF", .5f), C("#8E7BB5", .2f), .5f, 1.5f, -.05f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(1f, 1.1f, 1.1f)); Shape(Ps(g, "Dom", glow, 1.1f, .05f, .3f, 0, 7, C("#C9A2FF", .9f), C("#8B4DE8", .5f), 1, .2f, -.08f, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(1.1f, 1.2f, 1.2f)); Save12(g, false, true);

        g = Root("FX_Chim_ThanhTay", 2.4f);
        At(Shape(Ps(g, "KhoiRoi", smoke, 1.6f, 1f, 2.2f, 26, 24, s0, s1, .5f, 1.6f, -.25f, .9f), ParticleSystemShapeType.Sphere, .8f), Vector3.up * 1.4f); p = At(Shape(Ps(g, "DomVang", glow, 1.7f, .09f, 1.3f, 12, 46, g0, g1, 1, .1f, -.22f, 1.5f), ParticleSystemShapeType.Sphere, 1.1f), Vector3.up * 1.2f); Delay(p, .35f);
        p = Ps(g, "QuangVang", glow, 1.3f, 6f, 0, 1, 0, C("#FFD98A", .75f), C("#FFC24A", .35f), .25f, 1.1f); Single(p, 1.3f, 6f); At(p, Vector3.up * 1.6f); Delay(p, .4f); Save12(g);

        // lưỡi gió lưỡi liềm: đạn của đòn chém cánh
        g = new GameObject("PF_LuoiGio"); var arcs = new GameObject("Hinh"); arcs.transform.SetParent(g.transform, false);
        p = Ps(arcs, "Luoi", jade, .22f, 3.2f, 0, 0, 14, C("#FFFFFF", 1), C("#8FF0CC", .8f), 1, 1, 0, 1, true); Single(p, .22f, 3.2f); p.transform.localRotation = Quaternion.Euler(52, 0, 0);
        { var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.Local; m.startRotation = 0; var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx"); r.alignment = ParticleSystemRenderSpace.Local; }
        Shape(Ps(arcs, "Vet", glow, .45f, .07f, .4f, 0, 60, C("#E8FFF6", .8f), C("#8B4DE8", .4f), 1, .2f, 0, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(2.4f, .1f, .2f)); Shape(Ps(arcs, "Suong", smoke, .6f, .5f, .3f, 0, 18, C("#FFFFFF", .4f), s1, .6f, 1.4f, 0, 1, true), ParticleSystemShapeType.Box, 1, 0, new Vector3(2f, .1f, .2f));
        Projectile(g, .65f, 2.2f, 0); Save12(g, false, true);

        // khối đá Đông Sơn: bay vồng 12 m/s, xoay, kéo vệt vàng–tím
        g = new GameObject("PF_KhoiDongSon_Nem"); var cube = C12CreatureSetup.Cube(g.transform); cube.AddComponent<ProjectileTumble>();
        Shape(Ps(g, "Khoi", smoke, .6f, .42f, .2f, 0, 26, s0, s1, .6f, 1.4f, 0, 1, true), ParticleSystemShapeType.Sphere, .12f); Shape(Ps(g, "Vang", glow, .5f, .06f, .3f, 0, 30, g0, g1, 1, .2f, 0, 1, true), ParticleSystemShapeType.Sphere, .18f);
        Projectile(g, .24f, 4f, 9.8f); Save12(g, false, true);
    }

    // Hồ sơ ML-Agents: bật lõi ngọc, gầm miễn choáng, gió lốc cắt đèn, Hắc Sương bùng nổ khi sang pha 2.
    internal static void Build12Elite()
    {
        chip = Chip();
        Material dust = Fx12("BuiVang", "Dust", false, Hex("#C9AE7C")), smoke = Fx12("HacSuong", "Dust", false, Hex("#3A2952")), glow = Fx12("Sang", "Glow", true, Color.white * 1.8f), jade = Fx12("GioNgoc", "WaterArc", true, new Color(.8f, 2f, 1.5f)), cyan = Fx12("CungXanh", "WaterArc", true, new Color(.5f, 1.8f, 1.9f)), ring = Fx12("VongVang", "WaterArc", true, new Color(2.6f, 1.6f, .35f));
        var stone = Load<Material>("Assets/_Project/Art/Chapter03_04/Folk/Materials/M_DaVun.mat"); Color d0 = C("#FFFFFF", .5f), d1 = C("#E6D6B4", .24f), g0 = C("#FFE9B0", 1), g1 = C("#FFC24A", .6f), s0 = C("#FFFFFF", .7f), s1 = C("#8E7BB5", .34f); ParticleSystem p; GameObject g;

        // gốc đặt ở lõi ngực
        g = Root("FX_HoVe_BatLoi", 1.4f); p = Ps(g, "Loe", glow, .7f, 4.2f, 0, 1, 0, C("#FFF2C4", 1), C("#FFB347", .5f), .2f, 1.1f); Single(p, .7f, 4.2f); p = Shape(Ps(g, "Tia", glow, .65f, .11f, 7f, 26, 0, g0, g1, 1, .2f), ParticleSystemShapeType.Sphere, .25f); Streak(p, 4.5f);
        At(Shape(Ps(g, "BuiRu", dust, 1.1f, .7f, .7f, 20, 0, d0, d1, .5f, 1.5f, .25f), ParticleSystemShapeType.Box, 1, 0, new Vector3(2.2f, .8f, 1.2f)), Vector3.up * .5f); p = Chips(g, 18, .14f, 2.6f, 1f, stone); Save12(g);

        // vòng vàng ở chân, lưỡi sáng dựng quanh (không dùng màu đỏ)
        g = Root("FX_HoVe_MienChoang", 1.2f);
        for (int i = 0; i < 4; i++) { p = Ps(g, "Vong" + i, ring, .95f, 4.6f, 0, 1, 0, C("#FFF0BE", 1), C("#FFB52E", .7f), .35f, 1f); Single(p, .95f, 4.6f); p.transform.localPosition = Vector3.up * .08f; p.transform.localRotation = Quaternion.Euler(90, i * 90, 0); var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx"); r.alignment = ParticleSystemRenderSpace.Local; }
        p = At(Shape(Ps(g, "Luoi", glow, .7f, .12f, 3.2f, 44, 0, g0, g1, 1, .1f), ParticleSystemShapeType.Circle, 2.1f, 0, null, Up), Vector3.up * .1f); { var v = p.velocityOverLifetime; v.enabled = true; v.x = v.z = 0; v.y = 2.8f; } Streak(p, 4f);
        p = At(Shape(Ps(g, "Bui", dust, .9f, 1f, 4.5f, 20, 0, d0, d1, .5f, 1.5f), ParticleSystemShapeType.Circle, 1f, 0, null, Up), Vector3.up * .2f); Save12(g);
        // đốm vàng lơ lửng suốt 3 giây miễn choáng
        g = Root("FX_HoVe_MienChoang_Giu", 1f, true); p = At(Shape(Ps(g, "Dom", glow, .8f, .07f, .5f, 0, 22, g0, g1, .6f, .1f, -.15f, 1, true), ParticleSystemShapeType.Circle, 1.5f, 0, null, Up), Vector3.up * .15f); Save12(g, false);

        // lốc ngọc phóng theo +Z: ba vòng xoáy và sợi gió
        g = Root("FX_Chim_GioLoc", 1f);
        for (int i = 0; i < 4; i++) { p = Ps(g, "Xoay" + i, i % 2 == 0 ? jade : cyan, .55f, 1.6f + i * .7f, 0, 1, 0, C("#F2FFFB", .95f), C("#59D9C8", .5f), .5f, 1.25f); Single(p, .55f, 1.6f + i * .7f); Delay(p, i * .05f); p.transform.localPosition = new Vector3(0, 1.1f, 1.2f + i * 1.1f); var m = p.main; m.startRotation = i * 1.4f; m.simulationSpace = ParticleSystemSimulationSpace.Local; var ro = p.rotationOverLifetime; ro.enabled = true; ro.z = 9f; var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.Local; v.x = v.y = 0; v.z = 9f; var r = p.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx"); r.alignment = ParticleSystemRenderSpace.Local; }
        p = At(Shape(Ps(g, "Soi", glow, .6f, .08f, 15f, 44, 0, C("#E8FFF6", .9f), C("#59D9C8", .4f), 1, .3f), ParticleSystemShapeType.Cone, 1.2f, 12), new Vector3(0, 1.2f, .8f)); Streak(p, 6f); At(Shape(Ps(g, "Suong", smoke, .8f, 1f, 9f, 14, 0, C("#FFFFFF", .4f), C("#8E7BB5", .14f), .5f, 1.6f), ParticleSystemShapeType.Cone, 1f, 16), new Vector3(0, 1.1f, .8f)); Save12(g);

        g = Root("FX_Chim_NoGian", 1.6f);
        At(Shape(Ps(g, "Khoi", smoke, 1.5f, 1.5f, 3.6f, 44, 26, s0, s1, .4f, 1.7f, -.12f, .7f), ParticleSystemShapeType.Sphere, .8f), Vector3.up * 1.1f); p = At(Shape(Ps(g, "TiaTim", glow, .7f, .09f, 8f, 34, 0, C("#E9D8FF", 1), C("#8B4DE8", .6f), 1, .2f), ParticleSystemShapeType.Sphere, .5f), Vector3.up * 1.3f); Streak(p, 4f);
        p = Ps(g, "QuangTim", glow, .8f, 5f, 0, 1, 0, C("#B98AFF", .8f), C("#6B2FD0", .3f), .2f, 1.1f); Single(p, .8f, 5f); At(p, Vector3.up * 1.3f); p = At(Shape(Ps(g, "Loc", smoke, 1.1f, .6f, .3f, 26, 20, s0, s1, .6f, 1.4f, 0, .6f), ParticleSystemShapeType.Circle, 1.5f, 0, null, Up), Vector3.up * .15f); { var v = p.velocityOverLifetime; v.enabled = true; v.x = v.z = v.orbitalX = v.orbitalZ = 0; v.y = 1.2f; v.orbitalY = 5f; } Save12(g);

        g = Root("FX_Chim_CatCanh", 1f); At(Shape(Ps(g, "Bui", dust, .9f, .9f, 3.6f, 20, 0, d0, d1, .5f, 1.5f), ParticleSystemShapeType.Circle, .5f, 0, null, Up), Vector3.up * .15f); p = Shape(Ps(g, "Gio", glow, .6f, .07f, 5f, 20, 0, C("#E8FFF6", .9f), C("#7FE0BE", .4f), 1, .3f), ParticleSystemShapeType.Cone, 1f, 18, null, Up); Streak(p, 4f); Save12(g);
    }

    static void Delay(ParticleSystem p, float t) { var m = p.main; m.startDelay = t; }

    static void Swirl(ParticleSystem p, float rise, float orbit, Material trail)
    {
        var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.Local; var v = p.velocityOverLifetime; v.enabled = true; v.x = v.z = v.orbitalX = v.orbitalZ = 0; v.y = rise; v.orbitalY = orbit;
        var t = p.trails; t.enabled = true; t.lifetime = .45f; t.minVertexDistance = .05f; t.widthOverTrail = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1.4f, 1, 0)); t.inheritParticleColor = true; p.GetComponent<ParticleSystemRenderer>().trailMaterial = trail;
    }

    static void Projectile(GameObject g, float radius, float life, float arc)
    { var so = new SerializedObject(g.AddComponent<EnemyProjectile>()); so.FindProperty("radius").floatValue = radius; so.FindProperty("lifetime").floatValue = life; so.FindProperty("arcGravity").floatValue = arc; so.ApplyModifiedPropertiesWithoutUndo(); }
}
