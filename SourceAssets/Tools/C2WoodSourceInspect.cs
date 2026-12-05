var src=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Art/Vendor/Imported/A16 - Survival Pack/FBX/WoodLog.fbx");
var lines=new System.Collections.Generic.List<string>();
foreach(var r in src.GetComponentsInChildren<UnityEngine.Renderer>(true)){var m=r.GetComponent<UnityEngine.MeshFilter>();lines.Add(r.name+" scale="+r.transform.lossyScale.ToString("F3")+" meshSize="+(m&&m.sharedMesh?m.sharedMesh.bounds.size.ToString("F3"):"none")+" bounds="+r.bounds.size.ToString("F3"));}
return string.Join("|",lines);
