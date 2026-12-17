using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Đạo cụ + kiến trúc Chương 2 (H17–H25) đặt đúng collider/gameplay cũ.</summary>
public static partial class C12CaveRework
{
    static void Off(string path) { var t = Find(path); if (t) foreach (var r in t.GetComponentsInChildren<Renderer>(true)) if (!PathOf(r.transform).Contains(Vis)) r.enabled = false; }

    /// Lốc gió ngọc: một hạt dạng lưới quay tròn mãi; nằm trong Visual nên bật/tắt đúng theo WindColumn.
    static void Funnel(WindColumn w, float r)
    {
        var mesh = AssetDatabase.LoadAssetAtPath<GameObject>(Models + "K_WindFunnel.fbx").GetComponentInChildren<MeshFilter>(); var vis = w.transform.Find("Visual"); float h = w.GetComponent<Collider>().bounds.size.y * .92f; var b = w.GetComponent<Collider>().bounds;
        for (int k = 0; k < 2; k++)
        {
            var g = new GameObject(Vis + "Funnel" + k); g.transform.SetParent(vis, false); g.transform.SetPositionAndRotation(new Vector3(b.center.x, w.transform.position.y + .05f, b.center.z), Quaternion.identity); Vector3 l = vis.lossyScale; g.transform.localScale = new Vector3(1 / l.x, 1 / l.y, 1 / l.z); var ps = g.AddComponent<ParticleSystem>();
            var m = ps.main; m.loop = true; m.prewarm = false; m.startLifetime = 9999; m.startSpeed = 0; m.maxParticles = 1; m.startSize3D = true; float q = k == 0 ? 1 : .62f; m.startSizeX = r * q; m.startSizeZ = r * q; m.startSizeY = h * (k == 0 ? 1 : .86f); m.startRotation3D = true; m.startRotationX = m.startRotationY = m.startRotationZ = 0; m.startRotationY = k * 1.3f; m.simulationSpace = ParticleSystemSimulationSpace.Local; m.scalingMode = ParticleSystemScalingMode.Hierarchy;
            var e = ps.emission; e.rateOverTime = 0; e.SetBursts(new[] { new ParticleSystem.Burst(0, 1) }); var sh = ps.shape; sh.enabled = false; var ro = ps.rotationOverLifetime; ro.enabled = true; ro.separateAxes = true; ro.x = 0; ro.z = 0; ro.y = -(k == 0 ? 2.6f : 4.2f);
            var rd = g.GetComponent<ParticleSystemRenderer>(); rd.renderMode = ParticleSystemRenderMode.Mesh; rd.mesh = mesh.sharedMesh; rd.alignment = ParticleSystemRenderSpace.Local; rd.sharedMaterial = Mat("M12_WindRibbon"); rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    static partial void Props2Impl(ref int n)
    {
        var cr = Fresh("World_Geometry", "C12_Colliders"); SteleCamera(cr);
        // ---- P1 Đáy Giếng Gió: bệ sen + lông vàng, lửa trại, thùng, bia
        Put("LotusPedestal", new Vector3(-2.35f, 0, -1.6f), 20); Hide("Gameplay/Pickup_LongChimLac"); Put("Feather", new Vector3(-2.35f, 1.36f, -1.6f), 155, 1, Find("Gameplay/Pickup_LongChimLac")); Glow("Feather_Glow", new Vector3(-2.3f, 1.6f, -2.1f), "#FFC860", 5, 6);
        Put("FireRing", new Vector3(-6.6f, 0, 6.5f), 20, .85f); C34ArtLibrary.Fire(propRoot, new Vector3(-6.6f, .12f, 6.5f), .9f); Put("Crate", new Vector3(-7.4f, 0, 3.6f), 12); Put("Crate_Rope", new Vector3(-7.3f, 0, 2.3f), 84); Put("Scrolls", new Vector3(-7.3f, .7f, 2.3f), 40, .8f); Put("Log", new Vector3(-4.6f, 0, 7.2f), 8, .9f);
        Put("Stele_Sun", new Vector3(-6.9f, 0, -6.6f), -135, 1.9f); Put("Stele_Bird", new Vector3(5.9f, 0, 7.3f), 30, 1.9f); Put("Stele_Wave", new Vector3(-2.6f, 0, -7.6f), 184, 1.9f);
        foreach (var s in new[] { "P1", "P2", "P3", "P4", "P5" }) { string q = "Gameplay/LoreSteles/Lore_C2_" + s + "/"; Off(q + "VIS_ChuaHienStele"); var t = Find(q + "Slab"); var b = t.GetComponent<BoxCollider>().bounds; Put("Stele_Big", new Vector3(b.center.x, b.min.y, b.center.z), t.eulerAngles.y); n++; }
        // ---- bệ đố vui, điểm lưu
        foreach (var s in new[] { "P1", "P2", "P3", "P4" }) { string q = "Gameplay/QuizPedestal_C2_" + s; Off(q + "/VIS_Feather_RitualAltar"); Off(q + "/ClosedVisual/VIS_Reward_SideTray"); var t = Find(q); Put("Pedestal_Tall", t.position, t.eulerAngles.y, .97f, t); n++; }
        foreach (var s in new[] { "CP_C2_Start", "CP_C2_Mid" }) { string q = "Gameplay/" + s; Off(q + "/VIS_C2_Art/Checkpoint_Carved_Stone"); Off(q + "/VIS_C2_Art/Resting_Lantern_Bowl"); foreach (var r in Find(q + "/VIS_C2_Checkpoint_BurningFire").GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false; Put("Brazier", Find(q).position, 45, 1, Find(q)); }
        { string q = "Gameplay/QuizPedestal_C2_P4/ClosedVisual/VIS_C2_RewardPreview"; Off(q); Put("Feather_Big", new Vector3(8.75f, 19.85f, 31.8f), 60, .8f, Find("Gameplay/QuizPedestal_C2_P4/ClosedVisual")); }
        // ---- Linh thần: Chim Lạc đã thanh tẩy (cùng mô hình trùm, bộ vật liệu đồng xanh)
        {
            Off("Gameplay/LinhThan_C2/Visual/ART_ChimLac_Spirit"); var vis = Find("Gameplay/LinhThan_C2/Visual"); Put("Pedestal_Relic", new Vector3(-13.3f, 18, 31.9f), -90, 1, vis, "SpiritPlinth", new Vector3(1.05f, .45f, 1.15f));
            var bird = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(C12CreatureSetup.Mdl + "ChimLac.fbx"), vis); bird.name = Vis + "Spirit"; bird.transform.SetPositionAndRotation(new Vector3(-13.3f, 18.42f, 31.9f), Quaternion.Euler(0, 90, 0)); Vector3 ls = vis.lossyScale; bird.transform.localScale = new Vector3(.85f / ls.x, .85f / ls.y, .85f / ls.z);
            var an = bird.GetComponent<Animator>(); an.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(C12CreatureSetup.Art + "Animators/AC_ChimLac.controller"); an.applyRootMotion = false;
            foreach (var r in bird.GetComponentsInChildren<Renderer>(true)) { if (r.name.EndsWith("_LOD1")) { r.gameObject.SetActive(false); continue; } var m = AssetDatabase.LoadAssetAtPath<Material>(C12CreatureSetup.MatDir + (r.name.Contains("Feathers") ? "M_LongVu" : "M_ChimLac") + ".mat"); r.sharedMaterials = r.sharedMaterials.Select(_ => m).ToArray(); }
        }
        // ---- cột gió: miệng gió chạm khắc
        foreach (var t in Find("Gameplay").GetComponentsInChildren<WindColumn>(true)) { bool big = t.name == "WindColumn_Arena"; Put(big ? "WindVent_Big" : "WindVent", t.transform.position + Vector3.up * .012f, 0, 1); Funnel(t, big ? 1.9f : 1.15f); n++; }
        // ---- P2 Vách Gió
        Put("Shrine", new Vector3(26.6f, 5, -10f), 205); Glow("Shrine_Light", new Vector3(26.4f, 6.1f, -9.2f), "#FFB45E", 5.5f, 6);
        foreach (var v in new[] { new Vector3(16.8f, 5, -2.9f), new Vector3(10.4f, 5, -3.7f), new Vector3(29.4f, 13, -7.95f), new Vector3(43.2f, 13, -10.2f), new Vector3(40.8f, 13, 10.4f), new Vector3(35.3f, 13, 12f), new Vector3(36.2f, 18, 26.2f), new Vector3(11.2f, 18, 26.1f), new Vector3(11.2f, 18, 32f) }) { Put("StoneLamp", v); Glow("StoneLamp_Light", v + new Vector3(0, 1.5f, 0), "#FFB45E", 5.5f, 5); n++; }
        // ---- P3 Nhà Sàn Đá Treo: 3 nhà, 3 chuông, dấu lông khắc trên xà thay chữ
        for (int i = 1; i <= 3; i++)
        {
            string q = "Gameplay/Puzzle_C2_Bells/Bell_" + i; var bt = Find(q); float yaw = i == 2 ? 90 : -90; var at = new Vector3(i == 2 ? 42.25f : 33.25f, 13, bt.position.z); Put("House_" + i, at, yaw); n++;
            foreach (var r in bt.GetComponentsInChildren<Renderer>(true)) if (!PathOf(r.transform).Contains(Vis) && !PathOf(r.transform).Contains("HitIndicator") && !(r is ParticleSystemRenderer)) r.enabled = false;
            var fr = Put("BellFrame", at + Vector3.up * 1.5f, yaw, 1, bt); var hook = new GameObject(Vis + "Hook").transform; hook.SetParent(bt, false); hook.SetPositionAndRotation(at + Vector3.up * 3.52f, Quaternion.Euler(0, yaw, 0)); var bell = Put("Bell", hook.position, yaw, 1, bt);
            var so = new SerializedObject(bt.GetComponent<BellSway>()); so.FindProperty("bellBody").objectReferenceValue = bell.transform; so.FindProperty("chain").objectReferenceValue = null; so.FindProperty("hanger").objectReferenceValue = hook; so.FindProperty("maxAngle").floatValue = 22; so.ApplyModifiedPropertiesWithoutUndo();
            float s = i == 2 ? -1 : 1; Solid(cr, "Col_HouseStairs", at + new Vector3(s * 2.75f, .42f, 0), new Vector3(2.35f, .3f, 1.5f), Quaternion.Euler(0, 0, -s * 36)); foreach (float a in new[] { -1.78f, 1.78f }) foreach (float b in new[] { -1.78f, 1.78f }) Solid(cr, "Col_HousePost", at + new Vector3(a, 2.1f, b), new Vector3(.42f, 4.2f, .42f));
            Glow("House_Lamp", at + new Vector3(s * 3.0f, 2.2f, 0), "#FFB45E", 6, 4);
        }
        Put("Relief", new Vector3(44.45f, 20.5f, 20.2f), 90); var rs = C34ArtLibrary.SpotLight("Relief_Light", propRoot, new Vector3(36.5f, 25.5f, 15.5f), new Vector3(44.6f, 20.5f, 20.2f), "#FFE9B4", 16, 62, 260); Hide("Gameplay/Relief_C2_Order"); Put("OrderSlab", new Vector3(37.8f, 15.45f, 21.94f), 0, 1, Find("Gameplay/Relief_C2_Order"));
        // ---- P4 Cầu Mây Gãy
        Put("Bridge_1", new Vector3(32.8f, 17.92f, 29)); Put("Bridge_2", new Vector3(23, 17.92f, 29)); Put("Bridge_3", new Vector3(15, 17.92f, 29)); Put("Pillar_Broken", new Vector3(31.25f, 18, 27.9f), 10, 1, null, "BridgeCover", new Vector3(.95f, .64f, .8f));
        Put("Gate_Arena", new Vector3(3.75f, 18, 29), -90); string dg = "Gameplay/Door_C2_Arena/Door/VIS_DoubleGate/"; foreach (var s in new[] { "Left", "Right" }) { Off(dg + "Leaf_" + s); Put(s == "Left" ? "ArenaLeaf_L" : "ArenaLeaf_R", new Vector3(3.75f, 18, 29), -90, 1, Find(dg + "Leaf_" + s)); }
        foreach (float z in new[] { 26.6f, 31.4f }) { Put("Torch", new Vector3(4.75f, 20.1f, z), -90); C34ArtLibrary.Fire(propRoot, new Vector3(4.99f, 20.46f, z), .42f); }
        // ---- P5 Đỉnh Tổ Chim
        Put("ArenaRail", new Vector3(-6.2f, 18, 29)); int k = 0; foreach (var c in Find("World_Geometry/Room_P5_DinhTo").GetComponentsInChildren<BoxCollider>().Where(c => c.name.StartsWith("Perch_"))) { var b = c.bounds; Put("PerchColumn", new Vector3(b.center.x, 18, b.center.z), 40 * k++, 1, null, null, new Vector3(1, 1.055f, 1)); n++; }
        Put("ArenaTerrace", new Vector3(-15.5f, 18, 29), -90); Put("LacStatue", new Vector3(-17.6f, 19.2f, 29), -90, 1.12f); C34ArtLibrary.SpotLight("Statue_Light", propRoot, new Vector3(-11.5f, 25.5f, 27.2f), new Vector3(-17.6f, 20.9f, 29), "#FFE3A3", 14, 42, 420);
        Off("Gameplay/RelicAltar_C2/VIS_Final_RitualAltar"); Put("SunAltar", new Vector3(-13.35f, 18, 29), -90, .92f, Find("Gameplay/RelicAltar_C2"));
        var pt = Find("Gameplay/ChapterExit_C2/Portal"); Off("Gameplay/ChapterExit_C2/Portal"); Put("SealGate", new Vector3(-6.2f, 18, 19.9f), 180); Put("SealSlab", new Vector3(-6.2f, 18.02f, 19.62f), 180, 1, null, null, new Vector3(1.85f, 1.12f, 1.2f)); Put("SealVeil", new Vector3(-6.2f, 18, 19.95f), 180, 1, pt);
        foreach (var v in new[] { new Vector3(-12.6f, 18, 35.3f), new Vector3(.6f, 18, 34.6f), new Vector3(-12.2f, 18, 22.6f), new Vector3(1.0f, 18, 23.6f) }) { Put("Brazier", v, 45); C34ArtLibrary.Fire(propRoot, v + Vector3.up * .8f, .7f); Solid(cr, "Col_Brazier", v + Vector3.up * .45f, new Vector3(.8f, .9f, .8f)); n++; }
        n += 40;
    }
}
