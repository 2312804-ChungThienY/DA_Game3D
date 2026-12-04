using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static partial class Chapter02ApprovedWorld
{
    const string RevisionArt = Art + "/Revision";

    public static void ApplyUserRevision() => Run("user_revision", (s,r) =>
    {
        if (Find(s,"ENV_C2_ApprovedWorld").Find("REV_20261108"))
            throw new InvalidOperationException("Revision already installed; do not duplicate pickups.");
        Chapter01RevisionSetup.Folder(RevisionArt);
        Directory.CreateDirectory("SourceAssets/SceneBackups/C2Approved/BeforeUserRevision");
        File.Copy(ScenePath,"SourceAssets/SceneBackups/C2Approved/BeforeUserRevision/03_GiengTroiChimLac.unity",true);
        var marker=Group("REV_20261108",Find(s,"ENV_C2_ApprovedWorld"));
        InstallSteleModels(s,r);
        InstallCrafting(s,r);
        ScatterIngredients(s,r);
        InstallDoubleGate(s,r);
        InstallFinalAltar(s,r);
        r.notes.Add("Wind presentation remains unchanged pending source approval. Existing wind triggers/IDs/hover heights retained.");
        ValidateUserRevision(s,r);
    });

    static void InstallSteleModels(Scene s,Report r)
    {
        string texturePath=RevisionArt+"/ChuaHien_Surface_1K.jpg";
        if(!File.Exists(texturePath))File.Copy("SourceAssets/Models/ChuaHienStele/textures/ChuaHien_EmbeddedAtlas_1K.jpg",texturePath);
        AssetDatabase.ImportAsset(texturePath);
        var ti=(TextureImporter)AssetImporter.GetAtPath(texturePath);ti.maxTextureSize=1024;ti.mipmapEnabled=true;ti.SaveAndReimport();
        var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="ChuaHien_ScannedStone"};
        material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));material.SetFloat("_Smoothness",.12f);material.SetFloat("_Cull",0);
        AssetDatabase.CreateAsset(material,"Assets/_Project/Materials/Chapter02Approved/Revision/ChuaHien_ScannedStone.mat");
        foreach(var lore in All<LoreStele>(s))
        {
            var old=lore.transform.Find("VIS_C2_Art");if(old)old.gameObject.SetActive(false);
            var slab=lore.transform.Find("Slab");if(slab)foreach(var rr in slab.GetComponentsInChildren<Renderer>(true))rr.enabled=false;
            var root=Group("VIS_ChuaHienStele",lore.transform);root.position=lore.transform.position;root.rotation=lore.transform.rotation;
            var renders=new Renderer[2][];
            for(int lod=0;lod<2;lod++)
            {
                var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"/Stele/ChuaHienStele_LOD"+lod+".fbx");
                if(!asset)throw new InvalidOperationException("Stele model not imported.");
                var model=(GameObject)PrefabUtility.InstantiatePrefab(asset);model.transform.SetParent(root,false);model.name="ChuaHien_LOD"+lod;
                // Export has a bottom-centred pivot and 2.4m height. Keep the source UVs.
                renders[lod]=model.GetComponentsInChildren<Renderer>(true);
                foreach(var rr in renders[lod])rr.sharedMaterials=rr.sharedMaterials.Select(_=>material).ToArray();
                foreach(var tr in model.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=2;
            }
            var group=root.gameObject.AddComponent<LODGroup>();group.SetLODs(new[]{new LOD(.07f,renders[0]),new LOD(.015f,renders[1])});group.RecalculateBounds();
            r.checks.Add("Stele source model + LOD, original LoreStele refs retained: "+lore.name);
        }
    }

    static RectTransform RevisionRect(GameObject g,Transform parent,Vector2 pos,Vector2 size)
    {
        var rt=(RectTransform)g.transform;rt.SetParent(parent,false);rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.anchoredPosition=pos;rt.sizeDelta=size;return rt;
    }
    static TMP_Text RevisionText(string name,Transform parent,string text,Vector2 pos,Vector2 size,float fontSize)
    {
        var g=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));RevisionRect(g,parent,pos,size);
        var t=g.GetComponent<TextMeshProUGUI>();t.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BuilderUtil.FontPath);t.text=text;t.fontSize=fontSize;t.color=new Color(.91f,.94f,.87f);t.raycastTarget=false;return t;
    }
    static void InstallCrafting(Scene s,Report r)
    {
        var inventory=All<InventoryPanel>(s).Single();var panel=Ref<GameObject>(inventory,"panel");var window=panel.transform.Find("Window");
        if(!window)throw new InvalidOperationException("C2 inventory window not found.");
        ((RectTransform)window).sizeDelta=new Vector2(1200,820);
        var title=window.Find("Title");title.GetComponent<TMP_Text>().text="TÚI ĐỒ / CHẾ TẠO";((RectTransform)title).anchoredPosition=new Vector2(0,365);
        var so=new SerializedObject(inventory);var buttons=so.FindProperty("slotButtons");var icons=new Image[12];
        for(int i=0;i<12;i++)
        {
            var b=(Button)buttons.GetArrayElementAtIndex(i).objectReferenceValue;RevisionRect(b.gameObject,window,new Vector2(-440+i%4*150,240-i/4*140),new Vector2(140,130));
            var label=b.GetComponentInChildren<TMP_Text>(true);var rect=(RectTransform)label.transform;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,0);rect.anchoredPosition=new Vector2(0,6);rect.sizeDelta=new Vector2(132,43);label.fontSize=17;label.alignment=TextAlignmentOptions.Center;
            var g=new GameObject("REV_ItemIcon",typeof(RectTransform),typeof(Image));RevisionRect(g,b.transform,new Vector2(0,18),new Vector2(64,64));icons[i]=g.GetComponent<Image>();icons[i].preserveAspect=true;icons[i].raycastTarget=false;icons[i].enabled=false;
        }
        BuilderUtil.Set(inventory,"slotIcons",icons);
        RevisionRect(Ref<TMP_Text>(inventory,"detailText").gameObject,window,new Vector2(-220,-250),new Vector2(650,150));
        var keys=Ref<TMP_Text>(inventory,"keyItemsText");RevisionRect(keys.gameObject,window,new Vector2(370,-230),new Vector2(390,210));keys.fontSize=18;
        var recipe=new GameObject("REV_Recipe",typeof(RectTransform),typeof(Image));RevisionRect(recipe,window,new Vector2(370,145),new Vector2(400,360));recipe.GetComponent<Image>().color=new Color(.045f,.12f,.11f,.98f);
        RevisionText("Recipe_Title",recipe.transform,"CHẾ TÚI SƠ CỨU",new Vector2(0,140),new Vector2(360,42),25);
        var ingredients=RevisionText("Recipe_Ingredients",recipe.transform,"",new Vector2(0,35),new Vector2(360,145),20);
        var status=RevisionText("Recipe_Status",recipe.transform,"Thu thập nguyên liệu quanh hang.",new Vector2(0,-76),new Vector2(360,58),17);
        var button=new GameObject("BTN_CraftFirstAid",typeof(RectTransform),typeof(Image),typeof(Button),typeof(UIButtonSound));RevisionRect(button,recipe.transform,new Vector2(0,-140),new Vector2(360,50));button.GetComponent<Image>().color=new Color(.24f,.39f,.27f);button.GetComponent<Button>().targetGraphic=button.GetComponent<Image>();
        RevisionText("Label",button.transform,"Chế Túi sơ cứu",Vector2.zero,new Vector2(345,44),22).alignment=TextAlignmentOptions.Center;
        BuilderUtil.Set(inventory,"craftPotionButton",button.GetComponent<Button>());BuilderUtil.Set(inventory,"recipeText",ingredients);BuilderUtil.Set(inventory,"craftingStatusText",status);
        RevisionRect(Ref<Button>(inventory,"closeButton").gameObject,window,new Vector2(0,-365),new Vector2(240,52));
        // Match C1: E checkpoints only save/heal. Crafting belongs to inventory I and never autosaves.
        foreach(var cp in All<CheckpointAltar>(s))BuilderUtil.Set(cp,"craftingPanel",(CraftingPanel)null);
        var service=All<InventoryService>(s).Single();var catalog=new SerializedObject(service).FindProperty("catalog");
        var definition=Enumerable.Range(0,catalog.arraySize).Select(i=>(ItemDefinition)catalog.GetArrayElementAtIndex(i).objectReferenceValue).Single(d=>d&&d.itemId==InventoryService.ThuocMau);
        definition.displayName="Túi sơ cứu";definition.description="Dùng Q khi đang chơi để hồi 35 máu. Chế trong túi I từ 1 Lá cẩm và 1 Linh chi.";
        var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Art/Vendor/Imported/A16 - Survival Pack/FBX/FirstAidKit.fbx");
        var render=typeof(Chapter01RevisionUI).GetMethod("RenderIcon",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
        string icon="Assets/_Project/UI/Chapter02Approved/Revision/Icon_FirstAidKit.png";render.Invoke(null,new object[]{model,icon});AssetDatabase.ImportAsset(icon);
        var importer=(TextureImporter)AssetImporter.GetAtPath(icon);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.maxTextureSize=256;importer.SaveAndReimport();definition.icon=AssetDatabase.LoadAssetAtPath<Sprite>(icon);EditorUtility.SetDirty(definition);
        r.checks.Add("Inventory I crafting, 12 icon slots, FirstAidKit source icon, display name updated; item ID/recipe/heal unchanged.");
    }

    static void ScatterIngredients(Scene s,Report r)
    {
        var sources=All<ItemPickup>(s);var leaf=sources.First(p=>new SerializedObject(p).FindProperty("itemId").stringValue==InventoryService.LaCam);var mushroom=sources.First(p=>new SerializedObject(p).FindProperty("itemId").stringValue==InventoryService.LinhChi);
        var positions=new[]{new Vector3(4,0,4.7f),new Vector3(20,9,-2),new Vector3(23,9,-2),new Vector3(42,13,20),new Vector3(10,18,25),new Vector3(9,18,27),new Vector3(7,18,26),new Vector3(-8,18,34),new Vector3(-12,18,33)};
        string[] ids={"la_cam_03","la_cam_04","linh_chi_03","la_cam_05","la_cam_06","linh_chi_04","linh_chi_05","la_cam_07","linh_chi_06"};
        for(int i=0;i<ids.Length;i++)
        {
            if(!NavMesh.SamplePosition(positions[i],out var hit,3f,NavMesh.AllAreas))throw new InvalidOperationException("No walkable ground for "+ids[i]);
            var source=ids[i].StartsWith("la_cam")?leaf:mushroom;var clone=UnityEngine.Object.Instantiate(source.gameObject,source.transform.parent);clone.name="Pickup_c2_"+ids[i];clone.transform.position=hit.position+Vector3.up*.35f;
            BuilderUtil.Set(clone.GetComponent<ItemPickup>(),"pickupId","c2_pickup_"+ids[i]);
            r.checks.Add("Unique persistent ingredient on sampled NavMesh: "+ids[i]+" @ "+hit.position);
        }
        r.notes.Add("P1/P2/P3/P4/P5: 3/2/2/3/2 ingredients in total, six leaves + six mushrooms. Old pickup IDs preserved; nine additive IDs registered.");
    }

    static void InstallDoubleGate(Scene s,Report r)
    {
        var requirement=All<RequirementDoor>(s).Single();var door=Ref<GameObject>(requirement,"door");
        var old=door.transform.Find("VIS_C2_Art");if(old)old.gameObject.SetActive(false);
        var renderer=door.GetComponent<Renderer>();if(renderer)renderer.enabled=false;
        // Door root is a scaled blockout. Neutralize the new visual container in local axes.
        var container=Group("VIS_DoubleGate",door.transform);container.localScale=new Vector3(1/door.transform.localScale.x,1/door.transform.localScale.y,1/door.transform.localScale.z);
        var leaves=new Transform[2];
        for(int i=0;i<2;i++)
        {
            leaves[i]=Group(i==0?"Leaf_Left":"Leaf_Right",container);
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"/Gate/Gate_Leaf_"+(i==0?"Left":"Right")+".fbx");
            var g=(GameObject)PrefabUtility.InstantiatePrefab(asset);g.transform.SetParent(leaves[i],false);g.transform.localScale=new Vector3(3/2.52263f,4/2.96938f,1);g.transform.localPosition=new Vector3(0,-2,0);
            var bounds=g.GetComponentsInChildren<Renderer>(true).First().bounds;g.transform.localScale*=4f/bounds.size.y;
            foreach(var rr in g.GetComponentsInChildren<Renderer>(true))rr.sharedMaterial=RockMat;
            foreach(var t in g.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;
        }
        var gate=door.AddComponent<DoubleLeafGate>();BuilderUtil.Set(gate,"leftLeaf",leaves[0]);BuilderUtil.Set(gate,"rightLeaf",leaves[1]);BuilderUtil.Set(gate,"blocker",door.GetComponent<Collider>());BuilderUtil.Set(gate,"duration",2.8f);BuilderUtil.Set(gate,"travel",1.65f);
        r.checks.Add("C2 existing progression gate: two Ruins-derived leaves slide apart over 2.8s; original blocker/requirements/save checkpoint retained.");
    }

    static void InstallFinalAltar(Scene s,Report r)
    {
        var altar=All<RelicAltar>(s).Single();var old=altar.transform.Find("VIS_C2_AltarBase");if(old)old.gameObject.SetActive(false);
        var baseBlock=altar.transform.Find("Base");if(baseBlock){var rr=baseBlock.GetComponent<Renderer>();if(rr)rr.enabled=false;}
        var root=Group("VIS_C1Style_FinalAltar",altar.transform);
        var model=Chapter01CompletionArt.Model("Assets/_Project/Art/Chapter01Revision/Models/Pedestal_A24.fbx","C1_Carved_Altar",root,altar.transform.position,1.2f,0,RockMat);
        r.checks.Add("C1 carved pedestal A24 reused at existing C2 restoration altar; boss/fragment/restoration/quiz references unchanged.");
    }

    public static void ValidateUserRevision() => Run("user_revision_validate",ValidateUserRevision);
    static void ValidateUserRevision(Scene s,Report r)
    {
        Check(r,All<LoreStele>(s).Length==5,"Five lore roots retained");
        Check(r,All<Transform>(s).Count(t=>t.name=="VIS_ChuaHienStele")==5,"Five source stele visuals");
        Check(r,All<ItemPickup>(s).Length==12,"Twelve herb pickups");
        var ids=All<ItemPickup>(s).Select(p=>new SerializedObject(p).FindProperty("pickupId").stringValue).ToArray();
        Check(r,ids.Distinct().Count()==12&&ids.All(id=>WorldIds.IsKnown(StateSet.Pickups,id)),"All herb IDs unique and registered");
        Check(r,Ref<Button>(All<InventoryPanel>(s).Single(),"craftPotionButton"),"Inventory crafting button wired");
        Check(r,All<DoubleLeafGate>(s).Length==1,"One animated double gate");
        Check(r,All<WindColumn>(s).Length==7,"Seven wind columns retained pending visual approval");
        Check(r,All<RelicAltar>(s).Length==1,"Existing final altar retained");
        Check(r,All<Transform>(s).All(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0),"No missing scripts");
    }
}
