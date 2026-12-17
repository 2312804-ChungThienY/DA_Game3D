using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// C5 visual styling only. Native UI components own text, buttons, pause and progression.
[DefaultExecutionOrder(900), DisallowMultipleComponent]
public sealed class C5UiPresentationB07 : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Canvas hud, reading;
    [SerializeField] private TMP_Text prompt, bossStatus, timer;
    [SerializeField] private TMP_Text[] objectives;
    [SerializeField] private LanternController lantern;
    [SerializeField] private BossHacSuongVuong boss;
    [SerializeField] private EscapeSequence escape;
    [SerializeField] private Renderer[] diagnosticVolumes;
    private readonly List<Action> undo=new List<Action>();
    private readonly List<GameObject> owned=new List<GameObject>();
    private readonly List<Fade> fades=new List<Fade>();
    private readonly List<CanvasGroup> quiet=new List<CanvasGroup>();
    private readonly Color ivory=new Color(.94f,.93f,.85f),gold=new Color(.85f,.70f,.39f),jade=new Color(.24f,.62f,.57f),plate=new Color(.025f,.07f,.08f,.96f);
    private CanvasGroup promptPlate;
    private RectTransform healthFill;
    private Image reticle, timerRule;
    private TMP_Text danger;
    private bool applied;
    public bool Applied=>applied;
    public TMP_FontAsset Font=>font;
    private sealed class Fade{public GameObject root;public CanvasGroup group;public bool visible;public float age;}

    private void OnEnable(){if(Application.isPlaying&&gameObject.scene.name=="06_TrucLinhMach")StartCoroutine(ApplyNextFrame());}
    private IEnumerator ApplyNextFrame()
    {
        yield return null;
        if(!font||!hud||!reading||!prompt||!bossStatus||!timer){Debug.LogError("C5 B07 presentation: missing UI reference.",this);yield break;}
        if(diagnosticVolumes!=null)foreach(var r in diagnosticVolumes){if(!r)continue;bool was=r.enabled;undo.Add(()=>{if(r)r.enabled=was;});r.enabled=false;}
        StyleHud();StyleQuiz();StyleStory();StyleTimer();StyleBoss();
        foreach(var text in reading.GetComponentsInChildren<TMP_Text>(true))SetFont(text);
        if(AppRoot.Instance&&AppRoot.Instance.UI)
        {
            var toast=AppRoot.Instance.UI.transform.Find("Canvas_AppRoot/Toast_Jade");
            if(!toast)foreach(var t in AppRoot.Instance.UI.GetComponentsInChildren<RectTransform>(true))if(t.name=="Toast_Jade"){toast=t;break;}
            if(toast){Rect((RectTransform)toast,new Vector2(.5f,1),new Vector2(0,-154),new Vector2(980,80));foreach(var t in toast.GetComponentsInChildren<TMP_Text>(true))Text(t,23,ivory,TextAlignmentOptions.Center);var im=toast.GetComponent<Image>();if(im)Tint(im,plate);}
        }
        applied=true;
    }
    private void OnDisable()
    {
        StopAllCoroutines();for(int i=undo.Count-1;i>=0;i--)undo[i]();undo.Clear();
        foreach(var g in owned)if(g)Destroy(g);owned.Clear();fades.Clear();quiet.Clear();applied=false;
    }
    private void RememberText(TMP_Text t)
    {
        var oldFont=t.font;var mat=t.fontSharedMaterial;float size=t.fontSize,min=t.fontSizeMin,max=t.fontSizeMax,line=t.lineSpacing,para=t.paragraphSpacing;bool auto=t.enableAutoSizing;var col=t.color;var style=t.fontStyle;var align=t.alignment;var wrap=t.textWrappingMode;var margin=t.margin;
        undo.Add(()=>{if(!t)return;t.font=oldFont;t.fontSharedMaterial=mat;t.fontSize=size;t.enableAutoSizing=auto;t.fontSizeMin=min;t.fontSizeMax=max;t.lineSpacing=line;t.paragraphSpacing=para;t.color=col;t.fontStyle=style;t.alignment=align;t.textWrappingMode=wrap;t.margin=margin;});
    }
    private void SetFont(TMP_Text t){RememberText(t);t.font=font;t.fontSharedMaterial=font.material;}
    private void Text(TMP_Text t,float size,Color color,TextAlignmentOptions alignment,bool bold=false,bool autosize=false)
    {
        if(!t)return;SetFont(t);t.fontSize=size;t.enableAutoSizing=autosize;t.fontSizeMax=size;t.fontSizeMin=Mathf.Max(18,size-4);t.color=color;t.alignment=alignment;t.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;t.textWrappingMode=TextWrappingModes.Normal;t.lineSpacing=4;t.paragraphSpacing=6;
    }
    private void Rect(RectTransform r,Vector2 anchor,Vector2 position,Vector2 size)
    {
        var a=r.anchorMin;var b=r.anchorMax;var p=r.pivot;var pos=r.anchoredPosition;var s=r.sizeDelta;
        undo.Add(()=>{if(r){r.anchorMin=a;r.anchorMax=b;r.pivot=p;r.anchoredPosition=pos;r.sizeDelta=s;}});
        r.anchorMin=r.anchorMax=anchor;r.pivot=anchor;r.anchoredPosition=position;r.sizeDelta=size;
    }
    private void Stretch(RectTransform r,Vector2 low,Vector2 high)
    {
        Rect(r,Vector2.zero,Vector2.zero,Vector2.zero);r.anchorMax=Vector2.one;r.offsetMin=low;r.offsetMax=-high;
    }
    private void Tint(Graphic g,Color c){var old=g.color;undo.Add(()=>{if(g)g.color=old;});g.color=c;}
    private Image Image(string name,Transform parent,Color color)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(parent,false);owned.Add(go);var im=go.GetComponent<Image>();im.color=color;im.raycastTarget=false;return im;
    }
    private TMP_Text Label(string name,Transform parent,string content,float size,Color color)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));go.transform.SetParent(parent,false);owned.Add(go);var t=go.GetComponent<TextMeshProUGUI>();t.font=font;t.fontSharedMaterial=font.material;t.text=content;t.fontSize=size;t.color=color;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;
    }
    private Image Backplate(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size)
    {
        var im=Image(name,parent,plate);Rect(im.rectTransform,anchor,pos,size);im.transform.SetAsFirstSibling();var rule=Image("BronzeRule_B07",im.transform,gold);Rect(rule.rectTransform,new Vector2(0,1),Vector2.zero,new Vector2(size.x,2));return im;
    }
    private void FadeIn(GameObject root)
    {
        var cg=root.GetComponent<CanvasGroup>();if(!cg){cg=root.AddComponent<CanvasGroup>();undo.Add(()=>{if(cg)Destroy(cg);});}else{float alpha=cg.alpha;undo.Add(()=>{if(cg)cg.alpha=alpha;});}
        fades.Add(new Fade{root=root,group=cg});
    }
    private void Quiet(GameObject root)
    {
        var g=root.GetComponent<CanvasGroup>();if(!g){g=root.AddComponent<CanvasGroup>();undo.Add(()=>{if(g)Destroy(g);});}else{float old=g.alpha;undo.Add(()=>{if(g)g.alpha=old;});}quiet.Add(g);
    }
    private void StyleHud()
    {
        var bars=hud.transform.Find("HUD_Bars");Rect((RectTransform)bars,new Vector2(0,1),new Vector2(32,-28),new Vector2(330,204));
        Rect((RectTransform)bars.Find("LanternGroup"),new Vector2(0,1),Vector2.zero,new Vector2(330,204));
        Backplate("Vitals_Backplate_B07",bars,Vector2.one,new Vector2(16,14),new Vector2(362,224));
        int index=0;foreach(string path in new[]{"Bar_Health","Bar_Stamina","LanternGroup/Bar_Lantern"})
        {
            var bar=bars.Find(path);if(!bar)continue;Rect((RectTransform)bar,new Vector2(0,1),new Vector2(0,-30-index*56),new Vector2(314,10));var label=bar.GetComponentInChildren<TMP_Text>(true);Text(label,19,ivory,TextAlignmentOptions.MidlineLeft);Rect(label.rectTransform,new Vector2(0,1),new Vector2(0,28),new Vector2(314,28));
            foreach(var im in bar.GetComponentsInChildren<Image>(true))Tint(im,im.name.ToLower().Contains("fill")?(index==0?new Color(.66f,.31f,.27f):index==1?jade:gold):new Color(.1f,.18f,.18f,.94f));index++;
        }
        var potions=bars.Find("TXT_Potions").GetComponent<TMP_Text>();Text(potions,19,ivory,TextAlignmentOptions.MidlineLeft);Rect(potions.rectTransform,new Vector2(0,1),new Vector2(0,-176),new Vector2(330,32));
        foreach(string name in new[]{"TXT_PlayerHealth","TXT_PlayerStamina","TXT_LanternEnergy"}){var t=hud.transform.Find(name).GetComponent<TMP_Text>();bool enabled=t.enabled;undo.Add(()=>{if(t)t.enabled=enabled;});t.enabled=false;}
        var help=hud.transform.Find("TXT_QuestObjective").GetComponent<TMP_Text>();Text(help,16,new Color(.71f,.78f,.73f),TextAlignmentOptions.BottomLeft);Rect(help.rectTransform,Vector2.zero,new Vector2(32,24),new Vector2(990,116));string oldHelp=help.text;undo.Add(()=>{if(help)help.text=oldHelp;});help.text=help.text.Replace("Q: Bình máu","Q: Túi sơ cứu");
        Text(prompt,25,ivory,TextAlignmentOptions.Center,false,true);Rect(prompt.rectTransform,new Vector2(.5f,0),new Vector2(0,170),new Vector2(900,66));
        var pp=Backplate("Interaction_Backplate_B07",hud.transform,new Vector2(.5f,0),new Vector2(0,162),new Vector2(960,82));promptPlate=pp.gameObject.AddComponent<CanvasGroup>();promptPlate.blocksRaycasts=false;promptPlate.interactable=false;promptPlate.alpha=0;
        Quiet(hud.gameObject);foreach(var t in objectives){Text(t,22,ivory,TextAlignmentOptions.TopLeft);Rect(t.rectTransform,new Vector2(1,1),new Vector2(-48,-42),new Vector2(520,112));Backplate("Objective_Backplate_B07",t.transform.parent,new Vector2(1,1),new Vector2(-32,-28),new Vector2(556,148));Quiet(t.transform.parent.gameObject);}
        reticle=Image("Focus_Reticle_B07",hud.transform,jade);Rect(reticle.rectTransform,new Vector2(.5f,.5f),Vector2.zero,new Vector2(4,4));
    }
    private Transform ReadingRoot(string name)=>reading.transform.Find(name+"/Panel");
    private void Card(Transform t,Vector2 size){Rect((RectTransform)t,new Vector2(.5f,.5f),Vector2.zero,size);var image=t.GetComponent<Image>();if(image)Tint(image,plate);}
    private void ButtonStyle(Transform b,Vector2 anchor,Vector2 pos,Vector2 size)
    {
        Rect((RectTransform)b,anchor,pos,size);var im=b.GetComponent<Image>();if(im)Tint(im,new Color(.08f,.23f,.23f,.98f));var button=b.GetComponent<Button>();if(button){var old=button.colors;undo.Add(()=>{if(button)button.colors=old;});var c=old;c.normalColor=Color.white;c.highlightedColor=new Color(.77f,.95f,.89f);c.selectedColor=new Color(.9f,.83f,.62f);c.pressedColor=new Color(.6f,.76f,.68f);button.colors=c;}foreach(var t in b.GetComponentsInChildren<TMP_Text>(true)){Text(t,22,ivory,TextAlignmentOptions.Center,false,true);Stretch(t.rectTransform,new Vector2(18,9),new Vector2(18,9));}
    }
    private void StyleQuiz()
    {
        var root=ReadingRoot("UI_Quiz_P4");var card=root.Find("C2_Quiz_Card");Card(card,new Vector2(1120,820));FadeIn(root.gameObject);
        var head=card.Find("TXT_Header").GetComponent<TMP_Text>();Text(head,21,gold,TextAlignmentOptions.TopLeft,true);Rect(head.rectTransform,new Vector2(0,1),new Vector2(60,-32),new Vector2(1000,48));
        var question=card.Find("TXT_Question").GetComponent<TMP_Text>();Text(question,28,ivory,TextAlignmentOptions.TopLeft,true,true);Rect(question.rectTransform,new Vector2(0,1),new Vector2(60,-98),new Vector2(1000,142));
        for(int i=0;i<4;i++)ButtonStyle(card.Find("BTN_Option"+i),new Vector2(0,1),new Vector2(60+(i%2)*510,-266-(i/2)*118),new Vector2(490,102));
        var scroll=card.Find("Explanation_Scroll");Rect((RectTransform)scroll,new Vector2(0,1),new Vector2(60,-516),new Vector2(1000,178));var explain=scroll.GetComponentInChildren<TMP_Text>(true);Text(explain,22,new Color(.77f,.86f,.81f),TextAlignmentOptions.TopLeft);explain.margin=new Vector4(8,8,12,8);
        ButtonStyle(card.Find("BTN_Retry"),Vector2.zero,new Vector2(60,36),new Vector2(260,52));ButtonStyle(card.Find("C2_CloseQuiz"),new Vector2(1,0),new Vector2(-60,36),new Vector2(250,52));
    }
    private void StyleStory()
    {
        var root=ReadingRoot("UI_StoryCard_P4");var card=root.Find("Card_JadeBronze");Card(card,new Vector2(1100,760));FadeIn(root.gameObject);
        var title=card.Find("TXT_Title").GetComponent<TMP_Text>();Text(title,32,gold,TextAlignmentOptions.TopLeft,true,true);Rect(title.rectTransform,new Vector2(0,1),new Vector2(60,-40),new Vector2(980,104));
        var scroll=card.Find("Scroll_TXT_Body");Stretch((RectTransform)scroll,new Vector2(60,112),new Vector2(60,170));foreach(var im in scroll.GetComponentsInChildren<Image>(true))Tint(im,im.name.ToLower().Contains("handle")?jade:new Color(.035f,.10f,.11f,.98f));var body=scroll.GetComponentInChildren<TMP_Text>(true);Text(body,24,ivory,TextAlignmentOptions.TopLeft);body.margin=new Vector4(6,4,12,8);body.lineSpacing=8;body.paragraphSpacing=12;
        ButtonStyle(card.Find("BTN_Continue"),new Vector2(.5f,0),new Vector2(0,34),new Vector2(360,58));
    }
    private void StyleBoss()
    {
        Text(bossStatus,24,ivory,TextAlignmentOptions.Center,true);Rect(bossStatus.rectTransform,new Vector2(.5f,1),new Vector2(0,-32),new Vector2(620,76));Backplate("Boss_Backplate_B07",bossStatus.transform.parent,new Vector2(.5f,1),new Vector2(0,-22),new Vector2(660,110));
        var bg=Image("Boss_VitalTrack_B07",bossStatus.transform.parent,new Color(.11f,.2f,.2f));Rect(bg.rectTransform,new Vector2(.5f,1),new Vector2(0,-118),new Vector2(560,6));healthFill=Image("Boss_VitalFill_B07",bg.transform,gold).rectTransform;Stretch(healthFill,Vector2.zero,Vector2.zero);
    }
    private void StyleTimer()
    {
        Text(timer,34,ivory,TextAlignmentOptions.Center,true);Rect(timer.rectTransform,new Vector2(.5f,1),new Vector2(0,-32),new Vector2(480,62));var bg=Backplate("Escape_Backplate_B07",timer.transform.parent,new Vector2(.5f,1),new Vector2(0,-22),new Vector2(520,112));timerRule=bg.transform.Find("BronzeRule_B07").GetComponent<Image>();danger=Label("Escape_Context_B07",timer.transform.parent,"HANG ĐANG SỤP ĐỔ",18,gold);Rect(danger.rectTransform,new Vector2(.5f,1),new Vector2(0,-94),new Vector2(480,28));
    }
    private void LateUpdate()
    {
        if(!applied)return;
        float quietAlpha=AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing?1:.16f;foreach(var g in quiet)if(g&&!Mathf.Approximately(g.alpha,quietAlpha))g.alpha=Mathf.MoveTowards(g.alpha,quietAlpha,Time.unscaledDeltaTime*8);
        foreach(var f in fades){bool on=f.root&&f.root.activeInHierarchy;if(on&&!f.visible)f.age=0;f.visible=on;if(on){f.age+=Time.unscaledDeltaTime;float a=Mathf.SmoothStep(0,1,Mathf.Clamp01(f.age/.14f));if(!Mathf.Approximately(f.group.alpha,a))f.group.alpha=a;}}
        if(promptPlate){float a=string.IsNullOrEmpty(prompt.text)?0:1;if(!Mathf.Approximately(promptPlate.alpha,a))promptPlate.alpha=Mathf.MoveTowards(promptPlate.alpha,a,Time.unscaledDeltaTime*9);}
        if(reticle){reticle.enabled=AppRoot.Instance&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing;reticle.color=lantern&&lantern.IsFocusing?gold:jade;var size=lantern&&lantern.IsFocusing?8:4;reticle.rectTransform.sizeDelta=new Vector2(size,size);}
        if(healthFill&&boss&&boss.Health){var a=healthFill.anchorMax;float x=Mathf.Clamp01(boss.Health.Current/boss.Health.Max);if(!Mathf.Approximately(a.x,x)){a.x=x;healthFill.anchorMax=a;}}
        if(danger&&escape){bool urgent=escape.Flow.Remaining<=20;string text=urgent?"KHẨN CẤP · HANG ĐANG SỤP ĐỔ":"HANG ĐANG SỤP ĐỔ";if(danger.text!=text)danger.text=text;if(timerRule)timerRule.color=urgent?new Color(.93f,.43f,.24f,.6f+.4f*Mathf.Sin(Time.unscaledTime*5)):gold;}
    }
}
