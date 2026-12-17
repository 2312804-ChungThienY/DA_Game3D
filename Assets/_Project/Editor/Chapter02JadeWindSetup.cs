using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Cột gió trắng ngọc xoắn nhẹ của C2, làm hoàn toàn bằng tài nguyên trong project.
// Thay bản Vefects: giấy phép Vefects không cho đưa nguồn lên kho công khai, nên máy clone từ Git bị thiếu prefab.
// Chỉ là hình ảnh; WindColumn vẫn giữ việc bật/tắt và lực nâng.
public static class Chapter02JadeWindSetup
{
    public const string ScenePath = "Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    public const string EffectName = "VIS_C2_JadeWind";
    private const string Art = "Assets/_Project/Art/Chapter02Approved/JadeWind";
    private const string PrefabPath = Art + "/PF_C2_JadeWind.prefab";
    private const string Backup = "SourceAssets/SceneBackups/C2JadeWind/2026-12-15/03_GiengTroiChimLac.unity";
    private const float RiseSpeed = 1.35f;

    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Rebuild Jade Wind")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || PrefabStageUtility.GetCurrentPrefabStage() != null)
            throw new InvalidOperationException("Cần dừng Play Mode, biên dịch xong và đóng Prefab Stage.");
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || SceneManager.sceneCount != 1 || scene.isDirty)
            throw new InvalidOperationException("Chỉ chạy khi scene 03 đang mở một mình và không có thay đổi chưa lưu.");

        WindColumn[] winds = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindColumn>(true)).ToArray();
        if (winds.Length != 7) throw new InvalidOperationException($"Cần 7 cột gió, đang có {winds.Length}.");
        string[] before = winds.Select(Contract).ToArray();
        if (!File.Exists(Backup))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Backup));
            File.Copy(ScenePath, Backup);
        }

        GameObject prefab = BuildPrefab();
        foreach (WindColumn wind in winds)
        {
            Transform visual = Visual(wind).transform;
            foreach (Transform child in visual.Cast<Transform>().ToArray())
                if (child.name.StartsWith("VIS_Vefects_JadeUpdraft") || child.name == EffectName)
                    UnityEngine.Object.DestroyImmediate(child.gameObject);

            Bounds bounds = wind.GetComponent<Collider>().bounds;
            GameObject fx = (GameObject)PrefabUtility.InstantiatePrefab(prefab, visual);
            fx.name = EffectName;
            fx.transform.position = new Vector3(bounds.center.x, bounds.min.y + 0.025f, bounds.center.z);
            fx.transform.rotation = Quaternion.identity;
            Vector3 s = visual.lossyScale;
            fx.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
            // Thời gian sống theo chiều cao cột để vệt gió tan đúng đỉnh cột.
            foreach (string layer in new[] { "Streaks", "Ribbons" })
            {
                ParticleSystem ps = fx.transform.Find(layer).GetComponent<ParticleSystem>();
                ParticleSystem.MainModule main = ps.main;
                main.startLifetime = bounds.size.y / RiseSpeed;
                PrefabUtility.RecordPrefabInstancePropertyModifications(ps);
            }
        }

        if (!before.SequenceEqual(winds.Select(Contract))) throw new InvalidOperationException("Thông số gameplay của cột gió bị đổi; không lưu scene.");
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Không lưu được scene 03.");
        AssetDatabase.SaveAssets();
    }

    private static GameObject Visual(WindColumn w) => (GameObject)new SerializedObject(w).FindProperty("visual").objectReferenceValue;

    private static string Contract(WindColumn w) =>
        EditorJsonUtility.ToJson(w) + EditorJsonUtility.ToJson(w.GetComponent<Collider>()) + EditorJsonUtility.ToJson(w.transform);

    private static GameObject BuildPrefab()
    {
        if (!AssetDatabase.IsValidFolder(Art)) AssetDatabase.CreateFolder("Assets/_Project/Art/Chapter02Approved", "JadeWind");
        // Vệt: đầu nhọn, mép mềm. U chạy dọc vệt, V chạy ngang.
        Material streak = Mat("M_C2_WindStreak", Tex("T_C2_WindStreak", 128, 32, (u, v) =>
            new Color(1, 1, 1, Mathf.Pow(Mathf.Sin(u * Mathf.PI), 1.3f) * Mathf.Pow(Mathf.Sin(v * Mathf.PI), 2f))));
        Material dust = Mat("M_C2_WindDust", Tex("T_C2_WindDust", 32, 32, (u, v) =>
            new Color(1, 1, 1, Mathf.SmoothStep(1, 0, Mathf.Clamp01(new Vector2(u - .5f, v - .5f).magnitude * 2f)))));
        Material leaf = Mat("M_C2_WindLeaf", Tex("T_C2_WindLeaf", 64, 64, (u, v) =>
        {
            float half = 0.26f * Mathf.Pow(Mathf.Sin(Mathf.Clamp01((u - .05f) / .9f) * Mathf.PI), .8f), d = Mathf.Abs(v - .5f);
            float vein = Mathf.Lerp(.72f, 1f, Mathf.Clamp01(d / .03f));
            return new Color(vein, vein, vein, Mathf.Clamp01((half - d) * 40f));
        }));

        GameObject root = new GameObject("PF_C2_JadeWind");
        try
        {
            Color jade = new Color(.87f, .98f, .95f);
            Layer(root, "Streaks", streak, 48, 7f, 7f / RiseSpeed, .045f, .07f, With(jade, .6f), .82f, RiseSpeed, 1.1f, .18f);
            Layer(root, "Ribbons", streak, 16, 2f, 7f / RiseSpeed, .16f, .26f, With(jade, .13f), .5f, RiseSpeed, .7f, .26f);
            ParticleSystem leaves = Layer(root, "Leaves", leaf, 10, 1.4f, 2.2f, .08f, .14f, new Color(.6f, .75f, .46f, .75f), .72f, .8f, .45f, 0f);
            ParticleSystem.MainModule lm = leaves.main;
            lm.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            ParticleSystem.RotationOverLifetimeModule spin = leaves.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-1.4f, 1.4f);
            Layer(root, "Dust", dust, 24, 8f, 1.8f, .025f, .05f, With(jade, .3f), .72f, .5f, .45f, 0f);
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
            return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }

    private static Color With(Color c, float a) { c.a = a; return c; }

    private static ParticleSystem Layer(GameObject root, string name, Material mat, int max, float rate, float life, float sizeMin, float sizeMax,
        Color color, float radius, float rise, float orbit, float trail)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = ps.main;
        main.duration = 8; main.loop = true; main.prewarm = true; main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.startSpeed = 0; main.startLifetime = life; main.maxParticles = max;
        main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
        main.startColor = color;
        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = rate;
        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = radius; shape.radiusThickness = trail > 0 ? .25f : 1f; shape.rotation = new Vector3(90, 0, 0);
        ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
        velocity.enabled = true; velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.y = rise; velocity.orbitalY = orbit;
        Gradient fade = new Gradient();
        fade.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .12f), new GradientAlphaKey(.7f, .72f), new GradientAlphaKey(0, 1) });
        ParticleSystem.ColorOverLifetimeModule over = ps.colorOverLifetime;
        over.enabled = true; over.color = fade;

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        if (trail > 0)
        {
            ParticleSystem.TrailModule t = ps.trails;
            t.enabled = true; t.ratio = 1; t.lifetime = trail; t.worldSpace = false; t.dieWithParticles = true;
            t.inheritParticleColor = true; t.sizeAffectsWidth = true; t.widthOverTrail = 1; t.minVertexDistance = .08f;
            t.textureMode = ParticleSystemTrailTextureMode.Stretch;
            r.renderMode = ParticleSystemRenderMode.None;
            r.trailMaterial = mat;
        }
        return ps;
    }

    private static Texture2D Tex(string name, int w, int h, Func<float, float, Color> pixel)
    {
        string path = $"{Art}/{name}.png";
        Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, pixel((x + .5f) / w, (y + .5f) / h));
        File.WriteAllBytes(path, t.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static Material Mat(string name, Texture2D map)
    {
        string path = $"{Art}/{name}.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.SetTexture("_BaseMap", map);
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_Cull", 0); m.SetFloat("_ZWrite", 0);
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
        return m;
    }
}
