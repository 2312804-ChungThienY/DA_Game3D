var sb = new System.Text.StringBuilder();
foreach (UnityEditor.SceneView v in UnityEditor.SceneView.sceneViews)
{
    sb.AppendLine($"before {v.titleContent.text} pivot={v.pivot} size={v.size} rot={v.rotation.eulerAngles}");
    v.LookAt(new UnityEngine.Vector3(0f, .95f, 0f), UnityEngine.Quaternion.Euler(6f, 175f, 0f), .8f, false, true);
    v.Repaint();
    sb.AppendLine($"after {v.titleContent.text} pivot={v.pivot} size={v.size} rot={v.rotation.eulerAngles}");
}
return sb.ToString();
