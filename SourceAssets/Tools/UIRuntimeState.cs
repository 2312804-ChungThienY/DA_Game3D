var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var root=AppRoot.Instance;
var session=root!=null?root.Session:null;
var inv=UnityEngine.Object.FindFirstObjectByType<InventoryPanel>();
string owner="none";
if(session!=null)
{
    var field=typeof(GameSession).GetField("uiOwners",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    var list=field.GetValue(session)as System.Collections.IEnumerable;
    if(list!=null)foreach(var item in list)owner+=(owner=="none"?"":"|")+item.GetType().Name;
}
return $"scene={scene.name} play={UnityEditor.EditorApplication.isPlaying} appRoot={(root!=null)} session={(session!=null?session.State.ToString():"none")} inventory={(inv!=null)} enabled={(inv!=null&&inv.enabled)} open={(inv!=null&&inv.IsOpen)} owner={owner}";
