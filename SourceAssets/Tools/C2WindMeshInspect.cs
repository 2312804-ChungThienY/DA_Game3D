var lines=new System.Collections.Generic.List<string>();
foreach(var name in new[]{"VFX_Wind_Flows_01","VFX_Wind_Flows_Trails_01","VFX_Wind_Debris_Tree_Leaves_01","VFX_Wind_Dust_Specs_01"}) {
 var p=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Vefects/Wind VFX URP/VFX/Particles/"+name+".prefab");
 foreach(var ps in p.GetComponentsInChildren<ParticleSystem>(true)) {
 var r=ps.GetComponent<ParticleSystemRenderer>();var m=ps.main;var v=ps.velocityOverLifetime;
 lines.Add(name+"/"+ps.name+" mesh="+r.mesh?.name+" bounds="+r.mesh?.bounds+" startSize="+m.startSize.constant+" color="+m.startColor.color+" rotation="+m.startRotation3D+" X="+m.startRotationX.constant+" Y="+m.startRotationY.constant+" Z="+m.startRotationZ.constant+" velocity="+v.enabled+" "+v.x.constant+","+v.y.constant+","+v.z.constant+" rate="+ps.emission.rateOverTime.constant+" trails="+ps.trails.enabled+" trailMat="+r.trailMaterial?.name+" shapeRot="+ps.shape.rotation);
 }
}
return string.Join("\n",lines);
