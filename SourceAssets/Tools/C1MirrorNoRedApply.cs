var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||active.isDirty||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new System.Exception("Stopped clean Editor and no prefab stage required");
var report=new System.Collections.Generic.List<string>();
var matPath="Assets/_Project/Materials/Chapter01Revision/C1_MirrorLamp_Ivory.mat";
var coreMaterial=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(matPath);
if(!coreMaterial){
 var shader=UnityEngine.Shader.Find("Universal Render Pipeline/Lit");if(!shader)throw new System.Exception("URP Lit shader missing");
 coreMaterial=new UnityEngine.Material(shader){name="C1_MirrorLamp_Ivory"};
 coreMaterial.SetColor("_BaseColor",new UnityEngine.Color(1f,.92f,.68f,1f));
 coreMaterial.EnableKeyword("_EMISSION");coreMaterial.SetColor("_EmissionColor",new UnityEngine.Color(1f,.8f,.42f,1f)*2.3f);
 UnityEditor.AssetDatabase.CreateAsset(coreMaterial,matPath);
}
foreach(var path in new[]{"Assets/_Project/Scenes/02_HangLinhMach.unity","Assets/_Project/Scenes/03_GiengTroiChimLac.unity"}){
 var s=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Additive);
 try{
  var roots=s.GetRootGameObjects();
  if(path.Contains("02_Hang")){
   var emitter=roots.SelectMany(x=>x.GetComponentsInChildren<MirrorBeamEmitter>(true)).Single();
   var source=new UnityEditor.SerializedObject(emitter).FindProperty("source").objectReferenceValue as UnityEngine.Transform;
   if(!source||source!=emitter.transform||source.position!=new UnityEngine.Vector3(25f,1.5f,211f))throw new System.Exception("C1 mirror source changed");
   if(source.Find("VIS_C1_GroundedLotusProjector"))throw new System.Exception("Mirror light visual already exists");
   var pedestal=roots.SelectMany(x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)).Single(x=>x.name=="VIS_ResetPedestal_A24");
   var player=roots.SelectMany(x=>x.GetComponentsInChildren<PlayerMotor>(true)).Single();
   var lotus=player.transform.Find("LanternSocket/LanternVisual/VIS_C1_C2_LotusLantern_Hand/VIS_Lotus_A21");
   if(!lotus||pedestal.GetComponentsInChildren<UnityEngine.Collider>(true).Length!=0)throw new System.Exception("Existing lotus/pedestal source unavailable");
   var visual=new UnityEngine.GameObject("VIS_C1_GroundedLotusProjector");visual.transform.SetParent(source,false);
   var stand=UnityEngine.Object.Instantiate(pedestal.gameObject,visual.transform);stand.name="A24_StoneStand";stand.transform.SetPositionAndRotation(new UnityEngine.Vector3(25f,0f,211f),UnityEngine.Quaternion.identity);stand.transform.localScale=pedestal.lossyScale;
   var lamp=UnityEngine.Object.Instantiate(lotus.gameObject,visual.transform);lamp.name="A21_LotusLamp";lamp.transform.SetPositionAndRotation(new UnityEngine.Vector3(25f,1f,211f),UnityEngine.Quaternion.identity);lamp.transform.localScale=UnityEngine.Vector3.one*1.8f;
   var core=UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Sphere);core.name="Ivory_LightCore";core.transform.SetParent(visual.transform,false);core.transform.localPosition=new UnityEngine.Vector3(0f,0f,.12f);core.transform.localScale=UnityEngine.Vector3.one*.16f;UnityEngine.Object.DestroyImmediate(core.GetComponent<UnityEngine.Collider>());core.GetComponent<UnityEngine.Renderer>().sharedMaterial=coreMaterial;
   var point=new UnityEngine.GameObject("Warm_LocalLight");point.transform.SetParent(visual.transform,false);point.transform.localPosition=new UnityEngine.Vector3(0f,-.06f,0f);var pl=point.AddComponent<UnityEngine.Light>();pl.type=UnityEngine.LightType.Point;pl.color=new UnityEngine.Color(1f,.79f,.47f);pl.intensity=1.5f;pl.range=2.6f;pl.shadows=UnityEngine.LightShadows.None;
   var spot=new UnityEngine.GameObject("Mirror_FocusLight");spot.transform.SetParent(visual.transform,false);spot.transform.localPosition=new UnityEngine.Vector3(0f,0f,.14f);var sl=spot.AddComponent<UnityEngine.Light>();sl.type=UnityEngine.LightType.Spot;sl.color=new UnityEngine.Color(1f,.87f,.58f);sl.intensity=2.4f;sl.range=5f;sl.spotAngle=24f;sl.shadows=UnityEngine.LightShadows.None;
   if(visual.GetComponentsInChildren<UnityEngine.Collider>(true).Length!=0)throw new System.Exception("Mirror visual introduced collider");
   report.Add("C1 grounded A24 pedestal + A21 lotus lamp: origin="+source.position+" standBounds="+stand.GetComponentInChildren<UnityEngine.Renderer>().bounds+" lampBounds="+lamp.GetComponentInChildren<UnityEngine.Renderer>().bounds);
  }
  int hidden=0;
  void Hide(UnityEngine.GameObject g){if(!g)throw new System.Exception("Missing warning object");var renderers=g.GetComponentsInChildren<UnityEngine.Renderer>(true);if(renderers.Length==0)throw new System.Exception("Warning has no renderer "+g.name);foreach(var r in renderers){r.enabled=false;hidden++;}report.Add("HIDDEN "+g.name+" renderers="+renderers.Length);}
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<EnemyBrain>(true)))Hide(new UnityEditor.SerializedObject(e).FindProperty("telegraph").objectReferenceValue as UnityEngine.GameObject);
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<StoneGuardian>(true))){var so=new UnityEditor.SerializedObject(e);Hide(so.FindProperty("sweepTelegraph").objectReferenceValue as UnityEngine.GameObject);Hide(so.FindProperty("slamTelegraph").objectReferenceValue as UnityEngine.GameObject);}
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<ThrowerBrain>(true))){var so=new UnityEditor.SerializedObject(e);Hide((so.FindProperty("aimTelegraph").objectReferenceValue as UnityEngine.Transform)?.gameObject);Hide(so.FindProperty("meleeTelegraph").objectReferenceValue as UnityEngine.GameObject);}
  foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<BossChimLac>(true))){var so=new UnityEditor.SerializedObject(e);Hide((so.FindProperty("diveTelegraph").objectReferenceValue as UnityEngine.Transform)?.gameObject);Hide((so.FindProperty("diveLandingMarker").objectReferenceValue as UnityEngine.Transform)?.gameObject);}
  report.Add(path+" hiddenRedWarningRenderers="+hidden);
  UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(s);if(!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(s))throw new System.Exception("Save failed "+path);
 }finally{UnityEditor.SceneManagement.EditorSceneManager.CloseScene(s,true);}
}
System.IO.File.WriteAllLines("docs/reports/C1_Mirror_NoRed_Apply_2026-11-12.txt",report);
return string.Join(" | ",report.Where(x=>x.StartsWith("C1 grounded")||x.Contains("hiddenRedWarningRenderers")));
