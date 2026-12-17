using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Đấu trường trùm C1/C2 theo hồ sơ PDF: 6 trụ đá, vòng trống Ø22, ba cột đậu, cột gió, tường chặn, tượng Kim Quy, cánh cửa C2.
// Chỉ sửa phần liên quan, chạy lại được nhiều lần. Nếu chạy lại "Apply cave art to open scene" thì phải chạy lại mục này sau đó.
public static partial class C12CaveRework
{
    const string StatueDir = Art + "KimQuy/", StatuePf = "Assets/_Project/Prefabs/Chapter01_02/PF_TuongKimQuy.prefab";
    static readonly Vector3 Centre1 = new Vector3(0, 0, 288.5f), Centre2 = new Vector3(-6.25f, 18, 29);

    [MenuItem("Tools/Chapter 1-2/Boss ML/3. Install boss arena in open scene")]
    public static void ArenaMenu() { Debug.Log(InstallArena()); }

    public static string InstallArena()
    {
        string s = EditorSceneManager.GetActiveScene().name; if (Application.isPlaying || s != "02_HangLinhMach" && s != "03_GiengTroiChimLac") return "Chỉ dùng cho scene 02/03, ngoài Play Mode.";
        Importers(); C12EliteTraining.EnsureTag(); propRoot = GameObject.Find("World_Geometry/" + RootName + "/Props").transform; string r = C1 ? Arena1() : Arena2();
        r += " | " + C12CreatureSetup.Install(); var boss = Object.FindObjectsByType<BossBase>(FindObjectsInactive.Include).First(b => b is StoneGuardian || b is BossChimLac); C12EliteTraining.Brain(boss, false);
        Physics.SyncTransforms(); EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); return r;
    }

    static void Ser(Object o, System.Action<SerializedObject> f) { var s = new SerializedObject(o); f(s); s.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(o); }
    static float Flat(Vector3 a, Vector3 b) { return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z)); }
    static WorldStateStore World() { return Object.FindObjectsByType<WorldStateStore>(FindObjectsInactive.Include).First(); }

    // Dời một lò lửa cùng lửa và khối va chạm của nó.
    static int MoveBrazier(Vector3 from, Vector3 to)
    {
        int n = 0; foreach (var t in propRoot.Cast<Transform>().Concat(GameObject.Find("World_Geometry/C12_Colliders").transform.Cast<Transform>()).ToArray())
            if ((t.name == Vis + "Brazier" || t.name == "VFX_Fire" || t.name == "Col_Brazier") && Flat(t.position, from) < .35f && Mathf.Abs(t.position.y - from.y) < 2) { t.position += new Vector3(to.x - from.x, 0, to.z - from.z); n++; }
        return n;
    }

    // ------------------------------------------------------------------ Chương 1
    static string Arena1()
    {
        var log = new List<string>(); var root = Fresh("World_Geometry", "C12_BossArena");
        // cột cũ của khu 5 nhường chỗ cho 6 trụ theo hồ sơ
        int off = 0; foreach (var c in Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include).Where(c => c.name.StartsWith("Ancient_Pillar") || c.name.StartsWith("Sanctum_Pillar")))
        {
            var b = c.enabled ? c.bounds.center : c.transform.TransformPoint(c.center); if (b.z < 274 || b.z > 303.4f || Mathf.Abs(b.x) > 17.5f) continue; c.enabled = false; off++;
            foreach (Transform t in propRoot.Cast<Transform>().ToArray()) if (t.name.StartsWith(Vis + "Pillar_") && Flat(t.position, b) < .6f) Object.DestroyImmediate(t.gameObject);
        }
        string[] kind = { "A", "B", "C", "A", "B", "C" }; for (int i = 0; i < 6; i++)
        {
            var p = Centre1 + C12EliteTraining.Pillars[i]; Put("TruDa_" + kind[i], p, i * 60 + 15, 1, root, "TruDa_" + (i + 1)); var box = Solid(root, "Col_TruDa_" + (i + 1), p + Vector3.up * 2.5f, new Vector3(1.7f, 5, 1.7f)); box.gameObject.tag = C12EliteTraining.PillarTag;
        }
        log.Add("tắt " + off + " cột cũ, 6 trụ đá; lò lửa " + (MoveBrazier(new Vector3(-14.2f, 0, 293), new Vector3(-18.2f, 0, 295.2f)) + MoveBrazier(new Vector3(13.6f, 0, 296.5f), new Vector3(16.6f, 0, 298.2f))));
        // tường vô hình trước thềm thờ: mở khi Hộ Vệ bị hạ
        var wall = Solid(root, "Col_TruocThem", new Vector3(0, 2, 301.0f), new Vector3(15.4f, 4, .4f)); Ser(wall.gameObject.AddComponent<BossBarrier>(), s => s.FindProperty("worldState").objectReferenceValue = World());
        wall.gameObject.AddComponent<Unity.AI.Navigation.NavMeshModifier>().ignoreFromBuild = true;   // tường chỉ chặn tạm: không được cắt NavMesh lên thềm
        {   // bia cũ nằm trong vòng trống: dời về chân thềm, quay mặt ra sân, kéo theo thân bia và khối tránh camera
            var stele = Find("Gameplay/LoreSteles/Lore_C1_KimQuy"); var slab = stele.Find("Slab"); var old = slab.position; var to = new Vector3(-6.2f, old.y, 302.2f); float turn = 8 - slab.eulerAngles.y;
            var follow = propRoot.Cast<Transform>().Where(t => t.name == Vis + "Stele_Big" && Flat(t.position, old) < .6f).Concat(GameObject.Find("World_Geometry/C12_Colliders").transform.Cast<Transform>().Where(t => t.name == "Col_SteleCamera" && Flat(t.position, old) < .6f)).Concat(new[] { stele }).ToArray();
            foreach (var t in follow) { t.RotateAround(old, Vector3.up, turn); t.position += to - old; } log.Add("dời bia Kim Quy cùng " + (follow.Length - 1) + " phần hình");
        }
        var exit = Find("Gameplay/Zone_KimQuy/ChapterExit_C1"); exit.position = new Vector3(-12.2f, 0, 300.6f);
        Ser(Object.FindObjectsByType<StoneGuardian>(FindObjectsInactive.Include).First(), s => { s.FindProperty("arenaMin").vector3Value = new Vector3(-16.5f, 0, 277.4f); s.FindProperty("arenaMax").vector3Value = new Vector3(16.5f, 0, 300); s.FindProperty("displayName").stringValue = "Hộ vệ Đá"; });
        log.Add(Statue()); return string.Join("; ", log);
    }

    // ------------------------------------------------------------------ tượng Kim Quy
    static GameObject StatuePrefab()
    {
        foreach (string k in new[] { "D", "N", "M", "E" })
        {
            string p = StatueDir + "T_KimQuy_" + k + ".png"; var ti = (TextureImporter)AssetImporter.GetAtPath(p); ti.textureType = k == "N" ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = k == "D" || k == "E"; ti.maxTextureSize = 2048; ti.anisoLevel = 6; ti.textureCompression = TextureImporterCompression.CompressedHQ; ti.alphaSource = k == "M" ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None; ti.SaveAndReimport();
        }
        var m = New("M_KimQuy"); System.Func<string, Texture2D> Tx = k => AssetDatabase.LoadAssetAtPath<Texture2D>(StatueDir + "T_KimQuy_" + k + ".png"); m.SetColor("_BaseColor", Color.white); m.SetTexture("_BaseMap", Tx("D")); m.SetTexture("_BumpMap", Tx("N")); m.EnableKeyword("_NORMALMAP"); m.SetTexture("_MetallicGlossMap", Tx("M")); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1); m.SetTexture("_OcclusionMap", Tx("M")); m.SetFloat("_OcclusionStrength", .8f); m.EnableKeyword("_OCCLUSIONMAP"); Glow(m, Tx("E"), "#FFFFFF", 1.1f);
        var mi = (ModelImporter)AssetImporter.GetAtPath(StatueDir + "KimQuy.fbx"); mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.animationType = ModelImporterAnimationType.None; mi.importAnimation = mi.importCameras = mi.importLights = false; mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk; mi.isReadable = false; mi.SaveAndReimport();
        // Bản 2 theo hồ sơ C5: bốn khối mesh (mai, thân, đế, rêu và khe sáng), mỗi khối hai LOD; mai và thân dùng convex, đế dùng hộp.
        var root = new GameObject("PF_TuongKimQuy") { layer = 3 }; var lods = new[] { new List<Renderer>(), new List<Renderer>() }; foreach (var f in AssetDatabase.LoadAssetAtPath<GameObject>(StatueDir + "KimQuy.fbx").GetComponentsInChildren<MeshFilter>())
        {
            int l = f.name.EndsWith("_LOD1") ? 1 : 0; var g = new GameObject(f.name) { layer = 3 }; g.transform.SetParent(root.transform, false); g.transform.localRotation = f.transform.rotation; g.transform.localScale = f.transform.lossyScale; g.AddComponent<MeshFilter>().sharedMesh = f.sharedMesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.lightProbeUsage = LightProbeUsage.Off; lods[l].Add(r);
            if (f.name == "Carapace_LOD1" || f.name == "Body_LOD1") { var mc = g.AddComponent<MeshCollider>(); mc.sharedMesh = f.sharedMesh; mc.convex = true; }
        }
        var box = root.AddComponent<BoxCollider>(); box.center = Vector3.up * .55f; box.size = new Vector3(2.8f, 1.1f, 3.8f);
        var lg = root.AddComponent<LODGroup>(); lg.SetLODs(new[] { new LOD(.14f, lods[0].ToArray()), new LOD(.006f, lods[1].ToArray()) }); lg.RecalculateBounds(); var pf = PrefabUtility.SaveAsPrefabAsset(root, StatuePf); Object.DestroyImmediate(root); return pf;
    }

    internal static string Statue()
    {
        var pf = StatuePrefab(); var host = Find("Gameplay/Zone_KimQuy/ART_KimQuy_Ending"); Hide("Gameplay/Zone_KimQuy/ART_KimQuy_Ending"); foreach (var g in host.GetComponentsInChildren<LODGroup>(true)) if (!g.name.StartsWith(Vis)) g.enabled = false;
        var old = host.Find(Vis + "TuongKimQuy"); if (old) Object.DestroyImmediate(old.gameObject); var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, host); go.name = Vis + "TuongKimQuy"; go.transform.SetPositionAndRotation(new Vector3(0, 1.8f, 310.95f), Quaternion.Euler(0, 180, 0)); var l = host.lossyScale; go.transform.localScale = new Vector3(1 / l.x, 1 / l.y, 1 / l.z);
        foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.enabled = true; var b = host.GetComponent<BoxCollider>(); if (b) b.enabled = false;
        // Đế mới cao 1,1 m đứng thẳng trên thềm: bỏ bệ cũ; bệ phục dựng trống nâng lên đúng 1,1 m.
        foreach (Transform t in propRoot.Cast<Transform>().ToArray()) if (t.name == Vis + "StatuePlinth") Object.DestroyImmediate(t.gameObject); else if (t.name == Vis + "AltarRound") t.localScale = new Vector3(1, 1.1f, 1);
        var plinth = GameObject.Find("World_Geometry/C12_Colliders").transform.Find("Col_StatuePlinth"); if (plinth) Object.DestroyImmediate(plinth.gameObject); var drum = Find("Gameplay/Zone_KimQuy/Altar_TrongDong/RestoredDrum"); drum.position = new Vector3(drum.position.x, 3.2f, drum.position.z);
        return "tượng Kim Quy mới";
    }

    // ------------------------------------------------------------------ Chương 2
    static string Arena2()
    {
        var log = new List<string>(); var root = Fresh("World_Geometry", "C12_BossArena"); var room = Find("World_Geometry/Room_P5_DinhTo");
        // ba cột đậu 0/120/240°, tâm R 7,5 m, cao 4,2 m
        foreach (Transform t in propRoot.Cast<Transform>().ToArray()) if (t.name == Vis + "PerchColumn") Object.DestroyImmediate(t.gameObject);
        var boss = Object.FindObjectsByType<BossChimLac>(FindObjectsInactive.Include).First(); var tops = new SerializedObject(boss).FindProperty("perchTops");
        for (int i = 0; i < 3; i++)
        {
            var p = Centre2 + Quaternion.Euler(0, i * 120, 0) * Vector3.forward * 7.5f; var c = room.Find("Perch_" + (i + 1)); c.position = p + Vector3.up * 2.1f; var box = c.GetComponent<BoxCollider>(); box.center = Vector3.zero; Vector3 l = c.lossyScale; box.size = new Vector3(1.45f / l.x, 4.2f / l.y, 1.45f / l.z); c.gameObject.tag = C12EliteTraining.PillarTag; EditorUtility.SetDirty(c.gameObject); EditorUtility.SetDirty(box);
            Put("PerchColumn42", p, i * 120, 1, root, "PerchColumn42_" + (i + 1)); var top = (Transform)tops.GetArrayElementAtIndex(i).objectReferenceValue; top.position = p + Vector3.up * 4.2f; EditorUtility.SetDirty(top);
        }
        boss.transform.position = Centre2 + new Vector3(0, 4.25f, 7.5f);
        Ser(boss, s => { s.FindProperty("floorY").floatValue = 18; var c = (Transform)s.FindProperty("arenaCenter").objectReferenceValue; if (c) { c.position = Centre2; EditorUtility.SetDirty(c); } });
        // cột gió giữa sân R 2,5 m, nâng tới +5 m
        var w = Find("Gameplay/WindColumn_Arena").GetComponent<WindColumn>(); w.transform.position = Centre2; var cap = w.GetComponent<CapsuleCollider>(); cap.radius = 2.5f; cap.height = Mathf.Max(cap.height, 7.5f); EditorUtility.SetDirty(cap); Ser(w, s => s.FindProperty("hoverTopY").floatValue = 23);
        foreach (Transform t in w.transform.Find("Visual").Cast<Transform>().ToArray()) if (t.name.StartsWith(Vis + "Funnel")) Object.DestroyImmediate(t.gameObject); Funnel(w, 2.5f); foreach (var pr in w.GetComponentsInChildren<ParticleSystemRenderer>(true)) if (pr.name.StartsWith(Vis + "Funnel")) pr.sharedMaterial = Thin(); foreach (Transform t in propRoot) if (t.name == Vis + "WindVent_Big") t.localScale = new Vector3(1.32f, 1, 1.32f);
        // lò lửa ra sát rìa, không chắn chỗ né
        MoveBrazier(new Vector3(-12.6f, 0, 35.3f) + Vector3.up * 18, new Vector3(-12.85f, 0, 34.9f)); log.Add("3 cột đậu, cột gió R2,5"); log.Add(ArenaDoor()); log.Add(Throwers()); return string.Join("; ", log);
    }

    // Lốc gió của đấu trường mỏng hơn: An đứng trong cột vẫn thấy rõ chim để rọi đèn.
    static Material Thin()
    {
        var m = New("M12_WindRibbon_Arena", "Universal Render Pipeline/Unlit"); m.CopyPropertiesFromMaterial(Mat("M12_WindRibbon")); m.shaderKeywords = Mat("M12_WindRibbon").shaderKeywords; var c = m.GetColor("_BaseColor"); c.a = .02f; m.SetColor("_BaseColor", c); EditorUtility.SetDirty(m); return m;
    }

    // Cánh cửa mới phải nằm dưới hai bản lề mà DoubleLeafGate xoay; tấm cũ chỉ tắt hình.
    static string ArenaDoor()
    {
        string dg = "Gameplay/Door_C2_Arena/Door/VIS_DoubleGate/"; int n = 0;
        foreach (var s in new[] { "Left", "Right" })
        {
            var hinge = Find(dg + "Leaf_" + s); string name = s == "Left" ? "ArenaLeaf_L" : "ArenaLeaf_R"; foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t => t.name == Vis + name).ToArray()) Object.DestroyImmediate(t.gameObject);
            Off(dg + "Leaf_" + s); if (Put(name, new Vector3(3.75f, 18, 29), -90, 1, hinge)) n++;
        }
        Off("Gameplay/Door_C2_Arena/Door/VIS_C2_Art"); return n + " cánh cửa gắn bản lề";
    }

    // Hắc Ảnh Ném bên phải đứng lệch ra mép trong của gờ để thấy ngay từ đầu cầu.
    static string Throwers()
    {
        var r = Find("Gameplay/Enemies/HacAnhNem_R"); r.position = new Vector3(24.25f, 21, 33.75f); var l = Find("Gameplay/Enemies/HacAnhNem_L"); l.position = new Vector3(24.25f, 21, 24.25f); return "dời Hắc Ảnh Ném";
    }
}
