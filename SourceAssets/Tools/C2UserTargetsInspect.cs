UnityEditor.AssetDatabase.Refresh();
var s=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(s.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Expected stopped C2.");
var list=new System.Collections.Generic.List<string>();
foreach(var b in UnityEngine.Object.FindObjectsByType<SequenceInputNode>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None).Where(x=>x.name.StartsWith("Bell_")))
  list.Add("BELL "+b.name+" pos="+b.transform.position.ToString("F2")+" children="+string.Join(",",Enumerable.Range(0,b.transform.childCount).Select(i=>b.transform.GetChild(i).name)));
foreach(var p in UnityEngine.Object.FindObjectsByType<QuizPedestal>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None))
{var f=typeof(QuizPedestal).GetField("closedVisual",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);var g=(GameObject)f.GetValue(p);list.Add("PEDESTAL "+p.name+" pos="+p.transform.position.ToString("F2")+" closed="+g.name+" children="+string.Join(",",Enumerable.Range(0,g.transform.childCount).Select(i=>g.transform.GetChild(i).name)));}
var feathers=UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None).Where(t=>t.name.IndexOf("Feather",StringComparison.OrdinalIgnoreCase)>=0).ToArray();
list.Add("FEATHERS total="+feathers.Length);
foreach(var t in feathers.Take(75))list.Add("F "+t.name+" parent="+(t.parent?t.parent.name:"root")+" pos="+t.position.ToString("F2")+" active="+t.gameObject.activeInHierarchy);
foreach(var path in new[]{"Assets/_Project/Art/Chapter02Approved/UserGLB/Models/C2_User_BronzeBell.fbx","Assets/_Project/Art/Chapter02Approved/UserGLB/Models/C2_User_AltarFeather.fbx","Assets/_Project/Art/Chapter02Approved/UserGLB/Models/C2_Floor_Feather_Eagle.fbx"})
{var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);list.Add("IMPORTED "+path+" exists="+(prefab!=null)+" renderers="+(prefab?prefab.GetComponentsInChildren<Renderer>(true).Length:0));}
return string.Join("\n",list);
