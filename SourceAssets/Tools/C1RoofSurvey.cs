var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/02_HangLinhMach.unity"||scene.isDirty)throw new System.InvalidOperationException("Clean C1 required.");
var roots=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)));
var groups=System.Linq.Enumerable.Where(roots,x=>x.name.StartsWith("ENV_0")&&x.gameObject.activeInHierarchy||x.name.StartsWith("LINK_")&&x.gameObject.activeInHierarchy);
var lines=new System.Collections.Generic.List<string>();
foreach(var g in groups){lines.Add("GROUP "+g.name+" colliders="+g.GetComponentsInChildren<UnityEngine.MeshCollider>(true).Length);foreach(var c in g.GetComponentsInChildren<UnityEngine.MeshCollider>(true))if(c.gameObject.activeInHierarchy)lines.Add("  "+c.name+" bounds="+c.bounds.ToString()+" trigger="+c.isTrigger+" convex="+c.convex);}
System.IO.File.WriteAllText("docs/reports/C1_RoofSurvey_2026-11-11.txt",string.Join("\n",lines));
return "C1 roof survey lines="+lines.Count;
