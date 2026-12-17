using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class Chapter05BodyCollisionPlayTests
{
    readonly List<GameObject> objects=new List<GameObject>();
    readonly Vector3 origin=new Vector3(1000,0,1000);
    CapsuleCollider body;CharacterController actor;SphereCollider focus;Behaviour guard;bool matrix;
    object Call(string n,params object[] args)=>guard.GetType().GetMethod(n).Invoke(guard,args);
    bool Pending=>(bool)guard.GetType().GetProperty("ReleasePending").GetValue(guard);
    GameObject Make(string n){var go=new GameObject("DCF_Test_"+n);objects.Add(go);go.transform.position=origin;return go;}
    [UnitySetUp] public IEnumerator Setup()
    {
        matrix=Physics.GetIgnoreLayerCollision(6,7);
        var ground=Make("Floor");ground.transform.position=origin+Vector3.down*.5f;var box=ground.AddComponent<BoxCollider>();box.size=new Vector3(20,1,20);
        var p=Make("Player");p.layer=6;p.transform.position=origin+Vector3.up*.02f;actor=p.AddComponent<CharacterController>();actor.height=1.8f;actor.radius=.3f;actor.center=Vector3.up*.9f;actor.skinWidth=.02f;
        var b=Make("Boss");b.layer=7;b.transform.position=origin+Vector3.up*4;body=b.AddComponent<CapsuleCollider>();body.radius=1;body.height=5;body.center=Vector3.up*2.5f;
        var f=Make("Focus");f.layer=7;f.transform.position=origin+new Vector3(3,2,0);focus=f.AddComponent<SphereCollider>();focus.radius=.3f;Physics.IgnoreCollision(actor,focus,true);
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("HacSuongBodyCollisionGuard")).First(t=>t!=null);guard=(Behaviour)b.AddComponent(type);Assert.That((bool)Call("Bind",body,actor),Is.True);Physics.SyncTransforms();yield return null;
    }
    [UnityTearDown] public IEnumerator Cleanup(){foreach(var go in objects)if(go)UnityEngine.Object.Destroy(go);objects.Clear();yield return null;Assert.That(Physics.GetIgnoreLayerCollision(6,7),Is.EqualTo(matrix));}
    [UnityTest] public IEnumerator SuppressesOnlyBodyPairAndKeepsQueryColliders()
    {
        Call("BeginDescent");Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);Assert.That(Physics.GetIgnoreCollision(focus,actor),Is.True);Assert.That(body.enabled&&!body.isTrigger&&actor.enabled,Is.True);
        Physics.SyncTransforms();RaycastHit hit;Assert.That(Physics.Raycast(body.bounds.center+Vector3.back*5,Vector3.forward,out hit,10,1<<7,QueryTriggerInteraction.Ignore),Is.True);Assert.That(hit.collider,Is.SameAs(body));
        Assert.That(Physics.OverlapSphere(actor.bounds.center,.1f,1<<6,QueryTriggerInteraction.Ignore),Does.Contain(actor));
        Assert.That(Physics.Raycast(focus.transform.position+Vector3.back*5,Vector3.forward,out hit,10,1<<7,QueryTriggerInteraction.Ignore),Is.True);Assert.That(hit.collider,Is.SameAs(focus));yield return null;
    }
    [UnityTest] public IEnumerator DefersReleaseUntilCurrentTransformsSeparate()
    {
        Call("BeginDescent");body.transform.position=origin;Physics.SyncTransforms();Call("EndDescent");Assert.That(Pending,Is.True);Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);
        body.transform.position=origin+Vector3.up*8; // deliberately no SyncTransforms: guard uses current geometric bounds
        yield return null;Assert.That(Pending,Is.False);Assert.That(Physics.GetIgnoreCollision(body,actor),Is.False);
    }
    [UnityTest] public IEnumerator OverlappingDescentDoesNotPushControllerThroughFloor()
    {
        Call("BeginDescent");body.transform.position=origin;Physics.SyncTransforms();
        for(int i=0;i<12;i++){actor.Move(Vector3.down*.02f);Assert.That(actor.transform.position.y,Is.GreaterThanOrEqualTo(origin.y-.03f));yield return null;}
        Call("EndDescent");Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);
    }
    [UnityTest] public IEnumerator RestoresPreexistingIgnoredPair()
    {
        Physics.IgnoreCollision(body,actor,true);Call("BeginDescent");Call("EndDescent");yield return null;Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);Assert.That(Pending,Is.False);
    }
    [UnityTest] public IEnumerator ReappliesPairAfterBodyColliderReenable()
    {
        Call("BeginDescent");body.enabled=false;yield return null;body.enabled=true;yield return null;Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);
        Call("EndDescent");yield return null;Assert.That(Physics.GetIgnoreCollision(body,actor),Is.False);
    }
    [UnityTest] public IEnumerator CancelledPhaseDoesNotRestoreInsideOverlap()
    {
        Call("BeginDescent");body.transform.position=origin;Physics.SyncTransforms();Call("EndDescent");yield return null;Assert.That(Pending,Is.True);
        Call("BeginDescent");Call("EndDescent");Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);body.transform.position=origin+Vector3.right*4;yield return null;Assert.That(Physics.GetIgnoreCollision(body,actor),Is.False);
    }
    [UnityTest] public IEnumerator DisabledGuardCompletesSafeDeferredRelease()
    {
        Call("BeginDescent");body.transform.position=origin;Physics.SyncTransforms();guard.enabled=false;yield return null;Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);
        body.transform.position=origin+Vector3.up*8;yield return null;yield return null;Assert.That(Physics.GetIgnoreCollision(body,actor),Is.False);
    }
    [UnityTest] public IEnumerator BossGameObjectReenableRemainsSafe()
    {
        Call("BeginDescent");body.transform.position=origin;Physics.SyncTransforms();body.gameObject.SetActive(false);yield return null;body.gameObject.SetActive(true);yield return null;
        Assert.That(Physics.GetIgnoreCollision(body,actor),Is.True);body.transform.position=origin+Vector3.up*8;yield return null;Assert.That(Physics.GetIgnoreCollision(body,actor),Is.False);
    }
}
