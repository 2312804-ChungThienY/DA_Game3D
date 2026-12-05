var player = UnityEngine.Object.FindFirstObjectByType<PlayerMotor>(UnityEngine.FindObjectsInactive.Include);
var bag = player.GetComponentsInChildren<UnityEngine.Transform>(true).FirstOrDefault(t => t.name == "An_FieldSatchel");
if (!bag) return "No satchel";
var sb = new System.Text.StringBuilder();
sb.AppendLine($"bag pos={bag.position.ToString("F4")} local={bag.localPosition.ToString("F4")} worldScale={bag.lossyScale.ToString("F4")} parent={bag.parent.name} parentWorldScale={bag.parent.lossyScale.ToString("F4")}");
foreach (var r in bag.GetComponentsInChildren<UnityEngine.Renderer>(true))
{
    var mesh = r.GetComponent<UnityEngine.MeshFilter>()?.sharedMesh;
    sb.AppendLine($"renderer {r.name} active={r.gameObject.activeInHierarchy} bounds={r.bounds.ToString("F6")} mesh={(mesh ? mesh.name : "null")} verts={mesh?.vertexCount} meshBounds={mesh?.bounds.ToString("F6")} materials={string.Join(",",System.Array.ConvertAll(r.sharedMaterials,m=>m?m.name+":"+m.shader.name:"null"))}");
}
return sb.ToString();
