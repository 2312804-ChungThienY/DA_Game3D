var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty||UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Clean stopped C2 required.");
UnityEngine.Transform tree=null;
foreach(var t in UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None))
  if(t.name=="Skylight_Tree" && UnityEngine.Vector3.Distance(t.position,new UnityEngine.Vector3(-14.25f,18,28))<.1f){tree=t;break;}
if(!tree)throw new System.InvalidOperationException("Expected P5 skylight tree not found.");
if(tree.GetComponentsInChildren<UnityEngine.Collider>().Length!=0)throw new System.InvalidOperationException("Tree unexpectedly has colliders.");
UnityEditor.Undo.RecordObject(tree,"Clear final exit sightline");
tree.position=new UnityEngine.Vector3(-17.0f,18f,30.25f);
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
return "P5 decorative tree shifted away from the restored exit arch; no colliders or gameplay references changed.";
