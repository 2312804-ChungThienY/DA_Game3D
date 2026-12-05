var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (current.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean stopped scene outside Prefab Stage.");
var restore = "Assets/_Project/Scenes/00_Boot.unity";
var path = "docs/images/an-quaternius-isolated-preview-2026-11-12.png";
UnityEngine.RenderTexture rt = null;
UnityEngine.Texture2D image = null;
try
{
    UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
    var source = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
    var player = UnityEngine.Object.Instantiate(source);
    player.transform.SetPositionAndRotation(UnityEngine.Vector3.zero, UnityEngine.Quaternion.identity);
    var keyGo = new UnityEngine.GameObject("Key Light");
    var key = keyGo.AddComponent<UnityEngine.Light>(); key.type = UnityEngine.LightType.Directional; key.intensity = 2.2f; keyGo.transform.rotation = UnityEngine.Quaternion.Euler(35f, -35f, 0f);
    var fillGo = new UnityEngine.GameObject("Fill Light");
    var fill = fillGo.AddComponent<UnityEngine.Light>(); fill.type = UnityEngine.LightType.Directional; fill.intensity = .9f; fillGo.transform.rotation = UnityEngine.Quaternion.Euler(25f, 145f, 0f);
    var cameraGo = new UnityEngine.GameObject("Preview Camera");
    var camera = cameraGo.AddComponent<UnityEngine.Camera>();
    camera.clearFlags = UnityEngine.CameraClearFlags.SolidColor; camera.backgroundColor = new UnityEngine.Color(.08f,.12f,.14f,1f);
    camera.fieldOfView = 34f; camera.nearClipPlane = .05f; camera.farClipPlane = 50f;
    cameraGo.transform.position = new UnityEngine.Vector3(2.2f,1.55f,3.8f);
    cameraGo.transform.LookAt(new UnityEngine.Vector3(0f,.98f,0f));
    rt = new UnityEngine.RenderTexture(1024,1024,24,UnityEngine.RenderTextureFormat.ARGB32);
    camera.targetTexture = rt; camera.Render(); UnityEngine.RenderTexture.active = rt;
    image = new UnityEngine.Texture2D(1024,1024,UnityEngine.TextureFormat.RGBA32,false);
    image.ReadPixels(new UnityEngine.Rect(0,0,1024,1024),0,0); image.Apply();
    System.IO.File.WriteAllBytes(path,image.EncodeToPNG());
    return $"rendered {path} bytes={new System.IO.FileInfo(path).Length} renderers={player.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true).Length}";
}
finally
{
    UnityEngine.RenderTexture.active = null;
    if (image) UnityEngine.Object.DestroyImmediate(image);
    if (rt) UnityEngine.Object.DestroyImmediate(rt);
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(restore,UnityEditor.SceneManagement.OpenSceneMode.Single);
}
