using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Reads the existing scanner's displayed prompt and committed C5 facts. No detection/input replacement.
[DefaultExecutionOrder(950), DisallowMultipleComponent]
public sealed class C5InteractionFeedbackB07 : MonoBehaviour
{
    [Serializable] public sealed class Binding
    {
        public MonoBehaviour source;
        public Transform anchor;
        public StateSet set;
        public string id;
        public LineRenderer pulse;
        [NonSerialized] public bool observed;
        [NonSerialized] public float until;
    }
    [SerializeField] private WorldStateStore world;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private Camera view;
    [SerializeField] private TMP_Text nativePrompt;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Binding[] targets;
    private RectTransform bracket;
    private uint version;
    public int CommittedPulses{get;private set;}
    public string VisibleTarget{get;private set;}
    private void OnEnable()
    {
        if(!Application.isPlaying)return;
        if(world){world.Changed+=Changed;ResetObserved();}
        if(canvas)
        {
            var go=new GameObject("Interact_Bracket_B07",typeof(RectTransform));go.transform.SetParent(canvas.transform,false);bracket=go.GetComponent<RectTransform>();bracket.anchorMin=bracket.anchorMax=Vector2.zero;bracket.pivot=new Vector2(.5f,.5f);bracket.sizeDelta=new Vector2(28,28);
            foreach(var side in new[]{-1,1}){MakeStroke(side*12,0,2,24);MakeStroke(side*8,12,10,2);MakeStroke(side*8,-12,10,2);}go.SetActive(false);
        }
    }
    private void MakeStroke(float x,float y,float w,float h)
    {
        var go=new GameObject("Stroke",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(bracket,false);var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);var im=go.GetComponent<Image>();im.color=new Color(.85f,.73f,.43f,.85f);im.raycastTarget=false;
    }
    private void OnDisable()
    {
        if(world)world.Changed-=Changed;if(bracket)Destroy(bracket.gameObject);bracket=null;
        if(targets!=null)foreach(var b in targets)if(b.pulse)b.pulse.enabled=false;
    }
    private void ResetObserved()
    {
        version=world.RestoreVersion;
        if(targets==null)return;
        foreach(var b in targets){b.observed=!string.IsNullOrEmpty(b.id)&&world.Has(b.set,b.id);b.until=0;if(b.pulse)b.pulse.enabled=false;}
    }
    private void Changed()
    {
        if(!world||targets==null)return;
        if(version!=world.RestoreVersion){ResetObserved();return;}
        foreach(var b in targets)
        {
            bool now=!string.IsNullOrEmpty(b.id)&&world.Has(b.set,b.id);
            if(now&&!b.observed&&b.pulse&&b.anchor&&b.anchor.gameObject.activeInHierarchy){b.until=Time.unscaledTime+.45f;CommittedPulses++;}
            b.observed=now;
        }
    }
    private void LateUpdate()
    {
        if(!Application.isPlaying||!world||!player||!view||targets==null)return;
        if(version!=world.RestoreVersion)ResetObserved();
        VisibleTarget=null;Binding visible=null;
        foreach(var b in targets)
        {
            if(b.pulse)
            {
                bool on=b.until>Time.unscaledTime&&b.anchor&&b.anchor.gameObject.activeInHierarchy;b.pulse.enabled=on;
                if(on)
                {
                    float t=1-(b.until-Time.unscaledTime)/.45f;b.pulse.startWidth=b.pulse.endWidth=.025f*(1-t);
                    var centre=b.anchor.position+Vector3.up*.08f;for(int i=0;i<25;i++){float a=i*Mathf.PI*2/24;b.pulse.SetPosition(i,centre+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.32f+t*.25f));}
                }
            }
            if(visible!=null||!nativePrompt||string.IsNullOrEmpty(nativePrompt.text)||!b.source||!b.source.isActiveAndEnabled||!(b.source is IInteractable target)||!b.anchor||!b.anchor.gameObject.activeInHierarchy)continue;
            if(Vector3.Distance(player.transform.position,b.anchor.position)>4||!target.CanInteract(player.gameObject))continue;
            // A hidden memory surface is never listed until its existing IInteractable child is active.
            if(nativePrompt.text=="[E] "+target.Prompt)visible=b;
        }
        if(bracket)
        {
            bool show=visible!=null&&AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing;bracket.gameObject.SetActive(show);
            if(show){var point=view.WorldToScreenPoint(visible.anchor.position+Vector3.up*.8f);if(point.z<=0){bracket.gameObject.SetActive(false);return;}bracket.anchoredPosition=new Vector2(point.x,point.y)/canvas.scaleFactor;VisibleTarget=visible.source.name;}
        }
    }
}
