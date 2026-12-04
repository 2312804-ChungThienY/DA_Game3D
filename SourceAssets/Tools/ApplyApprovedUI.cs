// Run only with a clean Boot scene and stopped Play Mode. This script edits the approved uGUI surfaces.
var boot = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (boot.path != "Assets/_Project/Scenes/00_Boot.unity" || boot.isDirty || UnityEditor.EditorApplication.isPlaying || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Expected clean Boot scene outside Play/Prefab stages");

const string artDir = "Assets/_Project/UI/Approved";
System.IO.Directory.CreateDirectory(artDir);
var jade = new UnityEngine.Color(0.025f, 0.105f, 0.086f, 0.97f);
var ivory = new UnityEngine.Color(0.95f, 0.93f, 0.82f, 1f);
var bronze = new UnityEngine.Color(0.82f, 0.66f, 0.34f, 1f);
var muted = new UnityEngine.Color(0.69f, 0.79f, 0.70f, 1f);

UnityEngine.Sprite MakeSprite(string name, int size, System.Func<int,int,UnityEngine.Color> pixel, int border)
{
    string path = artDir + "/" + name + ".png";
    var texture = new UnityEngine.Texture2D(size, size, UnityEngine.TextureFormat.RGBA32, false, false);
    texture.filterMode = UnityEngine.FilterMode.Bilinear;
    for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) texture.SetPixel(x, y, pixel(x,y));
    texture.Apply();
    System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
    UnityEngine.Object.DestroyImmediate(texture);
    UnityEditor.AssetDatabase.ImportAsset(path, UnityEditor.ImportAssetOptions.ForceUpdate);
    var importer = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
    importer.textureType = UnityEditor.TextureImporterType.Sprite;
    importer.spriteImportMode = UnityEditor.SpriteImportMode.Single;
    importer.alphaIsTransparency = true;
    importer.mipmapEnabled = false;
    importer.spritePixelsPerUnit = 100f;
    importer.spriteBorder = new UnityEngine.Vector4(border,border,border,border);
    importer.SaveAndReimport();
    return UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>(path);
}

UnityEngine.Color PanelPixel(int x, int y)
{
    const int s=96;
    int edge=System.Math.Min(System.Math.Min(x,y),System.Math.Min(s-1-x,s-1-y));
    float cx=x<12?12:x>83?83:x, cy=y<12?12:y>83?83:y;
    float radius=UnityEngine.Mathf.Sqrt((x-cx)*(x-cx)+(y-cy)*(y-cy));
    if(radius>12f) return UnityEngine.Color.clear;
    if(edge<2 || (radius>9.4f && (x<12||x>83) && (y<12||y>83))) return new UnityEngine.Color(.78f,.61f,.29f,.95f);
    if(edge<4) return new UnityEngine.Color(.32f,.34f,.18f,.98f);
    bool corner=(x<22||x>73)&&(y<22||y>73);
    if(corner)
    {
        int a=x<48?x:95-x, b=y<48?y:95-y;
        if((a>=8&&a<=9&&b>=8&&b<=19)||(b>=8&&b<=9&&a>=8&&a<=19))
            return new UnityEngine.Color(.69f,.53f,.25f,.85f);
        if(a>=13&&a<=15&&b>=13&&b<=15) return new UnityEngine.Color(.96f,.79f,.41f,.95f);
    }
    float v=.91f+.08f*y/95f;
    return new UnityEngine.Color(.025f*v,.105f*v,.085f*v,1f);
}

UnityEngine.Color ButtonPixel(int x, int y)
{
    int edge=System.Math.Min(System.Math.Min(x,y),System.Math.Min(63-x,63-y));
    float cx=x<8?8:x>55?55:x, cy=y<8?8:y>55?55:y;
    if(UnityEngine.Mathf.Sqrt((x-cx)*(x-cx)+(y-cy)*(y-cy))>8f) return UnityEngine.Color.clear;
    if(edge<2) return new UnityEngine.Color(.78f,.62f,.31f,.96f);
    if(edge<4) return new UnityEngine.Color(.40f,.36f,.19f,.97f);
    float v=1f+.13f*y/63f;
    return new UnityEngine.Color(.07f*v,.21f*v,.17f*v,.98f);
}

