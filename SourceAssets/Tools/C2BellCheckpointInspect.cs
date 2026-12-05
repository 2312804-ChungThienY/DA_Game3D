var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var all=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)));
var lines=new System.Collections.Generic.List<string>();
foreach(var bell in System.Linq.Enumerable.OrderBy(System.Linq.Enumerable.Where(System.Linq.Enumerable.Select(all,x=>x.GetComponent<SequenceInputNode>()),x=>x),x=>x.name)){
 var colliders=bell.GetComponentsInChildren<UnityEngine.Collider>(true);
 var names=System.Linq.Enumerable.Select(colliders,c=>c.name+"/layer="+c.gameObject.layer+"/active="+c.gameObject.activeInHierarchy+"/enabled="+c.enabled+"/trigger="+c.isTrigger+"/bounds="+c.bounds.ToString());
 var model=bell.transform.Find("VIS_User_BronzeBell");
 lines.Add("BELL "+bell.name+" pos="+bell.transform.position.ToString("F2")+" rootLayer="+bell.gameObject.layer+" model="+(model?model.gameObject.activeInHierarchy.ToString():"missing")+" colliders=["+string.Join(";",names)+"]");
}
foreach(var cp in System.Linq.Enumerable.Where(System.Linq.Enumerable.Select(all,x=>x.GetComponent<CheckpointAltar>()),x=>x)){
 var children=System.Linq.Enumerable.Select(cp.GetComponentsInChildren<UnityEngine.Transform>(true),x=>x.name+":"+x.gameObject.activeSelf+":"+x.position.ToString("F2"));
 lines.Add("CP "+cp.name+" id="+cp.CheckpointId+" pos="+cp.transform.position.ToString("F2")+" spawn="+cp.SpawnPoint.position.ToString("F2")+" children=["+string.Join(",",children)+"]");
}
var fire=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Environment/Camp/PF_VIS_Checkpoint_Fire.prefab");
lines.Add("FIRE_PREFAB="+(fire?string.Join(",",System.Linq.Enumerable.Select(fire.GetComponentsInChildren<UnityEngine.Transform>(true),x=>x.name)):"missing"));
var scanner=System.Linq.Enumerable.FirstOrDefault(System.Linq.Enumerable.Select(all,x=>x.GetComponent<InteractionScanner>()),x=>x);
lines.Add("SCANNER="+(scanner?new UnityEditor.SerializedObject(scanner).FindProperty("detectionMask").intValue.ToString():"missing"));
return "scene="+scene.path+" dirty="+scene.isDirty+" play="+UnityEditor.EditorApplication.isPlaying+" | "+string.Join(" | ",lines);
