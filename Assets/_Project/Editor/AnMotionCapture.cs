using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Chụp dải hình động tác của An trong scene xem trước (không đụng scene đang mở) để duyệt animation bằng mắt.
public static class AnMotionCapture
{
    public const string PrefabPath = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";
    private const int W = 300, H = 400;

    // Mỗi hàng một clip, mỗi cột một thời điểm (0..1). yaw: 0 = nhìn từ trước mặt, 90 = nhìn ngang.
    public static void Clips(string png, float yaw, AnimationClip[] clips, float[] times)
    {
        Render(png, yaw, clips.Length, times.Length, (root, animator, row, col) =>
        {
            animator.Rebind();
            clips[row].SampleAnimation(root, clips[row].length * times[col]);
        });
    }

    // Chạy controller thật: chuẩn bị (play state, đặt trọng số) rồi tiến từng bước 1/60 giây tới mỗi thời điểm.
    public static List<string> Live(string png, float yaw, Action<Animator>[] rows, Action<Animator, float> tick, float[] seconds)
    {
        var log = new List<string>();
        float now = 0f;
        Render(png, yaw, rows.Length, seconds.Length, (root, animator, row, col) =>
        {
            if (col == 0)
            {
                animator.Rebind();
                animator.SetBool("Grounded", true);
                animator.SetFloat("MotionSpeed", 1f);
                for (int i = 0; i < 30; i++) { tick?.Invoke(animator, -1f); animator.Update(1f / 60f); }
                rows[row](animator);
                now = 0f;
            }
            while (now < seconds[col] - 0.0001f) { tick?.Invoke(animator, now); animator.Update(1f / 60f); now += 1f / 60f; }
            log.Add($"{row}@{seconds[col]:0.00} {Pose(root.transform, animator)}");
        });
        return log;
    }

    // Độ nghiêng thân theo chiều tiến (dương = cúi tới, âm = ngửa ra sau), độ).
    public static float Lean(Transform root, Animator a)
    {
        Vector3 d = root.InverseTransformDirection(a.GetBoneTransform(HumanBodyBones.Neck).position - a.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position * .5f
            - a.GetBoneTransform(HumanBodyBones.RightUpperLeg).position * .5f);
        return Mathf.Atan2(d.z, d.y) * Mathf.Rad2Deg;
    }

    public static string Pose(Transform root, Animator a)
    {
        Vector3 P(HumanBodyBones b) => root.InverseTransformPoint(a.GetBoneTransform(b).position);
        return $"nghiêng {Lean(root, a):0} hông {P(HumanBodyBones.Hips):0.00} đầu {P(HumanBodyBones.Head):0.00} tayP {P(HumanBodyBones.RightHand):0.00} tayT {P(HumanBodyBones.LeftHand):0.00} " +
               $"chânT {P(HumanBodyBones.LeftFoot):0.00} chânP {P(HumanBodyBones.RightFoot):0.00}";
    }

    private static void Render(string png, float yaw, int rows, int cols, Action<GameObject, Animator, int, int> pose)
    {
        Scene scene = EditorSceneManager.NewPreviewScene();
        var sheet = new Texture2D(W * cols, H * rows, TextureFormat.RGB24, false);
        var rt = new RenderTexture(W, H, 24);
        Material floorMat = null;
        try
        {
            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath), scene);
            root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            Animator animator = root.GetComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            Camera cam = Add<Camera>(scene, "Cam");
            cam.scene = scene;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(.20f, .25f, .29f);
            cam.fieldOfView = 34;
            cam.transform.position = Quaternion.Euler(0, yaw, 0) * new Vector3(0, 1.35f, 4.3f);
            cam.transform.LookAt(new Vector3(0, .95f, 0));
            Light key = Add<Light>(scene, "Key");
            key.type = LightType.Directional; key.intensity = 2.2f;
            key.transform.rotation = Quaternion.Euler(40, yaw + 150, 0);
            Light fill = Add<Light>(scene, "Fill");
            fill.type = LightType.Directional; fill.intensity = 1.1f;
            fill.transform.rotation = Quaternion.Euler(20, yaw + 230, 0);
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            SceneManager.MoveGameObjectToScene(floor, scene);
            floor.transform.position = Vector3.down * .05f;
            floor.transform.localScale = new Vector3(6, .1f, 6);
            floorMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(.3f, .34f, .33f) };
            floor.GetComponent<Renderer>().sharedMaterial = floorMat;

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    pose(root, animator, r, c);
                    Frame(root, cam, rt, sheet, c * W, (rows - 1 - r) * H);
                }
            sheet.Apply();
            File.WriteAllBytes(png, sheet.EncodeToPNG());
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(sheet);
            UnityEngine.Object.DestroyImmediate(floorMat);
        }
    }

    private static T Add<T>(Scene scene, string name) where T : Component
    {
        var go = new GameObject(name);
        SceneManager.MoveGameObjectToScene(go, scene);
        return go.AddComponent<T>();
    }

    // Skinning trong scene xem trước không cập nhật theo từng lần render, nên đông cứng lưới của tư thế hiện tại.
    private static void Frame(GameObject root, Camera cam, RenderTexture rt, Texture2D sheet, int x, int y)
    {
        var trash = new List<UnityEngine.Object>();
        SkinnedMeshRenderer[] skins = root.GetComponentsInChildren<SkinnedMeshRenderer>();
        RenderTexture before = RenderTexture.active;
        try
        {
            foreach (SkinnedMeshRenderer skin in skins)
            {
                var mesh = new Mesh();
                skin.BakeMesh(mesh, true);
                var go = new GameObject("Pose");
                go.transform.SetParent(skin.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterials = skin.sharedMaterials;
                skin.enabled = false;
                trash.Add(go); trash.Add(mesh);
            }
            RenderPipeline.SubmitRenderRequest(cam, new UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture.active = rt;
            sheet.ReadPixels(new Rect(0, 0, W, H), x, y);
        }
        finally
        {
            RenderTexture.active = before;
            foreach (UnityEngine.Object o in trash) UnityEngine.Object.DestroyImmediate(o);
            foreach (SkinnedMeshRenderer skin in skins) skin.enabled = true;
        }
    }
}
