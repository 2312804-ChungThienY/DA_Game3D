var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(UnityEditor.EditorApplication.isPlaying||scene.path!="Assets/_Project/Scenes/03_GiengTroiChimLac.unity"||scene.isDirty)throw new System.InvalidOperationException("Clean stopped C2 required.");
var roots=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Where(t=>t.name=="VIS_Vefects_JadeUpdraft").ToArray();
foreach(var root in roots)foreach(var ps in root.GetComponentsInChildren<ParticleSystem>(true)) {
 bool flow=ps.name=="Wind Particles",trail=ps.name=="Wind Trails";if(!flow&&!trail)continue;
 ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.startColor=new Color(.87f,.98f,.95f,flow?.3f:.42f);if(trail)main.maxParticles=48;
 var e=ps.emission;e.rateOverTime=flow?4.5f:7;var v=ps.velocityOverLifetime;if(trail)v.orbitalY=1.1f;
 UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(ps);
}
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
return "Refined pale-stone contrast and helix pitch on seven source-derived wind visuals.";
