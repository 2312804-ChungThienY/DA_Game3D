var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var all=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)));
var lines=new System.Collections.Generic.List<string>();
foreach(var cp in System.Linq.Enumerable.Where(System.Linq.Enumerable.Select(all,x=>x.GetComponent<CheckpointAltar>()),x=>x)){
 foreach(var name in new[]{"Checkpoint_Carved_Stone","Feather_Inlay","VIS_Checkpoint_Lotus","Checkpoint_Flame"}){
  var t=System.Linq.Enumerable.FirstOrDefault(cp.GetComponentsInChildren<UnityEngine.Transform>(true),x=>x.name==name);if(!t)continue;var rr=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(t.GetComponentsInChildren<UnityEngine.Renderer>(true),x=>x.enabled));if(rr.Length==0)continue;var b=rr[0].bounds;foreach(var r in System.Linq.Enumerable.Skip(rr,1))b.Encapsulate(r.bounds);lines.Add(cp.name+"/"+name+" "+b.ToString());
 }
}
var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Environment/Camp/PF_VIS_Checkpoint_Fire.prefab");
foreach(var r in prefab.GetComponentsInChildren<UnityEngine.Renderer>(true))lines.Add("PREFAB "+r.name+" enabled="+r.enabled+" bound="+r.bounds.ToString());
return string.Join(" | ",lines);
