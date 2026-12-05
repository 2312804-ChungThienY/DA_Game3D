var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var all=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(), x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)));
var names=new[]{"VIS_User_BronzeBell","VIS_User_PeacockFeather","VIS_User_FloorFeather_01","VIS_Exit_JadeHalo","Bridge_Cover_Stone"};
var lines=new System.Collections.Generic.List<string>();
foreach(var name in names) foreach(var t in System.Linq.Enumerable.Where(all,x=>x.name==name)){
 var rr=t.GetComponentsInChildren<UnityEngine.Renderer>(true);
 var active=System.Linq.Enumerable.Where(rr,x=>x.enabled).ToArray();
 var bounds=active.Length>0?active[0].bounds:new UnityEngine.Bounds(t.position,UnityEngine.Vector3.zero);
 foreach(var r in System.Linq.Enumerable.Skip(active,1)) bounds.Encapsulate(r.bounds);
 lines.Add(name+" pos="+t.position.ToString("F2")+" scale="+t.lossyScale.ToString("F2")+" bounds="+bounds.ToString()+" renderers="+active.Length);
}
var exit=System.Linq.Enumerable.Single(all,x=>x.GetComponent<ChapterExit>()).GetComponent<ChapterExit>();
var halo=System.Linq.Enumerable.Single(all,x=>x.name=="VIS_Exit_JadeHalo");
lines.Add("exit="+exit.transform.position.ToString("F2")+" lineWorld="+halo.GetComponent<UnityEngine.LineRenderer>().useWorldSpace+" dirty="+scene.isDirty);
return string.Join(" | ",lines);
