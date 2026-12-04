var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(active.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Clean stopped editor required");
var lines=new System.Collections.Generic.List<string>();
foreach(var path in new[]{"Assets/_Project/Scenes/02_HangLinhMach.unity","Assets/_Project/Scenes/03_GiengTroiChimLac.unity"}){
 var s=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Additive);
 try{
  var roots=s.GetRootGameObjects();
  var drums=roots.SelectMany(x=>x.GetComponentsInChildren<DrumInteractable>(true)).ToArray();
  var bells=roots.SelectMany(x=>x.GetComponentsInChildren<SequenceInputNode>(true)).ToArray();
  var attackers=roots.SelectMany(x=>x.GetComponentsInChildren<AttackVisualEffects>(true)).ToArray();
  if(path.Contains("02_Hang")){if(drums.Length!=3||bells.Length!=0||attackers.Length!=3)throw new System.Exception("C1 count mismatch");}
  else if(drums.Length!=0||bells.Length!=3||attackers.Length!=5)throw new System.Exception("C2 count mismatch");
  foreach(var d in drums){var c=d.GetComponent<DrumHeadRumble>();var p=new UnityEditor.SerializedObject(c).FindProperty("drumhead").objectReferenceValue as UnityEngine.Transform;if(!p||p.name!="Circle.005"||p.GetComponent<UnityEngine.Collider>())throw new System.Exception("Drum rig invalid "+d.name);}
  foreach(var b in bells){var c=b.GetComponent<BellSway>();if(!c)throw new System.Exception("Missing bell sway "+b.name);var so=new UnityEditor.SerializedObject(c);foreach(var f in new[]{"bellBody","chain","hanger"})if(!so.FindProperty(f).objectReferenceValue)throw new System.Exception("Bell missing "+f);if(b.transform.Find("Bell").GetComponent<UnityEngine.SphereCollider>()==null)throw new System.Exception("Bell interaction collider missing");}
  foreach(var e in attackers){var so=new UnityEditor.SerializedObject(e);var primary=so.FindProperty("primaryPrefab").objectReferenceValue as UnityEngine.GameObject;if(!primary)throw new System.Exception("Missing attack prefab "+e.name);foreach(var prefab in new[]{primary,so.FindProperty("secondaryPrefab").objectReferenceValue as UnityEngine.GameObject}.Where(x=>x)){if(prefab.GetComponentsInChildren<UnityEngine.Collider>(true).Any())throw new System.Exception("VFX prefab has collider "+prefab.name);foreach(var r in prefab.GetComponentsInChildren<UnityEngine.ParticleSystemRenderer>(true))foreach(var m in r.sharedMaterials.Where(x=>x))if(!m.shader.isSupported)throw new System.Exception("Unsupported VFX shader "+m.shader.name);}}
  if(s.isDirty)throw new System.Exception("Read-only verification dirtied scene");
  lines.Add(path+": drums="+drums.Length+" bells="+bells.Length+" attackers="+attackers.Length+" clean=true");
 }finally{UnityEditor.SceneManagement.EditorSceneManager.CloseScene(s,true);}
}
System.IO.File.WriteAllLines("docs/reports/C1C2_AttackVisual_Verify_2026-11-11.txt",lines);
return string.Join(" | ",lines);
