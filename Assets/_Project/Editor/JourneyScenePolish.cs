using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class JourneyScenePolish
{
    private const string Scenes = "Assets/_Project/Scenes/";
    private const string HintPrefab = "Assets/_Project/Prefabs/Chapter01_02/PF_BiaGoiY.prefab";

    public static string Apply()
    {
        if (Application.isPlaying || PrefabStageUtility.GetCurrentPrefabStage() != null ||
            EditorSceneManager.GetSceneManagerSetup().Any(s => s.isLoaded && SceneManager.GetSceneByPath(s.path).isDirty))
            throw new InvalidOperationException("Cần Edit Mode và các scene đang mở đã lưu.");

        var report = new List<string>();
        Edit("02_HangLinhMach", FixCamp, report);
        Edit("05_SongNgamThuyTinh", FixLore, report);
        Edit("06_TrucLinhMach", PlaceFinalGuides, report);
        return string.Join("\n", report);
    }

    private static void Edit(string name, Func<Scene, List<string>, int> edit, List<string> report)
    {
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = SceneManager.GetSceneByPath(Scenes + name + ".unity");
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(Scenes + name + ".unity", OpenSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            Physics.SyncTransforms();
            if (edit(scene, report) > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Không lưu được " + name);
            }
        }
        finally
        {
            SceneManager.SetActiveScene(previous);
            if (opened) EditorSceneManager.CloseScene(scene, true);
        }
    }

    private static IEnumerable<T> InScene<T>(Scene scene) where T : Component =>
        scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true));

    private static int FixCamp(Scene scene, List<string> report)
    {
        int count = 0;
        foreach (var paper in InScene<PuzzleCluePickup>(scene).Where(c =>
            c.ClueId == WorldIds.GuideCampIntro || c.ClueId == WorldIds.GuideCampControls))
        {
            var foot = paper.transform.position;
            if (!FindFloor(scene, foot, out var floor)) { report.Add(paper.name + ": không tìm thấy sàn"); continue; }
            string standName = "Guide_Reading_Stone_" + paper.name;
            var stand = paper.transform.parent.Find(standName);
            if (stand == null)
            {
                var original = InScene<Transform>(scene).First(t => t.name == "Guide_Reading_Stone_Guide_Before_KimQuy");
                stand = Object.Instantiate(original, paper.transform.parent);
                stand.name = standName;
                foreach (var collider in stand.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
                stand.position = floor;
                var shape = Chapter01GuidePedestalSetup.GeometryBounds(stand.gameObject);
                stand.position += Vector3.up * (floor.y - shape.min.y);
            }
            var bounds = Chapter01GuidePedestalSetup.GeometryBounds(stand.gameObject);
            paper.transform.position = new Vector3(bounds.center.x, bounds.max.y + .015f, bounds.center.z);
            Record(paper.transform);
            report.Add(paper.name + " trên giá tại " + paper.transform.position.ToString("F2"));
            count++;
        }
        return count;
    }

    private static int FixLore(Scene scene, List<string> report)
    {
        int count = 0;
        foreach (var lore in InScene<LoreStele>(scene).Where(t => t.name.StartsWith("Lore_C4_P")))
        {
            var root = lore.transform;
            var text = lore.GetComponentInChildren<TMP_Text>(true);
            var point = root.Find("RevealPoint");
            var anchor = root.position;
            var outside = -text.transform.forward;
            outside.y = 0;
            outside.Normalize();
            var right = Vector3.Cross(Vector3.up, outside);
            var offsets = new[] { Vector3.zero, outside * .65f, right * .65f, -right * .65f,
                outside * 1.15f + right * .5f, outside * 1.15f - right * .5f };
            Vector3 best = anchor;
            Quaternion rotation = root.rotation;
            int bestScore = -1;
            foreach (var offset in offsets)
            {
                if (!FindFloor(scene, anchor + offset, out var floor) || Mathf.Abs(floor.y - anchor.y) > .47f) continue;
                foreach (float yaw in new[] { 0f, -35f, 35f, -65f, 65f, 180f })
                {
                    var direction = Quaternion.Euler(0, yaw, 0) * outside;
                    var aim = floor + Vector3.up * 1.18f + direction * .30f;
                    var standing = floor + direction * 1.85f;
                    if (!FindFloor(scene, standing, out var approach) || Mathf.Abs(approach.y - floor.y) > .50f) continue;
                    var eye = approach + Vector3.up * 1.38f;
                    if (Blocks(scene, root, eye, aim) || Physics.OverlapSphere(eye, .24f).Any(c =>
                        c.gameObject.scene == scene && !c.isTrigger && !c.transform.IsChildOf(root))) continue;
                    int score = 1000 - Mathf.RoundToInt(offset.magnitude * 160 + Mathf.Abs(yaw));
                    if (score <= bestScore) continue;
                    best = floor;
                    rotation = Quaternion.Euler(0, yaw, 0) * root.rotation;
                    bestScore = score;
                }
            }
            if (bestScore < 0) { report.Add(lore.name + ": cần xem tay vị trí tiếp cận"); continue; }
            root.SetPositionAndRotation(best, rotation);
            var outward = -text.transform.forward;
            var ray = new Ray(text.transform.position + outward, -outward);
            float front = 1f;
            foreach (var collider in root.GetComponentsInChildren<Collider>())
                if (collider.Raycast(ray, out var hit, 1.06f)) front = Mathf.Min(front, hit.distance);
            text.transform.position += outward * (1.025f - front);
            if (point != null)
            {
                point.position = text.transform.position + outward * .035f;
                Record(point);
            }
            Record(root);
            Record(text.transform);
            report.Add(lore.name + " sàn và hướng tiếp cận hợp lệ tại " + best.ToString("F2"));
            count++;
        }
        return count;
    }

    private static int PlaceFinalGuides(Scene scene, List<string> report)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HintPrefab);
        var panel = InScene<StoryCardPanel>(scene).Single();
        var positions = new[]
        {
            new Vector3(3.8f, 0, 9f), new Vector3(-3.15f, 0, 45.5f), new Vector3(-3.2f, 3, 93.5f),
            new Vector3(-3.45f, 3, 101.5f), new Vector3(3.15f, 3, 161.5f)
        };
        int count = 0;
        for (int i = 0; i < positions.Length; i++)
        {
            int room = i + 1;
            string name = "BiaGoiY_C5_P" + room;
            if (InScene<HintStele>(scene).Any(t => t.name == name)) continue;
            if (!FindFloor(scene, positions[i], out var floor)) { report.Add(name + ": không tìm thấy sàn"); continue; }
            var made = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            made.name = name;
            made.transform.SetPositionAndRotation(floor, Quaternion.Euler(0, floor.x > 0 ? 43 : -43, 0));
            var stele = made.GetComponent<HintStele>();
            JourneyFieldNotes.TryFind(name, out var note);
            var fields = new SerializedObject(stele);
            fields.FindProperty("title").stringValue = note.Title;
            fields.FindProperty("verse").stringValue = "Lời chỉ đường\n" + note.Title;
            fields.FindProperty("readPanel").objectReferenceValue = panel;
            fields.ApplyModifiedPropertiesWithoutUndo();
            var text = made.GetComponentInChildren<TMP_Text>();
            text.text = "Lời chỉ đường\n" + note.Title;
            Record(text);
            report.Add(name + ": " + floor.ToString("F2"));
            count++;
        }
        return count;
    }

    private static bool FindFloor(Scene scene, Vector3 guess, out Vector3 floor)
    {
        foreach (var hit in Physics.RaycastAll(guess + Vector3.up * .9f, Vector3.down, 2.5f, ~0, QueryTriggerInteraction.Ignore)
                     .OrderBy(h => h.distance))
        {
            if (hit.collider.gameObject.scene != scene || hit.normal.y < .73f ||
                hit.collider.gameObject.layer != LayerMask.NameToLayer("Environment")) continue;
            floor = hit.point;
            return true;
        }
        floor = default;
        return false;
    }

    private static bool Blocks(Scene scene, Transform target, Vector3 from, Vector3 to)
    {
        Vector3 offset = to - from;
        return Physics.RaycastAll(from, offset.normalized, offset.magnitude, ~0, QueryTriggerInteraction.Ignore)
            .Any(hit => hit.collider.gameObject.scene == scene && !hit.collider.transform.IsChildOf(target));
    }

    private static void Record(Object obj)
    {
        EditorUtility.SetDirty(obj);
        PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
    }
}
