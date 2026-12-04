var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var q=new Bounds(new Vector3(12.5f,20,29),new Vector3(7,4,6));
var list=new System.Collections.Generic.List<string>();
foreach(var c in UnityEngine.Object.FindObjectsByType<UnityEngine.Collider>(UnityEngine.FindObjectsInactive.Exclude,UnityEngine.FindObjectsSortMode.None))
  if(!c.isTrigger&&c.bounds.Intersects(q))list.Add(c.name+" bounds="+c.bounds.ToString()+" layer="+UnityEngine.LayerMask.LayerToName(c.gameObject.layer));
var path=new UnityEngine.AI.NavMeshPath();var ok=UnityEngine.AI.NavMesh.CalculatePath(new Vector3(9,18,29),new Vector3(18,18,29),UnityEngine.AI.NavMesh.AllAreas,path);
list.Add("NavMesh west-east="+ok+" status="+path.status+" corners="+string.Join(";",path.corners.Select(p=>p.ToString("F2"))));
for(float x=10;x<=16;x+=1.5f){var row=new System.Collections.Generic.List<string>();for(float z=27.5f;z<=30.5f;z+=.5f){var a=new Vector3(x,18.45f,z);var b=new Vector3(x,19.35f,z);var hits=UnityEngine.Physics.OverlapCapsule(a,b,.35f).Where(c=>!c.isTrigger&&c.bounds.max.y>18.15f).Select(c=>c.name).Distinct().ToArray();row.Add(z.ToString("F1")+":"+(hits.Length==0?"clear":string.Join("/",hits)));}list.Add("x="+x.ToString("F1")+" "+string.Join(" ",row));}
return string.Join("\n",list);
