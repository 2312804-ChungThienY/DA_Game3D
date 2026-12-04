var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/02_HangLinhMach.unity"||scene.isDirty)throw new System.InvalidOperationException("Clean C1 required.");
UnityEngine.Physics.SyncTransforms();
var roofs=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.MeshCollider>(true)),x=>x.gameObject.activeInHierarchy&&(x.name.StartsWith("CaveVault_Skylight_")||x.name.StartsWith("Winding_CaveShell_"))));
var lines=new System.Collections.Generic.List<string>();
var pattern=new[]{new UnityEngine.Vector2(-.55f,-.55f),new UnityEngine.Vector2(-.63f,.18f),new UnityEngine.Vector2(-.28f,.65f),new UnityEngine.Vector2(.37f,.60f),new UnityEngine.Vector2(.66f,.20f),new UnityEngine.Vector2(.58f,-.48f),new UnityEngine.Vector2(.08f,-.67f),new UnityEngine.Vector2(-.72f,-.19f),new UnityEngine.Vector2(-.25f,-.25f),new UnityEngine.Vector2(.30f,-.30f),new UnityEngine.Vector2(.72f,.50f),new UnityEngine.Vector2(-.45f,.42f)};
foreach(var roof in roofs){if(roof.name=="CaveVault_Skylight_0"||roof.name=="Winding_CaveShell_0")continue;var b=roof.bounds;var hits=new System.Collections.Generic.List<string>();foreach(var q in pattern){float x=b.center.x+q.x*b.extents.x;float z=b.center.z+q.y*b.extents.z;UnityEngine.RaycastHit h;if(roof.Raycast(new UnityEngine.Ray(new UnityEngine.Vector3(x,2,z),UnityEngine.Vector3.up),out h,35))hits.Add("("+x.ToString("F1")+","+z.ToString("F1")+")->"+h.point.y.ToString("F1"));}lines.Add(roof.name+" accepted="+hits.Count+"/"+pattern.Length+" "+string.Join(" ",hits));}
System.IO.File.WriteAllText("docs/reports/C1_DripPlan_2026-11-11.txt",string.Join("\n",lines));
return string.Join(" | ",lines);
