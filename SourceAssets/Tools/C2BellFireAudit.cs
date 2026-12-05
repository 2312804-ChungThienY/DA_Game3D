var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Clean stopped C2 required.");
UnityEngine.Physics.SyncTransforms();
var bells=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.OrderBy(System.Linq.Enumerable.Where(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<SequenceInputNode>(true)),x=>x.name.StartsWith("Bell_")),x=>x.name));
var checkpoints=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.OrderBy(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<CheckpointAltar>(true)),x=>x.CheckpointId));
var checks=new System.Collections.Generic.List<string>();
System.Action<bool,string> check=(ok,name)=>{if(!ok)throw new System.InvalidOperationException(name);checks.Add(name);};
check(bells.Length==3,"Three bell interaction roots retained");
var mask=new UnityEditor.SerializedObject(System.Linq.Enumerable.First(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<InteractionScanner>(true)))).FindProperty("detectionMask").intValue;
foreach(var bell in bells){
 var c=bell.GetComponentInChildren<UnityEngine.SphereCollider>(true);
 check(c&&c.enabled&&c.gameObject.layer==8&&((mask&(1<<8))!=0)&&System.Math.Abs(c.bounds.center.y-14.77f)<.05f,bell.name+" collider aligns with bronze bell and scanner mask");
 var origin=bell.transform.position+new UnityEngine.Vector3(0,-1.3f,2.2f);
 var direction=(c.bounds.center-origin).normalized;
 UnityEngine.RaycastHit hit;var found=UnityEngine.Physics.Raycast(origin,direction,out hit,3.5f,mask,UnityEngine.QueryTriggerInteraction.Ignore);
 check(found&&hit.collider.GetComponentInParent<SequenceInputNode>()==bell&&hit.distance<3f,bell.name+" camera ray reaches interaction collider within E range");
}
check(checkpoints.Length==2&&checkpoints[0].CheckpointId=="c2_cp_mid"&&checkpoints[1].CheckpointId=="c2_cp_start","Both C2 checkpoint IDs retained");
foreach(var cp in checkpoints){var root=cp.transform.Find("VIS_C2_Checkpoint_BurningFire");var lotus=cp.transform.Find("VIS_Checkpoint_Lotus");var ps=root?root.GetComponentsInChildren<UnityEngine.ParticleSystem>(true):System.Array.Empty<UnityEngine.ParticleSystem>();check(root&&!lotus.gameObject.activeSelf&&ps.Length==2&&System.Linq.Enumerable.All(ps,x=>x.main.loop&&x.main.playOnAwake)&&cp.SpawnPoint!=null,cp.name+" has animated flames/embers and original spawn");}
check(System.Linq.Enumerable.Count(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)),x=>x.name=="ENV_C2_BellFireRepair_Nov11")==1,"Repair marker stored once");
var report="Unity 6000.4.8f1 Editor Edit Mode; C2 bell/fire checks="+checks.Count+"; failures=0\n"+string.Join("\n",checks);
System.IO.File.WriteAllText("docs/reports/C2_BellFire_Audit_2026-11-11.txt",report);
return report;
