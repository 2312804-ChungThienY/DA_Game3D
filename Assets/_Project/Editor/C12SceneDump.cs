using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Liệt kê component gameplay của scene đang mở ra tệp, chỉ đọc.
public static class C12SceneDump
{
    static string PathOf(Transform t) => t.parent ? PathOf(t.parent) + "/" + t.name : t.name;
    public static string Dump(string file)
    {
        var l = new StringBuilder("=== " + EditorSceneManager.GetActiveScene().name + "\n");
        foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (!m || m.GetType().Namespace != null) continue; string p = PathOf(m.transform); if (!p.StartsWith("Gameplay") && !p.StartsWith("World_Geometry")) continue;
            var v = m.transform.position; l.AppendLine($"{m.GetType().Name} | {p} | {v.x:0.0},{v.y:0.0},{v.z:0.0} yaw{m.transform.eulerAngles.y:0}{(m.gameObject.activeInHierarchy ? "" : " OFF")}");
        }
        File.AppendAllText(file, l.ToString()); return l.Length.ToString();
    }
    public static string DumpScene(string scene, string file) { if (EditorSceneManager.GetActiveScene().isDirty) return "scene chưa lưu"; EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + scene + ".unity"); return Dump(file); }
}
