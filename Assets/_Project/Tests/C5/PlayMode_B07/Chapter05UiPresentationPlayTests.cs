using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class Chapter05UiPresentationPlayTests
{
    const BindingFlags Flags=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static;
    string slot;bool background;
    static Type T(string n)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(n)).First(x=>x!=null);
    static Component Find(string n)=>UnityEngine.Object.FindObjectsByType(T(n),FindObjectsInactive.Include,FindObjectsSortMode.None).Cast<Component>().Single();
    static object Field(object c,string n)=>c.GetType().GetField(n,Flags).GetValue(c);
    static object Prop(object c,string n)=>c.GetType().GetProperty(n,Flags).GetValue(c);
    static object Call(object c,string n,params object[] args)=>c.GetType().GetMethod(n,Flags).Invoke(c,args);
    void Route(Scene scene,LoadSceneMode mode)
    {
        if(scene.name!="06_TrucLinhMach")return;
        Assert.That((bool)Call(Find("Chapter05AltarState"),"ConfigureEditorSaveSlot",Path.GetFileName(slot)),Is.True);
        Find("SaveService").GetType().GetField("editorTestSavePath",Flags).SetValue(Find("SaveService"),slot);T("SaveService").GetField("editorContinueTestPath",Flags).SetValue(null,slot);
    }
    [UnitySetUp]
    public IEnumerator Setup()
    {
        background=Application.runInBackground;Application.runInBackground=true;
        slot=Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/C5_Art_2026-12-07_B07/NUnitSaveSlots/"+Guid.NewGuid().ToString("N")+".json"));Directory.CreateDirectory(Path.GetDirectoryName(slot));SceneManager.sceneLoaded+=Route;
        yield return SceneManager.LoadSceneAsync("06_TrucLinhMach",LoadSceneMode.Single);SceneManager.sceneLoaded-=Route;
        Call(Find("Chapter05P5Progress"),"EnsureServices");
        float until=Time.realtimeSinceStartup+10;while(!(bool)Prop(Find("SaveService"),"IsReady")&&Time.realtimeSinceStartup<until)yield return null;
        yield return null;yield return null;
        Assert.That((bool)Prop(Find("C5UiPresentationB07"),"Applied"),Is.True);
        Assert.That((string)Field(Find("SaveService"),"editorTestSavePath"),Is.EqualTo(slot));
    }
    [UnityTearDown]
    public IEnumerator TearDown()
    {
        SceneManager.sceneLoaded-=Route;var q=Find("QuizPanel");if((bool)Prop(q,"IsOpen"))Call(q,"CloseFromBack");Application.runInBackground=background;yield return null;
    }
    [UnityTest]
    public IEnumerator P1NativeWrongRetryCorrectKeepsTwoItemReward()
    {
        Assert.That(UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include,FindObjectsSortMode.None).Count(c=>c.gameObject.scene.name=="06_TrucLinhMach"),Is.EqualTo(246));
        var interaction=GameObject.Find("Gameplay/P1/QuizPedestal_C5_P1").GetComponent(T("Chapter05P1Interaction"));var player=Find("PlayerMotor");Call(player,"Teleport",interaction.transform.position+Vector3.back*1.5f,Quaternion.identity);yield return null;Call(interaction,"Interact",player.gameObject);
        float until=Time.realtimeSinceStartup+4;var quiz=Find("QuizPanel");while(!(bool)Prop(quiz,"IsOpen")&&Time.realtimeSinceStartup<until)yield return null;Assert.That((bool)Prop(quiz,"IsOpen"),Is.True);
        var def=Prop(quiz,"Current");int answer=(int)def.GetType().GetField("correctIndex").GetValue(def);Call(quiz,"Choose",(answer+1)%4);Assert.That((bool)Prop(quiz,"IsOpen"),Is.True);((Button)Field(quiz,"retryButton")).onClick.Invoke();
        var inv=Find("InventoryService");string id=(string)T("InventoryService").GetField("ThuocMau",Flags).GetRawConstantValue();int old=(int)Call(inv,"Count",id);Call(quiz,"Choose",answer);yield return null;
        Assert.That((bool)Prop(quiz,"IsOpen"),Is.False);Assert.That((int)Call(inv,"Count",id),Is.EqualTo(old+2));Assert.That((bool)Prop(Find("MemoryStele"),"IsRevealed"),Is.False);
    }
    [UnityTest]
    public IEnumerator ThemeDisableRestoresPersistentToastAndReenableKeepsNativeSecretHidden()
    {
        var theme=(Behaviour)Find("C5UiPresentationB07");var app=Find("AppRootUI");var toast=(TMP_Text)Field(app,"toastText");var c5=(TMP_FontAsset)Prop(theme,"Font");Assert.That(toast.font,Is.EqualTo(c5));theme.enabled=false;yield return null;
        Assert.That(toast.font,Is.Not.EqualTo(c5));theme.enabled=true;yield return null;yield return null;Assert.That(toast.font,Is.EqualTo(c5));
        Assert.That((bool)Prop(Find("MemoryStele"),"IsRevealed"),Is.False);Assert.That(Find("C5InteractionFeedbackB07").GetComponentsInChildren<Collider>(true),Is.Empty);
    }
}
