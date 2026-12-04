var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var list=new System.Collections.Generic.List<string>();
foreach(var t in UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None))
  if(t.position.x>7&&t.position.x<21&&t.position.z>24&&t.position.z<34&&t.position.y>16&&t.position.y<25&&t.parent&&t.parent.name=="ART_C2_Environment")
    list.Add(t.name+" pos="+t.position.ToString("F2")+" scale="+t.lossyScale.ToString("F2")+" collider="+t.GetComponentsInChildren<UnityEngine.Collider>().Length+" active="+t.gameObject.activeInHierarchy);
return string.Join("\n",list.OrderBy(x=>x).Take(100));
