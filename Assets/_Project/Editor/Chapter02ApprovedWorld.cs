using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Focused authoring of the approved C2 layout. Never calls the legacy chapter builders.
public static partial class Chapter02ApprovedWorld
{
    const string ScenePath = "Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    const string Art = "Assets/_Project/Art/Chapter02Approved";
    const string ReportDir = "docs/reports";
    const string Cave = "Assets/_Project/Art/Vendor/Imported/A09 - Mines and Cave Set/MInesAndCaveSet/prefabs/Wall/";
    const string Nature = "Assets/_Project/Art/Vendor/Imported/A11 - Ultimate Stylized Nature Pack/FBX/";
    const string C1 = "Assets/_Project/Materials/Chapter01Expanded/";
    static readonly string[] RoomNames = {"Room_P1_DayGieng", "Room_P2_VachGio", "Room_P3_NhaSan", "Room_P4_CauMay", "Room_P5_DinhTo"};
    static readonly string[] ZoneNames = {"P1_DayGiengGio", "P2_VachGio", "P3_NhaSanDaTreo", "P4_CauMayGay", "P5_DinhToChim"};
    static readonly Vector3[] OldOrigins = {Vector3.zero, new Vector3(5,0,16), new Vector3(5,0,31), new Vector3(5,0,38), new Vector3(5,0,38)};
    static readonly Vector3[] NewOrigins = {Vector3.zero, new Vector3(22,0,-5), new Vector3(37.75f,0,18), new Vector3(37.75f,0,29), new Vector3(37.75f,0,29)};
    static readonly float[] Yaws = {90,90,0,-90,-90};
    [Serializable] class Entry { public string objectId, name, type, values; public Vector3 position; }
    [Serializable] class Report
    {
        public string action, scene, date="2026-11-08";
        public List<string> checks=new List<string>(), failures=new List<string>(), notes=new List<string>();
        public List<Entry> gameplay=new List<Entry>();
    }
    static T[] All<T>(Scene s) where T:Component => s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static Transform Find(Scene s,string n) => All<Transform>(s).Single(t=>t.name==n);
    static T Ref<T>(UnityEngine.Object o,string field) where T:UnityEngine.Object => Chapter01RevisionSetup.Ref<T>(o,field);
    static Quaternion Turn(int zone) => Quaternion.Euler(0,Yaws[zone],0);
    public static Vector3 Map(int zone,Vector3 p) => NewOrigins[zone]+Turn(zone)*(p-OldOrigins[zone]);
    static int Zone(Vector3 p) => p.z<9.5f?0:p.z<24?1:p.z<38?2:p.z<73.5f?3:4;
    static Transform Group(string name,Transform parent)
    {var g=new GameObject(name);g.transform.SetParent(parent,false);return g.transform;}
    static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>(C1+name+".mat");
    static Material RockMat => Load("Limestone_Moss");

