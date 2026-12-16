using UnityEngine;
using UnityEngine.AI;

// The imported rig follows the existing FSM. Animation never owns actor motion or damage.
public sealed class EnemyPresentation:MonoBehaviour
{
    [SerializeField] EnemyHealth health;
    [SerializeField] EnemyBrain brain;
    [SerializeField] StoneGuardian guardian;
    [SerializeField] Animator animator;
    [SerializeField] string brainAttackPose="Attack";
    [SerializeField] bool stoneVoice;
    [SerializeField,HideInInspector] Renderer[] surfaces;
    ILanternStunned lantern;Vector3 previous;
    string pose;float hurtUntil,nextVoice;float lastHp,stepDistance;bool struck;
    void Awake(){lantern=health.GetComponent<ILanternStunned>();previous=health.transform.position;lastHp=health.Current;animator.applyRootMotion=false;}
    void OnEnable(){if(health)health.Changed+=OnHealth;}
    void OnDisable(){if(health)health.Changed-=OnHealth;}
    void OnHealth(){if(health.Current<lastHp&&!health.IsDead){hurtUntil=Time.time+.24f;SoundscapeRuntime.Play(guardian||stoneVoice?SoundCue.Stone:SoundCue.Hit,health.transform.position,.55f);}lastHp=health.Current;}
    void LateUpdate()
    {
        if(!animator||!health)return;
        Vector3 delta=health.transform.position-previous;previous=health.transform.position;
        string next=health.IsDead?"Death":Time.time<hurtUntil?"Hurt":delta.sqrMagnitude>.00001f?"Walk":"Idle";
        bool attack=guardian&&(guardian.State==StoneGuardian.GuardianState.Sweep||guardian.State==StoneGuardian.GuardianState.Slam)||brain&&brain.State==EnemyState.Attack;
        bool stunned=lantern!=null&&lantern.IsStunned&&!health.IsDead;
        if(stunned){next="Stunned";attack=false;}
        else if(attack&&!health.IsDead)next=guardian?(guardian.State==StoneGuardian.GuardianState.Sweep?"Sweep":"Slam"):brainAttackPose;
        if(next!=pose)
        {
            pose=next;animator.CrossFadeInFixedTime(pose,.09f,0,0);struck=false;
            if(next=="Death")SoundscapeRuntime.Play(guardian||stoneVoice?SoundCue.Stone:SoundCue.Ghost,health.transform.position,.7f);
            if(next=="Stunned")SoundscapeRuntime.Play(SoundCue.Stunned,health.transform.position,.65f);
            if(brain&&!stoneVoice&&next=="Walk"&&Time.time>=nextVoice){SoundscapeRuntime.Play(SoundCue.Ghost,health.transform.position,.23f);nextVoice=Time.time+7;}
        }
        if(attack&&!struck)
        {
            float elapsed=guardian?guardian.StateElapsed:brain.StateElapsed;
            float windup=guardian?guardian.AttackWindup:brain.Definition.attackTelegraph;
            if(elapsed>=windup){struck=true;if(!guardian)SoundscapeRuntime.Play(stoneVoice?SoundCue.Slam:SoundCue.Throw,health.transform.position,.62f);}
        }
        if(guardian&&!health.IsDead&&Time.deltaTime>0){stepDistance+=delta.magnitude;if(stepDistance>1.2f){stepDistance=0;SoundscapeRuntime.Play(SoundCue.Stone,health.transform.position,.22f);}}
    }
}
