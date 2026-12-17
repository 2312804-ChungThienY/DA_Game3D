using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Xuất số đo của cảnh 02/03 cho bộ dựng hang trong Blender (SourceAssets/C1C2/Env). Chỉ đọc cảnh, không sửa.</summary>
public static class C12CaveExport
{
    const string Out = "SourceAssets/C1C2/Env/data/";
    static string F(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
    static string V(Vector3 v) { return "[" + F(v.x) + "," + F(v.y) + "," + F(v.z) + "]"; }
    static string PathOf(Transform t) { var s = t.name; while (t.parent != null) { t = t.parent; s = t.name + "/" + s; } return s.Replace("\"", "'"); }

    [MenuItem("Tools/Chapter 1-2/Environment/Export scene measurements")]
    public static string Run()
    {
        Directory.CreateDirectory(Out); Physics.SyncTransforms();
        bool c1 = SceneManager.GetActiveScene().name.StartsWith("02"); string ch = c1 ? "c1" : "c2";
        var sb = new StringBuilder("{\"colliders\":[\n"); bool first = true;
        foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
        {
            if (!c.enabled) continue;
            var b = c.bounds; var box = c as BoxCollider; var t = c.transform;
            sb.Append(first ? "" : ",\n"); first = false;
            sb.Append("{\"p\":\"" + PathOf(t) + "\",\"t\":\"" + c.GetType().Name.Replace("Collider", "") + "\",\"trig\":" + (c.isTrigger ? "true" : "false") + ",\"b\":" + V(b.min).TrimEnd(']') + "," + V(b.max).TrimStart('[') +
                      ",\"c\":" + V(box != null ? t.TransformPoint(box.center) : b.center) + ",\"s\":" + V(box != null ? Vector3.Scale(box.size, t.lossyScale) : b.size) + ",\"r\":" + V(t.eulerAngles) + "}");
        }
        sb.Append("],\n\"renderers\":[\n"); first = true;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
        {
            var mf = r.GetComponent<MeshFilter>(); if (!r.enabled || mf == null || mf.sharedMesh == null) continue; var b = r.bounds;
            sb.Append(first ? "" : ",\n"); first = false;
            sb.Append("{\"p\":\"" + PathOf(r.transform) + "\",\"m\":\"" + mf.sharedMesh.name.Replace("\"", "'") + "\",\"b\":" + V(b.min).TrimEnd(']') + "," + V(b.max).TrimStart('[') + ",\"pos\":" + V(r.transform.position) + ",\"r\":" + V(r.transform.eulerAngles) + "}");
        }
        sb.Append("]}"); File.WriteAllText(Out + ch + "_scene.json", sb.ToString());

        // Lưới đá: 1 = đá tự nhiên, 2 = công trình/đạo cụ của World, 3 = cả hai. Bỏ Gameplay (cửa, địch, An) để giữ lối đi thông suốt.
        var rock = new HashSet<Collider>(); var arch = new HashSet<Collider>(); var floor = new HashSet<Collider>();
        foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
        {
            if (c.isTrigger || !c.enabled) continue; string p = PathOf(c.transform); if (!p.StartsWith("World_Geometry")) continue; string n = c.name;
            if (n.StartsWith("Walkable_") || n.StartsWith("LinkFloor") || n.StartsWith("Neck_Safety") || n.StartsWith("Floor") || n.StartsWith("Plat_") || n.StartsWith("Ledge_") || n.StartsWith("Bridge")) { floor.Add(c); continue; }
            if (n.StartsWith("Cave") || n.StartsWith("Cliff") || n.Contains("Outcrop") || n.StartsWith("Continuous") || n.StartsWith("Winding") || n.StartsWith("Passage_Bank") || n.StartsWith("Closed_Neck") || n.StartsWith("Collision_Backface") || (n.StartsWith("Collision_") && p.Contains("ClosedJunctions")) || n.StartsWith("Wall_") || n.Contains("Shelf") || n.Contains("Natural_Rock") || n.Contains("NorthTurn")) rock.Add(c);
            else arch.Add(c);
        }
        Vector3 lo = c1 ? new Vector3(-42, 0, -24) : new Vector3(-24, -4, -24), hi = c1 ? new Vector3(54, 0, 326) : new Vector3(58, 40, 50);
        float h = c1 ? .4f : .5f; var ys = new List<float>();
        if (c1) ys.AddRange(new[] { .55f, 1.2f, 2f, 3f, 4.5f, 6.5f }); else for (float y = lo.y; y <= hi.y; y += .5f) ys.Add(y);
        int nx = Mathf.CeilToInt((hi.x - lo.x) / h) + 1, nz = Mathf.CeilToInt((hi.z - lo.z) / h) + 1; var data = new byte[nx * nz * ys.Count]; var buf = new Collider[64]; int k = 0;
        for (int j = 0; j < ys.Count; j++) for (int x = 0; x < nx; x++) for (int z = 0; z < nz; z++, k++)
        {
            int m = Physics.OverlapSphereNonAlloc(new Vector3(lo.x + x * h, ys[j], lo.z + z * h), h * .55f, buf, ~0, QueryTriggerInteraction.Ignore); byte v = 0;
            for (int i = 0; i < m; i++) { if (rock.Contains(buf[i])) v |= 1; else if (arch.Contains(buf[i])) v |= 2; else if (floor.Contains(buf[i])) v |= 4; }
            data[k] = v;
        }
        File.WriteAllBytes(Out + ch + "_grid.bin", data);
        // Cao độ mặt sàn thật (tia từ trên 2,2 m xuống) — chỉ chương 1 vì chương 2 nhiều tầng.
        if (c1)
        {
            var fl = new float[nx * nz]; k = 0; var hits = new RaycastHit[64];
            for (int x = 0; x < nx; x++) for (int z = 0; z < nz; z++, k++)
            {
                fl[k] = -99; int m = Physics.RaycastNonAlloc(new Vector3(lo.x + x * h, 6f, lo.z + z * h), Vector3.down, hits, 12, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < m; i++) if (floor.Contains(hits[i].collider)) fl[k] = Mathf.Max(fl[k], hits[i].point.y);
            }
            var bytes = new byte[fl.Length * 4]; System.Buffer.BlockCopy(fl, 0, bytes, 0, bytes.Length); File.WriteAllBytes(Out + ch + "_floor.bin", bytes);
        }
        var yy = new List<string>(); foreach (var y in ys) yy.Add(F(y));
        File.WriteAllText(Out + ch + "_grid.json", "{\"lo\":" + V(lo) + ",\"h\":" + F(h) + ",\"nx\":" + nx + ",\"nz\":" + nz + ",\"ys\":[" + string.Join(",", yy.ToArray()) + "]}");
        return ch + " rock " + rock.Count + " arch " + arch.Count + " floor " + floor.Count + " cells " + data.Length;
    }
}
