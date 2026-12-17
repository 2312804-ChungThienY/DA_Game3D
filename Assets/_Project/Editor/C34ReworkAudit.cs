using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Lượt cải tạo hang động C3/C4: ảnh trước/sau cùng góc nhìn + "dấu vân tay" collider/gameplay để chứng minh không đổi layout.
public static class C34ReworkAudit
{
    public const string QaDir = "docs/qa/c34_cave_rework";
    struct View { public string n; public Vector3 p, t; public View(string a, float x, float y, float z, float u, float v, float w) { n = a; p = new Vector3(x, y, z); t = new Vector3(u, v, w); } }

    static readonly View[] C3 =
    {
        new View("c3_p1_a", .6f, 1.9f, -7.4f, 0, 1.8f, 8), new View("c3_p1_b", 6.6f, 2f, -6.2f, -5, 1.4f, 5),
        new View("c3_p2_a", .6f, 2f, 9.3f, 0, 1, 24), new View("c3_p2_b", -4.6f, 2f, 14.6f, 4, 1, 26),
        new View("c3_p3_a", .6f, 0, 33.6f, 0, -.4f, 46), new View("c3_p3_b", 6.2f, 0, 44.6f, -5, -1, 35),
        new View("c3_p4_a", 1.6f, 0, 47.9f, 0, -1, 57), new View("c3_p4_b", .5f, .1f, 57.4f, 0, -1.1f, 66), new View("c3_p4_c", -4.2f, 0, 66.6f, 3, -1, 71),
        new View("c3_p5_a", -3f, -1.8f, 77f, 0, -1.6f, 92), new View("c3_p5_b", 1f, -.8f, 90.2f, 0, -3, 78),
    };
    static readonly View[] C4 =
    {
        new View("c4_p1_a", .6f, 2, -7.4f, 0, .6f, 8), new View("c4_p1_b", -6.6f, 2, 8.6f, 4, 0, -4),
        new View("c4_p2_a", .6f, 2, 10.4f, 0, 1, 27), new View("c4_p2_b", 6.2f, 2, 27.2f, -4, -1, 14),
        new View("c4_p3_a", .5f, 2, 32.4f, -1, 0, 46), new View("c4_p3_b", 3.2f, 2f, 45.4f, -5, -1, 35),
        new View("c4_p4_a", -3.6f, 2, 50.3f, -1.6f, .8f, 70), new View("c4_p4_b", 4, 2, 73.4f, -2, 0, 55),
        new View("c4_p5_a", .5f, 2, 76.8f, 0, 1, 92), new View("c4_p5_b", -8.6f, 2, 90f, 4, .5f, 80), new View("c4_p5_c", .6f, 2.3f, 95.6f, -.6f, 2.2f, 103),
    };

    static bool IsC3 => EditorSceneManager.GetActiveScene().name.StartsWith("04_");

    // tag: "before" / "after". only: tiền tố để chụp lại một phòng.
    public static string Capture(string tag, string only = null, int w = 1280, int h = 720)
    {
        int n = 0;
        foreach (var v in IsC3 ? C3 : C4)
        {
            if (only != null && !only.Split(',').Any(o => v.n.StartsWith(o))) continue;
            C34QaCapture.Shot($"{QaDir}/{tag}/{v.n}.png", v.p, v.t, 52f, w, h, 4f);
            n++;
        }
        return n + " ảnh " + tag;
    }

    static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;
    static string F(Vector3 v) => string.Format(CultureInfo.InvariantCulture, "{0:F3},{1:F3},{2:F3}", v.x, v.y, v.z);

