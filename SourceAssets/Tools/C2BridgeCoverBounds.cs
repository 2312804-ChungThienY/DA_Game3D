var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var list=new System.Collections.Generic.List<string>();
foreach(var t in UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None))
  if((t.name=="Bridge_Cover_Stone"||t.name=="Bridge_3"||t.name=="Bridge_1")&&t.position.x>10&&t.position.x<36)
  {var c=t.GetComponent<UnityEngine.Collider>();var r=t.GetComponent<UnityEngine.Renderer>();list.Add(t.name+" pos="+t.position.ToString("F2")+" collider="+(c?c.bounds.ToString():"none")+" renderer="+(r?r.bounds.ToString():"none")+" parent="+(t.parent?t.parent.name:"root"));}
return string.Join("\n",list);