UnityEngine.Color LotusPixel(int x, int y)
{
    float px=x-32f, py=y-13f;
    float fill=0f, outline=0f;
    for(int i=-2;i<=2;i++)
    {
        float ang=i*.51f, sx=UnityEngine.Mathf.Sin(ang), cy=UnityEngine.Mathf.Cos(ang);
        float length=i==0?43f:i==1||i==-1?37f:31f;
        float u=px*sx+py*cy, v=px*cy-py*sx;
        if(u<0||u>length)continue;
        float width=(i==0?8f:7f)*UnityEngine.Mathf.Pow(UnityEngine.Mathf.Sin(UnityEngine.Mathf.PI*u/length),.8f);
        if(UnityEngine.Mathf.Abs(v)>width)continue;
        fill=1f;
        if(width-UnityEngine.Mathf.Abs(v)<1.8f||u>length-2f)outline=1f;
    }
    if(y>=11&&y<=17&&UnityEngine.Mathf.Abs(px)<22f)
    {
        float edge=UnityEngine.Mathf.Abs(px)/22f;
        if(y<14+3f*(1f-edge))fill=1f;
    }
    if(fill<=0f)return UnityEngine.Color.clear;
    return outline>0f?new UnityEngine.Color(1f,.85f,.47f,1f):new UnityEngine.Color(.69f,.43f,.12f,.95f);
}

UnityEngine.Color RingPixel(int x, int y)
{
    float dx=x-32f,dy=y-32f,d=UnityEngine.Mathf.Sqrt(dx*dx+dy*dy);
    bool arc=d>22f&&d<25f;
    bool spoke=(UnityEngine.Mathf.Abs(dx)<1.5f&&UnityEngine.Mathf.Abs(dy)>26f&&UnityEngine.Mathf.Abs(dy)<31f)||
               (UnityEngine.Mathf.Abs(dy)<1.5f&&UnityEngine.Mathf.Abs(dx)>26f&&UnityEngine.Mathf.Abs(dx)<31f);
    bool center=d<2.6f;
    return arc||spoke||center?UnityEngine.Color.white:UnityEngine.Color.clear;
}

UnityEngine.Color HeartPixel(int x,int y)
{
    float u=(x-31.5f)/25f, v=(y-31f)/25f;
    float a=u*u+v*v-1f;
    float shape=a*a*a-u*u*v*v*v;
    return shape<=0f?new UnityEngine.Color(.88f,.28f,.30f,1f):UnityEngine.Color.clear;
}

UnityEngine.Color LeafPixel(int x,int y)
{
    float px=x-10f,py=y-10f;
    float u=(px+py)*.7071f,v=(py-px)*.7071f;
    if(u>=0f&&u<=43f)
    {
        float width=10f*UnityEngine.Mathf.Sin(UnityEngine.Mathf.PI*u/43f);
        if(UnityEngine.Mathf.Abs(v)<width)
            return UnityEngine.Mathf.Abs(v)<1.2f?new UnityEngine.Color(.69f,.83f,.53f,1f):new UnityEngine.Color(.33f,.71f,.49f,1f);
    }
    return UnityEngine.Color.clear;
}

var panelSprite=MakeSprite("JadeBronze_Panel",96,PanelPixel,24);
var buttonSprite=MakeSprite("JadeBronze_Button",64,ButtonPixel,12);
var lotusSprite=MakeSprite("Lotus_Gold",64,LotusPixel,0);
var ringSprite=MakeSprite("Focus_Ring",64,RingPixel,0);
var heartSprite=MakeSprite("Health_Heart",64,HeartPixel,0);
var leafSprite=MakeSprite("Stamina_Leaf",64,LeafPixel,0);
var medkitSprite=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/_Project/UI/Chapter02Approved/Revision/Icon_FirstAidKit.png");

UnityEngine.Transform Find(UnityEngine.Transform root,string name)
{
    if(root.name==name)return root;
    foreach(UnityEngine.Transform child in root)
    {
        var result=Find(child,name); if(result!=null)return result;
    }
    return null;
}

