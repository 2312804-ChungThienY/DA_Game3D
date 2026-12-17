#if UNITY_EDITOR
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Chapter05BossVisualContractTests
{
    private const string Model = "Assets/_Project/Art/Chapter05/Animation_B06/Models/SM_C5_B06_HacSuongRig.fbx";
    private const string Prefab = "Assets/_Project/Prefabs/Characters/Chapter05/B06/PF_C5_B06_HacSuongRig.prefab";

    [Test]
    public void RigIsGenericRootMotionFreeAndContainsNoGameplayComponents()
    {
        var p = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        Assert.That(p, Is.Not.Null);
        var animator = p.GetComponentInChildren<Animator>(true);
        Assert.That(animator && animator.avatar && animator.avatar.isValid, Is.True);
        Assert.That(animator.avatar.isHuman, Is.False);
        Assert.That(animator.applyRootMotion, Is.False);
        Assert.That(p.GetComponentsInChildren<Collider>(true), Is.Empty);
        var names = p.GetComponentsInChildren<Component>(true).Where(c => c).Select(c => c.GetType().Name).ToArray();
        Assert.That(names, Does.Not.Contain("EnemyHealth"));
        Assert.That(names, Does.Not.Contain("BossHacSuongVuong"));
        Assert.That(p.GetComponentsInChildren<LODGroup>(true).Length, Is.EqualTo(1));
    }

    [Test]
    public void AllFifteenClipsHaveCurvesWithoutAnimationEvents()
    {
        var clips = AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>()
            .Where(c => !c.name.StartsWith("__preview__")).ToArray();
        var names = new[] { "Idle", "Glide", "CleaveWindup", "CleaveStrike", "OrbCharge", "OrbRelease", "Hit",
            "Transition", "AirRise", "AirHover", "SlamWindup", "SlamDive", "SlamLand", "Stun", "Defeated" };
        Assert.That(clips.Select(c => c.name), Is.EquivalentTo(names));
        foreach (var c in clips)
        {
            Assert.That(AnimationUtility.GetCurveBindings(c).Length, Is.GreaterThan(30), c.name);
            Assert.That(c.events, Is.Empty, c.name);
            Assert.That(c.length, Is.GreaterThan(.2f), c.name);
        }
    }

    [Test]
    public void BothLodsHaveThirteenBonesAndNormalizedWeights()
    {
        var p = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        var renderers = p.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        Assert.That(renderers.Length, Is.EqualTo(2));
        foreach (var r in renderers)
        {
            Assert.That(r.bones.Length, Is.EqualTo(13));
            Assert.That(r.bones.All(b => b), Is.True);
            foreach (var w in r.sharedMesh.boneWeights)
            {
                Assert.That(w.weight0 + w.weight1 + w.weight2 + w.weight3, Is.EqualTo(1).Within(.0001));
                Assert.That(w.weight2 + w.weight3, Is.LessThan(.0001));
            }
            Assert.That(r.sharedMesh.normals.Length, Is.EqualTo(r.sharedMesh.vertexCount));
            Assert.That(r.sharedMesh.uv.Length, Is.EqualTo(r.sharedMesh.vertexCount));
        }
    }

    [TestCase("CleaveWindup", .7f)]
    [TestCase("Defeated", 1.2f)]
    public void ImportedClipActuallyDeformsSkinWithoutMovingPrefabRoot(string clipName, float time)
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
        GameObject instance = null;
        var before = new Mesh(); var after = new Mesh();
        try
        {
            instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefab), scene);
            var animator = instance.GetComponentInChildren<Animator>(true);
            var renderer = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r => r.name.EndsWith("_LOD0"));
            var clips = AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().ToArray();
            var originalPosition = instance.transform.position;
            clips.Single(c => c.name == "Idle").SampleAnimation(animator.gameObject, 0);
            renderer.BakeMesh(before);
            clips.Single(c => c.name == clipName).SampleAnimation(animator.gameObject, time);
            renderer.BakeMesh(after);
            var a = before.vertices; var b = after.vertices;
            Assert.That(a.Select((v, i) => Vector3.Distance(v, b[i])).Max(), Is.GreaterThan(.0001f));
            Assert.That(instance.transform.position, Is.EqualTo(originalPosition));
        }
        finally
        {
            if (instance) Object.DestroyImmediate(instance);
            Object.DestroyImmediate(before); Object.DestroyImmediate(after);
            UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);
        }
    }
}
#endif
