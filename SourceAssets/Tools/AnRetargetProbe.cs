var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab");
if (!prefab) throw new System.InvalidOperationException("An prefab missing");
var clips = prefab.GetComponent<UnityEngine.Animator>().runtimeAnimatorController.animationClips;
var names = new[] { "Idle", "Walk_N", "Run_N", "JumpStart", "AN_Slash1", "AN_Roll", "AN_LanternHold" };
var report = new System.Text.StringBuilder();
var preview = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
try
{
    foreach (var name in names)
    {
        var clip = System.Array.Find(clips, c => c.name == name);
        if (!clip) throw new System.InvalidOperationException("Clip missing: " + name);
        var instance = UnityEditor.PrefabUtility.InstantiatePrefab(prefab, preview) as UnityEngine.GameObject;
        if (!instance) throw new System.InvalidOperationException("Preview instantiate failed");
        try
        {
            var animator = instance.GetComponent<UnityEngine.Animator>();
            var hand = animator.GetBoneTransform(UnityEngine.HumanBodyBones.RightHand);
            var foot = animator.GetBoneTransform(UnityEngine.HumanBodyBones.RightFoot);
            if (!animator.avatar.isValid || !hand || !foot) throw new System.InvalidOperationException("Invalid rig: " + name);
            var handBefore = hand.localRotation;
            var footBefore = foot.localRotation;
            clip.SampleAnimation(instance, clip.length * 0.45f);
            var handAngle = UnityEngine.Quaternion.Angle(handBefore, hand.localRotation);
            var footAngle = UnityEngine.Quaternion.Angle(footBefore, foot.localRotation);
            report.AppendLine($"{name}: human={clip.humanMotion} sample=ok handDelta={handAngle:F2}deg footDelta={footAngle:F2}deg rightHand={hand.position.ToString("F3")}");
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
    }
}
finally { UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview); }
System.IO.File.WriteAllText("docs/reports/An_Quaternius_Retarget_2026-11-14.txt", report.ToString());
return report.ToString();
