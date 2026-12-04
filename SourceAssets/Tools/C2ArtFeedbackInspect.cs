for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new System.InvalidOperationException("Unsaved scene must be preserved.");
UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/03_GiengTroiChimLac.unity");
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var lines=new System.Collections.Generic.List<string>();
foreach(var c in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MonoBehaviour>(true)).Where(c=>c is LanternController||c is ItemPickup||c is ChapterExit||c is RequirementDoor||c is ArenaGate||c is QuizPedestal)) {
 lines.Add(c.name+" / "+c.GetType().Name+" pos="+c.transform.position+" rot="+c.transform.eulerAngles+" scale="+c.transform.lossyScale+" data="+JsonUtility.ToJson(c));
 foreach(var r in c.GetComponentsInChildren<Renderer>(true).Where(r=>!(r is ParticleSystemRenderer)))lines.Add("  "+r.name+" active="+r.gameObject.activeInHierarchy+" enabled="+r.enabled+" bounds="+r.bounds+" mats="+string.Join(",",r.sharedMaterials.Select(m=>m?m.name+"/"+m.shader.name:"null")));
}
var text=string.Join("\n",lines);System.IO.File.WriteAllText("docs/reports/C2_ArtFeedback_Baseline_2026-11-08.txt",text);return text;