UnityEngine.UI.Image AddImage(UnityEngine.Transform parent,string name,UnityEngine.Sprite sprite,UnityEngine.Color tint,UnityEngine.Vector2 min,UnityEngine.Vector2 max,UnityEngine.Vector2 pos,UnityEngine.Vector2 size)
{
    var t=parent.Find(name) as UnityEngine.RectTransform;
    if(t==null){var go=new UnityEngine.GameObject(name,typeof(UnityEngine.RectTransform),typeof(UnityEngine.UI.Image));t=(UnityEngine.RectTransform)go.transform;t.SetParent(parent,false);}
    t.anchorMin=min;t.anchorMax=max;t.pivot=new UnityEngine.Vector2(.5f,.5f);t.anchoredPosition=pos;t.sizeDelta=size;
    var img=t.GetComponent<UnityEngine.UI.Image>();img.sprite=sprite;img.color=tint;img.raycastTarget=false;
    return img;
}

void StyleTree(UnityEngine.Transform root)
{
    var images=root.GetComponentsInChildren<UnityEngine.UI.Image>(true);
    foreach(var img in images)
    {
        string n=img.name;
        bool card=n=="Card_JadeBronze"||n=="Vitals_Frame"||n=="Quest_Frame"||n=="Resource_Card"||n=="Quest_Card"||n=="Potion_Quickslot"||n=="REV_Recipe"||n=="C2_Quiz_Card"||n=="Toast_Jade"||n=="Scroll_TXT_Knowledge"||n=="Scroll_TXT_Body";
        bool window=n=="Window";
        if(card||window)
        {
            img.sprite=panelSprite;img.type=UnityEngine.UI.Image.Type.Sliced;img.color=UnityEngine.Color.white;
            img.raycastTarget=false;
        }
        else if(n=="Panel"&&img.transform.parent!=null&&img.transform.parent.name.StartsWith("UI_"))
            img.color=new UnityEngine.Color(.012f,.025f,.024f,.78f);
        else if(n=="Kenney_Frame")img.gameObject.SetActive(false);
        else if(n.StartsWith("REV_Border_"))img.color=new UnityEngine.Color(.82f,.66f,.34f,.32f);
        else if(n=="Background"&&img.transform.parent.GetComponent<UnityEngine.UI.Slider>()!=null)img.color=new UnityEngine.Color(.075f,.15f,.13f,1f);
        else if(n=="Background"&&img.transform.parent.GetComponent<UnityEngine.UI.Toggle>()!=null)
        {img.sprite=buttonSprite;img.type=UnityEngine.UI.Image.Type.Sliced;img.color=new UnityEngine.Color(.18f,.32f,.27f,1f);}
        else if(n=="Checkmark"&&img.transform.parent.name=="Background")img.color=bronze;
        else if(n=="Fill"&&img.transform.parent.name=="Fill Area")img.color=new UnityEngine.Color(.73f,.58f,.31f,1f);
        else if(n=="Handle"&&img.transform.parent.name=="Handle Slide Area")img.color=bronze;
    }
    foreach(var button in root.GetComponentsInChildren<UnityEngine.UI.Button>(true))
    {
        var img=button.image; if(!img)continue;
        img.sprite=buttonSprite;img.type=UnityEngine.UI.Image.Type.Sliced;img.color=UnityEngine.Color.white;
        var cb=button.colors;
        cb.normalColor=UnityEngine.Color.white;cb.highlightedColor=new UnityEngine.Color(1.12f,1.08f,.96f,1f);
        cb.pressedColor=new UnityEngine.Color(.7f,.78f,.69f,1f);cb.selectedColor=new UnityEngine.Color(1.08f,1.02f,.88f,1f);
        cb.disabledColor=new UnityEngine.Color(.42f,.49f,.45f,.75f);cb.colorMultiplier=1f;button.colors=cb;
    }
    foreach(var label in root.GetComponentsInChildren<TMPro.TMP_Text>(true))
    {
        if(label.name=="Title"||label.name=="TXT_Title"||label.name=="Recipe_Title"||label.name=="Quest_Header"||label.name=="TXT_Header"||label.name=="Title_SonDoong")label.color=ivory;
        else if(label.name.Contains("Progress")||label.name.StartsWith("Value_")||label.name=="Subtitle"||label.name=="Chapter")label.color=bronze;
        else if(label.name=="Controls"||label.name=="REV_ScrollHelp")label.color=muted;
        else if(label.color.grayscale>.7f)label.color=ivory;
    }
    foreach(var img in images)
    {
        if(img==null||!img.gameObject.activeSelf)continue;
        string n=img.name;
        if(n!="Card_JadeBronze"&&n!="Window"&&n!="C2_Quiz_Card")continue;
        var rect=img.rectTransform;
        if(rect.rect.width<500||rect.rect.height<350)continue;
        var title=rect.Find("Title") as UnityEngine.RectTransform;
        if(title==null)title=rect.Find("TXT_Header") as UnityEngine.RectTransform;
        if(title!=null&&title.anchorMin.y>.8f)
        {
            AddImage(rect,"UI_Lotus_Crest",lotusSprite,UnityEngine.Color.white,new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(42,-46),new UnityEngine.Vector2(42,42));
            title.anchoredPosition=new UnityEngine.Vector2(80,title.anchoredPosition.y);
            title.sizeDelta=new UnityEngine.Vector2(UnityEngine.Mathf.Max(250,rect.rect.width-120),title.sizeDelta.y);
            AddImage(rect,"UI_Header_Rule",null,new UnityEngine.Color(.77f,.62f,.32f,.82f),new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(1,1),new UnityEngine.Vector2(0,-88),new UnityEngine.Vector2(-80,2));
        }
    }
}

