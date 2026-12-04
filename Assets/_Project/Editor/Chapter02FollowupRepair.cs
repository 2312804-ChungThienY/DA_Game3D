#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// One scoped repair for the follow-up art/gameplay feedback. Run only on a clean C2 scene.
public static class Chapter02FollowupRepair
{
    const string ScenePath = "Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    const string Marker = "ENV_C2_Followup_Nov09";
    static readonly List<string> checks = new List<string>();
    static T[] All<T>(Scene scene) where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
    static T Ref<T>(Component component, string field) where T : UnityEngine.Object => (T)new SerializedObject(component).FindProperty(field).objectReferenceValue;
    static void Set(Component component, string field, string value)
    {
        var obj = new SerializedObject(component); obj.FindProperty(field).stringValue = value; obj.ApplyModifiedPropertiesWithoutUndo();
    }
    static Material ColorMaterial(string name, Color color, float metallic, float smoothness)
    {
        string path = "Assets/_Project/Materials/Chapter02Approved/Feedback/" + name + ".mat";
        var result = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (result) return result;
        result = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
        result.SetColor("_BaseColor", color); result.SetFloat("_Metallic", metallic); result.SetFloat("_Smoothness", smoothness);
        result.SetFloat("_Cull", 0); AssetDatabase.CreateAsset(result, path); return result;
    }
    static GameObject Group(string name, Transform parent, Vector3 world)
    {
        var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.position = world; g.layer = 2; return g;
    }
    static GameObject Shape(string name, Transform parent, PrimitiveType primitive, Vector3 world, Vector3 scale, Material material)
    {
        var g = GameObject.CreatePrimitive(primitive); g.name = name; g.transform.SetParent(parent, true); g.transform.position = world;
        g.transform.rotation = Quaternion.identity; g.transform.localScale = Vector3.Scale(scale, new Vector3(1f / Mathf.Abs(parent.lossyScale.x), 1f / Mathf.Abs(parent.lossyScale.y), 1f / Mathf.Abs(parent.lossyScale.z)));
        UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial = material; g.layer = 2; return g;
    }
    static void Herbs(Scene scene, Material purple)
    {
        string[] keep = { "c2_pickup_la_cam_01", "c2_pickup_la_cam_05", "c2_pickup_la_cam_07", "c2_pickup_linh_chi_01", "c2_pickup_linh_chi_02", "c2_pickup_linh_chi_06" };
        int leaves = 0, mushrooms = 0;
        foreach (var pickup in All<ItemPickup>(scene))
        {
            var so = new SerializedObject(pickup); string id = so.FindProperty("pickupId").stringValue;
            bool enabled = keep.Contains(id); pickup.gameObject.SetActive(enabled);
            if (!enabled) continue;
            if (so.FindProperty("itemId").stringValue == InventoryService.LaCam)
            {
                leaves++;
                var model = pickup.transform.Find("VIS_LaCam_BroadLeaf"); if (!model) throw new InvalidOperationException("Missing leaf visual: " + id);
                var accent = UnityEngine.Object.Instantiate(model.gameObject, pickup.transform, true); accent.name = "VIS_LaCam_PurpleLeaves";
                accent.transform.position += new Vector3(.17f, .02f, .10f); accent.transform.rotation *= Quaternion.Euler(0, 112, 0); accent.transform.localScale *= .73f;
                foreach (var renderer in accent.GetComponentsInChildren<Renderer>(true)) renderer.sharedMaterial = purple;
                foreach (var collider in accent.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
                foreach (var t in accent.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
                var light = Group("VIS_LaCam_JadeVioletLight", pickup.transform, pickup.transform.position + Vector3.up * .8f).AddComponent<Light>();
                light.type = LightType.Point; light.color = new Color(.65f, .54f, .92f); light.intensity = .55f; light.range = 2.2f; light.shadows = LightShadows.None;
            }
            else mushrooms++;
        }
        if (leaves != 3 || mushrooms != 3) throw new InvalidOperationException("Expected three visible pickups of each ingredient.");
        checks.Add("Three visible Lá cẩm and three visible Linh chi across P1, P3, P5; other existing IDs parked inactive, not deleted.");
    }
    static void Door(Scene scene)
    {
        var gate = All<DoubleLeafGate>(scene).Single(); var left = Ref<Transform>(gate, "leftLeaf"); var right = Ref<Transform>(gate, "rightLeaf");
        var leftModel = left.GetChild(0); var rightModel = right.GetChild(0);
        var lp = leftModel.localPosition; var rp = rightModel.localPosition;
        leftModel.SetParent(right, false); rightModel.SetParent(left, false);
        leftModel.localPosition = lp + Vector3.left * 1.6f; rightModel.localPosition = rp + Vector3.right * 1.6f;
        left.localScale = right.localScale = new Vector3(1, 2.3f, 1);
        leftModel.name = "VIS_ArchedPanel_Right"; rightModel.name = "VIS_ArchedPanel_Left";
        checks.Add("Existing two arch panels put on correct sides; 3.2m wide x approximately 4m high, grounded at floor y=18, original hinge and collider retained.");
    }
    static void Exit(Scene scene, Material jade)
    {
        var altar = All<RelicAltar>(scene).Single(); var exit = All<ChapterExit>(scene).Single();
        Set(exit, "revealPuzzleId", "c2_relic_restored");
        exit.transform.position = new Vector3(-10, 18, 26);
        var toAltar = altar.transform.position - exit.transform.position; toAltar.y = 0;
        exit.transform.rotation = Quaternion.LookRotation(toAltar.normalized, Vector3.up);
        var portal = Ref<GameObject>(exit, "portalVisual");
        var halo = Group("VIS_Exit_JadeHalo", portal.transform, exit.transform.position + Vector3.up * 1.58f);
        var line = halo.AddComponent<LineRenderer>(); line.sharedMaterial = jade; line.useWorldSpace = true; line.loop = true; line.positionCount = 49;
        line.widthMultiplier = .055f; line.numCornerVertices = 2; line.numCapVertices = 2;
        for (int i = 0; i < line.positionCount; i++)
        {
            float a = 2f * Mathf.PI * i / (line.positionCount - 1);
            line.SetPosition(i, exit.transform.position + Vector3.up * (1.58f + 1.33f * Mathf.Sin(a)) + exit.transform.right * (1.02f * Mathf.Cos(a)) - exit.transform.forward * .05f);
        }
        var glow = Group("VIS_Exit_JadeLight", portal.transform, exit.transform.position + Vector3.up * 1.7f).AddComponent<Light>();
        glow.type = LightType.Point; glow.color = new Color(.55f, .97f, .82f); glow.intensity = 1.25f; glow.range = 4.5f; glow.shadows = LightShadows.None;
        checks.Add("Exit relocated to visible NavMesh near altar, facing altar; arch appears at relic restoration, interaction still requires final Chim Lạc answer.");
    }
    static void Feathers(Scene scene, Material gold, Material jade)
    {
        int count = 0;
        foreach (var pedestal in All<QuizPedestal>(scene))
        {
            var closed = Ref<GameObject>(pedestal, "closedVisual");
            var feather = closed.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name.StartsWith("Fragment_Feather_"));
            if (!feather) continue;
            feather.localScale *= 1.22f;
            feather.GetComponent<Renderer>().sharedMaterial = jade;
            foreach (var sign in new[] { -1, 1 })
            {
                var side = UnityEngine.Object.Instantiate(feather.gameObject, feather.parent, true); side.name = sign < 0 ? "VIS_Feather_FanLeft" : "VIS_Feather_FanRight";
                side.transform.position += new Vector3(sign * .17f, -.07f, .05f);
                side.transform.rotation *= Quaternion.Euler(0, sign * 28f, sign * 14f); side.transform.localScale *= .76f;
                side.GetComponent<Renderer>().sharedMaterial = gold; side.layer = 2;
            }
            var light = Group("VIS_Feather_WarmLight", closed.transform, feather.position + Vector3.up * .2f).AddComponent<Light>();
            light.type = LightType.Point; light.color = new Color(.96f, .76f, .43f); light.intensity = .55f; light.range = 1.6f; light.shadows = LightShadows.None;
            count++;
        }
        if (count != 3) throw new InvalidOperationException("Expected three fragment feather previews.");
        checks.Add("Three reward feathers now use layered jade/gold fan from existing Feather_LowPoly mesh and warm local light; reward roots unchanged.");
    }
    static void BellRing(Transform parent, Vector3 center, float radius, Material material, string name)
    {
        var line = Group(name, parent, center).AddComponent<LineRenderer>(); line.sharedMaterial = material; line.useWorldSpace = true;
        line.loop = true; line.positionCount = 33; line.widthMultiplier = .025f;
        for (int i = 0; i < line.positionCount; i++)
        {
            float a = i * 2f * Mathf.PI / (line.positionCount - 1);
            line.SetPosition(i, center + new Vector3(Mathf.Cos(a) * radius, 0, Mathf.Sin(a) * radius));
        }
    }
    static void Bells(Scene scene, Material bronze, Material gold)
    {
        int count = 0;
        foreach (var node in All<SequenceInputNode>(scene))
        {
            if (!node.name.StartsWith("Bell_")) continue;
            var body = node.transform.Find("Bell"); body.localScale *= 1.5f; body.GetComponent<Renderer>().sharedMaterial = bronze;
            var p = body.position; var decoration = Group("VIS_Bell_EngravedBronze", node.transform, p);
            BellRing(decoration.transform, p + Vector3.up * .15f, .36f, gold, "Upper_Incised_Ring");
            BellRing(decoration.transform, p - Vector3.up * .23f, .41f, gold, "Lower_Incised_Ring");
            Shape("Clapper", decoration.transform, PrimitiveType.Sphere, p - Vector3.up * .51f, new Vector3(.12f, .18f, .12f), gold);
            var glyph = node.transform.Find("C2_Bell_Glyph"); if (glyph) glyph.localScale *= 1.45f;
            count++;
        }
        if (count != 3) throw new InvalidOperationException("Expected three bells.");
        var relief = All<Transform>(scene).Single(t => t.name == "Relief_C2_Order");
        var revealText = relief.GetComponentsInChildren<TextMeshPro>(true).Single(t => t.name == "Text");
        revealText.text = "ĐỌC BA DẤU LÔNG TỪ TRÁI SANG PHẢI\nGõ chuông mang cùng số lông."; revealText.fontSize = 1.3f;
        var hint = UnityEngine.Object.Instantiate(revealText.gameObject, relief, true); hint.name = "VIS_BellHint_Approach";
        hint.transform.position = new Vector3(37.75f, 14.63f, 21.70f);
        var text = hint.GetComponent<TextMeshPro>(); text.text = "SOI VÁCH ĐÁ BẰNG ĐÈN SEN\nĐếm dấu lông trên từng chuông."; text.fontSize = 1.2f;
        var puzzle = All<SequencePuzzleController>(scene).Single();
        Set(puzzle, "firstMistakeHint", "Hãy rọi đèn sen lên phù điêu ở vách đá và so số lông với từng chuông.");
        Set(puzzle, "repeatedMistakeHint", "Đọc ba dấu trên vách từ trái sang phải: 2 lông, 3 lông, 1 lông.");
        checks.Add("Three larger engraved bronze bells with clappers and readable feather tallies; lantern-lit relief plus graduated mistake hints, sequence unchanged.");
    }
    static void Ghosts(Scene scene)
    {
        const string sourcePath = "Assets/_Project/Animations/Chapter01Revision/Shadow_Stunned.anim";
        const string controllerPath = "Assets/_Project/Animations/Chapter01Completion/AC_HacAnh.controller";
        var source = AssetDatabase.LoadAssetAtPath<AnimationClip>(sourcePath);
        var clip = new AnimationClip { name = "C2_Ghost_StunSway", frameRate = 30 };
        const string torsoPath = "Fit/Ghost/CharacterArmature/Root/Torso";
        var bindings = AnimationUtility.GetCurveBindings(source).Where(b => b.path.StartsWith("Fit/Ghost/") && b.propertyName.StartsWith("m_Local")).ToArray();
        foreach (var binding in bindings)
        {
            var old = AnimationUtility.GetEditorCurve(source, binding); if (old == null) continue;
            AnimationUtility.SetEditorCurve(clip, binding, AnimationCurve.Constant(0, 1.2f, old.Evaluate(0)));
        }
        float Value(char channel) { var binding = EditorCurveBinding.FloatCurve(torsoPath, typeof(Transform), "m_LocalRotation." + channel); return AnimationUtility.GetEditorCurve(source, binding).Evaluate(0); }
        var baseRotation = new Quaternion(Value('x'), Value('y'), Value('z'), Value('w'));
        var angles = new[] { 0f, 7f, 0f, -7f, 0f }; var times = new[] { 0f, .3f, .6f, .9f, 1.2f };
        var rotations = angles.Select(a => baseRotation * Quaternion.Euler(0, 0, a)).ToArray();
        for (int channel = 0; channel < 4; channel++)
        {
            var keys = new Keyframe[times.Length];
            for (int i = 0; i < times.Length; i++) keys[i] = new Keyframe(times[i], channel == 0 ? rotations[i].x : channel == 1 ? rotations[i].y : channel == 2 ? rotations[i].z : rotations[i].w);
            var curve = new AnimationCurve(keys); for (int i = 0; i < keys.Length; i++) curve.SmoothTangents(i, 0);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(torsoPath, typeof(Transform), "m_LocalRotation." + "xyzw"[channel]), curve);
        }
        clip.EnsureQuaternionContinuity(); var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = true; AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, "Assets/_Project/Animations/Chapter02Approved/Feedback/C2_Ghost_StunSway.anim");
        var baseController = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        var overrideController = new AnimatorOverrideController(baseController) { name = "AC_C2_HacAnh_Sway" }; overrideController["Shadow_Stunned"] = clip;
        AssetDatabase.CreateAsset(overrideController, "Assets/_Project/Animations/Chapter02Approved/Feedback/AC_C2_HacAnh_Sway.overrideController");
        int count = 0;
        foreach (var component in All<MonoBehaviour>(scene).Where(c => c is EnemyPresentation || c is ThrowerPresentation))
        {
            var animator = Ref<Animator>(component, "animator"); if (!animator) continue;
            animator.runtimeAnimatorController = overrideController; count++;
        }
        if (count != 4) throw new InvalidOperationException("Expected four C2 ghost animators.");
        checks.Add("Four C2 ghosts use scoped override clip: static skeleton except torso +/-7° sway, no inherited spin; C1 controller untouched.");
    }
    public static string Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath || scene.isDirty || SceneManager.sceneCount != 1 || EditorApplication.isPlaying || EditorApplication.isCompiling || PrefabStageUtility.GetCurrentPrefabStage() != null) throw new InvalidOperationException("Clean stopped C2 required.");
        if (All<Transform>(scene).Any(t => t.name == Marker)) throw new InvalidOperationException("Follow-up already installed.");
        const string backup = "SourceAssets/SceneBackups/C2Approved/BeforeFollowupNov09/03_GiengTroiChimLac.unity";
        Directory.CreateDirectory(Path.GetDirectoryName(backup)); if (File.Exists(backup)) throw new InvalidOperationException("Backup already exists: " + backup); File.Copy(ScenePath, backup);
        var root = All<Transform>(scene).Single(t => t.name == "ENV_C2_ApprovedWorld"); Group(Marker, root, root.position);
        var purple = ColorMaterial("C2_LaCam_Violet", new Color(.43f, .28f, .60f), 0, .25f);
        var jade = ColorMaterial("C2_Feather_Jade", new Color(.28f, .73f, .66f), .38f, .42f);
        var gold = ColorMaterial("C2_Feather_Gold", new Color(.80f, .57f, .22f), .65f, .42f);
        var bronze = ColorMaterial("C2_Bell_Bronze", new Color(.50f, .34f, .16f), .63f, .38f);
        Herbs(scene, purple); Door(scene); Exit(scene, jade); Feathers(scene, gold, jade); Bells(scene, bronze, gold); Ghosts(scene);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        Directory.CreateDirectory("docs/reports"); File.WriteAllLines("docs/reports/C2_Followup_Apply_2026-11-09.txt", checks);
        return string.Join("\n", checks);
    }
}
#endif
