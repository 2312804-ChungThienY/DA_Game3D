var start=new UnityEngine.Vector3(9,18,29);var end=new UnityEngine.Vector3(20,18,29);
var p=new UnityEngine.AI.NavMeshPath();var ok=UnityEngine.AI.NavMesh.CalculatePath(start,end,UnityEngine.AI.NavMesh.AllAreas,p);
UnityEngine.AI.NavMeshHit a,b;var aa=UnityEngine.AI.NavMesh.SamplePosition(start,out a,6,UnityEngine.AI.NavMesh.AllAreas);var bb=UnityEngine.AI.NavMesh.SamplePosition(end,out b,6,UnityEngine.AI.NavMesh.AllAreas);
var p2=new UnityEngine.AI.NavMeshPath();var ok2=aa&&bb&&UnityEngine.AI.NavMesh.CalculatePath(a.position,b.position,UnityEngine.AI.NavMesh.AllAreas,p2);
var points=new System.Collections.Generic.List<string>();
foreach(var x in new[]{9f,11f,12f,13f,14f,15f,16f,17f,18f,19f,20f}){UnityEngine.AI.NavMeshHit hit;bool found=UnityEngine.AI.NavMesh.SamplePosition(new UnityEngine.Vector3(x,18,29),out hit,1,UnityEngine.AI.NavMesh.AllAreas);points.Add(x+":"+(found?hit.position.ToString("F2")+" d="+hit.distance.ToString("F2"):"none"));}
return "direct="+ok+" status="+p.status+" corners="+string.Join(",",System.Linq.Enumerable.Select(p.corners,x=>x.ToString("F2")))+" a="+aa+"/"+(aa?a.position.ToString("F2"):"none")+" b="+bb+"/"+(bb?b.position.ToString("F2"):"none")+" sampled="+ok2+" status2="+p2.status+" samples="+string.Join("|",points);
