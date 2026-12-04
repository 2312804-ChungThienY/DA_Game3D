var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (current.path != "Assets/_Project/Scenes/00_Boot.unity" || current.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean stopped Boot scene");
var report = new System.Text.StringBuilder();
System.Action<UnityEngine.Transform,int> dump = null;
dump = (t,depth) =>
{
    if (depth > 7) return;
    var go=t.gameObject;
    report.Append(' ',depth*2).Append(go.name).Append(go.activeSelf?" [on]":" [off]");
    var r=t as UnityEngine.RectTransform;
    if (r) report.Append($" rect=({r.rect.width:F0},{r.rect.height:F0}) anchor={r.anchorMin.ToString("F2")}/{r.anchorMax.ToString("F2")} pos={r.anchoredPosition.ToString("F0")}");
    var image=go.GetComponent<UnityEngine.UI.Image>();
    if (image) report.Append($" img={image.color.ToString("F2")} sprite={UnityEditor.AssetDatabase.GetAssetPath(image.sprite)} type={image.type}");
    var text=go.GetComponent<TMPro.TMP_Text>();
    if (text) report.Append($" text=\"{text.text.Replace('\n',' ')}\" size={text.fontSize:F0} color={text.color.ToString("F2")}");
    if (go.GetComponent<UnityEngine.UI.Button>()) report.Append(" Button");
    if (go.GetComponent<UnityEngine.UI.Slider>()) report.Append(" Slider");
    if (go.GetComponent<TMPro.TMP_Dropdown>()) report.Append(" Dropdown");
    if (go.GetComponent<InventoryPanel>()) report.Append(" InventoryPanel");
    if (go.GetComponent<HudBars>()) report.Append(" HudBars");
    if (go.GetComponent<AppRootUI>()) report.Append(" AppRootUI");
    report.AppendLine();
    for (int i=0;i<t.childCount;i++) dump(t.GetChild(i),depth+1);
};
try
{
    var prefab=UnityEditor.PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/UI/Resources/PF_AppRootUI.prefab");
    try { report.AppendLine("=== PF_AppRootUI ==="); dump(prefab.transform,0); }
    finally { UnityEditor.PrefabUtility.UnloadPrefabContents(prefab); }
    foreach (var path in new[]{"Assets/_Project/Scenes/01_MainMenu.unity","Assets/_Project/Scenes/02_HangLinhMach.unity","Assets/_Project/Scenes/03_GiengTroiChimLac.unity"})
    {
        var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Single);
        report.AppendLine("=== "+path+" dirty="+scene.isDirty+" ===");
        foreach (var root in scene.GetRootGameObjects())
            if (root.GetComponentInChildren<UnityEngine.Canvas>(true)) dump(root.transform,0);
    }
}
finally { UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/00_Boot.unity",UnityEditor.SceneManagement.OpenSceneMode.Single); }
System.IO.File.WriteAllText("docs/reports/UI_Baseline_2026-11-19.txt",report.ToString());
return $"UI audit lines={report.ToString().Split('\n').Length} bytes={report.Length}";
