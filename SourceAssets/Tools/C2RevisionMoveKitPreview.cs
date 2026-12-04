var altar=UnityEngine.Object.FindAnyObjectByType<RelicAltar>();
var root=altar.transform.Find("VIS_FirstAidKit_Sample");
var pedestal=UnityEngine.Object.FindObjectsByType<QuizPedestal>(UnityEngine.FindObjectsInactive.Include).Single(p=>p.name=="QuizPedestal_C2_P4");
var so=new UnityEditor.SerializedObject(pedestal);var closed=(GameObject)so.FindProperty("closedVisual").objectReferenceValue;
if(root){root.SetParent(closed.transform,true);root.name="VIS_FirstAidKit_RewardPreview";root.position=pedestal.transform.position+Vector3.up*1.05f+Vector3.forward*.4f;}
UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
return "FirstAidKit model preview now accompanies the existing P4 reward, and hides with the claimed pedestal.";
