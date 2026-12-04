var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var pickup=System.Linq.Enumerable.Single(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<ItemPickup>(true)),x=>x.name=="Pickup_thuoc_mau_01");
var src=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Art/Vendor/Imported/A16 - Survival Pack/FBX/FirstAidKit.fbx");
var lines=new System.Collections.Generic.List<string>();
foreach(var r in pickup.GetComponentsInChildren<UnityEngine.Renderer>(true))lines.Add("OLD "+r.name+" enabled="+r.enabled+" active="+r.gameObject.activeInHierarchy+" bounds="+r.bounds.ToString());
foreach(var c in pickup.GetComponentsInChildren<UnityEngine.Collider>(true))lines.Add("COLLIDER "+c.name+" "+c.GetType().Name+" bounds="+c.bounds.ToString()+" layer="+c.gameObject.layer);
foreach(var r in src.GetComponentsInChildren<UnityEngine.Renderer>(true))lines.Add("SOURCE "+r.name+" scale="+r.transform.lossyScale.ToString("F3")+" bounds="+r.bounds.ToString()+" materials="+string.Join(",",System.Linq.Enumerable.Select(r.sharedMaterials,m=>m?m.name+":"+m.shader.name:"none")));
return string.Join(" | ",lines);
