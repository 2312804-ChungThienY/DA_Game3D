const string path="Assets/_Project/Art/Chapter02Approved/WindVefects/PF_C2_Vefects_JadeUpdraft.prefab";
var root=UnityEditor.PrefabUtility.LoadPrefabContents(path);
try {
 var method=typeof(Chapter02WindVefectsSetup).GetMethod("Configure",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
 var cache=new System.Collections.Generic.Dictionary<Material,Material>();var kinds=new[]{"flow","trail","leaf","dust"};
 for(int i=0;i<4;i++)method.Invoke(null,new object[]{root.transform.GetChild(i).gameObject,kinds[i],7f,cache});
 UnityEditor.PrefabUtility.SaveAsPrefabAsset(root,path);
}finally{UnityEditor.PrefabUtility.UnloadPrefabContents(root);}
return "Reusable derived prefab matches the final approved C2 visual settings.";
