var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.sceneCount!=1)throw new System.InvalidOperationException("Expected clean stopped single C2 scene.");
var all=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<UnityEngine.Transform>(true)));
if(System.Linq.Enumerable.Count(all,x=>x.name=="ENV_C2_UserGLB_Nov11")!=1)throw new System.InvalidOperationException("C2 model pass absent.");
var cover=System.Linq.Enumerable.Single(all,x=>x.name=="Bridge_Cover_Stone"&&UnityEngine.Vector3.Distance(x.position,new UnityEngine.Vector3(17.35f,18.95f,28.10f))<.1f);
if(!cover.gameObject.activeSelf)throw new System.InvalidOperationException("Bridge cover already hidden.");
UnityEditor.Undo.RecordObject(cover.gameObject,"Clear C2 square bridge opening");
cover.gameObject.SetActive(false);
var nav=System.Linq.Enumerable.Single(System.Linq.Enumerable.SelectMany(scene.GetRootGameObjects(),x=>x.GetComponentsInChildren<Unity.AI.Navigation.NavMeshSurface>(true)));
var old=nav.navMeshData;
if(!old||UnityEditor.AssetDatabase.GetAssetPath(old)!="Assets/_Project/Scenes/03_GiengTroiChimLac_NavMesh.asset")throw new System.InvalidOperationException("Unexpected C2 NavMesh asset.");
nav.BuildNavMesh();var generated=nav.navMeshData;
if(generated!=old){UnityEditor.EditorUtility.CopySerialized(generated,old);nav.RemoveData();nav.navMeshData=old;nav.AddData();UnityEditor.EditorUtility.SetDirty(old);UnityEngine.Object.DestroyImmediate(generated);}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
if(!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene))throw new System.InvalidOperationException("C2 scene save failed.");
return "West bridge cover hidden, C2 NavMesh rebaked into existing asset; scene dirty="+scene.isDirty;
