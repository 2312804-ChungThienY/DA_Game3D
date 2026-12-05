using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

// Reflection preserves the existing Editor test asmdef contract.
public sealed class Chapter05P5PhaseFlowTests
{
    static Type FlowType => AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("HacSuongPhaseFlow")).First(t=>t!=null);
    static object Flow() => Activator.CreateInstance(FlowType);
    static object Call(object flow,string method,params object[] args)=>FlowType.GetMethod(method).Invoke(flow,args);
    static int Phase(object flow)=>(int)FlowType.GetProperty("Phase").GetValue(flow);
    static string State(object flow)=>FlowType.GetProperty("State").GetValue(flow).ToString();

    [Test]
    public void FourPhasesRequireThreeCommittedTransitionsAndOneVictory()
    {
        var flow=Flow();int phaseWrites=0,wins=0;
        Call(flow,"Activate");
        for(int i=1;i<=4;i++)
        {
            Assert.That(Phase(flow),Is.EqualTo(i));Assert.That(Call(flow,"HealthDepleted"),Is.True);
            if(i<4)
            {
                Call(flow,"Tick",2.99f,true,new Func<int,bool>(next=>{phaseWrites++;return true;}));
                Assert.That(Phase(flow),Is.EqualTo(i));Assert.That(State(flow),Is.EqualTo("Transition"));
                Call(flow,"Tick",.02f,true,new Func<int,bool>(next=>{phaseWrites++;return next==i+1;}));
                Assert.That(State(flow),Is.EqualTo("Active"));Assert.That(wins,Is.Zero);
            }
            else Assert.That(Call(flow,"RetrySave",null,new Func<bool>(()=>{wins++;return true;})),Is.True);
        }
        Assert.That(phaseWrites,Is.EqualTo(3));Assert.That(wins,Is.EqualTo(1));Assert.That(State(flow),Is.EqualTo("Defeated"));
        Assert.That(Call(flow,"Activate"),Is.False);Assert.That(Call(flow,"HealthDepleted"),Is.False);
    }
    [Test]
    public void FailedPhaseSaveBlocksProgressAndRetriesWithoutSkipping()
    {
        var flow=Flow();Call(flow,"Activate");Call(flow,"HealthDepleted");
        Call(flow,"Tick",3f,true,new Func<int,bool>(_=>false));
        Assert.That(Phase(flow),Is.EqualTo(1));Assert.That(State(flow),Is.EqualTo("AwaitingPhaseSave"));
        Assert.That(Call(flow,"HealthDepleted"),Is.False);
        Assert.That(Call(flow,"RetrySave",new Func<int,bool>(p=>p==2),null),Is.True);
        Assert.That(Phase(flow),Is.EqualTo(2));
    }
    [Test]
    public void PausedOrInvalidTimeCannotAdvanceTransition()
    {
        var flow=Flow();Call(flow,"Activate");Call(flow,"HealthDepleted");
        foreach(float delta in new[]{float.NaN,float.PositiveInfinity,-1f,0f})Call(flow,"Tick",delta,true,new Func<int,bool>(_=>true));
        Call(flow,"Tick",100f,false,new Func<int,bool>(_=>true));
        Assert.That(FlowType.GetProperty("TransitionRemaining").GetValue(flow),Is.EqualTo(3f));
    }
    [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
    public void RestorePhaseCancelsPendingTransitionAndWaitsForArena(int phase)
    {
        var flow=Flow();Call(flow,"Activate");Call(flow,"HealthDepleted");Call(flow,"Restore",phase,false);
        Assert.That(Phase(flow),Is.EqualTo(phase));Assert.That(State(flow),Is.EqualTo("Dormant"));
        Assert.That(Call(flow,"RetrySave",new Func<int,bool>(_=>true),new Func<bool>(()=>true)),Is.False);
    }
    [Test]
    public void VictoryIsUnpublishedUntilPersistenceSucceeds()
    {
        var flow=Flow();Call(flow,"Restore",4,false);Call(flow,"Activate");Call(flow,"HealthDepleted");
        Assert.That(Call(flow,"RetrySave",null,new Func<bool>(()=>false)),Is.False);Assert.That(State(flow),Is.EqualTo("AwaitingVictorySave"));
        Assert.That(Call(flow,"RetrySave",null,new Func<bool>(()=>true)),Is.True);Assert.That(State(flow),Is.EqualTo("Defeated"));
    }
}
