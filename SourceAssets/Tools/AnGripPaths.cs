var root = UnityEditor.PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
try
{
    var sb = new System.Text.StringBuilder();
    foreach (var t in root.GetComponentsInChildren<UnityEngine.Transform>(true))
    {
        if (!new[] { "KnifeGrip", "BladeTrail", "LanternSocket", "Skeleton", "Geometry", "Hips" }.Contains(t.name)) continue;
        var names = new System.Collections.Generic.List<string>();
        for (var p = t; p != null; p = p.parent) names.Add(p.name);
        names.Reverse();
        sb.AppendLine(string.Join("/", names) + $" localPos={t.localPosition} localRot={t.localEulerAngles} localScale={t.localScale}");
    }
    return sb.ToString();
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
