using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Asset/scene contract tests use serialized data so the test assembly need not
// depend on the project's predefined gameplay assembly. Preview scenes are read-only.
[Category("C5P3")]
public sealed class Chapter05P3ContractTests
{
    static Component ComponentNamed(GameObject root, string type) =>
        root.GetComponentsInChildren<Component>(true).First(c => c && c.GetType().Name == type);
    static void ReadScene(string path, Action<Scene> check)
    {
        var scene = EditorSceneManager.OpenPreviewScene(path);
        try { check(scene); }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void C5GuardianHasNoPersistentBossReferences()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Chapters/C5/PF_C5_P3_HoVeDa.prefab");
        Assert.That(prefab, Is.Not.Null);
        var config = new SerializedObject(ComponentNamed(prefab, "StoneGuardian"));
        Assert.That(config.FindProperty("persistDefeat").boolValue, Is.False);
        Assert.That(config.FindProperty("worldState").objectReferenceValue, Is.Null);
        Assert.That(config.FindProperty("bossId").stringValue, Is.Empty);
        Assert.That(config.FindProperty("bossBar").objectReferenceValue, Is.Null);
        Assert.That(prefab.GetComponents<Component>().Count(c => c && c.GetType().Name == "NavMeshAgent"), Is.Zero);
        var health = new SerializedObject(ComponentNamed(prefab, "EnemyHealth"));
        var definition = new SerializedObject(health.FindProperty("definition").objectReferenceValue);
        Assert.That(definition.FindProperty("maxHealth").floatValue, Is.EqualTo(180));
        Assert.That(prefab.activeSelf, Is.False, "Inactive template must not awaken before runtime configuration.");
    }

    [Test]
    public void ExistingC1GuardianRetainsDefaultPersistentConfiguration()
    {
        ReadScene("Assets/_Project/Scenes/02_HangLinhMach.unity", scene =>
        {
            var guardian = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Component>(true)).Single(c => c && c.GetType().Name == "StoneGuardian");
            var config = new SerializedObject(guardian);
            Assert.That(config.FindProperty("persistDefeat").boolValue, Is.True);
            Assert.That(config.FindProperty("bossId").stringValue, Is.EqualTo("guardian_01"));
            Assert.That(config.FindProperty("worldState").objectReferenceValue, Is.Not.Null);
        });
    }

    [Test]
    public void SavedP3CannotSilentlySkipRequiredArmoredEnemy()
    {
        ReadScene("Assets/_Project/Scenes/06_TrucLinhMach.unity", scene =>
        {
            var p3 = scene.GetRootGameObjects().Single(g => g.name == "Gameplay").transform.Find("P3");
            var arena = ComponentNamed(p3.gameObject, "Chapter05WaveArena");
            var config = new SerializedObject(arena);
            var first = config.FindProperty("waveOne"); var second = config.FindProperty("waveTwo");
            Assert.That(first.arraySize, Is.EqualTo(3)); Assert.That(second.arraySize, Is.EqualTo(4));
            Assert.That(first.GetArrayElementAtIndex(2).FindPropertyRelative("template").objectReferenceValue, Is.Null);
            for (int i = 0; i < second.arraySize; i++)
                Assert.That(second.GetArrayElementAtIndex(i).FindPropertyRelative("template").objectReferenceValue, Is.Not.Null);
            var armor = p3.Find("Wave1_VoDa");
            Assert.That(armor.GetComponentsInChildren<Collider>(true), Is.Empty);
            Assert.That(armor.GetComponentsInChildren<MonoBehaviour>(true), Is.Empty);
            Assert.That(config.FindProperty("intermissionSeconds").floatValue, Is.EqualTo(2));
            var restart = (Transform)config.FindProperty("editorRestartSpawn").objectReferenceValue;
            Assert.That(Vector3.Distance(restart.position, new Vector3(0, 7.2f, 68.8f)), Is.LessThan(.001f));
        });
    }

    [Test]
    public void SavedP3GatesTriggerAndNavigationAreConfinedToP3()
    {
        ReadScene("Assets/_Project/Scenes/06_TrucLinhMach.unity", scene =>
        {
            var roots = scene.GetRootGameObjects();
            var p3 = roots.Single(g => g.name == "Gameplay").transform.Find("P3");
            var back = p3.Find("Gate_C5_Wave_Back/Barrier_Environment");
            var exit = p3.Find("Gate_C5_Wave_Exit/Barrier_Environment");
            Assert.That(back.gameObject.activeSelf, Is.False); Assert.That(exit.gameObject.activeSelf, Is.False);
            Assert.That(back.GetComponent<BoxCollider>().isTrigger, Is.False);
            Assert.That(exit.GetComponent<BoxCollider>().isTrigger, Is.False);
            Assert.That(back.localScale, Is.EqualTo(new Vector3(18, 6, .3f)));
            Assert.That(exit.localScale, Is.EqualTo(new Vector3(6, 6, .3f)));
            Assert.That(back.gameObject.layer, Is.EqualTo(3)); Assert.That(exit.gameObject.layer, Is.EqualTo(3));
            var trigger = p3.Find("ArenaGate_C5_Wave/Volume");
            Assert.That(trigger.GetComponent<BoxCollider>().isTrigger, Is.True);
            Assert.That(trigger.localScale.x, Is.EqualTo(18)); Assert.That(trigger.gameObject.layer, Is.EqualTo(2));
            var room = roots.Single(g => g.name == "World_Geometry").transform.Find("P3_ChienLuy");
            var nav = new SerializedObject(ComponentNamed(room.gameObject, "NavMeshSurface"));
            Assert.That(AssetDatabase.GetAssetPath(nav.FindProperty("m_NavMeshData").objectReferenceValue), Is.EqualTo("Assets/_Project/Scenes/06_TrucLinhMach_P3_NavMesh.asset"));
        });
    }
}