    [MenuItem("Tools/Son Doong/Chapter 02 Approved/01 Record Baseline")]
    public static void Baseline() => Run("baseline",(s,r)=>Snapshot(s,r));
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/02 Apply Ring Layout")]
    public static void Layout() => Run("layout",ApplyLayout);
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/03 Dress P1")]
    public static void P1() => Run("p1",(s,r)=>Dress(s,0,r));
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/04 Dress P2")]
    public static void P2() => Run("p2",(s,r)=>Dress(s,1,r));
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/05 Dress P3")]
    public static void P3() => Run("p3",(s,r)=>Dress(s,2,r));
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/06 Dress P4")]
    public static void P4() => Run("p4",(s,r)=>Dress(s,3,r));
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/07 Dress P5")]
    public static void P5() => Run("p5",(s,r)=>Dress(s,4,r));
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/08 Validate and Capture")]
    public static void Validate() => Run("validate",(s,r)=>{Inspect(s,r);Capture(s,r);});
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Refine Cave Roof and Stone")]
    public static void Refine() => Run("refine",RefineCave);
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Refine Grounding and Vistas")]
    public static void Grounding() => Run("grounding",(s,r)=>
    {
        int grounded=0,retired=0;
        var propNames=new[]{"Distant_Canopy","Canopy_Above_Well","Skylight_Tree","Moss_Fern_Cluster","Cave_Groundcover","Grounded_Grass","Bush_At_Rock_Foot","Well_Rim_Rock"};
        foreach(var t in All<Transform>(s).Where(t=>propNames.Contains(t.name)&&t.gameObject.activeInHierarchy))
        {
            if(Physics.Raycast(t.position+Vector3.up*.22f,Vector3.down,out var hit,.7f,1<<3,QueryTriggerInteraction.Ignore))
            {var p=t.position;p.y=hit.point.y;t.position=p;grounded++;}
            else {t.gameObject.SetActive(false);retired++;}
        }
        foreach(var t in All<Transform>(s).Where(t=>t.name.StartsWith("Wall_P1_")||t.name.StartsWith("Wall_P2_")||t.name.StartsWith("Wall_P3_")))
        {
            var collider=t.GetComponent<BoxCollider>();if(!collider)continue;
            float top=t.name.StartsWith("Wall_P1_")?10:t.name.StartsWith("Wall_P2_")?18:23;
            if(collider.bounds.max.y>top+.01f)LowerWall(s,t.name,Mathf.Max(top,collider.bounds.min.y+.5f));
        }
        foreach(var t in Find(s,"ENV_C2_ApprovedWorld").GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Natural_Stalactite"&&t.gameObject.activeSelf))
        {var scale=t.localScale;scale.x=scale.z=Mathf.Max(scale.x,scale.y*.13f);t.localScale=scale;t.GetComponent<LODGroup>().RecalculateBounds();}
        Physics.SyncTransforms();Bake(s);
        r.checks.Add(grounded+" plant/edge props grounded; "+retired+" unsupported legacy props retired.");
        r.checks.Add("P1/P2/P3 walls lowered above their landing heights to expose the cavern skyline without a traversable shortcut.");
        r.checks.Add("Stalactite roots broadened to natural mass proportions; NavMesh rebuilt in the same asset.");
    });
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Repair P3 Bridge Entry")]
    public static void RepairBridgeEntry() => Run("bridge_entry",(s,r)=>
    {
        var rail=Find(s,"Rail_L_1");
        var p=rail.localPosition;p.z=44;rail.localPosition=p;
        var scale=rail.localScale;scale.z=8;rail.localScale=scale;
        Physics.SyncTransforms();Bake(s);
        r.checks.Add("First near-side rail starts at original bridge Z40, leaving a 2m entry opening aligned with the P3 turning shelf.");
        r.checks.Add("Other bridge rails, both gaps, enemy ledges and IDs retained; same NavMesh asset rebuilt.");
    });
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/09 Play Mode Smoke")]
    public static void PlaySmoke()
    {
        var s=SceneManager.GetActiveScene();
        if(s.path!=ScenePath||s.isDirty||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Clean C2 alone in Edit Mode is required.");
        SessionState.SetBool("SonDoong.C2ApprovedProbe",true);
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        EditorApplication.isPaused=false;EditorApplication.EnterPlaymode();
    }
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Inspect Unsaved Copy")]
    public static void InspectUnsavedCopy()
    {
        var s=SceneManager.GetActiveScene();
        if(s.path!=ScenePath||EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Assigned C2 in Edit Mode required.");
        Directory.CreateDirectory("SourceAssets/SceneBackups/C2Approved");
        string path=Path.GetFullPath("SourceAssets/SceneBackups/C2Approved/C2_unsaved_diagnostic_2026-11-08.unity");
        if(!EditorSceneManager.SaveScene(s,path,true))throw new InvalidOperationException("Could not preserve a diagnostic copy.");
        Debug.Log("Preserved unsaved C2 as a copy; original scene and dirty state retained: "+path);
    }

    static void Run(string action,Action<Scene,Report> work)
    {
        var r=new Report{action=action,scene=ScenePath};
        try
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)
                throw new InvalidOperationException("Editor must be stopped and compiled.");
            if(PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new InvalidOperationException("Close the Prefab Stage before authoring C2.");
            var s=SceneManager.GetActiveScene();
            if(s.path!=ScenePath||SceneManager.sceneCount!=1)throw new InvalidOperationException("Only the assigned C2 scene must be open and active.");
            if(s.isDirty)throw new InvalidOperationException("C2 has unsaved changes; preserve them before this authoring step.");
            work(s,r);
            if(action!="baseline"&&action!="validate")
            {
                foreach(var c in All<Component>(s))if(c&&PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);
                EditorSceneManager.MarkSceneDirty(s);
                EditorSceneManager.SaveScene(s);
                AssetDatabase.SaveAssets();
                r.checks.Add("Saved only "+s.path);
            }
        }
        catch(Exception e){r.failures.Add(e.ToString());}
        Directory.CreateDirectory(ReportDir);
        File.WriteAllText(ReportDir+"/C2_Approved_"+action+"_2026-11-08.json",JsonUtility.ToJson(r,true));
        Debug.Log("C2 approved "+action+": "+r.checks.Count+" checks, "+r.failures.Count+" failures. See docs/reports.");
    }
    static void Snapshot(Scene s,Report r)
    {
        foreach(var c in All<MonoBehaviour>(s).Where(c=>c&&!(c is Chapter02Atmosphere)))
        {
            var values=new List<string>();var so=new SerializedObject(c);var p=so.GetIterator();
            while(p.Next(true))
            {
                if(p.propertyType==SerializedPropertyType.String)values.Add(p.propertyPath+"="+p.stringValue);
                if(p.propertyType==SerializedPropertyType.ObjectReference&&p.objectReferenceValue)
                    values.Add(p.propertyPath+"="+GlobalObjectId.GetGlobalObjectIdSlow(p.objectReferenceValue));
            }
            r.gameplay.Add(new Entry{objectId=GlobalObjectId.GetGlobalObjectIdSlow(c).ToString(),name=c.name,type=c.GetType().Name,position=c.transform.position,values=string.Join("\n",values)});
        }
        r.notes.Add("Roots="+string.Join(",",s.GetRootGameObjects().Select(g=>g.name)));
        r.notes.Add("NavMesh="+AssetDatabase.GetAssetPath(All<NavMeshSurface>(s).Single().navMeshData));
        foreach(var cp in All<MonoBehaviour>(s).OfType<ICheckpoint>())r.notes.Add(cp.CheckpointId+" spawn="+cp.SpawnPoint.position);
        r.checks.Add("Recorded legacy gameplay IDs and object references before any spatial change.");
    }
    static void Move(Transform t,int zone)
    {Undo.RecordObject(t,"C2 approved layout");t.SetPositionAndRotation(Map(zone,t.position),Turn(zone)*t.rotation);}
    static void ApplyLayout(Scene s,Report r)
    {
        var world=Find(s,"World_Geometry");
        if(world.Find("ENV_C2_ApprovedWorld"))throw new InvalidOperationException("Approved layout is already installed.");
        if(!File.Exists(ReportDir+"/C2_Approved_baseline_2026-11-08.json"))throw new InvalidOperationException("Record baseline first.");
        for(int i=0;i<5;i++)Move(Find(s,RoomNames[i]),i);
        foreach(var art in world.Cast<Transform>().Where(t=>t.name.StartsWith("ART_C2_")).ToArray())
        {
            foreach(Transform child in art)
            {
                if(child.name=="Distant_Cliff"||child.name=="Nest_Outer_Cliff") {child.gameObject.SetActive(false);continue;}
                int z=art.name=="ART_C2_Arena"?4:Zone(child.position);
                Move(child,z);
            }
        }
        var gameplay=Find(s,"Gameplay");
        foreach(Transform child in gameplay)
        {
            if(child.name=="PrototypeRig")continue;
            if(child.name=="LoreSteles") {foreach(Transform stele in child)Move(stele,Zone(stele.position));continue;}
            if(child.name=="Enemies") {Move(child,3);continue;}
            Move(child,Zone(child.position));
        }
        var player=All<PlayerMotor>(s).Single();Move(player.transform,0);
        foreach(var camera in All<Unity.Cinemachine.CinemachineCamera>(s))Move(camera.transform,0);
        foreach(var camera in All<Camera>(s).Where(c=>!c.GetComponent<Unity.Cinemachine.CinemachineCamera>()))Move(camera.transform,0);
        foreach(Transform child in Find(s,"Lighting"))if(!child.GetComponent<Light>()||child.GetComponent<Light>().type!=LightType.Directional)Move(child,Zone(child.position));
        var kill=All<KillZone>(s).Single();kill.transform.position=new Vector3(14,-10,12);kill.transform.rotation=Quaternion.identity;kill.transform.localScale=Vector3.one;
        var hazard=kill.GetComponent<BoxCollider>();hazard.center=Vector3.zero;hazard.size=new Vector3(145,4,125);
        var root=Group("ENV_C2_ApprovedWorld",world);
        var links=Group("Connections",root);
        Floor(links,"P1_P2_LimestoneShelf",new Vector3(13,4.5f,-5),new Vector3(6.2f,1,3.4f));
        Rail(links,new Vector3(13,5.6f,-6.72f),new Vector3(6.3f,1.2f,.3f));
        Rail(links,new Vector3(13,5.6f,-3.28f),new Vector3(6.3f,1.2f,.3f));
        Floor(links,"P2_P3_EastShelf",new Vector3(36.25f,12.5f,-9.25f),new Vector3(11.7f,1,3.4f));
        Floor(links,"P2_P3_NorthShelf",new Vector3(42,12.5f,.875f),new Vector3(3.4f,1,23.65f));
        Rail(links,new Vector3(36.2f,13.6f,-10.97f),new Vector3(11.9f,1.2f,.3f));
        Rail(links,new Vector3(35.35f,13.6f,-7.53f),new Vector3(9.9f,1.2f,.3f));
        Rail(links,new Vector3(43.72f,13.6f,.8f),new Vector3(.3f,1.2f,23.8f));
        Rail(links,new Vector3(40.28f,13.6f,2.7f),new Vector3(.3f,1.2f,19.8f));
        Floor(links,"P3_P4_NorthTurn",new Vector3(37.75f,17.5f,27),new Vector3(4,1,4.2f));
        Rail(links,new Vector3(39.9f,18.6f,27.2f),new Vector3(.3f,1.2f,4.5f));
        Rail(links,new Vector3(37.75f,18.6f,31.2f),new Vector3(4.5f,1.2f,.3f));
        // Open the inner faces toward the sinkhole; the rock parapets still block walking off the route.
        LowerWall(s,"Wall_P1_West",2.0f);
        LowerWall(s,"Wall_P2_West",7.0f);
        LowerWall(s,"Wall_P3_West",15.0f);
        var atmosphere=All<Chapter02Atmosphere>(s).Single();
        var anchors=new[]{Map(0,new Vector3(0,0,0)),Map(1,new Vector3(5,5,16)),Map(2,new Vector3(5,13,31)),Map(3,new Vector3(5,18,55)),Map(4,new Vector3(5,18,82))};
        BuilderUtil.Set(atmosphere,"zoneAnchors",anchors);
        BuilderUtil.Set(atmosphere,"useSpatialZones",true);
        BuilderUtil.Set(atmosphere,"zoneMin",new[]{new Vector3(-12,0,-12),new Vector3(15,0,-12),new Vector3(29.5f,0,10),new Vector3(3.7f,0,24.8f),new Vector3(-17,0,18)});
        BuilderUtil.Set(atmosphere,"zoneMax",new[]{new Vector3(15,0,12),new Vector3(46,0,10),new Vector3(46,0,25),new Vector3(40,0,33.5f),new Vector3(3.7f,0,40)});
        Physics.SyncTransforms();Bake(s);
        r.checks.Add("Five legacy rooms, gameplay roots, patrol points, checkpoints and boss references moved with rigid XZ transforms.");
        r.checks.Add("Three connecting shelves and expanded KillZone cover the ring route.");
        r.notes.Add("P1 origin=(0,0), P2=(22,-5), P3=(37.75,18), bridge west along Z29, arena=(-6.25,29). Elevations and both 1.5m bridge gaps retained.");
    }
    static void LowerWall(Scene s,string name,float top)
    {
        var t=Find(s,name);var c=t.GetComponent<BoxCollider>();var b=c.bounds;float bottom=b.min.y;
        var scale=t.localScale;scale.y*= (top-bottom)/b.size.y;t.localScale=scale;
        var p=t.position;p.y=(top+bottom)*.5f;t.position=p;
    }
    static GameObject Floor(Transform p,string name,Vector3 center,Vector3 size)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.layer=3;g.transform.SetParent(p,false);g.transform.position=center;g.transform.localScale=size;
        g.GetComponent<Renderer>().sharedMaterial=Load("Worn_Path_Stone");g.isStatic=true;return g;
    }
    static void Rail(Transform p,Vector3 center,Vector3 size) => Floor(p,"Natural_Rock_Edge",center,size).GetComponent<Renderer>().sharedMaterial=RockMat;
    static void Bake(Scene s)
    {
        var nav=All<NavMeshSurface>(s).Single();var old=nav.navMeshData;
        nav.collectObjects=CollectObjects.Children;nav.useGeometry=NavMeshCollectGeometry.PhysicsColliders;nav.layerMask=1<<3;
        nav.BuildNavMesh();var generated=nav.navMeshData;
        if(old&&generated!=old){EditorUtility.CopySerialized(generated,old);nav.RemoveData();nav.navMeshData=old;nav.AddData();EditorUtility.SetDirty(old);UnityEngine.Object.DestroyImmediate(generated);}
    }
    static void Dress(Scene s,int zone,Report r)
    {
        var approved=Find(s,"ENV_C2_ApprovedWorld");
        if(approved.Find(ZoneNames[zone]))throw new InvalidOperationException("Zone already dressed; preserve authored scene.");
        var root=Group(ZoneNames[zone],approved);
        if(zone==0)CavernShell(approved);
        Vector3[] centers={new Vector3(0,0,0),new Vector3(5,5,16),new Vector3(5,13,31),new Vector3(5,18,54),new Vector3(5,18,82)};
        float[] radii={9.5f,8.0f,9.2f,13,11};
        int[] counts={11,9,10,5,13};
        for(int i=0;i<counts[zone];i++)
        {
            float a=(i+.3f)*Mathf.PI*2/counts[zone];
            var c=centers[zone];var old=c+new Vector3(Mathf.Cos(a)*radii[zone],0,Mathf.Sin(a)*radii[zone]);
            // Leave the entrance, exit and wind landing corridors readable.
            if(zone<3&&old.z>c.z+5.7f&&old.x>2&&old.x<11)continue;
            if(zone==3&&Mathf.Abs(old.x-5)<5)continue;
            float height=zone==3?15+i%3*4:6+i%4*2.6f;
            if(zone==0&&old.x< -5)height=4+i%2*2;
            Rock(root,"Limestone_Mass_"+i,Map(zone,old-Vector3.up*.2f),new Vector3(3.5f+i%3, height,3.6f+i%2),i*37+Yaws[zone]);
        }
        // Reuse the project's high/low natural drip meshes instead of adding a new pack.
        for(int i=0;i<(zone==3?10:14);i++)
        {
            float a=i*Mathf.PI*2/(zone==3?10:14);var c=centers[zone];
            var old=c+new Vector3(Mathf.Cos(a)*(radii[zone]+.5f),16+i%3*1.8f,Mathf.Sin(a)*(radii[zone]+.5f));
            Drip(root,Map(zone,old),2.2f+i%4*1.0f,.55f+i%3*.2f,i*47,false);
        }
        if(zone<3)
        {
            for(int i=0;i<7;i++)
            {
                var c=centers[zone];var old=c+new Vector3(i%2==0?-6.6f:6.6f,-.04f,-5+i*1.65f);
                // C2 raised platforms have their own retained floor; only plant at the base room elevation.
                Plant(root,Map(zone,old),i);
            }
        }
        if(zone==0)
        {
            Drip(root,Map(0,new Vector3(-6,0,6)),5.0f,1.2f,31,true);
            Drip(root,Map(0,new Vector3(7,0,-6)),3.7f,.9f,62,true);
            SunPool(root,Map(0,new Vector3(0,13,0)),new Color(1,.83f,.57f),2,22);
        }
        if(zone==1)
        {
            for(int i=0;i<5;i++)Rock(root,"Vertical_Flowstone_"+i,Map(1,new Vector3(12.3f,-3,10+i*2.8f)),new Vector3(3.4f,21+i%2*3,4),i*43);
            DressConnections(approved);
        }
        if(zone==2)
        {
            for(int i=0;i<3;i++)Drip(root,Map(2,new Vector3(-3.5f+i*8.5f,3,30)),11+i,1.6f,i*71,true);
            SunPool(root,Map(2,new Vector3(5,25,31)),new Color(1,.85f,.60f),2,20);
        }
        if(zone==3)
        {
            foreach(float z in new[]{41.5f,46.0f,52.5f,59.7f,63.0f})
            foreach(float x in new[]{2.6f,7.4f})
                Rock(root,"Bridge_Natural_Support",Map(3,new Vector3(x,-13,z)),new Vector3(2.5f,30,3.2f),z*13);
        }
        if(zone==4)
        {
            foreach(float a in new[]{35f,145f,250f})
            {float rad=a*Mathf.Deg2Rad;Drip(root,Map(4,new Vector3(5+Mathf.Cos(rad)*12,-5,82+Mathf.Sin(rad)*12)),24,2.7f,a,true);}
            SunPool(root,Map(4,new Vector3(5,34,82)),new Color(1,.91f,.72f),2.2f,25);
        }
        AddRewardPreview(s,zone);
        foreach(var g in root.GetComponentsInChildren<Transform>(true))g.gameObject.layer=2;
        r.checks.Add(ZoneNames[zone]+": limestone masses, natural drips, grounded edge vegetation and item presentation installed.");
        r.notes.Add("Decoration has no enabled collider; existing gameplay collision remains authoritative. Large formations use LOD groups.");
    }
    static void Rock(Transform parent,string name,Vector3 foot,Vector3 size,float yaw)
    {
        var group=Group(name,parent);group.position=foot;
        var high=Chapter01CompletionArt.Model(Cave+"Cave_Rocks_B.prefab","LOD0_ImportedLimestone",group,foot,size.y,yaw,RockMat);
        Fit(high,size,foot);
        var low=Chapter01CompletionArt.Model(Nature+"Rock_1.fbx","LOD1_StylizedSilhouette",group,foot,size.y,yaw,RockMat);
        Fit(low,size,foot);
        var lod=group.gameObject.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.075f,high.GetComponentsInChildren<Renderer>(true)),new LOD(.012f,low.GetComponentsInChildren<Renderer>(true))});lod.RecalculateBounds();
    }
    static void Fit(GameObject g,Vector3 size,Vector3 foot)
    {
        var bounds=CampEnvironmentSetup.BoundsOf(g);var fit=g.transform.GetChild(0);var scale=fit.localScale;
        scale.x*=size.x/Mathf.Max(.01f,bounds.size.x);scale.z*=size.z/Mathf.Max(.01f,bounds.size.z);fit.localScale=scale;
        bounds=CampEnvironmentSetup.BoundsOf(g);fit.position+=new Vector3(foot.x-bounds.center.x,foot.y-bounds.min.y,foot.z-bounds.center.z);
    }
    static void Drip(Transform parent,Vector3 point,float length,float radius,float yaw,bool upright)
    {
        var group=Group(upright?"Natural_Stalagmite":"Natural_Stalactite",parent);group.position=point;group.rotation=Quaternion.Euler(upright?180:0,yaw,0);group.localScale=new Vector3(radius,length,radius);
        var renderers=new Renderer[2];
        foreach(int i in new[]{0,1})
        {
            var child=Group("LOD"+i,group).gameObject;child.AddComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Project/Art/Chapter01GiengTroi/Stalactite_"+(i==0?"High":"Low")+".asset");
            renderers[i]=child.AddComponent<MeshRenderer>();renderers[i].sharedMaterial=RockMat;
        }
        var lod=group.gameObject.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.20f,new[]{renderers[0]}),new LOD(.025f,new[]{renderers[1]})});lod.RecalculateBounds();
    }
    static void Plant(Transform p,Vector3 foot,int i)
    {
        Chapter01CompletionArt.Model(Nature+"Bush_Small.fbx","Moss_Fern_Cluster",p,foot,.45f+i%2*.15f,i*63,Load("Fern_Leaf"));
        Chapter01CompletionArt.Model(Nature+"Grass_Small.fbx","Cave_Groundcover",p,foot+new Vector3(.3f,0,.2f),.25f,i*37,Load("Fern_Leaf"));
    }
    static void SunPool(Transform p,Vector3 point,Color color,float intensity,float range)
    {var l=Group("Skylight_Warm_Pool",p).gameObject.AddComponent<Light>();l.type=LightType.Point;l.transform.position=point;l.color=color;l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;}
    static void CavernShell(Transform p)
    {
        var shell=Group("SonDoong_MegalithicCavern",p);
        for(int i=0;i<22;i++)
        {
            float a=i*Mathf.PI*2/22;var foot=new Vector3(14+Mathf.Cos(a)*48,-24,12+Mathf.Sin(a)*44);
            Rock(shell,"Distant_Limestone_Buttress_"+i,foot,new Vector3(15+i%3*3,66+i%4*5,15+i%2*4),i*29);
            Drip(shell,foot+Vector3.up*(65+i%4*5),8+i%4*2,2.2f+i%3*.4f,i*37,false);
        }
        for(int i=0;i<7;i++)
        {
            float a=i*Mathf.PI*2/7;var foot=new Vector3(13+Mathf.Cos(a)*9,-26,12+Mathf.Sin(a)*7);
            Drip(shell,foot,10+i%3*3,2.3f,i*71,true);
        }
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.0055f;
        RenderSettings.fogColor=new Color(.30f,.43f,.43f);
    }
    static void DressConnections(Transform approved)
    {
        var p=Group("Limestone_ConnectorSills",approved);
        for(int i=0;i<5;i++)Rock(p,"P2_P3_Canyon_Rib",new Vector3(46,-6,-8+i*4.7f),new Vector3(5.3f,30+i%2*3,5.5f),i*57);
        for(int i=0;i<4;i++)Drip(p,new Vector3(42,28,-6+i*5),3.2f+i%2,1,i*41,false);
        Rock(p,"P1_P2_Arch_Left",new Vector3(13,-4,-9),new Vector3(5,14,4),32);
        Rock(p,"P1_P2_Arch_Right",new Vector3(13,-4,-1),new Vector3(5,14,4),83);
    }
    static void AddRewardPreview(Scene s,int zone)
    {
        if(zone>3)return;
        var pedestal=Find(s,"QuizPedestal_C2_P"+(zone+1)).GetComponent<QuizPedestal>();
        var closed=Ref<GameObject>(pedestal,"closedVisual");
        var root=Group("VIS_C2_RewardPreview",closed.transform);root.position=pedestal.transform.position+Vector3.up*1.35f;root.rotation=Quaternion.Euler(0,Yaws[zone],0);root.localScale=Vector3.one;
        // Parent can have non-unit prefab scale: compensate while retaining its active-state lifecycle.
        var lossy=closed.transform.lossyScale;root.localScale=new Vector3(1/lossy.x,1/lossy.y,1/lossy.z);
        var g=Group(zone<3?"Fragment_Feather_"+(zone+1):"Long_Gio_Lon",root).gameObject;
        g.AddComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Project/Art/Chapter02Opening/Feather_LowPoly.asset");
        g.AddComponent<MeshRenderer>().sharedMaterial=Load("Aged_Bronze");g.transform.localScale=Vector3.one*(zone<3?.45f:.72f);g.transform.localRotation=Quaternion.Euler(-15,25,-25);
        if(zone<3)for(int i=0;i<zone+1;i++)
        {
            var mark=GameObject.CreatePrimitive(PrimitiveType.Sphere);mark.name="Fragment_Index_Inlay";UnityEngine.Object.DestroyImmediate(mark.GetComponent<Collider>());mark.transform.SetParent(root,false);mark.transform.localPosition=new Vector3((i-zone*.5f)*.12f,-.30f,.07f);mark.transform.localScale=Vector3.one*.055f;mark.GetComponent<Renderer>().sharedMaterial=Load("Jade_Glyph");
        }
        foreach(var t in root.GetComponentsInChildren<Transform>())t.gameObject.layer=2;
    }
    static Mesh StoreMesh(string name,List<Vector3> vertices,List<int> triangles,List<Vector2> uv)
    {
        Chapter01CompletionArt.Folder(Art+"/Meshes");string path=Art+"/Meshes/"+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);bool fresh=!mesh;if(fresh)mesh=new Mesh{name=name};else mesh.Clear();
        if(vertices.Count>65000)mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateBounds();
        if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);return mesh;
    }
    static float RoofY(float x,float z)
    {float a=Mathf.Atan2((z-12)/21,(x-14)/25);float radius=Mathf.Sqrt(Mathf.Pow((x-14)/25,2)+Mathf.Pow((z-12)/21,2));return 50+3*Mathf.Sin(a*3)+2*Mathf.Cos(a*5)+Mathf.Clamp01((radius-1)/1.7f)*3;}
    static void RefineCave(Scene s,Report r)
    {
        var approved=Find(s,"ENV_C2_ApprovedWorld");
        if(approved.Find("Natural_CaveRoof"))throw new InvalidOperationException("Cave roof refinement already authored.");
        Chapter01CompletionArt.Folder("Assets/_Project/Materials/Chapter02Approved/Environment");
        string path="Assets/_Project/Materials/Chapter02Approved/Environment/Limestone_Pale.mat";
        var pale=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!pale){pale=new Material(RockMat);pale.name="Limestone_Pale";AssetDatabase.CreateAsset(pale,path);}
        pale.SetColor("_BaseColor",new Color(.98f,1,.94f));pale.SetFloat("_Smoothness",.18f);EditorUtility.SetDirty(pale);
        var roof=Group("Natural_CaveRoof",approved);roof.gameObject.layer=2;
        var levels=new Renderer[2];
        for(int lod=0;lod<2;lod++)
        {
            int segments=lod==0?80:28,rings=lod==0?7:3;
            var v=new List<Vector3>();var t=new List<int>();var uv=new List<Vector2>();
            for(int j=0;j<rings;j++)for(int i=0;i<segments;i++)
            {
                float a=i*Mathf.PI*2/segments,rad=(float)j/(rings-1);
                float ripple=1+.035f*Mathf.Sin(a*7)+.025f*Mathf.Cos(a*11);
                float x=14+Mathf.Cos(a)*Mathf.Lerp(25,68,rad)*ripple,z=12+Mathf.Sin(a)*Mathf.Lerp(21,57,rad)*ripple;
                v.Add(new Vector3(x,RoofY(x,z)+.8f*Mathf.Sin(a*9+j*1.9f),z));uv.Add(new Vector2(x,z)*.15f);
                if(j>0){int b=(j-1)*segments+i,n=(j-1)*segments+(i+1)%segments;t.AddRange(new[]{b,b+segments,n,n,b+segments,n+segments});}
            }
            var g=Group("LOD"+lod,roof).gameObject;g.layer=2;g.AddComponent<MeshFilter>().sharedMesh=StoreMesh("SonDoong_Roof_LOD"+lod,v,t,uv);levels[lod]=g.AddComponent<MeshRenderer>();levels[lod].sharedMaterial=pale;
        }
        var roofLod=roof.gameObject.AddComponent<LODGroup>();roofLod.SetLODs(new[]{new LOD(.06f,new[]{levels[0]}),new LOD(.005f,new[]{levels[1]})});roofLod.RecalculateBounds();
        int count=0,retired=0;
        foreach(var drip in approved.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Natural_Stalactite"))
        {
            var p=drip.position;float radius=Mathf.Sqrt(Mathf.Pow((p.x-14)/25,2)+Mathf.Pow((p.z-12)/21,2));
            if(radius<1.08f){drip.gameObject.SetActive(false);retired++;continue;}
            p.y=RoofY(p.x,p.z)+.15f;drip.position=p;var scale=drip.localScale;scale.y=Mathf.Min(18+(count%5)*2.1f,p.y-28);drip.localScale=scale;count++;
        }
        foreach(Transform mass in approved.Find("SonDoong_MegalithicCavern"))if(mass.name.StartsWith("Distant_Limestone"))mass.localScale=new Vector3(1.38f,1.15f,1.35f);
        int index=0;
        var world=Find(s,"World_Geometry");
        foreach(var mf in world.GetComponentsInChildren<MeshFilter>(true))
        {
            var rr=mf.GetComponent<MeshRenderer>();
            if(!rr||!mf.sharedMesh||!rr.sharedMaterials.Contains(RockMat))continue;
            rr.sharedMaterials=rr.sharedMaterials.Select(m=>m==RockMat?pale:m).ToArray();
            // Create C2-only, metre-scaled UV derivatives. Source meshes and C1 materials remain untouched.
            var original=mf.sharedMesh;var points=original.vertices;var tris=original.triangles;
            var v=new List<Vector3>();var t=new List<int>();var uv=new List<Vector2>();
            for(int k=0;k<tris.Length;k+=3)
            {
                var a=mf.transform.TransformPoint(points[tris[k]]);var b=mf.transform.TransformPoint(points[tris[k+1]]);var c=mf.transform.TransformPoint(points[tris[k+2]]);
                var n=Vector3.Cross(b-a,c-a).normalized;int axis=Mathf.Abs(n.y)>Mathf.Abs(n.x)&&Mathf.Abs(n.y)>Mathf.Abs(n.z)?1:Mathf.Abs(n.x)>Mathf.Abs(n.z)?0:2;
                for(int q=0;q<3;q++)
                {
                    var p=points[tris[k+q]];var wp=mf.transform.TransformPoint(p);v.Add(p);t.Add(v.Count-1);
                    uv.Add((axis==1?new Vector2(wp.x,wp.z):axis==0?new Vector2(wp.z,wp.y):new Vector2(wp.x,wp.y))*.16f);
                }
            }
            mf.sharedMesh=StoreMesh("Limestone_MetreUV_"+(index++).ToString("000"),v,t,uv);
            if(PrefabUtility.IsPartOfPrefabInstance(mf))PrefabUtility.RecordPrefabInstancePropertyModifications(mf);
        }
        RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.68f,.76f,.74f);RenderSettings.ambientEquatorColor=new Color(.50f,.59f,.55f);RenderSettings.ambientGroundColor=new Color(.28f,.35f,.31f);
        if(RenderSettings.sun){RenderSettings.sun.intensity=2;RenderSettings.sun.color=new Color(1,.91f,.73f);RenderSettings.sun.transform.rotation=Quaternion.Euler(53,-25,0);}
        r.checks.Add("Continuous natural ceiling surrounds the open sinkhole.");r.checks.Add(count+" stalactites attached to roof; "+retired+" hanging inside open skylight retired.");r.checks.Add(index+" C2-only limestone mesh derivatives use metre-scaled UVs.");
    }
    static void Check(Report r,bool ok,string text){if(ok)r.checks.Add(text);else r.failures.Add(text);}
    static void Inspect(Scene s,Report r)
    {
        Physics.SyncTransforms();
        Check(r,All<Transform>(s).All(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0),"No missing scripts");
        Check(r,All<WindColumn>(s).Length==7,"Seven wind columns");Check(r,All<QuizPedestal>(s).Length==4,"Four reward pedestals");
        Check(r,All<LoreStele>(s).Length==5,"Five lore steles");Check(r,All<SequenceInputNode>(s).Length==3,"Three bells");
        var current=new Report();Snapshot(s,current);var before=JsonUtility.FromJson<Report>(File.ReadAllText(ReportDir+"/C2_Approved_baseline_2026-11-08.json"));
        foreach(var old in before.gameplay)
        {var now=current.gameplay.FirstOrDefault(e=>e.objectId==old.objectId);Check(r,now!=null&&now.values==old.values,"Legacy IDs/references retained: "+old.type+" "+old.name);}
        foreach(var cp in All<MonoBehaviour>(s).OfType<ICheckpoint>())
        {
            var q=cp.SpawnPoint.position;
            Check(r,Physics.Raycast(q+Vector3.up*.2f,Vector3.down,1.2f,1<<3,QueryTriggerInteraction.Ignore),"Checkpoint has floor: "+cp.CheckpointId);
            Check(r,!Physics.CheckCapsule(q+Vector3.up*.4f,q+Vector3.up*1.4f,.28f,1<<3,QueryTriggerInteraction.Ignore),"Checkpoint capsule clear: "+cp.CheckpointId);
        }
        var route=new[]{new Vector3(11,5,-5),new Vector3(15,5,-5),new Vector3(31,13,-9.25f),new Vector3(38,13,-9.25f),new Vector3(42,13,-7),new Vector3(42,13,5),new Vector3(42,13,10.5f),new Vector3(37.75f,18,26),new Vector3(37.75f,18,27),new Vector3(37.75f,18,27.5f),new Vector3(37.75f,18,28)};
        foreach(var q in route)
        {
            Check(r,Physics.Raycast(q+Vector3.up*.3f,Vector3.down,.8f,1<<3,QueryTriggerInteraction.Ignore),"Connector floor "+q);
            Check(r,!Physics.CheckCapsule(q+Vector3.up*.4f,q+Vector3.up*1.4f,.28f,1<<3,QueryTriggerInteraction.Ignore),"Connector headroom "+q);
        }
        var root=Find(s,"ENV_C2_ApprovedWorld");
        Check(r,root.GetComponentsInChildren<Collider>(true).Where(c=>c.enabled).All(c=>c.transform.IsChildOf(root.Find("Connections"))),"All new terrain decoration remains without collision");
        Check(r,root.GetComponentsInChildren<LODGroup>(true).Length>100,"LOD on large limestone and drip formations");
        foreach(var rr in All<Renderer>(s).Where(rr=>rr.enabled&&rr.gameObject.activeInHierarchy))
            if(rr.sharedMaterials.Any(m=>!m||!m.shader||!m.shader.isSupported))r.failures.Add("Invalid material: "+rr.name);
        var nav=All<NavMeshSurface>(s).Single();Check(r,AssetDatabase.GetAssetPath(nav.navMeshData)=="Assets/_Project/Scenes/03_GiengTroiChimLac_NavMesh.asset","Existing C2 NavMesh asset retained");
        foreach(var name in new[]{"HacAnh_C2_1","HacAnh_C2_2"})
        {var t=Find(s,name);Check(r,NavMesh.SamplePosition(t.position,out var hit,1,NavMesh.AllAreas),"Enemy on new NavMesh: "+name);}
        r.notes.Add("Editor geometric checks only; Play Mode, native Continue, full route combat and Windows performance need separate verification.");
    }
    static void Capture(Scene s,Report r)
    {
        Directory.CreateDirectory("docs/images");
        var go=new GameObject("C2_Approved_EditorCapture");var cam=go.AddComponent<Camera>();cam.fieldOfView=66;cam.nearClipPlane=.1f;cam.farClipPlane=220;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=RenderSettings.fogColor;
        var rt=new RenderTexture(1600,900,24);rt.Create();var old=RenderTexture.active;
        Vector3[] eyes={Map(0,new Vector3(0,1.8f,-6)),Map(1,new Vector3(4,10.7f,13)),Map(2,new Vector3(6.7f,14.7f,26)),Map(3,new Vector3(5,19.7f,42)),Map(4,new Vector3(5,19.7f,76)),new Vector3(15,75,-22)};
        Vector3[] aims={Map(0,new Vector3(4,6,4)),Map(1,new Vector3(8,15,20)),Map(2,new Vector3(4,16,32)),Map(3,new Vector3(5,20,65)),Map(4,new Vector3(5,23,84)),new Vector3(17,12,12)};
        var hanging=Find(s,"ENV_C2_ApprovedWorld").GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Natural_Stalactite"&&t.gameObject.activeSelf).ToArray();
        try
        {
            for(int i=0;i<eyes.Length;i++)
            {
                var shell=Find(s,"ENV_C2_ApprovedWorld").Find("SonDoong_MegalithicCavern");var roof=Find(s,"ENV_C2_ApprovedWorld").Find("Natural_CaveRoof");
                if(i==5){shell.gameObject.SetActive(false);if(roof)roof.gameObject.SetActive(false);foreach(var t in hanging)t.gameObject.SetActive(false);r.notes.Add("Overview is an Editor cutaway: outer cavern shell, ceiling and attached stalactites temporarily hidden to show the route.");}
                cam.transform.position=eyes[i];cam.transform.LookAt(aims[i]);
                RenderPipeline.SubmitRenderRequest(cam,new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt});
                RenderTexture.active=rt;var tex=new Texture2D(1600,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1600,900),0,0);tex.Apply();
                string path="docs/images/c2-approved-"+(i<5?"p"+(i+1):"overview")+"-2026-11-08.png";File.WriteAllBytes(path,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);r.notes.Add(path);
                if(i==5){shell.gameObject.SetActive(true);if(roof)roof.gameObject.SetActive(true);foreach(var t in hanging)t.gameObject.SetActive(true);}
            }
        }
        finally{RenderTexture.active=old;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
    }
}
