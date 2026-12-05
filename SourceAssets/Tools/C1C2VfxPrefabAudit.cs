var names=new[]{"FX_Purple_Hit_02","FX_Orange_Slash_1","FX_Green_Hit","FX_Greenlight_shrink","FX_Fireball"};
var lines=new System.Collections.Generic.List<string>();
foreach(var name in names){
 var path="Assets/_Project/Art/Vendor/Imported/Eric VFX Studio/Free Game VFX/Prefab/"+name+".prefab";
 var go=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
 if(!go){lines.Add(name+" MISSING");continue;}
 var systems=go.GetComponentsInChildren<UnityEngine.ParticleSystem>(true);
 lines.Add(name+" particles="+systems.Length+" renderers="+go.GetComponentsInChildren<UnityEngine.Renderer>(true).Length+" scripts="+string.Join(",",go.GetComponentsInChildren<UnityEngine.MonoBehaviour>(true).Select(x=>x?x.GetType().Name:"missing")));
 foreach(var p in systems.Take(4)){var main=p.main;var r=p.GetComponent<UnityEngine.ParticleSystemRenderer>();lines.Add("  "+p.name+" dur="+main.duration+" loop="+main.loop+" max="+main.maxParticles+" mat="+(r&&r.sharedMaterial?r.sharedMaterial.name:"none")+" shader="+(r&&r.sharedMaterial?r.sharedMaterial.shader.name:"none"));}
}
System.IO.File.WriteAllLines("docs/reports/C1C2_VfxPrefab_Audit_2026-11-11.txt",lines);
return string.Join(" | ",lines.Where(x=>!x.StartsWith("  ")));
