var current=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(current.isDirty||UnityEditor.EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.sceneCount!=1||UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new System.Exception("Clean stopped single scene required.");
var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/03_GiengTroiChimLac.unity",UnityEditor.SceneManagement.OpenSceneMode.Single);
var all=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).ToArray();
var lines=new System.Collections.Generic.List<string>();
var lantern=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LanternController>(true)).Single();
var holder=(GameObject)new UnityEditor.SerializedObject(lantern).FindProperty("lanternVisual").objectReferenceValue;
lines.Add("SCENE "+scene.path+" dirty="+scene.isDirty+" roots="+string.Join(",",scene.GetRootGameObjects().Select(x=>x.name)));
lines.Add("LANTERN holder="+holder.name+" pos="+holder.transform.position+" scale="+holder.transform.lossyScale+" active="+holder.activeSelf);
foreach(var t in holder.GetComponentsInChildren<Transform>(true))if(t.name=="VIS_LotusLantern_C2"||t.name=="VIS_Lotus_A21"||t.name=="Fit"||t.name=="MC_10003"||t.name=="Bronze_Handle"||t.name=="LanternLight")lines.Add("LAMP_NODE "+t.name+" parent="+t.parent.name+" active="+t.gameObject.activeSelf+" local="+t.localPosition+" world="+t.position+" scale="+t.localScale+" lossy="+t.lossyScale+" components="+string.Join(",",t.GetComponents<Component>().Select(c=>c.GetType().Name)));
foreach(var r in holder.GetComponentsInChildren<Renderer>(true))lines.Add("LAMP_RENDER "+r.name+" active="+r.gameObject.activeInHierarchy+" enabled="+r.enabled+" bounds="+r.bounds+" mat="+string.Join(",",r.sharedMaterials.Select(m=>m?m.name:"null")));
foreach(var p in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<ItemPickup>(true)))
{var so=new UnityEditor.SerializedObject(p);var type=so.FindProperty("itemId").stringValue;if(type!=InventoryService.LaCam&&type!=InventoryService.LinhChi)continue;
lines.Add("PICKUP "+p.name+" id="+so.FindProperty("pickupId").stringValue+" type="+type+" active="+p.gameObject.activeInHierarchy+" pos="+p.transform.position+" scale="+p.transform.lossyScale);
foreach(var r in p.GetComponentsInChildren<Renderer>(true))if(r.enabled&&r.gameObject.activeInHierarchy)lines.Add("PICKUP_RENDER "+r.name+" bounds="+r.bounds+" mat="+string.Join(",",r.sharedMaterials.Select(m=>m?m.name:"null")));
foreach(var l in p.GetComponentsInChildren<Light>(true))if(l.enabled&&l.gameObject.activeInHierarchy)lines.Add("PICKUP_LIGHT "+l.name+" color="+l.color+" intensity="+l.intensity+" range="+l.range);
}
System.IO.File.WriteAllLines("docs/reports/C2_VisualReference_ForC1_2026-11-11.txt",lines);
return "C2 visual inventory lines="+lines.Count+" saved; scene dirty="+scene.isDirty;
