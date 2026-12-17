using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Ảnh đối chiếu C1–C2 với hồ sơ PDF: dải khung của clip trên prefab, và ảnh cảnh từ một điểm nhìn.
public static class C12Capture
{
    const string Out = "docs/qa/c1c2_pdf/unity/";

    static Texture2D Shot(Camera cam, int w, int h)
    {
        var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB, 4); cam.targetTexture = rt; cam.Render(); var old = RenderTexture.active; RenderTexture.active = rt;
        var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = old; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt); return t;
    }

    static void Save(Texture2D t, string name) { Directory.CreateDirectory(Out); File.WriteAllBytes(Out + name + ".jpg", t.EncodeToJPG(88)); Object.DestroyImmediate(t); }

    // Dải khung: mở cảnh trống để không đụng scene đang làm.
    public static string Clips(string prefab, string fbx, string name, float height, float width, float yaw, params string[] rows)
    {
        if (EditorSceneManager.GetActiveScene().isDirty) return "scene đang có thay đổi chưa lưu";
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.42f, .45f, .50f);
        var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.6f; sun.color = new Color(1, .95f, .85f); sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(48, 150, 0);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.transform.localScale = Vector3.one * 4; var fm = new Material(Shader.Find("Universal Render Pipeline/Lit")); fm.SetColor("_BaseColor", new Color(.42f, .40f, .35f)); floor.GetComponent<Renderer>().sharedMaterial = fm;
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(C12CreatureSetup.Pf + prefab + ".prefab")); g.GetComponent<LODGroup>().ForceLOD(0); foreach (var s in g.GetComponentsInChildren<SkinnedMeshRenderer>(true)) s.forceMatrixRecalculationPerRender = true;
        var cam = new GameObject("Cam").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.32f, .34f, .38f); cam.fieldOfView = 24; float d = width / 2 / Mathf.Tan(12 * Mathf.Deg2Rad); var dir = Quaternion.Euler(8, yaw, 0) * Vector3.forward; var look = Vector3.up * height; cam.transform.position = look - dir * d; cam.transform.LookAt(look);
        var clips = AssetDatabase.LoadAllAssetsAtPath(C12CreatureSetup.Mdl + fbx + ".fbx").OfType<AnimationClip>().ToArray(); const int S = 300; int cols = rows.Max(r => r.Split(',').Length - 1);
        var sheet = new Texture2D(S * cols, S * rows.Length, TextureFormat.RGB24, false);
        for (int y = 0; y < rows.Length; y++)
        {
            var q = rows[y].Split(','); var c = clips.First(x => x.name == q[0]);
            for (int x = 1; x < q.Length; x++) { c.SampleAnimation(g, float.Parse(q[x]) / 30f); var t = Shot(cam, S, S); sheet.SetPixels((x - 1) * S, (rows.Length - 1 - y) * S, S, S, t.GetPixels()); Object.DestroyImmediate(t); }
        }
        sheet.Apply(); Save(sheet, name); return name;
    }

    // Ảnh cảnh với đúng hậu kỳ của camera chính.
    public static string View(string name, Vector3 from, Vector3 to, float fov = 60, int w = 1280, int h = 720)
    {
        var go = new GameObject("QA_Cam") { hideFlags = HideFlags.HideAndDontSave }; var cam = go.AddComponent<Camera>(); var main = Camera.main; if (main) cam.CopyFrom(main); cam.cullingMask = ~(1 << 5); cam.fieldOfView = fov; cam.nearClipPlane = .1f;
        var data = go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); data.renderPostProcessing = true; data.volumeLayerMask = ~0;
        go.transform.position = from; go.transform.LookAt(to); var t = Shot(cam, w, h); Save(t, name); Object.DestroyImmediate(go); return name;
    }

    // "ten x,y,z x,y,z fov; ..." : chụp nhiều góc một lần, có chạy thử hạt để thấy mây/lửa.
    public static string Set(string spec)
    {
        foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude)) if (!ps.transform.parent || !ps.transform.parent.GetComponentInParent<ParticleSystem>()) ps.Simulate(ps.name.StartsWith("VFX_C") || ps.name.StartsWith("VFX_M") ? 24 : 5, true, true);
        System.Func<string, Vector3> V = q => { var a = q.Split(',').Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); return new Vector3(a[0], a[1], a[2]); };
        var l = spec.Split(';').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray(); for (int i = -1; i < l.Length; i++) { var f = l[Mathf.Max(0, i)].Split(' '); View("env/" + f[0], V(f[1]), V(f[2]), float.Parse(f[3])); }
        return l.Length + " ảnh";
    }
}
