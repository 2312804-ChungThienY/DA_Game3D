if(!UnityEditor.EditorApplication.isPlaying)throw new System.InvalidOperationException("Play Mode required");
var inv=UnityEngine.Object.FindFirstObjectByType<InventoryPanel>();
if(inv==null)throw new System.Exception("No inventory panel");
var field=typeof(InventoryPanel).GetField("panel",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
var panel=(UnityEngine.GameObject)field.GetValue(inv);
panel.SetActive(true);
var method=typeof(InventoryPanel).GetMethod("Refresh",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
method.Invoke(inv,null);
return "Inventory visible="+panel.activeInHierarchy+" slots="+panel.GetComponentsInChildren<UnityEngine.UI.Button>(true).Length;
