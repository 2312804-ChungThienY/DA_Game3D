var transforms=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
return string.Join("\n",transforms.Where(t=>t.name=="VIS_ChuaHienStele"||t.name=="Leaf_Left"||t.name=="Leaf_Right"||t.name=="VIS_C1Style_FinalAltar").Select(t=>t.name+" @ "+t.position+" scale "+t.lossyScale+" renderers="+string.Join(";",t.GetComponentsInChildren<Renderer>(true).Select(rr=>rr.name+" "+rr.bounds+" enabled="+rr.enabled+" active="+rr.gameObject.activeInHierarchy))));

