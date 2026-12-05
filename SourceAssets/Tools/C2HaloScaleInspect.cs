var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var all=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)));
var halo=System.Linq.Enumerable.Single(all,x=>x.name=="VIS_Exit_JadeHalo");
var feather=System.Linq.Enumerable.First(all,x=>x.name=="VIS_User_FloorFeather_01");
var rr=feather.GetComponentsInChildren<UnityEngine.Renderer>(true);
var parts=new System.Collections.Generic.List<string>();
foreach(var r in rr){var m=r.GetComponent<UnityEngine.MeshFilter>();parts.Add(r.name+" active="+r.gameObject.activeInHierarchy+" enabled="+r.enabled+" bounds="+r.bounds.size.ToString("F6")+" mesh="+(m&&m.sharedMesh?m.sharedMesh.vertexCount.ToString():"none")+" meshBounds="+(m&&m.sharedMesh?m.sharedMesh.bounds.size.ToString("F6"):"none")+" lossy="+r.transform.lossyScale.ToString("F6"));}
return "halo local="+halo.localScale+" parent="+halo.parent.lossyScale+" localpos="+halo.localPosition+" localrot="+halo.localEulerAngles+" feather="+string.Join("/",parts);
