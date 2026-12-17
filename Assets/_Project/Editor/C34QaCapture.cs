using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Chụp ảnh nghiệm thu C3/C4 trong Edit Mode. Camera tạm, không lưu vào scene.
public static class C34QaCapture
{
    public static string Shot(string file, Vector3 pos, Vector3 target, float fov = 60f, int w = 1280, int h = 720, float simulate = 4f, bool ui = false, bool noFog = false, bool ortho = false, float orthoSize = 10f)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        if (simulate > 0f)
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude))
                if (!ps.transform.parent || !ps.transform.parent.GetComponentInParent<ParticleSystem>())
                    ps.Simulate(simulate, true, true, true);

        var go = new GameObject("C34_QA_Cam") { hideFlags = HideFlags.HideAndDontSave };
        var cam = go.AddComponent<Camera>();
        var data = go.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.requiresDepthTexture = true;
        data.requiresColorTexture = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        cam.useOcclusionCulling = false;
        cam.nearClipPlane = 0.05f; cam.farClipPlane = 250f;
        cam.fieldOfView = fov;
        cam.orthographic = ortho; cam.orthographicSize = orthoSize;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = RenderSettings.fogColor;
        go.transform.position = pos;
        var dir = (target - pos).normalized;
        go.transform.rotation = Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > 0.98f ? Vector3.forward : Vector3.up);

        var canvas = ui ? BuilderUtil.FindInScene("Canvas_Gameplay").GetComponent<Canvas>() : null;
        var oldMode = RenderMode.ScreenSpaceOverlay; Camera oldCam = null; float oldDist = 100;
        if (canvas)
        {
            oldMode = canvas.renderMode; oldCam = canvas.worldCamera; oldDist = canvas.planeDistance;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 0.2f;
            Canvas.ForceUpdateCanvases();
        }
        bool fog = RenderSettings.fog;
        if (noFog) RenderSettings.fog = false;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var req = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
        RenderPipeline.SubmitRenderRequest(cam, req);
        RenderPipeline.SubmitRenderRequest(cam, req);
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
        RenderTexture.active = prev;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        RenderSettings.fog = fog;
        if (canvas) { canvas.renderMode = oldMode; canvas.worldCamera = oldCam; canvas.planeDistance = oldDist; }
        Object.DestroyImmediate(tex); rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(go);
        return file;
    }

    // Bật/tắt khung HUD C34 để chụp; gọi lại với danh sách rỗng để trả về mặc định (tắt hết).
    public static void ShowHud(params string[] names)
    {
        var root = BuilderUtil.FindInScene("C34_UI_Hud");
        if (!root) return;
        foreach (Transform t in root.transform) t.gameObject.SetActive(names.Contains(t.name));
    }
}
