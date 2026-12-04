var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Clean stopped C2 required.");
var results=new System.Collections.Generic.List<string>();
foreach(var t in UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None))
  if(t.name.IndexOf("Palm",System.StringComparison.OrdinalIgnoreCase)>=0 && UnityEngine.Vector3.Distance(t.position,new UnityEngine.Vector3(-10,18,26))<15)
    results.Add(t.name+" position="+t.position.ToString("F2")+" scale="+t.lossyScale.ToString("F2")+" parent="+(t.parent?t.parent.name:"root")+" grandparent="+(t.parent&&t.parent.parent?t.parent.parent.name:"root")+" rootPosition="+(t.parent&&t.parent.parent?t.parent.parent.position.ToString("F2"):"?")+" colliders="+t.GetComponentsInChildren<UnityEngine.Collider>().Length);
return string.Join("\n",results);