    // Mọi collider (kể cả tắt) và mọi MonoBehaviour gameplay: đường dẫn + pose + dữ liệu serialize.
    public static string Fingerprint(string tag)
    {
        var lines = new List<string>();
        foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include))
            lines.Add($"COL {PathOf(c.transform)} {c.GetType().Name} trig={c.isTrigger} en={c.enabled} act={c.gameObject.activeSelf} layer={c.gameObject.layer} pos={F(c.transform.position)} rot={F(c.transform.eulerAngles)} scl={F(c.transform.lossyScale)} " +
                      (c is BoxCollider b ? "box " + F(b.center) + " " + F(b.size) : c is SphereCollider s ? "sph " + F(s.center) + " " + s.radius : c is CapsuleCollider k ? "cap " + F(k.center) + " " + k.radius + " " + k.height : c is MeshCollider m ? "mesh " + (m.sharedMesh ? m.sharedMesh.name + m.sharedMesh.vertexCount : "-") : ""));
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (!mb) continue;
            string ns = mb.GetType().Namespace ?? "";
            if (ns.StartsWith("UnityEngine.Rendering")) continue;   // dữ liệu đèn/volume thuộc lớp hình
            string json = EditorJsonUtility.ToJson(mb);
            lines.Add($"MB {PathOf(mb.transform)} {mb.GetType().Name} en={mb.enabled} pos={F(mb.transform.position)} {json}");
        }
        lines.Sort(System.StringComparer.Ordinal);
        Directory.CreateDirectory("Temp/C34Rework");
        string f = $"Temp/C34Rework/{EditorSceneManager.GetActiveScene().name}_{tag}.txt";
        File.WriteAllLines(f, lines);
        return $"{f}: {lines.Count(l => l.StartsWith("COL"))} collider, {lines.Count(l => l.StartsWith("MB"))} script";
    }

    public static string Compare()
    {
        string s = EditorSceneManager.GetActiveScene().name;
        var a = File.ReadAllLines($"Temp/C34Rework/{s}_before.txt"); var b = File.ReadAllLines($"Temp/C34Rework/{s}_after.txt");
        var gone = a.Except(b).ToArray(); var add = b.Except(a).ToArray();
        return $"trước {a.Length} / sau {b.Length}; mất/đổi {gone.Length}; mới {add.Length}\n" + string.Join("\n", gone.Take(10).Select(x => "- " + x.Substring(0, Mathf.Min(300, x.Length)))) + "\n" + string.Join("\n", add.Take(10).Select(x => "+ " + x.Substring(0, Mathf.Min(300, x.Length))));
    }

    // Xuất hình học cảnh cho bộ sinh Blender: renderer + collider, tọa độ thế giới.
    public static string Export()
    {
        var sb = new StringBuilder("{\"renderers\":[");
        bool first = true;
        string B(Bounds b) => "[" + F(b.min) + "," + F(b.max) + "]";
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
        {
            if (!r.TryGetComponent(out MeshFilter mf) || !mf.sharedMesh || PathOf(r.transform).Contains("PrototypeRig")) continue;
            if (!first) sb.Append(','); first = false;
            sb.Append($"\n{{\"p\":\"{PathOf(r.transform)}\",\"m\":\"{mf.sharedMesh.name}\",\"b\":{B(r.bounds)},\"pos\":[{F(r.transform.position)}],\"yaw\":{r.transform.eulerAngles.y.ToString("F2", CultureInfo.InvariantCulture)},\"s\":[{F(r.transform.lossyScale)}],\"r\":[{F(r.transform.right)}],\"u\":[{F(r.transform.up)}],\"f\":[{F(r.transform.forward)}],\"on\":{(r.enabled && r.gameObject.activeInHierarchy ? "true" : "false")}}}");
        }
        sb.Append("],\"colliders\":["); first = true;
        foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude))
        {
            if (PathOf(c.transform).Contains("PrototypeRig")) continue;
            if (!first) sb.Append(','); first = false;
            sb.Append($"\n{{\"p\":\"{PathOf(c.transform)}\",\"trig\":{(c.isTrigger ? "true" : "false")},\"b\":{B(c.bounds)}}}");
        }
        sb.Append("]}");
        Directory.CreateDirectory("SourceAssets/C3C4/Rework");
        string f = "SourceAssets/C3C4/Rework/" + (IsC3 ? "c3" : "c4") + "_scene.json";
        File.WriteAllText(f, sb.ToString());
        return f;
    }
}
