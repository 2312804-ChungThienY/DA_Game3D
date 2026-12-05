var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||active.isDirty||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new System.Exception("Editor must be stopped and active scene clean");
var lines=new System.Collections.Generic.List<string>();
lines.Add("active="+active.path+" dirty="+active.isDirty);
foreach(var path in new[]{"Assets/_Project/Scenes/02_HangLinhMach.unity","Assets/_Project/Scenes/03_GiengTroiChimLac.unity"}){
 var s=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Additive);
 try{
  lines.Add("SCENE "+path+" dirty="+s.isDirty);
  var roots=s.GetRootGameObjects();
  var all=roots.SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).ToArray();
  foreach(var d in roots.SelectMany(x=>x.GetComponentsInChildren<DrumInteractable>(true))){
   lines.Add("DRUM "+d.name+" path="+Path(d.transform)+" pos="+d.transform.position);
   Renderers(d.transform,lines);
  }
  foreach(var n in roots.SelectMany(x=>x.GetComponentsInChildren<SequenceInputNode>(true))){
   lines.Add("NODE "+n.name+" path="+Path(n.transform)+" pos="+n.transform.position);
   Renderers(n.transform,lines);
  }
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<EnemyBrain>(true)))lines.Add("ENEMY "+Path(e.transform)+" pos="+e.transform.position);
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<ThrowerBrain>(true)))lines.Add("THROWER "+Path(e.transform)+" pos="+e.transform.position);
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<StoneGuardian>(true)))lines.Add("GUARDIAN "+Path(e.transform)+" pos="+e.transform.position);
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<BossChimLac>(true)))lines.Add("CHIM "+Path(e.transform)+" pos="+e.transform.position);
  lines.Add("SceneObjects="+all.Length);
 }finally{UnityEditor.SceneManagement.EditorSceneManager.CloseScene(s,true);}
}
System.IO.Directory.CreateDirectory("docs/reports");
System.IO.File.WriteAllLines("docs/reports/C1C2_AttackVisual_Inventory_2026-11-11.txt",lines);
return string.Join(" | ",lines.Where(x=>x.StartsWith("SCENE")||x.StartsWith("DRUM")||x.StartsWith("NODE")||x.StartsWith("ENEMY")||x.StartsWith("THROWER")||x.StartsWith("GUARDIAN")||x.StartsWith("CHIM")));

string Path(UnityEngine.Transform t){var names=new System.Collections.Generic.List<string>();while(t){names.Add(t.name);t=t.parent;}names.Reverse();return string.Join("/",names);}
void Renderers(UnityEngine.Transform t,System.Collections.Generic.List<string> output){foreach(var r in t.GetComponentsInChildren<UnityEngine.Renderer>(true).Where(x=>!(x is UnityEngine.ParticleSystemRenderer)).Take(18)){var mf=r.GetComponent<UnityEngine.MeshFilter>();var mesh=mf?mf.sharedMesh:(r is UnityEngine.SkinnedMeshRenderer sr?sr.sharedMesh:null);output.Add("  R "+Path(r.transform)+" type="+r.GetType().Name+" mesh="+(mesh?mesh.name:"none")+" material="+(r.sharedMaterial?r.sharedMaterial.name:"none")+" bounds="+r.bounds+" collider="+(r.GetComponent<UnityEngine.Collider>()?r.GetComponent<UnityEngine.Collider>().GetType().Name:"none"));}}
