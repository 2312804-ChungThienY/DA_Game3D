var root = UnityEditor.PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
try
{
    var sb = new System.Text.StringBuilder();
    foreach (var type in new[] { typeof(PlayerAnimator), typeof(PlayerMeleeVisual), typeof(LanternController), typeof(CombatController) })
    {
        var comp = root.GetComponent(type);
        var so = new UnityEditor.SerializedObject(comp);
        sb.AppendLine(type.Name);
        var p = so.GetIterator();
        while (p.NextVisible(true))
            if (p.propertyType == UnityEditor.SerializedPropertyType.ObjectReference)
                sb.AppendLine($"  {p.propertyPath}={(p.objectReferenceValue ? p.objectReferenceValue.name : "null")}");
    }
    return sb.ToString();
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
