using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Tạo bộ animation blockout cho An (spec phần 43) bằng đường cong muscle Humanoid, vì gói clip có sẵn
// trong dự án (A10 Character_Animated) có rig không map được Humanoid. Chạy lại an toàn: ghi đè asset.
// Locomotion/nhảy giữ clip Starter Assets; thêm layer Actions (nửa thân trên), FullBody (lộn, chết), LanternArm.
public static class AnAnimationBuilder
{
    private const string Folder = "Assets/_Project/Animations";
    private const string SourceController =
        "Assets/_Project/Animations/Vendor/Imported/A01 - First Person + Third Person  Character Controllers/Runtime/ThirdPersonController/Character/Animations/StarterAssetsThirdPerson.controller";
    private const string ControllerPath = Folder + "/AC_An.controller";
    private const string PrefabPath = "Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab";

    private static readonly Dictionary<string, float> Neutral = new Dictionary<string, float>
    {
        { "Left Arm Down-Up", -0.55f }, { "Right Arm Down-Up", -0.55f },
        { "Left Arm Front-Back", 0.1f }, { "Right Arm Front-Back", 0.1f },
        { "Left Forearm Stretch", 0.8f }, { "Right Forearm Stretch", 0.8f },
        { "Spine Front-Back", 0f }, { "Chest Front-Back", 0f }, { "Chest Twist Left-Right", 0f },
        { "Head Nod Down-Up", 0f }
    };

    [MenuItem("Tools/Son Doong/Build An Animations")]
    public static void Build()
    {
        // Preserve the configured controller GUID and tuned layers on subsequent rebuilds.
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
        {
            MeleeVisualSetup.Rebuild();
            return;
        }
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project", "Animations");

        AnimationClip slash1 = Clip("AN_Slash1", 0.65f, false, new[]
        {
            K(0f, Neutral),
            K(0.15f, M("Right Arm Down-Up", 0.6f), M("Right Arm Front-Back", -0.4f), M("Right Forearm Stretch", 0.2f), M("Chest Twist Left-Right", 0.45f), M("Left Arm Down-Up", -0.55f), M("Left Arm Front-Back", 0.1f), M("Left Forearm Stretch", 0.8f), M("Spine Front-Back", 0f), M("Chest Front-Back", 0f), M("Head Nod Down-Up", 0f)),
            K(0.27f, M("Right Arm Down-Up", 0.1f), M("Right Arm Front-Back", 1f), M("Right Forearm Stretch", 1f), M("Chest Twist Left-Right", -0.5f), M("Spine Front-Back", 0.25f)),
            K(0.45f, M("Right Arm Down-Up", -0.1f), M("Right Arm Front-Back", 0.9f), M("Right Forearm Stretch", 0.9f), M("Chest Twist Left-Right", -0.4f), M("Spine Front-Back", 0.2f)),
            K(0.65f, Neutral)
        });
        AnimationClip slash2 = Clip("AN_Slash2", 0.65f, false, new[]
        {
            K(0f, Neutral),
            K(0.15f, M("Right Arm Down-Up", -0.2f), M("Right Arm Front-Back", 0.9f), M("Right Forearm Stretch", 0.3f), M("Chest Twist Left-Right", -0.45f), M("Left Arm Down-Up", -0.55f), M("Left Arm Front-Back", 0.1f), M("Left Forearm Stretch", 0.8f), M("Spine Front-Back", 0.1f), M("Chest Front-Back", 0f), M("Head Nod Down-Up", 0f)),
            K(0.27f, M("Right Arm Down-Up", 0.25f), M("Right Arm Front-Back", -0.3f), M("Right Forearm Stretch", 1f), M("Chest Twist Left-Right", 0.55f), M("Spine Front-Back", 0.25f)),
            K(0.45f, M("Right Arm Down-Up", 0.1f), M("Right Arm Front-Back", -0.2f), M("Right Forearm Stretch", 0.9f), M("Chest Twist Left-Right", 0.4f), M("Spine Front-Back", 0.2f)),
            K(0.65f, Neutral)
        });
        AnimationClip hit = Clip("AN_Hit", 0.4f, false, new[]
        {
            K(0f, Neutral),
            K(0.1f, M("Spine Front-Back", -0.6f), M("Chest Front-Back", -0.4f), M("Head Nod Down-Up", 0.5f), M("Left Arm Down-Up", -0.2f), M("Right Arm Down-Up", -0.2f), M("Left Arm Front-Back", 0.3f), M("Right Arm Front-Back", 0.3f), M("Left Forearm Stretch", 0.5f), M("Right Forearm Stretch", 0.5f), M("Chest Twist Left-Right", 0f)),
            K(0.4f, Neutral)
        });
        AnimationClip interact = Clip("AN_Interact", 0.5f, false, new[]
        {
            K(0f, Neutral),
            K(0.2f, M("Right Arm Down-Up", -0.15f), M("Right Arm Front-Back", 0.85f), M("Right Forearm Stretch", 0.95f), M("Spine Front-Back", 0.4f), M("Chest Front-Back", 0.2f), M("Head Nod Down-Up", -0.3f), M("Left Arm Down-Up", -0.55f), M("Left Arm Front-Back", 0.1f), M("Left Forearm Stretch", 0.8f), M("Chest Twist Left-Right", 0f)),
            K(0.5f, Neutral)
        });
        AnimationClip lantern = Clip("AN_LanternHold", 1f, true, new[]
        {
            K(0f, M("Left Arm Down-Up", -0.15f), M("Left Arm Front-Back", 0.7f), M("Left Forearm Stretch", 0.15f), M("Left Hand Down-Up", 0.2f)),
            K(1f, M("Left Arm Down-Up", -0.12f), M("Left Arm Front-Back", 0.72f), M("Left Forearm Stretch", 0.15f), M("Left Hand Down-Up", 0.2f))
        });
        AnimationClip roll = BuildRollClip();
        AnimationClip death = Clip("AN_Death", 0.8f, false, new[]
        {
            K(0f, M("Spine Front-Back", 0f), M("Left Upper Leg Front-Back", 0f), M("Right Upper Leg Front-Back", 0f), M("Left Lower Leg Stretch", 1f), M("Right Lower Leg Stretch", 1f), M("Left Arm Down-Up", -0.55f), M("Right Arm Down-Up", -0.55f), M("Head Nod Down-Up", 0f)),
            K(0.8f, M("Spine Front-Back", -0.3f), M("Left Upper Leg Front-Back", 0.3f), M("Right Upper Leg Front-Back", 0.1f), M("Left Lower Leg Stretch", 0.4f), M("Right Lower Leg Stretch", 0.7f), M("Left Arm Down-Up", 0.2f), M("Right Arm Down-Up", 0.3f), M("Head Nod Down-Up", -0.5f))
        });

        // Controller: nhân bản bộ Starter Assets (locomotion, nhảy) rồi thêm layer.
        AssetDatabase.CopyAsset(SourceController, ControllerPath);
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("AttackIndex", AnimatorControllerParameterType.Int);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Interact", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Roll", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);

