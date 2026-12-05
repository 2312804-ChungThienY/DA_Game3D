foreach (UnityEditor.SceneView v in UnityEditor.SceneView.sceneViews)
{
    v.LookAt(new UnityEngine.Vector3(0f,.95f,0f),UnityEngine.Quaternion.Euler(8f,0f,0f),.8f,false,true);
    v.Repaint();
}
return "framed An from rear";
