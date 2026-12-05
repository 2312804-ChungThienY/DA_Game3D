var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||active.isDirty||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new System.Exception("Editor must be stopped with a clean scene and no prefab stage");
var basePath="Assets/_Project/Art/Vendor/Imported/Eric VFX Studio/Free Game VFX/Prefab/";
UnityEngine.GameObject Fx(string name){var go=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(basePath+name+".prefab");if(!go)throw new System.Exception("Missing VFX prefab "+name);return go;}
var purple=Fx("FX_Purple_Hit_02");var orange=Fx("FX_Orange_Slash_1");var green=Fx("FX_Green_Hit");var wind=Fx("FX_Greenlight_shrink");
var lines=new System.Collections.Generic.List<string>();
foreach(var path in new[]{"Assets/_Project/Scenes/02_HangLinhMach.unity","Assets/_Project/Scenes/03_GiengTroiChimLac.unity"}){
 var s=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Additive);
 try{
  var roots=s.GetRootGameObjects();
  if(path.Contains("02_Hang")){
   var drums=roots.SelectMany(x=>x.GetComponentsInChildren<DrumInteractable>(true)).ToArray();
   if(drums.Length!=3)throw new System.Exception("Expected 3 C1 drums");
   foreach(var d in drums){var head=d.transform.Find("VIS_DongSon_Playable/Fit/TrongDongDongSonArt/Circle.005");if(!head||head.GetComponent<UnityEngine.Collider>())throw new System.Exception("Drumhead mismatch "+d.name);var c=d.GetComponent<DrumHeadRumble>()??d.gameObject.AddComponent<DrumHeadRumble>();SetRef(c,"drumhead",head);lines.Add("DRUM "+d.name+" head="+head.name);}
   foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<EnemyBrain>(true)))Attach(e.gameObject,purple,null,.75f,1f,lines);
   foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<StoneGuardian>(true)))Attach(e.gameObject,orange,green,1.25f,1.6f,lines);
  }else{
   var bells=roots.SelectMany(x=>x.GetComponentsInChildren<SequenceInputNode>(true)).ToArray();
   if(bells.Length!=3)throw new System.Exception("Expected 3 C2 bells");
   foreach(var b in bells){var body=b.transform.Find("VIS_User_BronzeBell/Object_2");var chain=b.transform.Find("VIS_User_BronzeBell/Object_3");var hanger=b.transform.Find("VIS_C2_BellFrame/Bell_Suspension");if(!body||!chain||!hanger||body.GetComponent<UnityEngine.Collider>())throw new System.Exception("Bell parts mismatch "+b.name);var c=b.GetComponent<BellSway>()??b.gameObject.AddComponent<BellSway>();SetRef(c,"bellBody",body);SetRef(c,"chain",chain);SetRef(c,"hanger",hanger);lines.Add("BELL "+b.name+" body="+body.name+" chain="+chain.name);}
   foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<EnemyBrain>(true)))Attach(e.gameObject,purple,null,.75f,1f,lines);
   foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<ThrowerBrain>(true)))Attach(e.gameObject,purple,purple,.65f,.75f,lines);
   foreach(var e in roots.SelectMany(x=>x.GetComponentsInChildren<BossChimLac>(true)))Attach(e.gameObject,wind,orange,2f,1.5f,lines);
  }
  UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(s);
  if(!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(s))throw new System.Exception("Cannot save "+path);
  lines.Add("SAVED "+path);
 }finally{UnityEditor.SceneManagement.EditorSceneManager.CloseScene(s,true);}
}
System.IO.File.WriteAllLines("docs/reports/C1C2_AttackVisual_Setup_2026-11-11.txt",lines);
return string.Join(" | ",lines);

void SetRef(UnityEngine.Object target,string field,UnityEngine.Object value){var so=new UnityEditor.SerializedObject(target);var p=so.FindProperty(field);if(p==null)throw new System.Exception("Missing field "+field);p.objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
void Attach(UnityEngine.GameObject host,UnityEngine.GameObject primary,UnityEngine.GameObject secondary,float primaryScale,float secondaryScale,System.Collections.Generic.List<string> output){var c=host.GetComponent<AttackVisualEffects>()??host.AddComponent<AttackVisualEffects>();var so=new UnityEditor.SerializedObject(c);so.FindProperty("primaryPrefab").objectReferenceValue=primary;so.FindProperty("secondaryPrefab").objectReferenceValue=secondary;so.FindProperty("primaryScale").floatValue=primaryScale;so.FindProperty("secondaryScale").floatValue=secondaryScale;so.FindProperty("visibleSeconds").floatValue=1.1f;so.ApplyModifiedPropertiesWithoutUndo();output.Add("ATTACK "+host.name+"="+primary.name+(secondary?"/"+secondary.name:""));}