        AvatarMask upper = Mask("AM_An_UpperBody", AvatarMaskBodyPart.Body, AvatarMaskBodyPart.Head,
            AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.RightArm, AvatarMaskBodyPart.LeftFingers, AvatarMaskBodyPart.RightFingers);
        AvatarMask leftArm = Mask("AM_An_LeftArm", AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.LeftFingers);

        // Actions (nửa thân trên): chém 2 nhát, bị đánh, tương tác.
        AnimatorStateMachine actions = AddLayer(controller, "Actions", upper, 1f);
        AnimatorState emptyA = actions.AddState("Empty");
        actions.defaultState = emptyA;
        AnimatorState s1 = OneShot(actions, emptyA, slash1, "Slash1", 1f);
        AnyTrigger(actions, s1, "Attack", ("AttackIndex", 0));
        AnimatorState s2 = OneShot(actions, emptyA, slash2, "Slash2", 1f);
        AnyTrigger(actions, s2, "Attack", ("AttackIndex", 1));
        AnyTrigger(actions, OneShot(actions, emptyA, hit, "Hit", 1f), "Hit");
        AnyTrigger(actions, OneShot(actions, emptyA, interact, "Interact", 1f), "Interact");

        // FullBody: lộn và chết (thân được xoay thêm bằng PlayerAnimator qua transform Skeleton).
        AnimatorStateMachine full = AddLayer(controller, "FullBody", null, 1f);
        AnimatorState emptyF = full.AddState("Empty");
        full.defaultState = emptyF;
        var rollState = OneShot(full, emptyF, roll, "Roll", 1f);
        AnyTrigger(full, rollState, "Roll");
        TuneRollTransitions(full, rollState);
        AnimatorState dead = full.AddState("Dead");
        dead.motion = death;
        AnimatorStateTransition toDead = full.AddAnyStateTransition(dead);
        toDead.AddCondition(AnimatorConditionMode.If, 0, "Dead");
        toDead.canTransitionToSelf = false;
        toDead.duration = 0.1f;
        AnimatorStateTransition revive = dead.AddTransition(emptyF);
        revive.AddCondition(AnimatorConditionMode.IfNot, 0, "Dead");
        revive.duration = 0.1f;