void StyleInventory(UnityEngine.Transform canvas)
{
    var inv=Find(canvas,"UI_Inventory");if(inv==null)return;
    var panel=inv.Find("Panel");if(panel==null)return;
    var slots=panel.GetComponentsInChildren<UnityEngine.UI.Button>(true);
    foreach(var slot in slots)
    {
        if(!slot.name.StartsWith("Slot_"))continue;
        slot.image.sprite=buttonSprite;slot.image.type=UnityEngine.UI.Image.Type.Sliced;
        var icon=Find(slot.transform,"Item_Icon")??Find(slot.transform,"REV_ItemIcon");
        if(icon!=null){var r=(UnityEngine.RectTransform)icon;r.sizeDelta=new UnityEngine.Vector2(74,74);}
    }
    var comp=inv.GetComponent<InventoryPanel>();
    if(comp!=null)
    {
        var so=new UnityEditor.SerializedObject(comp);
        var normal=so.FindProperty("normalColor"); var selected=so.FindProperty("selectedColor");
        if(normal==null||selected==null)throw new System.InvalidOperationException("InventoryPanel colors missing: "+inv.name);
        normal.colorValue=UnityEngine.Color.white;
        selected.colorValue=new UnityEngine.Color(1f,.83f,.48f,1f);
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    var card=Find(panel,"Card_JadeBronze")??Find(panel,"Window");
    if(card!=null)
    {
        var title=Find(card,"Title");
        if(title!=null)
        {
            var t=title.GetComponent<TMPro.TMP_Text>();if(t!=null)t.text="TÚI ĐỒ  /  CHẾ TẠO";
            var titleRect=title as UnityEngine.RectTransform;
            if(titleRect!=null&&titleRect.anchorMin.y<.8f)
            {
                titleRect.anchorMin=new UnityEngine.Vector2(0,1);titleRect.anchorMax=new UnityEngine.Vector2(0,1);
                titleRect.pivot=new UnityEngine.Vector2(0,.5f);titleRect.anchoredPosition=new UnityEngine.Vector2(92,-48);
                titleRect.sizeDelta=new UnityEngine.Vector2(740,58);
                if(t!=null)t.alignment=TMPro.TextAlignmentOptions.Left;
                AddImage(card,"UI_Lotus_Crest",lotusSprite,UnityEngine.Color.white,new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(43,-48),new UnityEngine.Vector2(44,44));
                AddImage(card,"UI_Header_Rule",null,new UnityEngine.Color(.77f,.62f,.32f,.82f),new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(1,1),new UnityEngine.Vector2(0,-88),new UnityEngine.Vector2(-80,2));
            }
        }
        var recipe=Find(card,"REV_Recipe");
        if(recipe!=null)
        {
            AddImage(recipe,"UI_Recipe_Rule",null,new UnityEngine.Color(.78f,.61f,.3f,.85f),new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(1,1),new UnityEngine.Vector2(0,-60),new UnityEngine.Vector2(-40,2));
            var preview=AddImage(recipe,"UI_Selected_Item_Icon",medkitSprite,UnityEngine.Color.white,new UnityEngine.Vector2(1,1),new UnityEngine.Vector2(1,1),new UnityEngine.Vector2(-55,-105),new UnityEngine.Vector2(74,74));
            preview.preserveAspect=true;preview.enabled=true;
            var ingredients=Find(recipe,"Recipe_Ingredients") as UnityEngine.RectTransform;
            if(ingredients!=null)
            {
                ingredients.sizeDelta=new UnityEngine.Vector2(ingredients.anchorMin.x<.1f?305:260,ingredients.sizeDelta.y);
                if(ingredients.anchorMin.x>.1f)ingredients.anchoredPosition=new UnityEngine.Vector2(-55,ingredients.anchoredPosition.y);
            }
            var recipeTitle=Find(recipe,"Recipe_Title") as UnityEngine.RectTransform;
            if(recipeTitle!=null)
            {
                recipeTitle.sizeDelta=new UnityEngine.Vector2(recipeTitle.anchorMin.x<.1f?310:260,recipeTitle.sizeDelta.y);
                if(recipeTitle.anchorMin.x>.1f)recipeTitle.anchoredPosition=new UnityEngine.Vector2(-55,recipeTitle.anchoredPosition.y);
            }
            if(comp!=null)
            {
                var so=new UnityEditor.SerializedObject(comp);
                var field=so.FindProperty("selectedItemIcon");
                if(field==null)throw new System.InvalidOperationException("InventoryPanel.selectedItemIcon not imported by Editor");
                field.objectReferenceValue=preview;
                var craftIcon=so.FindProperty("craftResultIcon");
                if(craftIcon==null)throw new System.InvalidOperationException("InventoryPanel.craftResultIcon not imported by Editor");
                craftIcon.objectReferenceValue=medkitSprite;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}

void StyleHUD(UnityEngine.Transform canvas)
{
    var hud=Find(canvas,"C1_HUD_Theme")??Find(canvas,"C2_HUD_Theme");if(hud==null)return;
    for(int i=0;i<3;i++)
    {
        var row=Find(hud,"Resource_"+i);
        if(row==null)continue;
        var icon=AddImage(row,"UI_Stat_Icon",i==0?heartSprite:i==1?leafSprite:lotusSprite,UnityEngine.Color.white,
            new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(12,-12),new UnityEngine.Vector2(23,23));
        icon.preserveAspect=true;
        var label=row.Find("Label") as UnityEngine.RectTransform;
        if(label!=null)
        {
            label.anchoredPosition=new UnityEngine.Vector2(31,label.anchoredPosition.y);
            label.sizeDelta=new UnityEngine.Vector2(((UnityEngine.RectTransform)row).rect.width-31,label.sizeDelta.y);
        }
    }
    var quick=Find(hud,"Potion_Quickslot") as UnityEngine.RectTransform;
    if(quick!=null)
    {
        quick.sizeDelta=new UnityEngine.Vector2(342,66);
        var icon=AddImage(quick,"UI_FirstAid_Icon",medkitSprite,UnityEngine.Color.white,new UnityEngine.Vector2(0,.5f),new UnityEngine.Vector2(0,.5f),new UnityEngine.Vector2(33,0),new UnityEngine.Vector2(43,43));
        icon.preserveAspect=true;
        var txt=Find(quick,"TXT_Potions") as UnityEngine.RectTransform;
        if(txt!=null){txt.anchorMin=new UnityEngine.Vector2(0,0);txt.anchorMax=new UnityEngine.Vector2(1,1);txt.offsetMin=new UnityEngine.Vector2(62,8);txt.offsetMax=new UnityEngine.Vector2(-10,-8);}
    }
    var quest=Find(hud,"Quest_Card");
    if(quest!=null)
    {
        AddImage(quest,"UI_Quest_Rule",null,new UnityEngine.Color(.78f,.61f,.3f,.8f),new UnityEngine.Vector2(0,1),new UnityEngine.Vector2(1,1),new UnityEngine.Vector2(0,-45),new UnityEngine.Vector2(-38,2));
        var chapter=quest.Find("UI_Chapter_Title") as UnityEngine.RectTransform;
        if(chapter==null)
        {
            var go=new UnityEngine.GameObject("UI_Chapter_Title",typeof(UnityEngine.RectTransform),typeof(TMPro.TextMeshProUGUI));
            chapter=(UnityEngine.RectTransform)go.transform;chapter.SetParent(quest,false);
        }
        chapter.anchorMin=new UnityEngine.Vector2(0,1);chapter.anchorMax=new UnityEngine.Vector2(0,1);
        chapter.pivot=new UnityEngine.Vector2(0,1);chapter.anchoredPosition=new UnityEngine.Vector2(20,-10);
        chapter.sizeDelta=new UnityEngine.Vector2(410,28);
        var chapterText=chapter.GetComponent<TMPro.TextMeshProUGUI>();
        var objective=Find(quest,"TXT_QuestObjective");
        if(objective!=null)chapterText.font=objective.GetComponent<TMPro.TMP_Text>().font;
        chapterText.text="GIẾNG TRỜI · CHIM LẠC";chapterText.fontSize=17;chapterText.color=bronze;
        chapterText.alignment=TMPro.TextAlignmentOptions.Left;chapterText.raycastTarget=false;
    }
    var anchor=(UnityEngine.RectTransform)hud;
    var reticle=AddImage(anchor,"UI_Focus_Reticle",ringSprite,new UnityEngine.Color(.91f,.88f,.70f,.42f),new UnityEngine.Vector2(.5f,.5f),new UnityEngine.Vector2(.5f,.5f),UnityEngine.Vector2.zero,new UnityEngine.Vector2(30,30));
    var bars=Find(canvas,"HUD_Bars");
    if(bars!=null)
    {
        var component=bars.GetComponent<HudBars>();
        if(component==null)throw new System.InvalidOperationException("HUD_Bars component missing");
        var so=new UnityEditor.SerializedObject(component);
        var field=so.FindProperty("focusReticle");
        if(field==null)throw new System.InvalidOperationException("HudBars.focusReticle not imported by Editor");
        field.objectReferenceValue=reticle;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}

var report=new System.Text.StringBuilder();
string phase="starting";
try
{
    phase="prefab";
    var prefab=UnityEditor.PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/UI/Resources/PF_AppRootUI.prefab");
    try
    {
        StyleTree(prefab.transform);
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(prefab,"Assets/_Project/Prefabs/UI/Resources/PF_AppRootUI.prefab");
        report.AppendLine("Styled PF_AppRootUI settings/pause/death/confirm");
    }
    finally{UnityEditor.PrefabUtility.UnloadPrefabContents(prefab);}
    foreach(string path in new[]{"Assets/_Project/Scenes/01_MainMenu.unity","Assets/_Project/Scenes/02_HangLinhMach.unity","Assets/_Project/Scenes/03_GiengTroiChimLac.unity"})
    {
        phase=path+" opening";
        var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,UnityEditor.SceneManagement.OpenSceneMode.Single);
        if(scene.isDirty)throw new System.InvalidOperationException("Scene already dirty: "+path);
        foreach(var root in scene.GetRootGameObjects())
        {
            foreach(var canvas in root.GetComponentsInChildren<UnityEngine.Canvas>(true))
            {
                if(canvas.name!="Canvas_Gameplay"&&canvas.name!="Canvas_MainMenu")continue;
                phase=path+" StyleTree";
                StyleTree(canvas.transform);
                if(canvas.name=="Canvas_Gameplay"){
                    phase=path+" StyleInventory";StyleInventory(canvas.transform);
                    phase=path+" StyleHUD";StyleHUD(canvas.transform);
                }
            }
        }
        phase=path+" saving";
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        if(!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene))throw new System.Exception("Save failed: "+path);
        report.AppendLine("Styled "+path);
    }
}
catch(System.Exception ex){report.AppendLine("FAILED at "+phase+": "+ex);}
finally{UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_Project/Scenes/00_Boot.unity",UnityEditor.SceneManagement.OpenSceneMode.Single);}
UnityEditor.AssetDatabase.SaveAssets();
System.IO.File.WriteAllText("docs/reports/UI_Approved_Apply_2026-11-19.txt",report.ToString());
return report.ToString();
