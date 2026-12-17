using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Đặt kiến trúc + đạo cụ C1/C2 vào đúng vị trí collider/gameplay cũ. Gameplay chỉ bị tắt MeshRenderer cũ và nhận thêm con hình VIS12_.</summary>
public static partial class C12CaveRework
{
    const string Vis = "VIS12_"; static Transform propRoot;

    static string ReadLabel() { return C1 ? "C1" : "C2"; }

    static partial void PropsImpl(ref string report)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include)) if (t && t.name.StartsWith(Vis)) Object.DestroyImmediate(t.gameObject);
        propRoot = new GameObject("Props").transform; propRoot.SetParent(GameObject.Find("World_Geometry/" + RootName).transform, false); int n = 0;
        if (C1) Props1(ref n); else Props2(ref n);
        report = n + " đạo cụ";
    }

    static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
    static GameObject Put(string model, Vector3 pos, float yaw = 0, float scale = 1, Transform parent = null, string name = null, Vector3? size = null)
    {
        var src = AssetDatabase.LoadAssetAtPath<GameObject>(Models + "K_" + model + ".fbx"); if (!src) { Debug.LogWarning("Thiếu model K_" + model); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(src, parent ? parent : propRoot); go.name = Vis + (name ?? model); go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        Vector3 s = size ?? Vector3.one * scale, l = parent ? parent.lossyScale : Vector3.one; go.transform.localScale = new Vector3(s.x / l.x, s.y / l.y, s.z / l.z);
        var g = go.GetComponent<LODGroup>(); if (g) { var q = g.GetLODs(); if (q.Length > 1) { q[0].screenRelativeTransitionHeight = .16f; q[1].screenRelativeTransitionHeight = .006f; g.SetLODs(q); } }
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>()) { r.lightProbeUsage = LightProbeUsage.Off; if (!C1) r.sharedMaterials = r.sharedMaterials.Select(m => m ? Mat(ForScene(m.name)) ?? m : m).ToArray(); }
        return go;
    }

    static Transform Find(string path) { var p = path.Split('/'); var g = GameObject.Find(p[0]); if (!g) return null; return p.Length == 1 ? g.transform : g.transform.Find(string.Join("/", p.Skip(1).ToArray())); }
    /// <summary>Tắt renderer lưới cũ dưới một nhánh gameplay (giữ chữ, hạt, đường sáng và hình mới).</summary>
    static void Hide(string path, params string[] keep)
    {
        var t = Find(path); if (!t) { Debug.LogWarning("Không thấy " + path); return; }
        foreach (var r in t.GetComponentsInChildren<MeshRenderer>(true)) { if (r.GetComponent<TMPro.TMP_Text>()) continue; string p = PathOf(r.transform); if (p.Contains(Vis) || p.Contains("VIS_C12") || keep.Any(k => p.Contains(k))) continue; r.enabled = false; }
        foreach (var r in t.GetComponentsInChildren<LineRenderer>(true)) { string q = PathOf(r.transform); if (q.Contains("Seal_Emblem") || q.Contains("DrumFragment")) r.enabled = false; }
    }

    static void Glow(string n, Vector3 p, string hex, float range, float k) { var l = C34ArtLibrary.PointLight(n, propRoot, p, hex, range, k); l.shadows = LightShadows.None; }
    static BoxCollider Solid(Transform root, string name, Vector3 c, Vector3 size, Quaternion? rot = null) { var g = new GameObject(name) { layer = 3 }; g.transform.SetParent(root, false); g.transform.SetPositionAndRotation(c, rot ?? Quaternion.identity); var b = g.AddComponent<BoxCollider>(); b.size = size; return b; }
    // Camera chỉ tránh lớp Default/Environment, còn Slab của bia ở lớp Interactable: thêm khối nhỏ hơn một chút nằm trong bia.
    static void SteleCamera(Transform cr) { foreach (var s in Object.FindObjectsByType<LoreStele>(FindObjectsInactive.Exclude)) { var b = s.GetComponentInChildren<BoxCollider>(); if (b) Solid(cr, "Col_SteleCamera", b.transform.TransformPoint(b.center), Vector3.Scale(b.size, b.transform.lossyScale) * .9f, b.transform.rotation).gameObject.layer = 0; } }   // lớp Environment sẽ chặn tia rọi đọc bia

    static void Props1(ref int n)
    {
        // ---- cổng
        Put("Gate_Camp", new Vector3(0, 0, 20)); Hide("Gameplay/Seal_CampExit/Barrier"); Put("Leaf_Camp", new Vector3(0, 0, 20), 0, 1, Find("Gameplay/Seal_CampExit/Barrier"));
        Put("Gate_Drum", new Vector3(-14, 0, 148)); Hide("Gameplay/Puzzle_Drum_01/Door"); Put("Leaf_Drum", new Vector3(-14, 0, 147.3f), 0, 1, Find("Gameplay/Puzzle_Drum_01/Door"));
        Put("Gate_Mirror", new Vector3(25, 0, 223)); Hide("Gameplay/Puzzle_Mirror_01/Door_Test"); Put("Leaf_Mirror", new Vector3(25, 0, 223), 0, 1, Find("Gameplay/Puzzle_Mirror_01/Door_Test"));
        Put("Gate_KimQuy", new Vector3(0, 0, 270)); foreach (var d in new[] { "Gate_DanKimQuy/Door", "Gate_ArenaLock" }) { Hide("Gameplay/Zone_KimQuy/" + d); Put("Leaf_KimQuy", new Vector3(0, 0, 270), 0, 1, Find("Gameplay/Zone_KimQuy/" + d)); }
        Put("Gate_Root", new Vector3(18.45f, 0, 94.3f), 4); Glow("Lamp_Root_L", new Vector3(16f, 2, 93.0f), "#FFB45E", 7, 9); Glow("Lamp_Root_R", new Vector3(20.8f, 2, 93.2f), "#FFB45E", 7, 9);
        foreach (float x in new[] { -3.45f, 3.45f }) { var p = new Vector3(-14 + x, 2.35f, 147.0f); Put("Torch", p); C34ArtLibrary.Fire(propRoot, p + new Vector3(0, .36f, -.24f), .42f); }
        foreach (float x in new[] { -3.1f, 3.1f }) { var p = new Vector3(x, 2.1f, 269.0f); Put("Torch", p); C34ArtLibrary.Fire(propRoot, p + new Vector3(0, .36f, -.24f), .42f); }
        // ---- cột theo collider cũ
        int i = 0; foreach (var c in Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Exclude).Where(c => c.name.StartsWith("Ancient_Pillar") || c.name.StartsWith("Sanctum_Pillar") || c.name.StartsWith("DrumHall_Reward")).OrderBy(c => c.bounds.center.z * 100 + c.bounds.center.x))
        {
            var b = c.bounds; var p = new Vector3(b.center.x, 0, b.center.z); bool tall = b.size.y > 6; i++; Put(tall ? "Pillar_Tall" : i % 5 == 3 ? "Pillar_Broken" : b.size.x > .8f ? "Pillar_A" : "Pillar_B", p, (i * 37) % 4 * 90 + (i % 3 - 1) * 4); n++;
        }
        // ---- Khu 1: trại
        Put("Tent_Main", new Vector3(-7.1f, 0, 1.5f), -24); Put("Tent_Small", new Vector3(-6.9f, 0, 5.4f), -40); Put("Crate", new Vector3(-9, 0, -2), 14); Put("Crate_Rope", new Vector3(-8.1f, 0, -3.4f), -18); Put("Scrolls", new Vector3(-8.1f, .70f, -3.4f), 30, .8f); Put("Scrolls", new Vector3(-7.1f, 0, -4.1f), -20);
        Put("Barrel", new Vector3(-10, 0, -1)); Put("Firewood", new Vector3(-9.25f, 0, 9), 90); Put("Cart", new Vector3(-13, 0, 3), 35); Put("Log", new Vector3(-3.8f, 0, -2.5f), -38); Put("Log", new Vector3(-6.1f, 0, -2), 42); Put("Log", new Vector3(-5.4f, 0, -3.8f), 12); Hide("Gameplay/Campfire_Placeholder"); Put("FireRing", new Vector3(-4, 0, 0));
        Hide("Gameplay/Camp_Interactables/LanternPedestal"); Put("Pedestal", new Vector3(0, 0, 2)); Glow("Lotus_Glow", new Vector3(0, 1.6f, 1.6f), "#FFC860", 6, 7);
        // ---- bia đọc: thân hoa văn Đông Sơn, giữ chữ hiện của gameplay
        foreach (var s in new[] { "Lore_C1_SonDoong", "Lore_C1_DongSon", "Lore_C1_KimQuy" }) { Hide("Gameplay/LoreSteles/" + s + "/Slab"); var t = Find("Gameplay/LoreSteles/" + s + "/Slab"); Put("Stele_Big", new Vector3(t.position.x, 0, t.position.z), t.eulerAngles.y); n++; }
        // ---- bệ mảnh trống, bệ ghi chép, điểm lưu
        Put("Pedestal_Relic", new Vector3(18, 0, 68), 12); Fragment("Gameplay/Pickup_DrumA", "Frag_A"); Fragment("Gameplay/Puzzle_Drum_01/RewardDisplay/Pickup_DrumB", "Frag_B"); Fragment("Gameplay/Puzzle_Mirror_01/RewardDisplay/Pickup_DrumC", "Frag_C");
        foreach (var q in new[] { "Gameplay/Puzzle_Drum_01/RewardDisplay", "Gameplay/Puzzle_Mirror_01/RewardDisplay" }) { var t = Find(q); if (!t) continue; foreach (Transform c in t) if (c.name.StartsWith("Reward")) foreach (var r in c.GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false; Put("Pedestal_Relic", t.position, 0, 1, t); }
        foreach (var v in new[] { new Vector3(-20.5f, 0, 136), new Vector3(19, 0, 203), new Vector3(4.2f, 0, 262.5f) }) Put("Pedestal", v, 0, 1, null, "Reading", new Vector3(.9f, .9f, .9f));
        foreach (var s in new[] { "CP_TruocDan", "Zone_KimQuy/CP_KimQuy" }) { Hide("Gameplay/" + s, "Checkpoint_Heart"); var t = Find("Gameplay/" + s); Put("Pedestal", t.position, 0, 1, t, "CP", new Vector3(.95f, 1.08f, .95f)); }
        Hide("Gameplay/CP_DienTrong", "Checkpoint_Heart"); Put("CrystalAltar", new Vector3(-19, 0, 139), -90, 1, Find("Gameplay/CP_DienTrong")); Glow("Altar_Crystal", new Vector3(-18.2f, 1.8f, 139), "#46E8CC", 8, 12); Hide("Gameplay/Puzzle_Drum_01/ResetPedestal"); Put("Pedestal", new Vector3(-11, 0, 145), 0, 1, null, "Reset", new Vector3(.9f, 1.2f, .9f));
        // ---- Khu 3
        string[] st = { "Stele_Sun", "Stele_Wave", "Stele_Bird" }; for (int k = 0; k < 3; k++) { float x = -17 + 3 * k; Put("DrumDais", new Vector3(x, 0, 144)); Put(st[k], new Vector3(x - 1.12f, 0, 143.0f), 0); }
        foreach (var r in Find("World_Geometry/ART_C1_Revision/Revised_Drums").GetComponentsInChildren<MeshRenderer>(true)) if (!r.GetComponent<TMPro.TMP_Text>()) r.enabled = false;
        foreach (var r in Find("World_Geometry").GetComponentsInChildren<LineRenderer>(true)) if (r.name.StartsWith("Bronze_Roof") || r.name == "Sanctum_Inlay" || r.name.StartsWith("Symbol_")) r.enabled = false;
        foreach (Transform t in Find("World_Geometry/ART_C1_Revision/Revised_Drums")) if (t.name.StartsWith("Symbol_")) t.position = new Vector3(-17 + 3 * (t.name[7] - 'A') - 1.12f, .34f, 142.78f);
        foreach (var v in new[] { new Vector3(-18.6f, 0, 139.5f), new Vector3(-9.4f, 0, 139.5f), new Vector3(-19.4f, 0, 146.2f), new Vector3(-8.4f, 0, 146.2f), new Vector3(-10.6f, 0, 128.4f), new Vector3(-17.2f, 0, 130.2f), new Vector3(14.8f, 0, 60), new Vector3(20.2f, 0, 79.5f), new Vector3(-2.6f, 0, 16.6f), new Vector3(2.6f, 0, 16.6f), new Vector3(-2.9f, 0, 265.6f), new Vector3(2.9f, 0, 266.2f) }) { Put("StoneLamp", v); Glow("StoneLamp_Light", v + new Vector3(0, 1.5f, -.3f), "#FFB45E", 5.5f, 5); n++; }
        Put("Censer", new Vector3(-8.3f, 0, 138.2f)); Put("Stele_Sun", new Vector3(-6.6f, 0, 136.7f), 80, .7f); Put("Stele_Bird", new Vector3(-6.4f, 0, 140.6f), 100, .75f);
        // ---- Khu 4: gương, máy chiếu sen, tinh thể nhận
        foreach (var m in new[] { "Mirror_01", "Mirror_02" }) { string p = "Gameplay/Puzzle_Mirror_01/" + m; Hide(p); var t = Find(p); Put("MirrorBase", new Vector3(t.position.x, 0, t.position.z)); Put("MirrorFrame", t.position, t.eulerAngles.y, 1, t); }
        foreach (var r in Find("World_Geometry/ART_C1_Revision/Revised_Mirrors").GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false;
        Hide("Gameplay/Puzzle_Mirror_01/BeamSource"); Put("Pedestal_Tall", new Vector3(25, 0, 211)); Put("LotusEmitter", new Vector3(25, 1.04f, 211)); Hide("Gameplay/Puzzle_Mirror_01/Receiver"); Put("Receiver", new Vector3(30, 0, 220)); Glow("Receiver_Light", new Vector3(30, 1.9f, 219.5f), "#58D8FF", 7, 10);
        // ---- Khu 5: nền đền +1,8 m (hồ sơ: 6 bậc × 0,3), dời nguyên cụm đàn/tượng/điểm lưu lên nền
        Put("TempleTerrace", new Vector3(0, 0, 311)); Put("Temple", new Vector3(0, 0, 311)); Put("StatuePlinth", new Vector3(0, 1.8f, 310.9f)); Put("AltarRound", new Vector3(0, 1.8f, 307)); Put("Censer", new Vector3(-2.1f, 1.8f, 305.4f)); Put("Censer", new Vector3(2.1f, 1.8f, 305.4f));
        Lift("Gameplay/Zone_KimQuy/Altar_TrongDong", 1.8f); Lift("Gameplay/Zone_KimQuy/CP_KimQuy", 1.8f); Lift("Gameplay/Zone_KimQuy/ART_KimQuy_Ending", 2.48f); Hide("Gameplay/Zone_KimQuy/Altar_TrongDong", "RestoredDrum");
        var cr = Fresh("World_Geometry", "C12_Colliders"); SteleCamera(cr); Solid(cr, "Col_TempleTerrace", new Vector3(0, .9f, 309.6f), new Vector3(15.2f, 1.8f, 12)); float a = Mathf.Atan2(1.8f, 2.4f) * Mathf.Rad2Deg; Solid(cr, "Col_TempleStairs", new Vector3(0, .9f, 302.4f) + Quaternion.Euler(-a, 0, 0) * new Vector3(0, -.25f, 0), new Vector3(6.4f, .5f, 3.02f), Quaternion.Euler(-a, 0, 0));
        foreach (float x in new[] { -4.15f, 4.15f }) foreach (float z in new[] { 306.1f, 313.7f }) Solid(cr, "Col_TemplePost", new Vector3(x, 3.8f, z), new Vector3(.8f, 4, .8f));
        foreach (float x in new[] { -2.4f, 2.4f }) Solid(cr, "Col_RootGate", new Vector3(18.45f + x, 1.5f, 94.3f), new Vector3(.95f, 3, 1.1f));
        foreach (var q in new[] { new Vector3(17.6f, 0, 207.2f), new Vector3(17.2f, 0, 213.4f), new Vector3(18, 0, 219), new Vector3(36.2f, 0, 206.4f), new Vector3(36.8f, 0, 212.2f), new Vector3(36, 0, 218.2f) }) Solid(cr, "Col_CrystalIslet", q + Vector3.up * 1.2f, new Vector3(2.1f, 2.4f, 1.9f));
        Solid(cr, "Col_StatuePlinth", new Vector3(0, 2.1f, 310.9f), new Vector3(4.5f, .65f, 5.5f));
        foreach (var v in new[] { new Vector3(-12.6f, 0, 283), new Vector3(12.6f, 0, 283), new Vector3(-14.2f, 0, 293), new Vector3(13.6f, 0, 296.5f), new Vector3(-9.2f, 0, 303.0f), new Vector3(9.2f, 0, 303.0f) }) { Put("Brazier", v, 30); Solid(cr, "Col_Brazier", v + Vector3.up * .45f, new Vector3(.8f, .9f, .8f)); C34ArtLibrary.Fire(propRoot, v + Vector3.up * .8f, .8f); n++; }
        Hide("Gameplay/Zone_KimQuy/ChapterExit_C1/Portal"); var pt = Find("Gameplay/Zone_KimQuy/ChapterExit_C1/Portal"); Put("Gate_Exit", new Vector3(-6, 0, 300), 0, 1, pt);
        Glow("Temple_Warm", new Vector3(0, 5.6f, 304.6f), "#FFC070", 11, 22); n += 60;
    }

    static void Lift(string path, float y) { var t = Find(path); if (t) t.position = new Vector3(t.position.x, y, t.position.z); }
    static void Fragment(string path, string model)
    {
        var t = Find(path); if (!t) { Debug.LogWarning("Không thấy " + path); return; }
        foreach (var r in t.GetComponentsInChildren<MeshRenderer>(true)) if (!r.GetComponent<TMPro.TMP_Text>() && !PathOf(r.transform).Contains(Vis)) r.enabled = false;
        foreach (var r in t.GetComponentsInChildren<LineRenderer>(true)) r.enabled = false;
        Put(model, t.position + Vector3.up * .06f, 20, 1.15f, t);
    }

    static partial void Props2Impl(ref int n);
    static void Props2(ref int n) { Props2Impl(ref n); }
}
