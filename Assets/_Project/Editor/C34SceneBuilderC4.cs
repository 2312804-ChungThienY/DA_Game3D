using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static C34ArtLibrary;
using static C34SceneBuilder;

// Scene 05_SongNgamThuyTinh: 5 phòng theo tọa độ spec C4 + mô tả PDF §4.
// Chỉ dựng hình và collider; Chapter04GameplaySetup gắn cơ chế nước, địch, trùm lên trên.
// Mức nước Cao dừng ngay dưới mép bờ (−0,1): An không bơi nên nước cao hơn bờ sẽ không lên bè được.
public static class C34SceneBuilderC4
{
    const string Wall = "C4_Wall_Flooded_2x4";
    static readonly string[] Rocks = { "CaveRock_Wet" };

    // ------------------------------------------------------------------ helper riêng của C4
    static GameObject Water(string name, Transform parent, float x0, float x1, float z0, float z1, float y, string mat = "M34_Water_C4")
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Plane);
        go.name = name;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3((x0 + x1) / 2, y, (z0 + z1) / 2);
        go.transform.localScale = new Vector3((x1 - x0) / 10f, 1, (z1 - z0) / 10f);
        go.layer = LayerMask.NameToLayer("Water");
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = M(mat);
        r.shadowCastingMode = ShadowCastingMode.Off;
        return go;
    }

    // Dốc có hình + collider, mặt trên đi từ low tới high.
    static void RampBlock(string name, Transform parent, Vector3 low, Vector3 high, float width, string mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        Vector3 d = high - low;
        go.transform.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        go.transform.position = (low + high) * 0.5f - go.transform.up * 0.3f;
        go.transform.localScale = new Vector3(width, 0.6f, d.magnitude);
        go.GetComponent<Renderer>().sharedMaterial = M(mat);
        go.layer = LayerMask.NameToLayer("Environment");
        // gờ ngang chống trượt: cho mắt đọc được độ dốc
        int n = Mathf.RoundToInt(d.magnitude / 0.6f);
        for (int i = 0; i < n; i++)
        {
            var b = Block("Cleat", parent, Vector3.zero, new Vector3(width * 0.92f, 0.05f, 0.14f), "M34_WeatheredLime", false);
            b.transform.position = Vector3.Lerp(low, high, (i + 0.5f) / n) + go.transform.up * 0.01f;
            b.transform.rotation = go.transform.rotation;
        }
    }

    static void Ceiling(Transform parent, float x0, float x1, float z0, float z1, float y, int stalactites, int seed)
    {
        var rnd = new System.Random(seed);
        for (int i = 0; i < stalactites; i++)
        {
            var p = new Vector3(Mathf.Lerp(x0, x1, (float)rnd.NextDouble()), y + (float)rnd.NextDouble() * 0.8f, Mathf.Lerp(z0, z1, (float)rnd.NextDouble()));
            Place("C4_Stalactite", parent, p, (float)rnd.NextDouble() * 360f, 0.9f + (float)rnd.NextDouble() * 1.1f);
        }
    }

    static void Crystals(Transform parent, Transform lights, params Vector3[] at)
    {
        for (int i = 0; i < at.Length; i++)
        {
            Place("C4_CrystalCluster", parent, at[i], i * 73f, 0.9f + 0.25f * (i % 3));
            PointLight("Light_Crystal", lights, at[i] + Vector3.up * 0.8f, "#B82E7A", 4.5f, 1.8f);
        }
    }

    static void Drips(Transform parent, float x0, float x1, float z0, float z1, float y)
    {
        Particles("VFX_Drips", parent, new Vector3((x0 + x1) / 2, y, (z0 + z1) / 2), ParticleMat("M34_FX_Drip", "#BFF6F5", true, 0.55f), 9, 1.4f, 0.1f, 0.05f,
            new Color(0.75f, 0.97f, 0.96f, 0.8f), new Color(0.5f, 0.9f, 0.95f, 0.5f), ParticleSystemShapeType.Box, gravity: 1f, euler: Vector3.zero,
            box: new Vector3(x1 - x0, 0.1f, z1 - z0), max: 40, stretch: true, sizeEnd: 1f);
    }

    static Texture2D Caustic()
    {
        string p = $"{TexDir}/T_C34_Caustic.png";
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        if (t) return t;
        Folder(TexDir);
        const int N = 256, K = 26;
        var rnd = new System.Random(7);
        var pts = Enumerable.Range(0, K).Select(_ => new Vector2((float)rnd.NextDouble(), (float)rnd.NextDouble())).ToArray();
        t = new Texture2D(N, N, TextureFormat.RGBA32, false);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                var q = new Vector2((x + 0.5f) / N, (y + 0.5f) / N);
                q += 0.025f * new Vector2(Mathf.Sin(q.y * 4 * Mathf.PI), Mathf.Sin(q.x * 4 * Mathf.PI));
                float a = 9, b = 9;
                foreach (var s in pts)
                {
                    float dx = Mathf.Abs(q.x - s.x), dy = Mathf.Abs(q.y - s.y);
                    dx = Mathf.Min(dx, 1 - dx); dy = Mathf.Min(dy, 1 - dy);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d < a) { b = a; a = d; } else if (d < b) b = d;
                }
                float e = Mathf.Pow(1 - Mathf.Clamp01((b - a) / 0.07f), 3f);
                float edge = Mathf.Clamp01((0.5f - Vector2.Distance(new Vector2((x + 0.5f) / N, (y + 0.5f) / N), Vector2.one * 0.5f)) * 8f);
                float v = (0.12f + 0.88f * e) * edge;
                t.SetPixel(x, y, new Color(v, v, v, v));
            }
        File.WriteAllBytes(p, t.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(p);
        var ti = (TextureImporter)AssetImporter.GetAtPath(p);
        ti.wrapMode = TextureWrapMode.Clamp; ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    static void CausticSpot(Transform lights, Vector3 from, Vector3 to, float angle, float intensity)
        => SpotLight("Light_Caustic", lights, from, to, "#5CE6E8", Vector3.Distance(from, to) + 4f, angle, intensity, false, Caustic());

    // Vành khăn đặc (lối vòng P5): tâm ở gốc, lưu thành mesh asset.
    static GameObject Ring(string name, Transform parent, Vector3 center, float r0, float r1, float y0, float y1, string mat, bool collider)
    {
        Folder(SettingsDir);
        string path = $"{SettingsDir}/Mesh_{name}.asset";
        const int S = 48;
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
        {
            int i = v.Count;
            v.AddRange(new[] { a, b, c, d }); uv.AddRange(new[] { ua, ub, uc, ud });
            tri.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
        }
        Vector3 P(int s, float r, float y) { float a = 2 * Mathf.PI * s / S; return new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r); }
        Vector2 Top(Vector3 p) => new Vector2(p.x, p.z) / 2f;
        for (int s = 0; s < S; s++)
        {
            Vector3 a = P(s, r0, y1), b = P(s + 1, r0, y1), c = P(s + 1, r1, y1), d = P(s, r1, y1);
            Quad(a, b, c, d, Top(a), Top(b), Top(c), Top(d));
            float u0 = 2 * Mathf.PI * s / S, u1 = 2 * Mathf.PI * (s + 1) / S;
            if (r0 > 0.01f) Quad(P(s, r0, y0), P(s + 1, r0, y0), P(s + 1, r0, y1), P(s, r0, y1), new Vector2(u0 * r0, y0) / 2, new Vector2(u1 * r0, y0) / 2, new Vector2(u1 * r0, y1) / 2, new Vector2(u0 * r0, y1) / 2);
            Quad(P(s + 1, r1, y0), P(s, r1, y0), P(s, r1, y1), P(s + 1, r1, y1), new Vector2(u1 * r1, y0) / 2, new Vector2(u0 * r1, y0) / 2, new Vector2(u0 * r1, y1) / 2, new Vector2(u1 * r1, y1) / 2);
        }
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool fresh = !mesh;
        if (fresh) mesh = new Mesh();
        mesh.Clear();
        mesh.name = "Mesh_" + name;
        mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0);
        mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
        if (fresh) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(parent, false);
        go.transform.position = center;
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial = M(mat);
        go.layer = LayerMask.NameToLayer("Environment");
        if (collider) go.AddComponent<MeshCollider>().sharedMesh = mesh;
        return go;
    }

    static void ReverseFall(Transform parent, Transform lights, Vector3 at, float height)
    {
        var g = Group("VFX_ReverseFall", parent).transform;
        g.position = at;
        var sheet = ParticleMat("M34_FX_ReverseFall", "#3CE3E6", true, 0.5f);
        Particles("Sheet", g, at, sheet, 60, height / 3.4f, 3.4f, 0.55f, new Color(0.35f, 0.9f, 0.95f, 0.5f), new Color(0.7f, 0.35f, 0.85f, 0.35f), radius: 0.5f, angle: 1.5f, max: 260, stretch: true, sizeEnd: 0.7f);
        Particles("Motes", g, at, ParticleMat("M34_FX_WaterMote", "#BFF6F5", true, 1f), 22, height / 2.2f, 2.2f, 0.11f, new Color(0.8f, 1f, 1f, 1f), new Color(0.8f, 0.5f, 1f, 0.8f), radius: 0.8f, angle: 4f, max: 120, sizeEnd: 0.4f);
        Particles("Foam", g, at, ParticleMat("M34_FX_Foam", "#CFF8F6", false, 0.35f), 12, 1.2f, 0.5f, 0.8f, new Color(0.8f, 0.97f, 0.96f, 0.4f), new Color(0.5f, 0.9f, 0.95f, 0f), radius: 0.8f, angle: 50f, max: 30, sizeEnd: 1.6f);
        PointLight("Light_ReverseFall", lights, at + Vector3.up * 1.6f, "#3CE3E6", 7f, 2.4f);
    }

    static GameObject Shrine(Transform props, Transform lights, Vector3 pos, float yaw, string name, bool petals)
    {
        var s = Place("C4_WaterShrine", props, pos, yaw, 1f, name, false);
        foreach (Transform t in s.transform) if (t.name.Contains("Petal")) t.gameObject.SetActive(petals);
        PointLight("Light_" + name, lights, pos + Vector3.up * 1.05f, "#3CE3E6", 5f, 2.2f);
        return s;
    }

    // ================================================================== CHƯƠNG 4
    public static void Build()
    {
        OpenOrCreate(C4Scene);
        var world = Root("World_Geometry", "C34_C4_World");
        var props = Root("Gameplay", "C34_C4_Props");
        var lights = Root("Lighting", "C34_C4_Lights");
        KeepOut.Clear();
        Keep(-8, -2.5f, -8, 8, 4, 8); Keep(-8, 0, 8, -5.5f, 4, 10); Keep(-7, -2, 10, 7, 4.5f, 28); Keep(-3, 0, 28, 3, 4, 32);
        Keep(-7, -3, 32, 7, 6, 46); Keep(1.5f, 5, 37, 8, 8.4f, 46); Keep(-12, -3, 38, -7, 0.5f, 43); Keep(-4, 0, 46, 4, 4, 50); Keep(-6, -2, 50, 6, 5, 74);
        Keep(-2, 0, 74, 2, 4, 77); Keep(-7.2f, -3, 78.8f, 7.2f, 8, 93.2f); Keep(-10, 0, 82, 10, 7, 90); Keep(-4, 0, 76, 4, 7, 96); Keep(-5.5f, 0, 97, 5.5f, 7.5f, 104);
        P1(world, props, lights);
        P2(world, props, lights);
        P3(world, props, lights);
        P4(world, props, lights);
        P5(world, props, lights);

        foreach (var f in new[] { new Vector3(0, 3.8f, -4), new Vector3(1, 3.8f, 4), new Vector3(0, 4.2f, 12), new Vector3(0, 4.2f, 20), new Vector3(0, 4.2f, 26), new Vector3(0, 3f, 30.5f), new Vector3(-2, 4.5f, 37), new Vector3(-2, 4.5f, 43), new Vector3(0, 3f, 48), new Vector3(-3, 4.5f, 54), new Vector3(-3, 4.5f, 61), new Vector3(0, 4f, 70), new Vector3(-6, 5, 81), new Vector3(6, 5, 81), new Vector3(-6, 5, 91), new Vector3(6, 5, 91), new Vector3(0, 4, 99.5f) })
            PointLight("Light_RoomFill", lights, f, "#7FB7C9", 14, 8f);

        KillZone(new Vector3(0, -14, 48), new Vector3(44, 4, 140));
        var spawn = BuilderUtil.FindInScene("Spawn_Default").transform;
        spawn.position = new Vector3(0, 0.2f, -6f);
        AnSpeedOverride(spawn.position);
        ApplyLighting("#16202C", false, "#111E28", 0, 0, 0.022f, "#8FC4D8", 0.45f, new Vector3(68, 160, 0));
        ChapterVolume("VP_C4_SongNgam", 1.1f, 0.9f, "#E4F4FF", 4f, 12f, 0.3f, 1.2f);
        C34Hud.Install(4);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Log("C4 built: " + C4Scene);
    }

    // ---------------- P1 Bến Ngầm: X −8..8, Z −8..8; hồ Z 0..8 đáy −2,5; mực mặc định Thấp −2,3
    static void P1(Transform world, Transform props, Transform lights)
    {
        var r = Group("Room_P1_BenNgam", world).transform;
        Solid("Floor_Shore", r, new Vector3(-8, -3.5f, -8), new Vector3(8, 0, 0));
        Block("Slab_Shore", r, new Vector3(-8.45f, -0.35f, -8), new Vector3(8.45f, -0.02f, 0), "M34_DarkLime", false);
        FloorTiles(r, -8, 8, -8, 0, 0, 51, null, "C3_FloorTile_2x2", null);
        Block("Quay_Face", r, new Vector3(-8, -2.5f, -0.3f), new Vector3(8, -0.3f, 0.02f), "M34_WetStone", false);
        Block("LakeBed", r, new Vector3(-8, -3.5f, 0), new Vector3(8, -2.5f, 8), "M34_LakeBed");
        Scatter(r, "Rubble", 7, -5, 7.5f, 0.8f, 7.5f, -2.5f, 52, 0.6f, 1.2f);
        Scatter(r, "C4_GlowMoss", 8, -7.5f, 7.5f, 0.5f, 7.6f, -2.48f, 53, 0.7f, 1.3f);
        Water("Water_P1", r, -8, 8, 0, 8, -2.3f);
        // lối men vách tây sang P2 (rộng 2,5 m)
        Block("Ledge_West", r, new Vector3(-8, -3.5f, 0), new Vector3(-5.5f, -0.02f, 10), "M34_DarkLime");
        for (int k = 0; k < 5; k++) Place("C3_FloorTile_2x2", r, new Vector3(-6.75f, 0, 1 + 2 * k), 90 * k).transform.localScale = new Vector3(1.25f, 1, 1);
        // dốc leo ra khi nước Thấp
        RampBlock("Ramp_P1", r, new Vector3(-2.6f, -2.5f, 6f), new Vector3(-2.6f, 0, 0.2f), 1.5f, "M34_DarkLime");
        // đảo đá
        Block("Islet_P1", r, new Vector3(3, -2.5f, 5), new Vector3(7, 0.48f, 8), "M34_WetStone");
        for (int k = 0; k < 2; k++) Place("C3_FloorTile_2x2", r, new Vector3(4 + 2 * k, 0.5f, 6.5f), 90 * k).transform.localScale = new Vector3(1, 1, 1.5f);
        foreach (var p in new[] { new Vector3(3, -1.2f, 5.2f), new Vector3(7, -1.4f, 5.1f), new Vector3(5, -1.8f, 4.9f) }) Place("CaveRock_Wet", r, p, p.x * 40, 0.9f);
        // tường + vỏ hang thấp
        WallLine(r, Wall, new Vector3(-8, 0, -8.3f), new Vector3(8, 0, -8.3f), 1, 0);
        WallLine(r, Wall, new Vector3(-8.3f, 0, -8), new Vector3(-8.3f, 0, 10), 1, 90);
        WallLine(r, Wall, new Vector3(8.3f, 0, -8), new Vector3(8.3f, 0, 0), 1, -90);
        WallLine(r, Wall, new Vector3(8.3f, -2.6f, 0), new Vector3(8.3f, -2.6f, 8), 2, -90);
        WallLine(r, Wall, new Vector3(-5.5f, -2.6f, 8.3f), new Vector3(8, -2.6f, 8.3f), 2, 180);
        Solid("Wall_S", r, new Vector3(-8.6f, -3, -8.6f), new Vector3(8.6f, 7, -8));
        Solid("Wall_W", r, new Vector3(-8.6f, -3, -8.6f), new Vector3(-8, 7, 10));
        Solid("Wall_E", r, new Vector3(8, -3, -8.6f), new Vector3(8.6f, 7, 8.6f));
        Solid("Wall_N", r, new Vector3(-5.5f, -3, 8), new Vector3(8.6f, 7, 8.6f));
        var tide = Place("C4_TideMarks", r, new Vector3(1.4f, 0, 7.93f), 180, 1f, "TideMarks_N");
        tide.transform.localScale = new Vector3(1.6f, 1, 1);
        Place("C4_TideMarks", r, new Vector3(7.93f, 0, 3.4f), -90, 1f, "TideMarks_E");
        CaveShell(r, -8.5f, 8.5f, -8.5f, 8.6f, -1, 4.5f, 7.2f, Rocks, 54);
        Ceiling(r, -7, 7, -7, 8, 6.8f, 16, 55);
        Crystals(r, lights, new Vector3(7.2f, 0, -6.8f), new Vector3(-7.3f, 0, -2.6f), new Vector3(-1.6f, -2.5f, 7.3f), new Vector3(7.2f, -2.5f, 2.2f));
        Scatter(r, "C4_GlowMoss", 12, -7.7f, 7.7f, -7.7f, -0.3f, 0, 56, 0.6f, 1.2f, p => Mathf.Abs(p.x) < 6.4f && p.z > -6.8f && p.z < -0.8f);
        Place("C4_DugoutBoat", props, new Vector3(4.6f, 0.02f, -3.2f), 62, 1f, "Boat_DugoutWreck").transform.rotation = Quaternion.Euler(0, 62, 9);
        Campfire(props, new Vector3(-5.2f, 0, -5.6f), "CP_C4_Start");
        Pedestal(props, new Vector3(0, 0, -3));
        Relic("C4_NgocNuoc", props, new Vector3(0, 1.62f, -3), 180, "#3CE3E6", 1.3f).name = "Pickup_NgocNuoc";
        Shrine(props, lights, new Vector3(-4, 0, -1), 0, "Shrine_P1", false);
        Place("C4_Raft_3x3", props, new Vector3(0, -2.3f, 3.5f), 0, 1, "Raft_P1", false);
        QuizPed(props, new Vector3(5.9f, 0.5f, 7.1f), 180, "QuizPedestal_C4_P1");
        Relic("C4_VanhSong_Frags", props, new Vector3(5.9f, 1.95f, 7.1f), 0, "#3CE3E6").name = "Fragment_VanhSong_1_Display";
        Stele(props, new Vector3(7.2f, 0, -2.4f), -90, "Lore_C4_P1");
        Herb(props, new Vector3(-7.45f, 0.35f, 6.4f), true, "Pickup_c4_linh_chi_01");
        Herb(props, new Vector3(2.4f, 0.35f, -7), false, "Pickup_c4_la_cam_01");
        Drips(r, -7, 7, 0, 8, 6f);
        CausticSpot(lights, new Vector3(1, -1.6f, 4), new Vector3(1.5f, 4f, 8), 120, 5f);
        CausticSpot(lights, new Vector3(0, 6.5f, 1), new Vector3(0, -2.4f, 4.5f), 85, 7f);
        PointLight("Light_P1_Lake", lights, new Vector3(0, -1, 4.5f), "#27A89E", 8, 2f);
    }

    // ---------------- P2 Hồ Cửa Van: X −7..7, Z 10..28; đáy −2; mực mặc định Giữa −0,5
    static void P2(Transform world, Transform props, Transform lights)
    {
        var r = Group("Room_P2_HoCuaVan", world).transform;
        Solid("Floor_South", r, new Vector3(-7, -3, 10), new Vector3(7, 0, 14));
        Solid("Floor_North", r, new Vector3(-7, -3, 26), new Vector3(7, 0, 32));
        Block("Slab_S", r, new Vector3(-7.45f, -0.35f, 10), new Vector3(7.45f, -0.02f, 14), "M34_DarkLime", false);
        Block("Slab_N", r, new Vector3(-7.45f, -0.35f, 26), new Vector3(7.45f, -0.02f, 28.5f), "M34_DarkLime", false);
        FloorTiles(r, -7, 7, 10, 14, 0, 61, null, "C3_FloorTile_2x2", null);
        FloorTiles(r, -7, 7, 26, 28, 0, 62, null, "C3_FloorTile_2x2", null);
        Block("Face_S", r, new Vector3(-7, -2, 13.7f), new Vector3(7, -0.3f, 14.02f), "M34_WetStone", false);
        Block("Face_N", r, new Vector3(-7, -2, 25.98f), new Vector3(7, -0.3f, 26.3f), "M34_WetStone", false);
        Block("LakeBed", r, new Vector3(-7, -3, 14), new Vector3(7, -2, 26), "M34_LakeBed");
        Scatter(r, "Rubble", 12, -6.4f, 6.4f, 15, 25.4f, -2, 63, 0.5f, 1f, p => Mathf.Abs(p.x + 3) < 1.6f && p.z < 17 || Mathf.Abs(p.x - 3.2f) < 2 && Mathf.Abs(p.z - 18.5f) < 2);
        Scatter(r, "C4_GlowMoss", 10, -6.6f, 6.6f, 14.5f, 25.5f, -1.98f, 64, 0.7f, 1.2f);
        Water("Water_P2", r, -7, 7, 14, 26, -0.5f);
        // bậc đá quanh hồ (một nấc sát nước)
        Block("Step_W", r, new Vector3(-7, -2, 22.4f), new Vector3(-6.2f, -0.35f, 26), "M34_DarkLime");
        Block("Step_E", r, new Vector3(6.2f, -2, 14), new Vector3(7, -0.35f, 17.6f), "M34_DarkLime");
        // bệ cần gạt A
        Block("Plat_LeverA", r, new Vector3(5, -2, 18), new Vector3(7, 1.08f, 21), "M34_DarkLime");
        Place("C3_FloorTile_2x2", r, new Vector3(6, 1.1f, 19.5f), 0).transform.localScale = new Vector3(1, 1, 1.5f);
        Place("C4_Lever", props, new Vector3(6.1f, 1.1f, 19.6f), -90, 1, "Lever_A", false);
        // hốc cần gạt B dưới đáy
        Block("Niche_B_Roof", r, new Vector3(-7, 0.4f, 19.8f), new Vector3(-5, 0.8f, 22.2f), "M34_DarkLime");
        Block("Niche_B_S", r, new Vector3(-7, -2, 19.6f), new Vector3(-5.2f, 0.4f, 20), "M34_DarkLime");
        Block("Niche_B_N", r, new Vector3(-7, -2, 22), new Vector3(-5.2f, 0.4f, 22.4f), "M34_DarkLime");
        Place("C4_Lever", props, new Vector3(-6.2f, -2, 21), 90, 1, "Lever_B", false);
        PointLight("Light_LeverB", lights, new Vector3(-5.8f, -1.2f, 21), "#27A89E", 4, 2.2f);
        Place("C3_RuneTile_2x2", props, new Vector3(-3, -2, 15), 0, 1, "Tile_P2_1", false);
        Place("C4_Raft_3x3", props, new Vector3(3.2f, -0.5f, 18.5f), 0, 1, "Raft_P2", false);
        Place("C4_Raft_3x3", props, new Vector3(3.2f, -0.5f, 23.6f), 0, 1, "Raft_P2_2", false);   // nối sang bờ bắc
        Place("C4_SluiceGate", props, new Vector3(0, 0, 28.2f), 180, 1, "Gate_P2", false);
        foreach (int s in new[] { -1, 1 })   // nước rỉ qua khe van
            Particles("VFX_GateLeak", props, new Vector3(s * 2.2f, 2.6f, 27.85f), ParticleMat("M34_FX_Drip", "#BFF6F5", true, 0.55f), 26, 0.8f, 0.3f, 0.09f,
                new Color(0.75f, 0.97f, 0.96f, 0.7f), new Color(0.5f, 0.9f, 0.95f, 0.3f), gravity: 0.9f, euler: new Vector3(0, 180, 0), radius: 0.05f, angle: 10, max: 40, stretch: true, sizeEnd: 1f);
        // tường
        WallLine(r, Wall, new Vector3(-7.3f, -2, 14), new Vector3(-7.3f, -2, 26), 2, 90);
        WallLine(r, Wall, new Vector3(7.3f, -2, 14), new Vector3(7.3f, -2, 26), 2, -90);
        WallLine(r, Wall, new Vector3(-7.3f, 0, 10), new Vector3(-7.3f, 0, 14), 1, 90);
        WallLine(r, Wall, new Vector3(7.3f, 0, 10), new Vector3(7.3f, 0, 14), 1, -90);
        WallLine(r, Wall, new Vector3(-7.3f, 0, 26), new Vector3(-7.3f, 0, 28), 1, 90);
        WallLine(r, Wall, new Vector3(7.3f, 0, 26), new Vector3(7.3f, 0, 28), 1, -90);
        WallLine(r, Wall, new Vector3(-5.4f, 0, 9.7f), new Vector3(7, 0, 9.7f), 1, 0);
        WallLine(r, Wall, new Vector3(-7, 0, 28.3f), new Vector3(-3, 0, 28.3f), 1, 180);
        WallLine(r, Wall, new Vector3(3, 0, 28.3f), new Vector3(7, 0, 28.3f), 1, 180);
        Solid("Wall_W", r, new Vector3(-7.6f, -3, 9.4f), new Vector3(-7, 7, 28.6f));
        Solid("Wall_E", r, new Vector3(7, -3, 9.4f), new Vector3(7.6f, 7, 28.6f));
        Solid("Wall_S", r, new Vector3(-5.5f, -3, 9.4f), new Vector3(7.6f, 7, 10));
        Solid("Wall_NW", r, new Vector3(-7.6f, 0, 28), new Vector3(-3, 7, 28.6f));
        Solid("Wall_NE", r, new Vector3(3, 0, 28), new Vector3(7.6f, 7, 28.6f));
        Solid("Wall_NTop", r, new Vector3(-3, 5, 28), new Vector3(3, 7, 28.6f));
        // hốc sau cổng → P3
        Block("Slab_Link", r, new Vector3(-3.45f, -0.35f, 28.5f), new Vector3(3.45f, -0.02f, 32), "M34_DarkLime", false);
        FloorTiles(r, -3, 3, 28.6f, 32.6f, 0, 65, (i, j) => j == 1, "C3_FloorTile_2x2", null);
        WallLine(r, Wall, new Vector3(-3.3f, 0, 28.6f), new Vector3(-3.3f, 0, 32), 1, 90);
        WallLine(r, Wall, new Vector3(3.3f, 0, 28.6f), new Vector3(3.3f, 0, 32), 1, -90);
        Solid("Link_W", r, new Vector3(-3.6f, 0, 28.6f), new Vector3(-3, 7, 32));
        Solid("Link_E", r, new Vector3(3, 0, 28.6f), new Vector3(3.6f, 7, 32));
        QuizPed(props, new Vector3(2.2f, 0, 30.6f), -90, "QuizPedestal_C4_P2");
        Relic("C4_VanhSong_Frags", props, new Vector3(2.2f, 1.45f, 30.6f), 0, "#3CE3E6").name = "Fragment_VanhSong_2_Display";
        Shrine(props, lights, new Vector3(1.2f, 0, 12), 0, "Shrine_P2", false);
        Stele(props, new Vector3(6.2f, 0, 12), -90, "Lore_C4_P2");
        Herb(props, new Vector3(-6.2f, 0.35f, 27.2f), false, "Pickup_c4_la_cam_02");
        Herb(props, new Vector3(6.2f, 0.35f, 27), true, "Pickup_c4_linh_chi_02");
        foreach (var c in new[] { new Vector3(-6.2f, 0, 13.2f), new Vector3(6.2f, 0, 13.4f), new Vector3(-4.4f, 0, 27.3f), new Vector3(4.4f, 0, 27.3f) }) Place("C4_Column_Water", r, c, 0);
        CaveShell(r, -7.5f, 7.5f, 9.5f, 28.6f, -1, 4.5f, 8.2f, Rocks, 66);
        Ceiling(r, -6, 6, 11, 27, 7.6f, 14, 67);
        Crystals(r, lights, new Vector3(-6.6f, 0, 10.6f), new Vector3(6.5f, -2, 24.8f), new Vector3(-6.5f, -2, 18.2f));
        Drips(r, -6, 6, 14, 26, 7f);
        CausticSpot(lights, new Vector3(0, 7.5f, 20), new Vector3(0, -2, 20), 95, 8f);
        CausticSpot(lights, new Vector3(0, 0.2f, 22), new Vector3(0, 3.2f, 28), 85, 6f);
        PointLight("Light_P2_Lake", lights, new Vector3(0, 0.6f, 20), "#27A89E", 10, 2.2f);
    }

    // ---------------- P3 Đền Ngập: X −7..7, Z 32..46; sảnh đáy −3; mực mặc định Giữa −1,6
    static void P3(Transform world, Transform props, Transform lights)
    {
        var r = Group("Room_P3_DenNgap", world).transform;
        Solid("Floor_Entry", r, new Vector3(-7, -4, 32), new Vector3(7, 0, 34));
        Block("Slab_Entry", r, new Vector3(-7.45f, -0.35f, 32), new Vector3(7.45f, -0.02f, 34), "M34_DarkLime", false);
        FloorTiles(r, -7, 7, 32, 34, 0, 71, null, "C3_FloorTile_2x2", null);
        Block("Face_Entry", r, new Vector3(-7, -3, 33.7f), new Vector3(7, -0.3f, 34.02f), "M34_WetStone", false);
        Block("PoolBed", r, new Vector3(-7, -4, 34), new Vector3(7, -3.02f, 46), "M34_LakeBed");
        FloorTiles(r, -7, 7, 34, 44, -3, 72, (i, j) => i == 1 && j <= 1, "C3_FloorTile_2x2", null);
        RampBlock("Ramp_South", r, new Vector3(0, -3, 39.6f), new Vector3(0, 0, 34), 2.4f, "M34_DarkLime");
        Water("Water_P3", r, -7, 7, 34, 46, -1.6f);
        Place("C3_RuneTile_2x2", props, new Vector3(-5, -3, 37), 0, 1, "Tile_P3_1", false);
        Place("C3_RuneTile_2x2", props, new Vector3(-5, -3, 35), 0, 1, "Tile_P3_2", false);
        // hai bè nối bờ nam với gờ bắc khi nước Cao
        Place("C4_Raft_3x3", props, new Vector3(2.9f, -1.6f, 36.9f), 0, 1, "Raft_P3", false);
        Place("C4_Raft_3x3", props, new Vector3(2.9f, -1.6f, 41.2f), 0, 1, "Raft_P3_2", false);
        // gian dưới phía tây: cửa Z 39..42 ở tường tây, sàn −3
        Solid("Lower_Floor", r, new Vector3(-12, -4, 38), new Vector3(-7, -3, 43));
        FloorTiles(r, -12, -8, 38.5f, 42.5f, -3, 73, null, "C3_FloorTile_2x2", null);
        Block("Lower_Slab", r, new Vector3(-12, -3.4f, 38), new Vector3(-7, -3.03f, 43), "M34_C4_Mud", false);
        WallLine(r, Wall, new Vector3(-12.3f, -3, 38), new Vector3(-12.3f, -3, 43), 1, 90);
        WallLine(r, Wall, new Vector3(-12, -3, 37.7f), new Vector3(-7.6f, -3, 37.7f), 1, 0);
        WallLine(r, Wall, new Vector3(-12, -3, 43.3f), new Vector3(-7.6f, -3, 43.3f), 1, 180);
        Block("Lower_Roof", r, new Vector3(-12.6f, 0.2f, 37.4f), new Vector3(-7, 0.7f, 43.6f), "M34_DarkLime");
        Solid("Lower_W", r, new Vector3(-12.6f, -3, 37.4f), new Vector3(-12, 1, 43.6f));
        Solid("Lower_S", r, new Vector3(-12.6f, -3, 37.4f), new Vector3(-7, 1, 38));
        Solid("Lower_N", r, new Vector3(-12.6f, -3, 43), new Vector3(-7, 1, 43.6f));
        Water("Water_P3_Lower", r, -12, -7, 38, 43, -1.6f);
        var lowDoor = Place("C4_Arch_Sluice", r, new Vector3(-7.2f, -3, 40.5f), 90, 0.82f, "Door_LowerChamber");
        lowDoor.transform.localScale = new Vector3(0.82f, 0.82f, 0.82f);
        Pedestal(props, new Vector3(-10, -3, 40.5f));
        Relic("C4_Key", props, new Vector3(-10, -1.35f, 40.5f), 90, "#C99D52", 1.6f).name = "Key_DenNgap";
        PointLight("Light_LowerChamber", lights, new Vector3(-9.6f, -1.6f, 40.5f), "#3CE3E6", 5, 2f);
        // 2 miệng cống lưới sắt phun bọt
        foreach (var d in new[] { new Vector4(-6.95f, -3, 44.4f, 90), new Vector4(6.95f, -3, 37.2f, -90) })
        {
            var at = new Vector3(d.x, d.y, d.z);
            Place("C4_DrainGrate", r, at, d.w, 1f, "DrainGrate_P3");
            var dir = Quaternion.Euler(0, d.w, 0) * Vector3.forward;
            Particles("VFX_DrainBubbles", props, at + dir * 0.5f + Vector3.up * 0.9f, ParticleMat("M34_FX_Foam", "#CFF8F6", false, 0.35f), 14, 1.6f, 1.1f, 0.28f,
                new Color(0.8f, 0.97f, 0.96f, 0.6f), new Color(0.6f, 0.92f, 0.95f, 0.1f), euler: new Vector3(0, d.w, 0), radius: 0.5f, angle: 18, gravity: -0.12f, max: 40, sizeEnd: 1.3f);
            PointLight("Light_Drain", lights, at + dir * 0.8f + Vector3.up, "#3CE3E6", 3.5f, 1.4f);
        }
        // gian trên: X 4,5..7, Z 39..44, y 3; cầu thang tách khỏi mặt nước, lan can, mái cong
        Block("Upper_Deck", r, new Vector3(4.5f, 2.6f, 39), new Vector3(7, 2.98f, 44), "M34_DarkLime");
        for (int k = 0; k < 2; k++) Place("C3_FloorTile_2x2", r, new Vector3(5.75f, 3, 40.25f + 2.5f * k), 0).transform.localScale = new Vector3(1.25f, 1, 1.25f);
        foreach (var c in new[] { new Vector3(4.9f, -3, 39.4f), new Vector3(4.9f, -3, 43.6f) })
        {
            Place("C4_Column_Water", r, c, 0).transform.localScale = new Vector3(0.75f, 1.41f, 0.75f);
            Place("C4_Column_Water", r, new Vector3(c.x, 3, c.z), 0).transform.localScale = new Vector3(0.5f, 0.72f, 0.5f);
        }
        foreach (var c in new[] { new Vector3(6.8f, 3, 39.4f), new Vector3(6.8f, 3, 43.6f) }) Place("C4_Column_Water", r, c, 0).transform.localScale = new Vector3(0.5f, 0.72f, 0.5f);
        Place("C4_Balustrade_2m", r, new Vector3(4.6f, 3, 43f), 90).transform.localScale = new Vector3(0.6f, 1, 1);
        Place("C4_Balustrade_2m", r, new Vector3(4.6f, 3, 40f), 90).transform.localScale = new Vector3(0.6f, 1, 1);
        Place("C4_Balustrade_2m", r, new Vector3(5.75f, 3, 39.1f), 0).transform.localScale = new Vector3(1.2f, 1, 1);
        var roof = Place("C4_Roof_Curved", r, new Vector3(5.75f, 5.85f, 41.5f), 90, 1f, "Roof_UpperGallery");
        roof.transform.localScale = new Vector3(0.82f, 0.85f, 0.88f);
        Place("C4_KeySocket", props, new Vector3(6.95f, 4.5f, 41.5f), -90, 1, "KeySocket_DenNgap", false);
        PointLight("Light_UpperGallery", lights, new Vector3(5.7f, 4.9f, 41.5f), "#E8C48A", 8, 5f);
        // gờ bắc y 0 trước Gate_P3 (từ gian trên thả xuống hoặc đi bè ở mực Cao)
        Block("Ledge_North", r, new Vector3(-3, -4, 44.2f), new Vector3(7, -0.02f, 46), "M34_DarkLime");
        for (int k = 0; k < 5; k++) Place("C3_FloorTile_2x2", r, new Vector3(-2 + 2 * k, 0, 45.1f), 90 * k).transform.localScale = new Vector3(1, 1, 0.9f);
        // bậc đá từ gờ bắc lên gian trên
        Block("Upper_Step1", r, new Vector3(3.4f, -0.1f, 44.35f), new Vector3(5.2f, 1f, 46), "M34_DarkLime");
        Block("Upper_Step2", r, new Vector3(5.2f, -0.1f, 44.02f), new Vector3(7, 2f, 46), "M34_DarkLime");
        Place("C4_Arch_Sluice", props, new Vector3(0, 0, 46.3f), 180, 0.95f, "Gate_P3", false);
        // phù điêu 2 trạng thái trên vách bắc phía tây
        var rel = Place("C4_Relief_Temple", props, new Vector3(-4.6f, 1.75f, 45.98f), 180, 0.72f, "Relief_C4_Temple", false);
        rel.GetComponentsInChildren<Transform>(true).First(t => t.name == "C4_Relief_Temple_Glow").gameObject.SetActive(false);
        SpotLight("Light_P3_Relief", lights, new Vector3(-4.6f, 5.5f, 40.5f), new Vector3(-4.6f, 1.6f, 46), "#9FE8E6", 12, 50, 3f, false);
        // tường
        WallLine(r, Wall, new Vector3(-7.3f, -3, 32), new Vector3(-7.3f, -3, 38.4f), 2, 90);
        WallLine(r, Wall, new Vector3(-7.3f, -3, 42.6f), new Vector3(-7.3f, -3, 46), 2, 90);
        WallLine(r, Wall, new Vector3(-7.3f, 1, 38.4f), new Vector3(-7.3f, 1, 42.6f), 1, 90);
        WallLine(r, Wall, new Vector3(7.3f, -3, 32), new Vector3(7.3f, -3, 46), 2, -90);
        WallLine(r, Wall, new Vector3(-7, -3, 46.3f), new Vector3(-2.4f, -3, 46.3f), 2, 180);
        WallLine(r, Wall, new Vector3(2.4f, 0, 46.3f), new Vector3(7, 0, 46.3f), 1, 180);
        WallLine(r, Wall, new Vector3(-7, 0, 31.7f), new Vector3(-3, 0, 31.7f), 1, 0);
        WallLine(r, Wall, new Vector3(3, 0, 31.7f), new Vector3(7, 0, 31.7f), 1, 0);
        Solid("Wall_W1", r, new Vector3(-7.6f, -4, 31.4f), new Vector3(-7, 8, 39.2f));
        Solid("Wall_W2", r, new Vector3(-7.6f, -4, 41.8f), new Vector3(-7, 8, 46.6f));
        Solid("Wall_W3", r, new Vector3(-7.6f, 0, 39.2f), new Vector3(-7, 8, 41.8f));
        Solid("Wall_E", r, new Vector3(7, -4, 31.4f), new Vector3(7.6f, 8, 46.6f));
        Solid("Wall_NW", r, new Vector3(-7.6f, -4, 46), new Vector3(-1.5f, 8, 46.6f));
        Solid("Wall_NE", r, new Vector3(1.5f, -4, 46), new Vector3(7.6f, 8, 46.6f));
        Solid("Wall_SW", r, new Vector3(-7.6f, 0, 31.4f), new Vector3(-3, 8, 32));
        Solid("Wall_SE", r, new Vector3(3, 0, 31.4f), new Vector3(7.6f, 8, 32));
        Campfire(props, new Vector3(-5.8f, 0, 32.9f), "CP_C4_Mid");
        Shrine(props, lights, new Vector3(5.9f, 0, 33), 0, "Shrine_P3", true);
        Stele(props, new Vector3(3.7f, 0, 32.35f), 0, "Lore_C4_P3");
        foreach (float x in new[] { -3.4f, -1.4f }) Place("C4_Column_Water", r, new Vector3(x, -3, 43.2f), 0).transform.localScale = new Vector3(0.8f, 1.6f, 0.8f);
        Scatter(r, "C4_GlowMoss", 10, -6.7f, 6.7f, 34.5f, 43.5f, -2.98f, 74, 0.7f, 1.2f, p => Mathf.Abs(p.x) < 1.6f || p.x < -3.8f && p.z < 38.2f);
        CaveShell(r, -7.5f, 7.5f, 31.6f, 46.5f, 1, 6, 9.5f, Rocks, 75);
        Ceiling(r, -6, 4, 34, 45, 9f, 10, 76);
        Crystals(r, lights, new Vector3(-6.4f, -3, 43.6f), new Vector3(6.3f, -3, 35.2f));
        Drips(r, -6, 4, 34, 45, 8f);
        CausticSpot(lights, new Vector3(-1, 8.5f, 39), new Vector3(-1, -3, 39.5f), 95, 9f);
        CausticSpot(lights, new Vector3(0, -0.4f, 41), new Vector3(-2, 3, 46), 110, 5f);
        PointLight("Light_P3_Pool", lights, new Vector3(-1.5f, 0.2f, 39.5f), "#27A89E", 10, 2.2f);
    }

    // ---------------- P4 Thác Ngược: X −6..6, Z 50..74; kênh đáy −2, nước cố định −0,6
    static void P4(Transform world, Transform props, Transform lights)
    {
        var r = Group("Room_P4_ThacNguoc", world).transform;
        // hốc sau Gate_P3 (Z 46,6..50)
        Solid("Link_Floor", r, new Vector3(-4, -3, 46), new Vector3(4, 0, 50));
        Block("Link_Slab", r, new Vector3(-4.45f, -0.35f, 46), new Vector3(4.45f, -0.02f, 50), "M34_DarkLime", false);
        FloorTiles(r, -4, 4, 46.4f, 50.4f, 0, 81, null, "C3_FloorTile_2x2", null);
        WallLine(r, Wall, new Vector3(-4.3f, 0, 46.6f), new Vector3(-4.3f, 0, 50), 1, 90);
        WallLine(r, Wall, new Vector3(4.3f, 0, 46.6f), new Vector3(4.3f, 0, 50), 1, -90);
        Solid("Link_W", r, new Vector3(-4.6f, 0, 46.6f), new Vector3(-4, 7, 50));
        Solid("Link_E", r, new Vector3(4, 0, 46.6f), new Vector3(4.6f, 7, 50));
        QuizPed(props, new Vector3(3.2f, 0, 48.6f), -90, "QuizPedestal_C4_P3");
        Relic("C4_VanhSong_Frags", props, new Vector3(3.2f, 1.45f, 48.6f), 0, "#3CE3E6").name = "Fragment_VanhSong_3_Display";
        Herb(props, new Vector3(-3.3f, 0.35f, 48.8f), true, "Pickup_c4_linh_chi_03");
        // cầu đá 3,5 m dọc X = −4 + kênh phát quang
        Solid("Bridge_Walk", r, new Vector3(-5.75f, -0.6f, 50), new Vector3(-2.25f, 0, 68));
        for (int k = 0; k < 5; k++) Place("C4_Bridge_Walkway_4m", r, new Vector3(-4, 0, 51.8f + 3.6f * k), 0).transform.localScale = new Vector3(1, 1, 0.9f);
        Block("Sill_P4_S", r, new Vector3(-6, -2, 49.6f), new Vector3(6, -0.02f, 50.05f), "M34_DarkLime");
        Block("CanalBed", r, new Vector3(-6, -3, 50), new Vector3(6, -2, 68), "M34_CanalBed");
        Scatter(r, "C4_GlowMoss", 16, -1.6f, 5.6f, 50.6f, 67.4f, -1.98f, 82, 0.8f, 1.5f);
        Water("Water_P4_Canal", r, -6, 6, 50, 68, -0.6f, "M34_Water_C4_Glow");
        foreach (var f in new[] { new Vector3(4.4f, -0.6f, 53), new Vector3(0.6f, -0.6f, 57.5f), new Vector3(4.4f, -0.6f, 61.5f), new Vector3(0.8f, -0.6f, 66) })
            ReverseFall(props, lights, f, 8.6f);
        for (int k = 0; k < 4; k++) PointLight("Light_Canal", lights, new Vector3(2, -1.1f, 52 + 4.6f * k), "#3CE3E6", 7, 2.6f);
        // sân cuối
        Solid("Court_Floor", r, new Vector3(-6, -3, 68), new Vector3(6, 0, 76.4f));
        Block("Court_Slab", r, new Vector3(-6.45f, -0.35f, 68), new Vector3(6.45f, -0.02f, 74), "M34_DarkLime", false);
        Block("Court_Face", r, new Vector3(-6, -2, 67.98f), new Vector3(6, -0.3f, 68.3f), "M34_WetStone", false);
        FloorTiles(r, -6, 6, 68, 74, 0, 83, null, "C3_FloorTile_2x2", null);
        Place("C4_Balustrade_2m", r, new Vector3(-0.9f, 0, 68.15f), 0);
        for (int k = 0; k < 2; k++) Place("C4_Balustrade_2m", r, new Vector3(1.1f + 2 * k, 0, 68.15f), 0);
        Place("C4_Balustrade_2m", r, new Vector3(5f, 0, 68.15f), 0);
        Pedestal(props, new Vector3(1.8f, 0, 71.4f));
        Relic("C4_NgocTrieu", props, new Vector3(1.8f, 1.75f, 71.4f), 180, "#3CE3E6", 1.2f).name = "Pickup_NgocTrieu";
        Campfire(props, new Vector3(4.6f, 0, 72.6f), "CP_C4_Arena");
        Stele(props, new Vector3(5.3f, 0, 69.8f), -90, "Lore_C4_P4");
        QuizPed(props, new Vector3(-4.8f, 0, 72.4f), 90, "QuizPedestal_C4_P4");
        Herb(props, new Vector3(-5.2f, 0.35f, 69), false, "Pickup_c4_la_cam_03");
        // tường
        WallLine(r, Wall, new Vector3(-6.3f, -2, 50), new Vector3(-6.3f, -2, 68), 2, 90);
        WallLine(r, Wall, new Vector3(6.3f, -2, 50), new Vector3(6.3f, -2, 68), 2, -90);
        WallLine(r, Wall, new Vector3(-6.3f, 0, 68), new Vector3(-6.3f, 0, 74), 1, 90);
        WallLine(r, Wall, new Vector3(6.3f, 0, 68), new Vector3(6.3f, 0, 74), 1, -90);
        WallLine(r, Wall, new Vector3(-6, 0, 74.3f), new Vector3(-2.4f, 0, 74.3f), 1, 180);
        WallLine(r, Wall, new Vector3(2.4f, 0, 74.3f), new Vector3(6, 0, 74.3f), 1, 180);
        Solid("Wall_W", r, new Vector3(-6.6f, -3, 49.6f), new Vector3(-6, 8, 74.6f));
        Solid("Wall_E", r, new Vector3(6, -3, 49.6f), new Vector3(6.6f, 8, 74.6f));
        Solid("Wall_SW", r, new Vector3(-6.6f, 0, 49.6f), new Vector3(-4, 8, 50));
        Solid("Wall_SE", r, new Vector3(4, 0, 49.6f), new Vector3(6.6f, 8, 50));
        Solid("Wall_NW", r, new Vector3(-6.6f, 0, 74), new Vector3(-1.5f, 8, 74.6f));
        Solid("Wall_NE", r, new Vector3(1.5f, 0, 74), new Vector3(6.6f, 8, 74.6f));
        Place("C4_Arch_Sluice", props, new Vector3(0, 0, 74.4f), 180, 0.95f, "Door_C4_Arena", false);
        CaveShell(r, -6.5f, 6.5f, 47, 74.6f, 0, 5, 9.5f, Rocks, 84);
        Ceiling(r, -5.5f, 5.5f, 50, 74, 8.9f, 30, 85);
        Crystals(r, lights, new Vector3(5.5f, -2, 56.8f), new Vector3(5.4f, -2, 65.2f), new Vector3(-5.4f, 0, 73.4f), new Vector3(3.5f, 0, 47.2f));
        foreach (float z in new[] { 54f, 60f, 66f }) PointLight("Light_PurpleCeiling", lights, new Vector3(2, 7.4f, z), "#B82E7A", 7, 3f);
        Drips(r, -5, 5, 50, 68, 8f);
        CausticSpot(lights, new Vector3(0, -0.4f, 58), new Vector3(-6, 3.4f, 60), 110, 5f);

        // quái (hình hiển thị, chưa AI): 3 Hắc Ảnh Nước trồi từ kênh, 2 Hắc Ảnh Vỏ Đá trên cầu
        const string shadow = "Assets/_Project/Materials/Chapter01Completion/Shadow_Atlas.mat";
        const string ctrl = "Assets/_Project/Animations/Chapter01Completion/AC_HacAnh.controller";
        var wet = ActorMat("M34_HacAnhNuoc", shadow, "#7FC4D4", 0.85f, "#1E9FB0", 0.06f);
        var shell = ActorMat("M34_HacAnhVoDa", shadow, "#3B3A44", 0.3f, "#27A89E", 0.015f);
        Vector3[] rise = { new Vector3(-0.9f, -0.75f, 55.6f), new Vector3(-0.6f, -0.5f, 59.6f), new Vector3(-0.9f, -0.85f, 63.4f) };
        for (int k = 0; k < rise.Length; k++)
        {
            ActorModel(GhostFbx, "VIS_HacAnhNuoc_" + (k + 1), props, rise[k], 235, 1.9f, wet, ctrl);
            var splash = Group("RisePoint_" + (k + 1), props).transform;
            splash.position = new Vector3(rise[k].x, -0.6f, rise[k].z);
            Particles("VFX_RiseSplash", splash, splash.position, ParticleMat("M34_FX_WaterMote", "#BFF6F5", true, 1f), 26, 0.8f, 2.4f, 0.13f, new Color(0.75f, 1f, 1f, 0.9f), new Color(0.3f, 0.85f, 0.95f, 0.4f), radius: 0.55f, angle: 22, gravity: 0.7f, max: 60);
            PointLight("Light_Rise", lights, rise[k] + Vector3.up * 1.1f, "#3CE3E6", 3, 1.6f);
        }
        foreach (var e in new[] { new Vector3(-4.5f, 0.05f, 60.2f), new Vector3(-3.5f, 0.05f, 63.8f) })
        {
            var g = ActorModel(GhostFbx, "VIS_HacAnhVoDa", props, e, 180, 1.9f, shell, ctrl);
            Armor(g, props, e);
        }
    }

    // Giáp 4 mảnh rời, đặt theo khung bao của Ghost đã dựng.
    static void Armor(GameObject ghost, Transform props, Vector3 at)
    {
        var b = C34ArtLibrary.Bounds(ghost);
        var a = Place("C4_ShellArmor", props, at, 180, 1f, "ShellArmor_4Plates", false).transform;
        float f = b.extents.z, w = b.extents.x;
        void Put(string n, Vector3 local, float s)
        {
            var t = a.Find(n);
            if (!t) return;
            t.position = b.center + Quaternion.Euler(0, 180, 0) * local;
            t.rotation = Quaternion.Euler(0, 180, 0);
            t.localScale = Vector3.one * s;
        }
        Put("ShellArmor_Chest", new Vector3(0, -b.extents.y * 0.12f, f * 0.62f), 1.25f);
        Put("ShellArmor_ShoulderL", new Vector3(-w * 0.36f, b.extents.y * 0.2f, f * 0.1f), 1.15f);
        Put("ShellArmor_ShoulderR", new Vector3(w * 0.36f, b.extents.y * 0.2f, f * 0.1f), 1.15f);
        Put("ShellArmor_Mask", new Vector3(0, b.extents.y * 0.5f, f * 0.55f), 1.5f);
    }

    // ---------------- P5 Vực Thuồng Luồng: tâm (0,0,86), hồ R 7, lối vòng R 7..10; điện thờ phía bắc
    static void P5(Transform world, Transform props, Transform lights)
    {
        var r = Group("Room_P5_VucThuongLuong", world).transform;
        var c = new Vector3(0, 0, 86);
        Block("Link_Slab", r, new Vector3(-2.45f, -0.35f, 74), new Vector3(2.45f, -0.02f, 76.4f), "M34_DarkLime", false);
        Ring("P5_Walkway", r, c, 7, 10, -3, 0, "M34_DarkLime", true);
        Ring("P5_InnerTrim", r, c, 7, 7.35f, -0.5f, 0.12f, "M34_PatinaCyan", false);
        Ring("P5_BandTrim", r, c, 8.5f, 8.62f, -0.2f, 0.02f, "M34_Bronze", false);
        Block("LakeBed", r, new Vector3(-7, -4, 79), new Vector3(7, -3, 93), "M34_LakeBed");
        Scatter(r, "Rubble", 8, -5, 5, 81, 91, -3, 91, 0.7f, 1.3f, p => Mathf.Abs(p.x) < 1.6f);
        Water("Water_P5", r, -7, 7, 79, 93, -0.5f);
        RampBlock("Ramp_S", r, new Vector3(0, -3, 84), new Vector3(0, 0, 79.05f), 2, "M34_DarkLime");
        RampBlock("Ramp_N", r, new Vector3(0, -3, 88), new Vector3(0, 0, 92.95f), 2, "M34_DarkLime");
        // đảo đền giữa hồ + cầu hẹp từ lối vòng phía tây
        Ring("P5_Islet", r, c, 0, 1.7f, -3, 0, "M34_DarkLime", true);
        Ring("P5_IsletTrim", r, c, 1.5f, 1.72f, -0.4f, 0.06f, "M34_Bronze", false);
        Block("Causeway", r, new Vector3(-7.2f, -0.35f, 85.25f), new Vector3(-1.5f, -0.01f, 86.75f), "M34_DarkLime");
        for (int k = 0; k < 3; k++) Block("Causeway_Pier", r, new Vector3(-6.1f + 1.8f * k, -3, 85.45f), new Vector3(-5.6f + 1.8f * k, -0.35f, 86.55f), "M34_WetStone", false);
        Shrine(props, lights, c, 180, "Shrine_Arena", false);
        for (int k = 0; k < 3; k++)
        {
            float a = new[] { 90f, 210f, 330f }[k] * Mathf.Deg2Rad;
            var s = c + new Vector3(Mathf.Cos(a) * 4, -0.5f, Mathf.Sin(a) * 4);
            var g = Group("Surface_" + (k + 1), props).transform;
            g.position = s;
            Particles("VFX_SurfaceRipple", g, s, ParticleMat("M34_FX_Foam", "#CFF8F6", false, 0.35f), 10, 1.5f, 0.35f, 0.9f, new Color(0.75f, 0.95f, 0.97f, 0.5f), new Color(0.4f, 0.8f, 0.9f, 0f), radius: 0.9f, angle: 70, max: 24, sizeEnd: 1.8f);
        }
        // tường tròn R 10,3, chừa cửa nam và bắc (mỗi cửa 4 m)
        int n = 32;
        for (int k = 0; k < n; k++)
        {
            float deg = (k + 0.5f) * 360f / n;
            var d = new Vector3(Mathf.Cos(deg * Mathf.Deg2Rad), 0, Mathf.Sin(deg * Mathf.Deg2Rad));
            float yaw = Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg;
            bool gap = Mathf.Abs(d.x) * 10.3f < 2.2f;
            for (int row = 0; row < 2; row++)
            {
                if (gap && row == 0) continue;
                var w = Place(Wall, r, c + d * 10.3f + Vector3.up * 4 * row, yaw);
                w.transform.localScale = new Vector3(1.03f, 1, 1);
            }
            if (gap) continue;
            var col = Solid("Wall_P5", r, new Vector3(-1.1f, -3, -0.3f), new Vector3(1.1f, 8, 0.3f));
            col.transform.position = c + d * 10.3f + Vector3.up * 2.5f;
            col.transform.rotation = Quaternion.Euler(0, yaw, 0);
        }
        Place("C4_Arch_Sluice", props, new Vector3(0, 0, 75.8f), 0, 0.95f, "ArenaGate_C4", false);
        foreach (float x in new[] { -1f, 1f })
        {
            Block("LinkWall_P5", r, new Vector3(x * 2.1f, 0, 74.6f), new Vector3(x * 2.6f, 5, 76.2f), "M34_DarkLime");
            for (int k = 0; k < 2; k++)
                Place("C4_Column_Water", r, c + Quaternion.Euler(0, 45 + 90 * k, 0) * new Vector3(0, 0, x * 9.4f), 45 + 90 * k).transform.localScale = new Vector3(1, 1.5f, 1);
        }
        // 4 xích cổ: từ vách hang chéo xuống lòng hồ
        for (int k = 0; k < 4; k++)
        {
            var dir = Quaternion.Euler(0, 45 + 90 * k, 0) * Vector3.forward;
            Vector3 top = c + dir * 9.9f + Vector3.up * 8.2f, bot = c + dir * 4.6f + Vector3.down * 2.6f;
            var ch = Place("C4_ChainLinks", r, top, 0, 1, "AncientChain_" + (k + 1));
            ch.transform.rotation = Quaternion.FromToRotation(Vector3.down, (bot - top).normalized);
            ch.transform.localScale = new Vector3(1.6f, (bot - top).magnitude / 7.2f, 1.6f);
        }
        // điện thờ Thủy Tinh: cầu ngắn Z 96..98, sân thờ Z 98..104, y 0,6
        Solid("Temple_Link", r, new Vector3(-2.2f, -1, 95.5f), new Vector3(2.2f, 0, 98));
        Block("Temple_LinkSlab", r, new Vector3(-2.2f, -0.5f, 95.8f), new Vector3(2.2f, -0.01f, 98), "M34_DarkLime", false);
        Block("Temple_Step1", r, new Vector3(-3, -0.5f, 97.4f), new Vector3(3, 0.3f, 98), "M34_DarkLime");
        Block("Temple_Floor", r, new Vector3(-5.5f, -0.5f, 98), new Vector3(5.5f, 0.58f, 104), "M34_DarkLime");
        FloorTiles(r, -5, 5, 98, 104, 0.6f, 92, null, "C3_FloorTile_2x2", null);
        WallLine(r, Wall, new Vector3(-5.8f, 0.6f, 98), new Vector3(-5.8f, 0.6f, 104), 2, 90);
        WallLine(r, Wall, new Vector3(5.8f, 0.6f, 98), new Vector3(5.8f, 0.6f, 104), 2, -90);
        WallLine(r, Wall, new Vector3(-5.5f, 0.6f, 104.3f), new Vector3(2.2f, 0.6f, 104.3f), 2, 180);
        WallLine(r, Wall, new Vector3(2.2f, 4.2f, 104.3f), new Vector3(5.5f, 4.2f, 104.3f), 1, 180);
        Solid("Temple_W", r, new Vector3(-6.1f, 0, 97), new Vector3(-5.5f, 9, 104.6f));
        Solid("Temple_E", r, new Vector3(5.5f, 0, 97), new Vector3(6.1f, 9, 104.6f));
        Solid("Temple_N", r, new Vector3(-6.1f, 0, 104), new Vector3(6.1f, 9, 104.6f));
        Block("Temple_FrontW", r, new Vector3(-6.1f, 0, 97), new Vector3(-2.2f, 7, 97.6f), "M34_DarkLime");
        Block("Temple_FrontE", r, new Vector3(2.2f, 0, 97), new Vector3(6.1f, 7, 97.6f), "M34_DarkLime");
        Place("Statue_ThuyTinh", props, new Vector3(-1, 0.6f, 102.4f), 180, 1, "LinhThan_C4", false);
        Place("C4_VanhSong_Restored", props, new Vector3(1.7f, 0.6f, 100.2f), 180, 1, "RelicAltar_C4", false);
        Stele(props, new Vector3(-4.3f, 0.6f, 101.6f), 150, "Lore_C4_P5");
        Place("C4_Arch_Sluice", props, new Vector3(3.8f, 0.6f, 104.1f), 180, 0.72f, "ChapterExit_C4", false);
        Block("ExitVoid_C4", r, new Vector3(2.6f, 0.6f, 104.35f), new Vector3(5f, 4f, 105.5f), "M34_Void", false);
        PointLight("Light_ExitC5", lights, new Vector3(3.8f, 2, 103.6f), "#7A5BD9", 4, 2f);
        Block("Niche_Back", r, new Vector3(-2.7f, 0.6f, 103.75f), new Vector3(0.7f, 5.6f, 104f), "M34_CaveDark", false);
        SpotLight("Light_P5_StatueKey", lights, new Vector3(1.4f, 4.4f, 98.4f), new Vector3(-1, 2.8f, 102.4f), "#DFF6F2", 8, 40, 14f, false);
        foreach (float x in new[] { -2.9f, 0.9f }) Place("C4_Column_Water", r, new Vector3(x, 0.6f, 103.2f), 0).transform.localScale = new Vector3(0.8f, 1.05f, 0.8f);
        Place("C4_Roof_Curved", r, new Vector3(-1, 4.85f, 101.6f), 0, 1, "Roof_ThuyTinhShrine").transform.localScale = new Vector3(0.82f, 0.9f, 1.05f);
        LightShaft(lights, new Vector3(-0.4f, 9, 99.4f), new Vector3(-1, 0.7f, 101.8f), 1.1f, "#9FE8F0", 0.07f);
        SpotLight("Light_P5_Statue", lights, new Vector3(0.8f, 3.6f, 98.2f), new Vector3(-1, 2.9f, 102.4f), "#A8F0F2", 10, 60, 7f);
        Reconciliation(props, new Vector3(1.7f, 2.15f, 100.2f));
        CaveShell(r, -10.5f, 10.5f, 75.5f, 97, -1, 7, 13f, Rocks, 93);
        CaveShell(r, -6.5f, 6.5f, 98, 104.6f, 2, 8, 11f, Rocks, 94);
        Ceiling(r, -9, 9, 77, 95, 12.3f, 24, 95);
        foreach (float deg in new[] { 20f, 110f, 160f, 250f, 340f })
        {
            var d = Quaternion.Euler(0, deg, 0) * Vector3.forward * 9.4f;
            Crystals(r, lights, c + d);
        }
        for (int k = 0; k < 14; k++) Place("C4_GlowMoss", r, c + Quaternion.Euler(0, k * 25.7f + 8, 0) * Vector3.forward * 9.6f, k * 60, 1f);
        Drips(r, -6, 6, 80, 92, 11);
        CausticSpot(lights, c + new Vector3(0, 11.5f, 0), c + new Vector3(0, -3, 0), 85, 14f);
        foreach (var o in new[] { new Vector3(4.5f, 0.6f, 0), new Vector3(-4.5f, 0.6f, 2), new Vector3(0, 0.6f, -4.8f) }) PointLight("Light_P5_Lake", lights, c + o, "#27A89E", 9, 2.6f);
        Block("CaveBackdrop_N", r, new Vector3(-17, -4, 109), new Vector3(17, 19, 110), "M34_CaveDark", false);
        Block("CaveBackdrop_S", r, new Vector3(-14, 0, -15), new Vector3(14, 14, -14), "M34_CaveDark", false);
        ThuongLuongDisplay(props, lights, c);
    }

    // Đầu + 10 đốt thon dần 1,0 → 0,36 + vây đuôi, uốn quanh đảo đền; đầu ngẩng nhìn về cửa nam.
    static void ThuongLuongDisplay(Transform props, Transform lights, Vector3 c)
    {
        var root = Group("Boss_ThuongLuong_Display", props).transform;
        const float R = 4.5f;
        float a0 = -62f * Mathf.Deg2Rad;
        Vector3 P(float s)
        {
            float a = a0 + s / R;
            float y = -0.95f + 3.3f * Mathf.Exp(-(s * s) / 5.5f) + 1.75f * Mathf.Exp(-(s - 5.4f) * (s - 5.4f) / 1.7f);
            return c + new Vector3(Mathf.Cos(a) * R, y, Mathf.Sin(a) * R);
        }
        float Step(float s, float len)
        {
            float e = s; var p = P(s);
            while (Vector3.Distance(P(e), p) < len && e < s + 4) e += 0.01f;
            return e;
        }
        var src = Place("ThuongLuong", root, Vector3.zero, 0, 1, "Source", false);
        var head = src.transform.Find("ThuongLuong_Head");
        var seg = src.transform.Find("ThuongLuong_BodySegment");
        var tail = src.transform.Find("ThuongLuong_TailFin");
        PrefabUtility.UnpackPrefabInstance(src, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        head.SetParent(root, true);
        head.position = P(0);
        head.rotation = Quaternion.LookRotation(new Vector3(-0.35f, -0.12f, -1f));
        float at = 0, k = 1;
        for (int i = 0; i < 10; i++)
        {
            k = Mathf.Lerp(1f, 0.36f, i / 9f);
            float next = Step(at, 1.15f * k);
            var t = UnityEngine.Object.Instantiate(seg.gameObject, root).transform;
            t.name = "ThuongLuong_Segment_" + (i + 1);
            t.position = P(at);
            t.rotation = Quaternion.LookRotation((P(at) - P(next)).normalized);
            t.localScale = new Vector3(k, k, k);
            at = next;
        }
        tail.SetParent(root, true);
        tail.position = P(at);
        tail.rotation = Quaternion.LookRotation((P(at) - P(at + 0.5f)).normalized + Vector3.down * 0.5f);
        UnityEngine.Object.DestroyImmediate(src);
        PointLight("Light_ThuongLuong", root, P(0) + new Vector3(0, 0.5f, -2.2f), "#B9A6FF", 5, 2.2f);
        Particles("VFX_BossRipple", root, P(2.6f), ParticleMat("M34_FX_Foam", "#CFF8F6", false, 0.35f), 12, 1.4f, 0.4f, 0.9f, new Color(0.8f, 0.97f, 0.98f, 0.5f), new Color(0.4f, 0.8f, 0.9f, 0f), radius: 0.8f, angle: 70, max: 30, sizeEnd: 1.8f);
    }

    // Cảnh kết: luồng lửa cam (Sơn Tinh) và luồng nước lam (Thủy Tinh) hòa vào Vành Sóng. Mặc định tắt.
    static void Reconciliation(Transform props, Vector3 at)
    {
        var g = Group("VFX_Reconciliation", props).transform;
        g.position = at;
        foreach (int s in new[] { -1, 1 })
        {
            string hex = s < 0 ? "#F28C28" : "#3CE3E6";
            Color c = s < 0 ? new Color(1f, 0.6f, 0.2f, 0.9f) : new Color(0.3f, 0.92f, 0.95f, 0.9f);
            var from = at + new Vector3(s * 2.6f, 0.9f, -0.6f);
            var euler = Quaternion.LookRotation(at - from).eulerAngles;
            Particles(s < 0 ? "Stream_Fire_SonTinh" : "Stream_Water_ThuyTinh", g, from, ParticleMat(s < 0 ? "M34_FX_Fire" : "M34_FX_ReverseFall", s < 0 ? "#FF8A2A" : "#3CE3E6", true, s < 0 ? 1f : 0.5f), 70, 1.15f, 2.5f, 0.42f, c, new Color(1f, 0.95f, 0.85f, 0.7f), radius: 0.12f, angle: 3, euler: euler, max: 160, sizeEnd: 0.45f);
            PointLight("Light_" + (s < 0 ? "Fire" : "Water"), g, from, hex, 4, 2.5f);
        }
        Particles("Merge", g, at, ParticleMat("M34_FX_Dust", "#E8D8B0", true, 0.5f), 30, 1.8f, 1.2f, 0.14f, new Color(1f, 0.9f, 0.7f, 1f), new Color(0.6f, 0.95f, 1f, 0.8f), radius: 0.4f, angle: 35, max: 90);
        g.gameObject.SetActive(false);
    }
}