        // LanternArm: tư thế giơ đèn tay trái; PlayerAnimator đặt trọng số theo đèn bật/tắt.
        AnimatorStateMachine lanternLayer = AddLayer(controller, "LanternArm", leftArm, 0f);
        AnimatorState hold = lanternLayer.AddState("LanternHold");
        hold.motion = lantern;
        lanternLayer.defaultState = hold;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        Animator animator = root.GetComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        if (root.GetComponent<PlayerAnimator>() == null) root.AddComponent<PlayerAnimator>();
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        Debug.Log("AnAnimationBuilder: đã tạo AC_An và 7 clip, gán vào PF_An_Prototype.");
        MeleeVisualSetup.Rebuild();
    }

    [MenuItem("Tools/Son Doong/Refresh An Roll Animation")]
    public static void RebuildRoll()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        var full = controller.layers.Single(layer => layer.name == "FullBody").stateMachine;
        var state = full.states.Single(child => child.state.name == "Roll").state;
        var clip = BuildRollClip();
        state.motion = clip;
        TuneRollTransitions(full, state);
        EditorUtility.SetDirty(state);
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssetIfDirty(clip);
        AssetDatabase.SaveAssetIfDirty(controller);
    }

    private static void TuneRollTransitions(AnimatorStateMachine layer, AnimatorState state)
    {
        var enter = layer.anyStateTransitions.Single(transition => transition.destinationState == state);
        enter.hasFixedDuration = true;
        enter.duration = .025f;
        enter.canTransitionToSelf = false;
        var exit = state.transitions.Single(transition => transition.destinationState == layer.defaultState);
        exit.exitTime = .88f;
        exit.hasFixedDuration = true;
        exit.duration = .055f;
        EditorUtility.SetDirty(enter);
        EditorUtility.SetDirty(exit);
    }

    private static AnimationClip BuildRollClip()
    {
        const float length = .45f;
        var clip = Clip("AN_Roll", length, false, new[]
        {
            // Plant a foot, then bring one shoulder and knee forward first.
            RollPose(0f,       .04f, 0f,    .04f, -.04f, .88f, .94f, .12f, -.12f, .65f, .75f),
            RollPose(.055f,    .30f, -.25f, .40f, .23f, .12f, .42f, .66f, .26f,  .18f, .42f),
            RollPose(.127f,    .70f, -.68f, .87f, .65f, -.83f,-.61f, .82f, .60f, -.40f,-.10f),
            RollPose(.220f,    .85f, -.80f, .94f, .88f, -.92f,-.86f, .56f, .71f, -.56f,-.41f),
            // Open the tuck and catch the recovery on the lead leg before standing.
            RollPose(.307f,    .50f, -.29f, .73f, .43f, -.51f,-.20f, .46f, .72f, -.02f, .25f),
            RollPose(.380f,    .23f,  .05f, .22f, .39f, .64f, .18f, .09f, .31f, .52f, .31f),
            RollPose(length,   .02f,  .07f, -.05f,.06f, .93f, .90f, -.12f,.12f, .74f, .67f)
        });
        // Humanoid foot translations are relative to the body. Missing tracks pin the feet to the torso.
        float[] times = { 0f, .055f, .127f, .220f, .307f, .380f, length };
        float[] bodyHeight = { .98f, .80f, .59f, .53f, .58f, .78f, .98f };
        void SetTrack(string property, float[] values)
        {
            var keys = times.Select((time, index) => new Keyframe(time, values[index])).ToArray();
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), property),
                new AnimationCurve(keys));
        }

        SetTrack("RootT.y", bodyHeight);
        SetTrack("LeftFootT.x", new[] { -.13f, -.14f, -.11f, -.10f, -.12f, -.14f, -.13f });
        SetTrack("RightFootT.x", new[] { .13f, .15f, .12f, .10f, .12f, .15f, .13f });
        SetTrack("LeftFootT.y", new[] { .025f, .045f, .30f, .43f, .24f, .035f, .025f }
            .Select((height, i) => height - bodyHeight[i]).ToArray());
        SetTrack("RightFootT.y", new[] { .025f, .07f, .24f, .38f, .35f, .12f, .025f }
            .Select((height, i) => height - bodyHeight[i]).ToArray());
        SetTrack("LeftFootT.z", new[] { .12f, .20f, .04f, .13f, .37f, .22f, .09f });
        SetTrack("RightFootT.z", new[] { -.12f, -.19f, -.19f, .02f, .24f, -.06f, -.11f });

        var locomotion = AssetDatabase.LoadAssetAtPath<AnimatorController>(SourceController);
        var idle = locomotion.animationClips.First(source => source.name == "Idle");
        foreach (var binding in AnimationUtility.GetCurveBindings(idle)
                     .Where(binding => binding.propertyName.StartsWith("LeftFootQ.") || binding.propertyName.StartsWith("RightFootQ.")))
        {
            float angle = AnimationUtility.GetEditorCurve(idle, binding).Evaluate(0f);
            SetTrack(binding.propertyName, Enumerable.Repeat(angle, times.Length).ToArray());
        }
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopBlendPositionY = true;
        settings.keepOriginalPositionY = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        foreach (var binding in AnimationUtility.GetCurveBindings(clip))
        {
            var curve = AnimationUtility.GetEditorCurve(clip, binding);
            for (int i = 0; i < curve.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
            }
            AnimationUtility.SetEditorCurve(clip, binding, curve);
        }
        return clip;
    }

    private static Key RollPose(float time, float bend, float chin, float leftHip, float rightHip,
        float leftKnee, float rightKnee, float leftArm, float rightArm, float leftElbow, float rightElbow)
    {
        return K(time, M("Spine Front-Back", bend), M("Chest Front-Back", bend * .75f),
            M("Chest Twist Left-Right", (leftArm - rightArm) * .27f), M("Head Nod Down-Up", chin),
            M("Left Upper Leg Front-Back", leftHip), M("Right Upper Leg Front-Back", rightHip),
            M("Left Lower Leg Stretch", leftKnee), M("Right Lower Leg Stretch", rightKnee),
            M("Left Arm Down-Up", -.50f + bend * .30f), M("Right Arm Down-Up", -.50f + bend * .25f),
            M("Left Arm Front-Back", leftArm), M("Right Arm Front-Back", rightArm),
            M("Left Forearm Stretch", leftElbow), M("Right Forearm Stretch", rightElbow));
    }

    private struct Key { public float time; public KeyValuePair<string, float>[] values; }

    private static KeyValuePair<string, float> M(string muscle, float value) => new KeyValuePair<string, float>(muscle, value);

    private static Key K(float time, params KeyValuePair<string, float>[] values) => new Key { time = time, values = values };

    private static Key K(float time, Dictionary<string, float> values)
    {
        var list = new List<KeyValuePair<string, float>>(values);
        return new Key { time = time, values = list.ToArray() };
    }

    // Mỗi muscle có mặt ở khóa nào thì có khóa đó; muscle vắng ở khóa giữa thì nội suy.
    private static AnimationClip Clip(string name, float length, bool loop, Key[] keys)
    {
        string path = $"{Folder}/{name}.anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.ClearCurves();

        Dictionary<string, AnimationCurve> curves = new Dictionary<string, AnimationCurve>();
        foreach (Key key in keys)
            foreach (KeyValuePair<string, float> mv in key.values)
            {
                if (!curves.TryGetValue(mv.Key, out AnimationCurve curve)) curves[mv.Key] = curve = new AnimationCurve();
                curve.AddKey(new Keyframe(key.time, mv.Value));
            }
        foreach (KeyValuePair<string, AnimationCurve> pair in curves)
        {
            if (pair.Value.keys[pair.Value.length - 1].time < length)
                pair.Value.AddKey(new Keyframe(length, pair.Value.keys[pair.Value.length - 1].value));
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), pair.Key), pair.Value);
        }

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AvatarMask Mask(string name, params AvatarMaskBodyPart[] parts)
    {
        string path = $"{Folder}/{name}.mask";
        AvatarMask mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(path);
        if (mask == null)
        {
            mask = new AvatarMask();
            AssetDatabase.CreateAsset(mask, path);
        }
        for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++) mask.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, false);
        foreach (AvatarMaskBodyPart part in parts) mask.SetHumanoidBodyPartActive(part, true);
        EditorUtility.SetDirty(mask);
        return mask;
    }

    private static AnimatorStateMachine AddLayer(AnimatorController controller, string name, AvatarMask mask, float weight)
    {
        AnimatorStateMachine sm = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy };
        AssetDatabase.AddObjectToAsset(sm, controller);
        controller.AddLayer(new AnimatorControllerLayer
        {
            name = name,
            stateMachine = sm,
            avatarMask = mask,
            defaultWeight = weight,
            blendingMode = AnimatorLayerBlendingMode.Override
        });
        return sm;
    }

    private static AnimatorState OneShot(AnimatorStateMachine sm, AnimatorState back, AnimationClip clip, string name, float speed)
    {
        AnimatorState state = sm.AddState(name);
        state.motion = clip;
        state.speed = speed;
        AnimatorStateTransition exit = state.AddTransition(back);
        exit.hasExitTime = true;
        exit.exitTime = 0.95f;
        exit.duration = 0.08f;
        return state;
    }

    private static void AnyTrigger(AnimatorStateMachine sm, AnimatorState target, string trigger, (string name, int value)? equals = null)
    {
        AnimatorStateTransition t = sm.AddAnyStateTransition(target);
        t.AddCondition(AnimatorConditionMode.If, 0, trigger);
        if (equals.HasValue) t.AddCondition(AnimatorConditionMode.Equals, equals.Value.value, equals.Value.name);
        t.duration = 0.06f;
        t.canTransitionToSelf = true;
    }
}
