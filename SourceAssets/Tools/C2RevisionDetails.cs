var panel=UnityEngine.Object.FindFirstObjectByType<InventoryPanel>(UnityEngine.FindObjectsInactive.Include);
var card=panel.transform;
var door=UnityEngine.Object.FindFirstObjectByType<RequirementDoor>();
var so=new UnityEditor.SerializedObject(door);var g=(GameObject)so.FindProperty("door").objectReferenceValue;
return string.Join("\n",card.GetComponentsInChildren<RectTransform>(true).Select(t=>t.name+" "+t.sizeDelta+" "+t.anchoredPosition))+"\nGATE "+g.name+" "+g.transform.position+" "+g.transform.rotation+" "+g.transform.localScale+" "+g.GetComponent<Collider>().bounds+"\n"+string.Join("\n",g.GetComponentsInChildren<Transform>(true).Select(t=>t.name+" "+t.localPosition+" "+t.localScale));

