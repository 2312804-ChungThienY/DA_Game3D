using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class Chapter05P1ContentContractTests
{
    static Type Runtime(string n)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(n)).First(t=>t!=null);
    static SerializedObject Asset(string p)=>new SerializedObject(AssetDatabase.LoadMainAssetAtPath(p));
    [Test] public void P1KnowledgeUsesExistingVerifiedQuizWithSeparateProgressId()
    {
        const string dir="Assets/_Project/Data/Chapters/C5/";
        var lore=Asset(dir+"P1/LR_C5_P1.asset");var quiz=Asset(dir+"P1/QZ_C5_P1.asset");var prior=Asset(dir+"P4/QZ_C5_CoiNguon_1.asset");
        Assert.That(lore.FindProperty("verified").boolValue,Is.True);Assert.That(quiz.FindProperty("verified").boolValue,Is.True);
        Assert.That(lore.FindProperty("sourceRef").stringValue,Does.Contain("baotanglichsu.vn"));
        Assert.That(lore.FindProperty("body").stringValue,Does.Contain("Văn Lang").And.Contain("Âu Lạc").And.Contain("An Dương Vương"));
        Assert.That(quiz.FindProperty("quizId").stringValue,Is.EqualTo("c5_qz_p1"));
        Assert.That(quiz.FindProperty("question").stringValue,Is.EqualTo(prior.FindProperty("question").stringValue));
        Assert.That(quiz.FindProperty("correctIndex").intValue,Is.EqualTo(prior.FindProperty("correctIndex").intValue));
        Assert.That(quiz.FindProperty("relatedLore").objectReferenceValue,Is.EqualTo(lore.targetObject));
    }
    [Test] public void P1SceneUsesNativeSystemsTwoPotionsAndExactSpawn()
    {
        var scene=EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/06_TrucLinhMach.unity");
        try
        {
            var p1=scene.GetRootGameObjects().Single(g=>g.name=="Gameplay").transform.Find("P1");
            var camp=p1.Find("CP_C5_Start").GetComponentInChildren(Runtime("CheckpointAltar"),true);var cs=new SerializedObject(camp);
            Assert.That(cs.FindProperty("checkpointId").stringValue,Is.EqualTo("c5_cp_start"));
            Assert.That(((Transform)cs.FindProperty("spawnPoint").objectReferenceValue).position,Is.EqualTo(new Vector3(0,.2f,2)));
            var pedestal=p1.Find("QuizPedestal_C5_P1").GetComponentInChildren(Runtime("QuizPedestal"),true);var ps=new SerializedObject(pedestal);
            var rewards=ps.FindProperty("rewards");Assert.That(rewards.arraySize,Is.EqualTo(1));Assert.That(rewards.GetArrayElementAtIndex(0).FindPropertyRelative("id").stringValue,Is.EqualTo("item_thuoc_mau"));Assert.That(rewards.GetArrayElementAtIndex(0).FindPropertyRelative("quantity").intValue,Is.EqualTo(2));
            foreach(string field in new[]{"worldState","inventory","rewardService","quizPanel","quiz"})Assert.That(ps.FindProperty(field).objectReferenceValue,Is.Not.Null,field);
            Assert.That(p1.Find("Lore_C5_P1").GetComponentInChildren(Runtime("LoreStele"),true),Is.Not.Null);
            Assert.That(p1.GetComponentsInChildren(Runtime("EnemyHealth"),true).Length,Is.EqualTo(5));
            var armor=p1.Find("A_HacAnhVoDa");Assert.That(armor.GetComponentsInChildren<Collider>(true),Is.Empty);Assert.That(armor.GetComponentsInChildren<MonoBehaviour>(true),Is.Empty);
            Assert.That(p1.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),Is.Zero);
        }
        finally{EditorSceneManager.ClosePreviewScene(scene);}
    }
}
