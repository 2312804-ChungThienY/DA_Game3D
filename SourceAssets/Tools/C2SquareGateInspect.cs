var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var objects=UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);
var lines=new System.Collections.Generic.List<string>();
foreach(var t in objects.Where(t=>t.name=="Bridge_Rail_Post"))
  lines.Add("POST path="+UnityEditor.AnimationUtility.CalculateTransformPath(t,null)+" world="+t.position.ToString("F2")+" local="+t.localPosition.ToString("F2")+" parent="+(t.parent?t.parent.name:"root")+" active="+t.gameObject.activeInHierarchy+" colliders="+t.GetComponentsInChildren<UnityEngine.Collider>().Length);
foreach(var t in objects.Where(t=>t.name.IndexOf("Gate",System.StringComparison.OrdinalIgnoreCase)>=0||t.name.IndexOf("Bridge",System.StringComparison.OrdinalIgnoreCase)>=0||t.name.IndexOf("Door",System.StringComparison.OrdinalIgnoreCase)>=0))
  if(t.position.y>16&&t.position.y<22&&t.position.x>5&&t.position.x<43&&t.position.z>17&&t.position.z<35&&t.name!="Bridge_Rail_Post")
    lines.Add("NEAR name="+t.name+" world="+t.position.ToString("F2")+" active="+t.gameObject.activeInHierarchy+" colliders="+t.GetComponentsInChildren<UnityEngine.Collider>().Length);
return string.Join("\n",lines.Take(90));
