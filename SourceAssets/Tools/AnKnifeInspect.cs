var root = UnityEditor.PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
try
{
    var grip = root.GetComponent<PlayerMeleeVisual>().KnifeGrip;
    var sb = new System.Text.StringBuilder();
    sb.AppendLine($"gripWorld={grip.position.ToString("F5")} handWorld={grip.parent.position.ToString("F5")} gripLocal={grip.localPosition.ToString("F5")} scale={grip.localScale.ToString("F5")} parentScale={grip.parent.lossyScale.ToString("F5")}");
    foreach (var t in grip.GetComponentsInChildren<UnityEngine.Transform>(true))
    {
        sb.Append($"{t.name} local={t.localPosition} rot={t.localEulerAngles} scale={t.localScale} world={t.position}");
        foreach (var r in t.GetComponents<UnityEngine.Renderer>()) sb.Append($" rendererBounds={r.bounds}");
        sb.AppendLine();
    }
    return sb.ToString();
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
