if(!UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Play Mode required");
var inv=UnityEngine.Object.FindFirstObjectByType<InventoryPanel>();
if(inv!=null)
{
    var field=typeof(InventoryPanel).GetField("panel",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    ((UnityEngine.GameObject)field.GetValue(inv)).SetActive(false);
}
var ui=UnityEngine.Object.FindFirstObjectByType<AppRootUI>();
if(ui==null)throw new System.Exception("No AppRootUI");
ui.OpenSettings();
return "settings open";
