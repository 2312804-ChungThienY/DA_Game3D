var winds=UnityEngine.Object.FindObjectsByType<WindColumn>(UnityEngine.FindObjectsInactive.Include);
var lines=new System.Collections.Generic.List<string>();
foreach(var w in winds) {
 var so=new UnityEditor.SerializedObject(w);var v=(GameObject)so.FindProperty("visual").objectReferenceValue;
 lines.Add(w.name+" @ "+w.transform.position+" rootScale="+w.transform.lossyScale+" collider="+w.GetComponent<Collider>().bounds+" hover="+w.HoverTopY+" visual="+v.name+" @ "+v.transform.position+" scale="+v.transform.lossyScale+" children="+string.Join(",",v.GetComponentsInChildren<Transform>(true).Select(t=>t.name)));
}
foreach(var name in new[]{"VFX_Wind_Flows_01","VFX_Wind_Flows_Trails_01","VFX_Wind_Debris_Tree_Leaves_01"}) {
 var p=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Vefects/Wind VFX URP/VFX/Particles/"+name+".prefab");
 lines.Add(name+" children="+string.Join(";",p.GetComponentsInChildren<Transform>(true).Select(t=>t.name+" pos="+t.localPosition+" rot="+t.localEulerAngles+" scale="+t.localScale)));
 foreach(var ps in p.GetComponentsInChildren<ParticleSystem>(true))lines.Add("PS "+ps.name+" shape="+ps.shape.shapeType+" shapeSize="+ps.shape.scale+" mesh="+ps.GetComponent<ParticleSystemRenderer>().renderMode+" material="+ps.GetComponent<Renderer>().sharedMaterial?.name+" lifetime="+ps.main.startLifetime.constant+" speed="+ps.main.startSpeed.constant+" simulation="+ps.main.simulationSpace);
}
return string.Join("\n",lines);

