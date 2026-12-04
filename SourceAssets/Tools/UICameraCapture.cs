if (!UnityEditor.EditorApplication.isPlaying) throw new System.InvalidOperationException("Play Mode required");
var cam=UnityEngine.Camera.main;
if(!cam)throw new System.Exception("No main camera");
var canvases=UnityEngine.Object.FindObjectsByType<UnityEngine.Canvas>(UnityEngine.FindObjectsInactive.Exclude,UnityEngine.FindObjectsSortMode.None);
var oldModes=new UnityEngine.RenderMode[canvases.Length];
var oldCameras=new UnityEngine.Camera[canvases.Length];
var oldDistances=new float[canvases.Length];
var oldTarget=cam.targetTexture;
var oldActive=UnityEngine.RenderTexture.active;
var target=new UnityEngine.RenderTexture(1920,1080,24,UnityEngine.RenderTextureFormat.ARGB32);
var report=new System.Text.StringBuilder();
try
{
    for(int i=0;i<canvases.Length;i++)
    {
        var c=canvases[i];oldModes[i]=c.renderMode;oldCameras[i]=c.worldCamera;oldDistances[i]=c.planeDistance;
        if(c.renderMode==UnityEngine.RenderMode.ScreenSpaceOverlay){c.renderMode=UnityEngine.RenderMode.ScreenSpaceCamera;c.worldCamera=cam;c.planeDistance=1f;}
        report.AppendLine(c.name+" active="+c.gameObject.activeInHierarchy+" mode="+c.renderMode);
    }
    UnityEngine.Canvas.ForceUpdateCanvases();
    cam.targetTexture=target;
    cam.Render();
    UnityEngine.RenderTexture.active=target;
    var tex=new UnityEngine.Texture2D(1920,1080,UnityEngine.TextureFormat.RGBA32,false);
    tex.ReadPixels(new UnityEngine.Rect(0,0,1920,1080),0,0);tex.Apply();
    string scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
    string mode="hud";
    var inventory=UnityEngine.Object.FindFirstObjectByType<InventoryPanel>();
    if(inventory!=null&&inventory.IsOpen)mode="inventory";
    var appUi=UnityEngine.Object.FindFirstObjectByType<AppRootUI>();
    if(appUi!=null)
    {
        foreach(var tr in appUi.GetComponentsInChildren<UnityEngine.Transform>(true))
            if(tr.name=="Panel_Settings"&&tr.gameObject.activeInHierarchy)mode="settings";
    }
    if(scene=="01_MainMenu")mode="menu";
    string path="docs/images/ui-applied-"+scene+"-"+mode+"-2026-11-26.png";
    System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
    UnityEngine.Object.DestroyImmediate(tex);
    report.AppendLine(path);
}
finally
{
    cam.targetTexture=oldTarget;UnityEngine.RenderTexture.active=oldActive;
    for(int i=0;i<canvases.Length;i++){if(canvases[i]){canvases[i].renderMode=oldModes[i];canvases[i].worldCamera=oldCameras[i];canvases[i].planeDistance=oldDistances[i];}}
    UnityEngine.Object.DestroyImmediate(target);
}
return report.ToString();
