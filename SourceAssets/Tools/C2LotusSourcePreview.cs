const string dir="Assets/_Project/Art/Chapter02Approved/Feedback/LotusSource/";
UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.ForceSynchronousImport);
var texture=UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"MC_T_10003.png");var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="A21_Lotus_URP"};material.SetTexture("_BaseMap",texture);material.SetFloat("_Cull",0);material.SetFloat("_Smoothness",.2f);UnityEditor.AssetDatabase.CreateAsset(material,dir+"A21_Lotus_URP.mat");
var source=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(dir+"MC_10003.fbx");var instance=UnityEngine.Object.Instantiate(source);
try{foreach(var rr in instance.GetComponentsInChildren<Renderer>(true))rr.sharedMaterials=rr.sharedMaterials.Select(_=>material).ToArray();typeof(Chapter01RevisionUI).GetMethod("RenderIcon",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,new object[]{instance,"docs/images/c2-feedback-a21-source-preview-2026-11-08.png"});}
finally{UnityEngine.Object.DestroyImmediate(instance);}
return "Existing A21 source previewed with its supplied texture, original archive unchanged.";
