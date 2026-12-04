using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Targeted response to the user's C2 lantern/gate/herb/pedestal feedback.
public static class Chapter02ArtFeedbackSetup
{
    const string ScenePath="Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    const string Art="Assets/_Project/Art/Chapter02Approved/Feedback";
    const string Ruins="Assets/_Project/Art/Vendor/Imported/A10 - Ultimate Modular Ruins Pack/FBX/";
    const string Drum="Assets/_Project/Art/DongSonDrum/Source/source/TrongDongDongSonArt.fbx";
    [Serializable]class Report {public List<string> checks=new List<string>(),failures=new List<string>(),notes=new List<string>();}
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static T Ref<T>(UnityEngine.Object o,string field)where T:UnityEngine.Object=>(T)new SerializedObject(o).FindProperty(field).objectReferenceValue;
    static string Text(UnityEngine.Object o,string field)=>new SerializedObject(o).FindProperty(field).stringValue;
    static Transform WorldGroup(string name,Transform parent,Vector3 position,float yaw=0)
    {
        var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.position=position;g.transform.rotation=Quaternion.Euler(0,yaw,0);
        var scale=parent?parent.lossyScale:Vector3.one;g.transform.localScale=new Vector3(1/scale.x,1/scale.y,1/scale.z);g.layer=2;return g.transform;
    }
    static Bounds BoundsIn(Transform space,GameObject root)
    {
        bool any=false;Bounds bounds=default;
        foreach(var rr in root.GetComponentsInChildren<Renderer>(true).Where(r=>!(r is ParticleSystemRenderer)&&!(r is LineRenderer)))
        {
            var b=rr.bounds;
            for(int i=0;i<8;i++){var p=space.InverseTransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));if(!any){bounds=new Bounds(p,Vector3.zero);any=true;}else bounds.Encapsulate(p);}
        }
        if(!any)throw new InvalidOperationException("No mesh geometry: "+root.name);return bounds;
    }
    static void Fit(Transform space,Transform scalable,Vector3 size,Vector3 center)
    {
        var b=BoundsIn(space,scalable.gameObject);scalable.localScale=Vector3.Scale(scalable.localScale,new Vector3(size.x/Mathf.Max(.001f,b.size.x),size.y/Mathf.Max(.001f,b.size.y),size.z/Mathf.Max(.001f,b.size.z)));
        b=BoundsIn(space,scalable.gameObject);scalable.position+=space.TransformVector(center-b.center);
    }
    static GameObject Model(string asset,string name,Transform parent,Vector3 foot,Vector3 size,Material material,float yaw=0)
    {
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(asset);if(!source)throw new InvalidOperationException("Missing existing model: "+asset);
        var root=WorldGroup(name,parent,foot);var fit=new GameObject("Fit").transform;fit.SetParent(root,false);
        var model=(GameObject)PrefabUtility.InstantiatePrefab(source);model.transform.SetParent(fit,false);model.transform.localRotation=Quaternion.Euler(0,yaw,0)*model.transform.localRotation;
        if(material)foreach(var rr in model.GetComponentsInChildren<Renderer>(true))rr.sharedMaterials=rr.sharedMaterials.Select(_=>material).ToArray();
        Fit(root,fit,size,new Vector3(0,size.y*.5f,0));
        foreach(var c in model.GetComponentsInChildren<Collider>(true))c.enabled=false;
        foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;
        return root.gameObject;
    }
    static Material Mat(string name,Color color,float metallic=0,float smoothness=.25f)
    {
        string path="Assets/_Project/Materials/Chapter02Approved/Feedback/" + name + ".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
        m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",smoothness);AssetDatabase.CreateAsset(m,path);return m;
    }
    static Material Load(string path)=>AssetDatabase.LoadAssetAtPath<Material>(path);
    static void Hide(Transform root){if(root)root.gameObject.SetActive(false);}
    static Transform Lotus(Transform parent,Vector3 center,float scale,Transform actor=null)
    {
        var root=WorldGroup(actor?"VIS_LotusLantern_C2":"VIS_Checkpoint_Lotus",parent,center);root.localScale*=scale;
        Model(Art+"/LotusSource/MC_10003.fbx","VIS_Lotus_A21",root,center-Vector3.up*.12f,new Vector3(.30f,.32f,.30f),Load("Assets/_Project/Materials/Chapter02Approved/Feedback/LotusSource/A21_Lotus_URP.mat"));
        var handle=new GameObject("Bronze_Handle",typeof(LineRenderer));handle.transform.SetParent(root,false);var line=handle.GetComponent<LineRenderer>();line.sharedMaterial=Mat("Lantern_Handle_Bronze",new Color(.30f,.16f,.06f),.55f,.15f);line.useWorldSpace=false;line.widthMultiplier=.006f;line.positionCount=25;
        for(int i=0;i<25;i++){float a=i*Mathf.PI/24;line.SetPosition(i,new Vector3(Mathf.Cos(a)*.32f,.72f+Mathf.Sin(a)*.30f,0));}
        if(actor)BuilderUtil.Set(root.gameObject.AddComponent<LotusLanternVisual>(),"actor",actor);
        foreach(var t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;return root;
    }
    static Material DrumMaterial()
    {
        string path="Assets/_Project/Materials/Chapter02Approved/Feedback/DongSon_Altar_1K.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material)return material;
        var original=Load("Assets/_Project/Materials/DongSonDrum/DongSon_EngravedBronze.mat");material=new Material(original){name="DongSon_Altar_1K"};
        var rt=RenderTexture.GetTemporary(1024,1024,0);var previous=RenderTexture.active;var tex=new Texture2D(1024,1024,TextureFormat.RGB24,false);
        try{Graphics.Blit(original.GetTexture("_BaseMap"),rt);RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1024,1024),0,0);tex.Apply();File.WriteAllBytes(Art+"/DongSon_Altar_Base_1K.png",tex.EncodeToPNG());}
        finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(tex);}
        AssetDatabase.ImportAsset(Art+"/DongSon_Altar_Base_1K.png");material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/DongSon_Altar_Base_1K.png"));material.SetTexture("_BumpMap",null);material.SetTexture("_MetallicGlossMap",null);material.DisableKeyword("_NORMALMAP");material.DisableKeyword("_METALLICSPECGLOSSMAP");material.SetFloat("_Metallic",.55f);material.SetFloat("_Smoothness",.26f);AssetDatabase.CreateAsset(material,path);return material;
    }
    static Transform Altar(Transform parent,string name,Vector3 foot,float width,float height,Material stone,Material drum)
    {
        var root=WorldGroup(name,parent,foot);
        Model(Ruins+"Floor_Standard_Half.fbx","Stepped_Stone_Foot",root,foot,new Vector3(width,.12f,width),stone);
        Model(Ruins+"Column_Square.fbx","Carved_Stone_Core",root,foot+Vector3.up*.12f,new Vector3(width*.62f,height-.30f,width*.62f),stone);
        Model(Drum,"DongSon_Sun_Crown",root,foot+Vector3.up*(height-.18f),new Vector3(width*.96f,.18f,width*.96f),drum);
        return root;
    }
    static void Lanterns(Scene s,Report report)
    {
        var lantern=All<LanternController>(s).Single();var visual=Ref<GameObject>(lantern,"lanternVisual");
        foreach(var rr in visual.GetComponentsInChildren<Renderer>(true))rr.enabled=false;
        Lotus(visual.transform,visual.transform.position-Vector3.up*.22f,.22f,lantern.transform);
        var point=visual.transform.Find("LanternLight")?.GetComponent<Light>();if(point&&point.type==LightType.Point)point.intensity=Mathf.Min(point.intensity,.65f);
        foreach(var cp in All<CheckpointAltar>(s))
        {
            var bowl=cp.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="Resting_Lantern_Bowl");if(!bowl)continue;
            var center=bowl.position;Hide(bowl);Lotus(cp.transform,center+Vector3.up*.08f,.3f);
        }
        report.checks.Add("Existing A21 lotus lantern source reused on the original hand anchor and checkpoint bowls; lantern controller, lights, An model/rig and energy refs retained.");
    }
    static void Herbs(Scene s,Report report)
    {
        var leaf=Mat("LaCam_BroadLeaf",new Color(.38f,.57f,.24f),0,.2f);leaf.SetFloat("_Cull",0);
        GameObject iconSource=null;
        foreach(var pickup in All<ItemPickup>(s).Where(p=>Text(p,"itemId")==InventoryService.LaCam))
        {
            string id=Text(pickup,"pickupId");
            if(id=="c2_pickup_la_cam_01"||id=="c2_pickup_la_cam_03")
            {
                var target=id.EndsWith("01")?new Vector3(-3.4f,0,-2.5f):new Vector3(3.8f,0,-2.5f);
                if(!NavMesh.SamplePosition(target,out var hit,1.2f,NavMesh.AllAreas))throw new InvalidOperationException("No accessible herb ground: "+id);pickup.transform.position=hit.position+Vector3.up*.35f;
            }
            Hide(pickup.transform.Find("VIS_C2_Art"));var foot=pickup.transform.position-Vector3.up*.35f;
            var model=Model("Assets/_Project/Art/Vendor/Imported/A11 - Ultimate Stylized Nature Pack/FBX/Plant_2.fbx","VIS_LaCam_BroadLeaf",pickup.transform,foot,new Vector3(.58f,.68f,.58f),leaf,25);
            iconSource=model;report.checks.Add("Visible broad-leaf herb, original pickup/item ID: "+id);
        }
        var catalog=new SerializedObject(All<InventoryService>(s).Single()).FindProperty("catalog");
        var definition=Enumerable.Range(0,catalog.arraySize).Select(i=>(ItemDefinition)catalog.GetArrayElementAtIndex(i).objectReferenceValue).Single(d=>d&&d.itemId==InventoryService.LaCam);
        string icon="Assets/_Project/UI/Chapter02Approved/Feedback/Icon_LaCam.png";typeof(Chapter01RevisionUI).GetMethod("RenderIcon",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{iconSource,icon});
        var importer=(TextureImporter)AssetImporter.GetAtPath(icon);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.maxTextureSize=256;importer.SaveAndReimport();definition.icon=AssetDatabase.LoadAssetAtPath<Sprite>(icon);EditorUtility.SetDirty(definition);
        report.notes.Add("Six leaf/six mushroom pickups remain. Two P1 leaf positions moved onto the approach route; other pickup IDs, colliders and counts unchanged. Leaf appearance is a stylized collectible, not botanical reconstruction.");
    }
    static void Gates(Scene s,Report report)
    {
        var requirement=All<RequirementDoor>(s).Single();var door=Ref<GameObject>(requirement,"door");var gate=door.GetComponent<DoubleLeafGate>();
        var left=Ref<Transform>(gate,"leftLeaf");var right=Ref<Transform>(gate,"rightLeaf");
        for(int i=0;i<2;i++)
        {
            var hinge=i==0?left:right;hinge.localPosition=Vector3.zero;hinge.localRotation=Quaternion.identity;
            var model=hinge.GetChild(0);Fit(hinge,model,new Vector3(1.6f,4,.22f),new Vector3(i==0?.8f:-.8f,0,0));hinge.localPosition=new Vector3(i==0?-1.6f:1.6f,0,0);
            var rr=model.GetComponentsInChildren<Renderer>(true);foreach(var r in rr)PrefabUtility.RecordPrefabInstancePropertyModifications(r);PrefabUtility.RecordPrefabInstancePropertyModifications(model);
        }
        BuilderUtil.Set(gate,"swingInward",true);BuilderUtil.Set(gate,"inwardAngle",95f);
        var arena=All<ArenaGate>(s).Single();var barrier=Ref<GameObject>(arena,"gateBehind");
        foreach(var r in barrier.GetComponentsInChildren<Renderer>(true))r.enabled=false;
        BuilderUtil.Set(arena,"doorPresentation",gate);
        var exit=All<ChapterExit>(s).Single();var portal=Ref<GameObject>(exit,"portalVisual");Hide(portal.transform.Find("VIS_C2_Art"));
        var stone=Load("Assets/_Project/Materials/Chapter02Approved/Environment/Limestone_Pale.mat");
        var frame=Model(Ruins+"Arch_Round_RoundColumn.fbx","VIS_ExitGate_Aligned",portal.transform,exit.transform.position+Vector3.up*.025f,new Vector3(2.8f,3,.5f),stone);
        report.checks.Add("Entry leaves fitted to 3.2m opening with outer hinge pivots; 95-degree inward swing replaces side translation.");
        report.checks.Add("Arena keeps its original blocker/trigger/boss refs, hides purple blockout mesh and closes the same carved doors while locked.");
        report.checks.Add("Symmetric A10 round arch grounded and fitted around the unchanged ChapterExit root/collider; portal visibility and chapter requirements retained.");
    }
    static void Pedestals(Scene s,Transform persistent,Report report)
    {
        var stone=Load("Assets/_Project/Materials/Chapter02Approved/Environment/Limestone_Pale.mat");var drum=DrumMaterial();
        foreach(var pedestal in All<QuizPedestal>(s))
        {
            Hide(pedestal.transform.Find("VIS_C2_Art"));Hide(pedestal.transform.Find("Feather_Inlay"));
            Altar(pedestal.transform,"VIS_Feather_RitualAltar",pedestal.transform.position+Vector3.up*.025f,1.15f,1.02f,stone,drum);
            if(pedestal.name=="QuizPedestal_C2_P4")
            {
                var closed=Ref<GameObject>(pedestal,"closedVisual");var kit=closed.transform.Find("VIS_FirstAidKit_RewardPreview");
                if(kit){var trayFoot=pedestal.transform.position+new Vector3(0,.025f,.8f);Model(Ruins+"Floor_Standard_Half.fbx","VIS_Reward_SideTray",closed.transform,trayFoot,new Vector3(.52f,.1f,.42f),stone);kit.position=trayFoot+Vector3.up*.10f;}
            }
            report.checks.Add("Stepped carved stone pedestal and Dong Son sun crown: "+pedestal.name);
        }
        var ability=All<AbilityPickup>(s).Single();var foot=new Vector3(ability.transform.position.x,.025f,ability.transform.position.z);
        Altar(persistent,"VIS_AbilityFeather_PersistentAltar",foot,1.02f,.78f,stone,drum);
        var altar=All<RelicAltar>(s).Single();Hide(altar.transform.Find("VIS_C1Style_FinalAltar"));Hide(altar.transform.Find("VIS_C2_AltarBase"));
        Altar(altar.transform,"VIS_Final_RitualAltar",altar.transform.position+Vector3.up*.025f,1.45f,1.08f,stone,drum);
        report.checks.Add("First feather altar persists after ability collection; final restoration altar uses the same visual language without changing rewards, quiz or restoration refs.");
    }
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Apply Art Feedback")]
    public static void Apply()
    {
        var scene=SceneManager.GetActiveScene();if(scene.path!=ScenePath||scene.isDirty||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new InvalidOperationException("Clean stopped C2 without Prefab Stage required.");
        if(All<Transform>(scene).Any(t=>t.name=="ENV_C2_ArtFeedback"))throw new InvalidOperationException("Feedback pass already installed.");
        var report=new Report();var stable=All<MonoBehaviour>(scene).Where(c=>c is ItemPickup||c is LanternController||c is RequirementDoor||c is ChapterExit||c is QuizPedestal||c is RelicAltar).ToDictionary(c=>c,c=>JsonUtility.ToJson(c));
        Directory.CreateDirectory("SourceAssets/SceneBackups/C2Approved/BeforeArtFeedback");File.Copy(ScenePath,"SourceAssets/SceneBackups/C2Approved/BeforeArtFeedback/03_GiengTroiChimLac.unity",true);
        Chapter01CompletionArt.Folder(Art);
        try
        {
            var world=All<Transform>(scene).Single(t=>t.name=="ENV_C2_ApprovedWorld");var persistent=WorldGroup("ENV_C2_ArtFeedback",world,Vector3.zero);
            Lanterns(scene,report);Herbs(scene,report);Gates(scene,report);Pedestals(scene,persistent,report);
            if(stable.Any(p=>p.Value!=JsonUtility.ToJson(p.Key)))throw new InvalidOperationException("A gameplay contract changed during visual work.");
            report.checks.Add("Item IDs, lantern/focus refs, progression door requirements, exit, quiz rewards and final altar contracts retained.");
            foreach(var c in All<Component>(scene))if(c&&PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();report.checks.Add("Saved only assigned C2 scene.");
        }
        catch(Exception e){report.failures.Add(e.ToString());throw;}
        finally{File.WriteAllText("docs/reports/C2_ArtFeedback_2026-11-08.json",JsonUtility.ToJson(report,true));}
    }
}
