var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var all=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)));
UnityEngine.Physics.SyncTransforms();
var lines=new System.Collections.Generic.List<string>();
foreach(var bell in System.Linq.Enumerable.OrderBy(System.Linq.Enumerable.Where(System.Linq.Enumerable.Select(all,x=>x.GetComponent<SequenceInputNode>()),x=>x),x=>x.name)){
 var model=bell.transform.Find("VIS_User_BronzeBell");var b=model.GetComponentsInChildren<UnityEngine.Renderer>(true)[0].bounds;
 foreach(var r in model.GetComponentsInChildren<UnityEngine.Renderer>(true))b.Encapsulate(r.bounds);
 var collider=bell.GetComponentInChildren<UnityEngine.Collider>(true);var hit=collider.transform;
 lines.Add(bell.name+" root="+bell.transform.position.ToString("F3")+" hit="+hit.name+"/"+collider.GetType().Name+" hitLocal="+hit.localPosition.ToString("F3")+" hitScale="+hit.lossyScale.ToString("F3")+" colliderBounds="+collider.bounds.ToString()+" modelBounds="+b.ToString());
}
foreach(var cp in System.Linq.Enumerable.Where(System.Linq.Enumerable.Select(all,x=>x.GetComponent<CheckpointAltar>()),x=>x)){
 foreach(var n in new[]{"Altar","Flame","VIS_Checkpoint_Lotus","Checkpoint_Flame"}){var t=System.Linq.Enumerable.FirstOrDefault(cp.GetComponentsInChildren<UnityEngine.Transform>(true),x=>x.name==n);if(!t)continue;var rr=t.GetComponentsInChildren<UnityEngine.Renderer>(true);var cc=t.GetComponentsInChildren<UnityEngine.Collider>(true);var ll=t.GetComponentsInChildren<UnityEngine.Light>(true);lines.Add(cp.name+"/"+n+" pos="+t.position.ToString("F3")+" scale="+t.lossyScale.ToString("F3")+" active="+t.gameObject.activeInHierarchy+" rend="+rr.Length+" enabledR="+System.Linq.Enumerable.Count(rr,x=>x.enabled)+" col="+cc.Length+" lights="+ll.Length);}
}
return string.Join(" | ",lines);
