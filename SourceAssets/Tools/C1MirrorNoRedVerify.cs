var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(active.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Clean stopped editor required");
var lines=new System.Collections.Generic.List<string>();
foreach(var path in new[]{"Assets/_Project/Scenes/02_HangLinhMach.unity","Assets/_Project/Scenes/03_GiengTroiChimLac.unity"}){
 var s=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Additive);
 try{
  var roots=s.GetRootGameObjects();var warnings=new System.Collections.Generic.List<UnityEngine.GameObject>();
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<EnemyBrain>(true)))warnings.Add(new UnityEditor.SerializedObject(e).FindProperty("telegraph").objectReferenceValue as UnityEngine.GameObject);
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<StoneGuardian>(true))){var so=new UnityEditor.SerializedObject(e);warnings.Add(so.FindProperty("sweepTelegraph").objectReferenceValue as UnityEngine.GameObject);warnings.Add(so.FindProperty("slamTelegraph").objectReferenceValue as UnityEngine.GameObject);}
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<ThrowerBrain>(true))){var so=new UnityEditor.SerializedObject(e);warnings.Add((so.FindProperty("aimTelegraph").objectReferenceValue as UnityEngine.Transform)?.gameObject);warnings.Add(so.FindProperty("meleeTelegraph").objectReferenceValue as UnityEngine.GameObject);}
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<BossChimLac>(true))){var so=new UnityEditor.SerializedObject(e);warnings.Add((so.FindProperty("diveTelegraph").objectReferenceValue as UnityEngine.Transform)?.gameObject);warnings.Add((so.FindProperty("diveLandingMarker").objectReferenceValue as UnityEngine.Transform)?.gameObject);}
  int expected=path.Contains("02_Hang")?4:8;if(warnings.Count!=expected||warnings.Any(x=>!x||x.GetComponentsInChildren<UnityEngine.Renderer>(true).Any(r=>r.enabled)))throw new System.Exception("Red warning renderer active/missing: "+path);
  var warningMaterials=roots.SelectMany(x=>x.GetComponentsInChildren<UnityEngine.Renderer>(true)).Where(r=>r.sharedMaterial&&(r.sharedMaterial.name.Contains("Telegraph")||r.sharedMaterial.name.Contains("Warning"))).ToArray();
  if(warningMaterials.Any(r=>r.enabled))throw new System.Exception("A red warning material remains visible: "+path);
  var effects=roots.SelectMany(x=>x.GetComponentsInChildren<AttackVisualEffects>(true)).ToArray();if(effects.Length!=(path.Contains("02_Hang")?3:5))throw new System.Exception("Attack VFX ref count changed");
  if(path.Contains("02_Hang")){
   var emitter=roots.SelectMany(x=>x.GetComponentsInChildren<MirrorBeamEmitter>(true)).Single();var source=new UnityEditor.SerializedObject(emitter).FindProperty("source").objectReferenceValue as UnityEngine.Transform;
   var v=source.Find("VIS_C1_GroundedLotusProjector");if(!v||source.position!=new UnityEngine.Vector3(25f,1.5f,211f)||UnityEngine.Vector3.Distance(source.forward,UnityEngine.Vector3.forward)>.001f||!source.GetComponent<UnityEngine.LineRenderer>().enabled)throw new System.Exception("Mirror source/ray moved or hidden");
   var stand=v.Find("A24_StoneStand").GetComponentInChildren<UnityEngine.Renderer>().bounds;var lamp=v.Find("A21_LotusLamp").GetComponentInChildren<UnityEngine.Renderer>().bounds;
   if(System.Math.Abs(stand.min.y)>.02f||System.Math.Abs(stand.max.y-lamp.min.y)>.04f||v.GetComponentsInChildren<UnityEngine.Light>(true).Length!=2||v.GetComponentsInChildren<UnityEngine.Collider>(true).Length!=0)throw new System.Exception("Mirror light is not grounded or blocks beam");
   if(v.GetComponentsInChildren<UnityEngine.Renderer>(true).Any(r=>!r.sharedMaterial||!r.sharedMaterial.shader.isSupported))throw new System.Exception("Mirror light material invalid");
   int beamMask=new UnityEditor.SerializedObject(emitter).FindProperty("beamMask").intValue;UnityEngine.Physics.SyncTransforms();
   if(!UnityEngine.Physics.Raycast(source.position,source.forward,out var firstHit,40,beamMask,UnityEngine.QueryTriggerInteraction.Ignore)||firstHit.collider.GetComponentInParent<MirrorRotator>()==null)throw new System.Exception("New source blocks mirror beam");
   lines.Add("C1 source="+source.position+" pedestalMin="+stand.min.y+" pedestalTop="+stand.max.y+" lotusBottom="+lamp.min.y+" lights=2 noCollider=true");
   lines.Add("C1 beam firstHit="+firstHit.collider.name+" distance="+firstHit.distance);
  }
  if(s.isDirty)throw new System.Exception("Read-only verification dirtied scene");
  lines.Add(path+" redWarningRenderersHidden="+warnings.Count+" attackVfxActors="+effects.Length+" sceneClean=true");
  lines.Add(path+" allWarningMaterialRenderersDisabled="+warningMaterials.Length);
 }finally{UnityEditor.SceneManagement.EditorSceneManager.CloseScene(s,true);}
}
System.IO.File.WriteAllLines("docs/reports/C1_Mirror_NoRed_Verify_2026-11-12.txt",lines);return string.Join(" | ",lines);
