using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Approved Vefects presentation only. WindColumn still owns activation and lift.
public static class Chapter02WindVefectsSetup
{
    public const string ScenePath="Assets/_Project/Scenes/03_GiengTroiChimLac.unity";
    const string Source="Assets/Vefects/Wind VFX URP/VFX/Particles/";
    const string Art="Assets/_Project/Art/Chapter02Approved/WindVefects";
    const string Evidence="docs/reports/C2_WindVefects_2026-11-08.json";
    [Serializable]public class Row
    {
        public string name,id,ability,bossTool,worldGuid,visualGuid,colliderType,colliderConfig;
        public bool startsActive;
        public float speed,hover;
        public Vector3 position,scale,colliderCenter,colliderSize;
        public Quaternion rotation;
    }
    [Serializable]public class Report
    {
        public string scene=ScenePath,source="Vefects official Free Unity VFX release v1.0.0",date="2026-11-08";
        public List<Row> before=new List<Row>(),after=new List<Row>();
        public List<string> checks=new List<string>(),failures=new List<string>();
    }
    static WindColumn[] Winds()=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindColumn>(true)).OrderBy(w=>w.name).ToArray();
    static GameObject Visual(WindColumn w)=>(GameObject)new SerializedObject(w).FindProperty("visual").objectReferenceValue;
    static Row Read(WindColumn w)
    {
        var so=new SerializedObject(w);var collider=w.GetComponent<Collider>();
        return new Row{name=w.name,id=so.FindProperty("columnId").stringValue,ability=so.FindProperty("requiredAbility").stringValue,bossTool=so.FindProperty("requiredBossTool").stringValue,
            worldGuid=GlobalObjectId.GetGlobalObjectIdSlow(so.FindProperty("worldState").objectReferenceValue).ToString(),visualGuid=GlobalObjectId.GetGlobalObjectIdSlow(Visual(w)).ToString(),
            startsActive=so.FindProperty("startsActive").boolValue,speed=so.FindProperty("liftSpeed").floatValue,hover=w.HoverTopY,position=w.transform.position,rotation=w.transform.rotation,scale=w.transform.localScale,colliderCenter=collider.bounds.center,colliderSize=collider.bounds.size,colliderType=collider.GetType().Name,colliderConfig=EditorJsonUtility.ToJson(collider)};
    }
    static void RequireScene()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||PrefabStageUtility.GetCurrentPrefabStage()!=null)throw new InvalidOperationException("Stopped, compiled scene without Prefab Stage required.");
        var scene=SceneManager.GetActiveScene();if(scene.path!=ScenePath||SceneManager.sceneCount!=1||scene.isDirty)throw new InvalidOperationException("Only the clean assigned C2 scene may be authored.");
    }
    static Material Derivative(Material source,Dictionary<Material,Material> cache)
    {
        if(!source)return null;if(AssetDatabase.GetAssetPath(source).StartsWith(Art+"/"))return source;if(cache.TryGetValue(source,out var copy))return copy;
        string path=Art+"/"+source.name+"_Jade.mat";copy=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!copy){copy=new Material(source);copy.name=source.name+"_Jade";if(copy.HasProperty("_EmissionMultiply"))copy.SetFloat("_EmissionMultiply",.8f);if(copy.HasProperty("_CameraDepthFadeLength"))copy.SetFloat("_CameraDepthFadeLength",.7f);AssetDatabase.CreateAsset(copy,path);}
        cache[source]=copy;return copy;
    }
    static Gradient Fade()
    {
        var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.12f),new GradientAlphaKey(.7f,.72f),new GradientAlphaKey(0,1)});return gradient;
    }
    static void Configure(GameObject effect,string kind,float height,Dictionary<Material,Material> materials)
    {
        effect.transform.localRotation=Quaternion.identity;effect.transform.localScale=Vector3.one;
        foreach(var ps in effect.GetComponentsInChildren<ParticleSystem>(true))
        {
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var renderer=ps.GetComponent<ParticleSystemRenderer>();var emission=ps.emission;
            if(ps.transform==effect.transform){emission.enabled=false;continue;}
            ps.transform.localPosition=Vector3.zero;ps.transform.localRotation=Quaternion.identity;ps.transform.localScale=Vector3.one;
            bool flow=kind=="flow",trail=kind=="trail",leaf=kind=="leaf";
            var main=ps.main;main.loop=true;main.prewarm=true;main.duration=8;main.playOnAwake=true;main.simulationSpace=ParticleSystemSimulationSpace.Local;main.scalingMode=ParticleSystemScalingMode.Hierarchy;main.gravityModifier=0;
            main.startDelay=0;main.startSpeed=0;main.startLifetime=flow||trail?height/1.35f:leaf?2.2f:1.8f;main.maxParticles=flow?32:trail?48:leaf?10:24;
            main.startSize3D=false;main.startSize=flow?new ParticleSystem.MinMaxCurve(.19f,.25f):trail?new ParticleSystem.MinMaxCurve(.045f,.07f):leaf?new ParticleSystem.MinMaxCurve(.055f,.10f):new ParticleSystem.MinMaxCurve(.025f,.05f);
            main.startColor=leaf?new ParticleSystem.MinMaxGradient(new Color(.49f,.67f,.38f,.55f),new Color(.72f,.82f,.55f,.65f)):new ParticleSystem.MinMaxGradient(new Color(.87f,.98f,.95f,flow?.3f:trail?.42f:.25f));
            main.startRotation3D=flow||leaf;
            if(flow){main.startRotationX=Mathf.PI*.5f;main.startRotationY=new ParticleSystem.MinMaxCurve(0,Mathf.PI*2);main.startRotationZ=0;}
            if(leaf){main.startRotationX=new ParticleSystem.MinMaxCurve(-1,1);main.startRotationY=new ParticleSystem.MinMaxCurve(0,Mathf.PI*2);main.startRotationZ=new ParticleSystem.MinMaxCurve(0,Mathf.PI*2);}
            var shape=ps.shape;shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Circle;shape.radius=flow?.05f:trail?.82f:.72f;shape.radiusThickness=trail?.2f:1;shape.rotation=new Vector3(90,0,0);shape.position=Vector3.zero;shape.scale=Vector3.one;
            emission.enabled=true;emission.SetBursts(Array.Empty<ParticleSystem.Burst>());emission.rateOverTime=flow?4.5f:trail?7:leaf?1.4f:8;emission.rateOverDistance=0;
            var velocity=ps.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.Local;velocity.x=0;velocity.y=flow||trail?1.35f:leaf?.8f:.5f;velocity.z=0;velocity.orbitalX=0;velocity.orbitalY=flow?.12f:trail?1.1f:.45f;velocity.orbitalZ=0;velocity.orbitalOffsetX=velocity.orbitalOffsetY=velocity.orbitalOffsetZ=0;velocity.radial=0;velocity.speedModifier=1;
            var force=ps.forceOverLifetime;force.enabled=false;var limit=ps.limitVelocityOverLifetime;limit.enabled=false;var noise=ps.noise;noise.enabled=false;var inherit=ps.inheritVelocity;inherit.enabled=false;
            var color=ps.colorOverLifetime;color.enabled=true;color.color=new ParticleSystem.MinMaxGradient(Fade());
            var size=ps.sizeOverLifetime;size.enabled=false;var rotate=ps.rotationOverLifetime;rotate.enabled=flow||leaf;rotate.separateAxes=true;rotate.x=0;rotate.y=flow?.45f:1.1f;rotate.z=leaf?.65f:0;
            renderer.sharedMaterial=Derivative(renderer.sharedMaterial,materials);renderer.trailMaterial=Derivative(renderer.trailMaterial,materials);renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
            if(trail){var trails=ps.trails;trails.enabled=true;trails.ratio=1;trails.lifetime=.18f;trails.worldSpace=false;trails.dieWithParticles=true;trails.inheritParticleColor=true;trails.sizeAffectsWidth=true;trails.widthOverTrail=1;}
            foreach(var component in ps.GetComponents<Component>())if(component&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
        foreach(var t in effect.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;
    }
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Install Approved Vefects Wind")]
    public static void Apply()
    {
        RequireScene();var report=new Report();var scene=SceneManager.GetActiveScene();var winds=Winds();
        if(winds.Length!=7||winds.Any(w=>Visual(w).transform.Find("VIS_Vefects_JadeUpdraft")))throw new InvalidOperationException("Expected seven unmodified wind visuals.");
        report.before=winds.Select(Read).ToList();Directory.CreateDirectory("SourceAssets/SceneBackups/C2Approved/BeforeVefectsWind");File.Copy(ScenePath,"SourceAssets/SceneBackups/C2Approved/BeforeVefectsWind/03_GiengTroiChimLac.unity",true);
        Chapter01RevisionSetup.Folder(Art);var materials=new Dictionary<Material,Material>();
        var template=new GameObject("PF_C2_Vefects_JadeUpdraft");
        string[] names={"VFX_Wind_Flows_01","VFX_Wind_Flows_Trails_01","VFX_Wind_Debris_Tree_Leaves_01","VFX_Wind_Dust_Specs_01"};string[] kinds={"flow","trail","leaf","dust"};
        try
        {
            for(int i=0;i<names.Length;i++){var source=AssetDatabase.LoadAssetAtPath<GameObject>(Source+names[i]+".prefab");if(!source)throw new InvalidOperationException("Missing vendor prefab: "+names[i]);var g=(GameObject)PrefabUtility.InstantiatePrefab(source);g.transform.SetParent(template.transform,false);Configure(g,kinds[i],7,materials);}
            var prefab=PrefabUtility.SaveAsPrefabAsset(template,Art+"/PF_C2_Vefects_JadeUpdraft.prefab");
            UnityEngine.Object.DestroyImmediate(template);template=null;
            foreach(var wind in winds)
            {
                var visual=Visual(wind);var old=visual.transform.Find("VIS_C2_WindParticles");if(old)old.gameObject.SetActive(false);var rr=visual.GetComponent<Renderer>();if(rr)rr.enabled=false;
                var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);root.name="VIS_Vefects_JadeUpdraft";root.transform.SetParent(visual.transform,false);
                var bounds=wind.GetComponent<Collider>().bounds;root.transform.position=new Vector3(bounds.center.x,bounds.min.y+.025f,bounds.center.z);root.transform.rotation=Quaternion.identity;
                var scale=visual.transform.lossyScale;root.transform.localScale=new Vector3(1/scale.x,1/scale.y,1/scale.z);
                for(int i=0;i<4;i++)Configure(root.transform.GetChild(i).gameObject,kinds[i],bounds.size.y,materials);
                foreach(var component in root.GetComponentsInChildren<Component>(true))if(component&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                report.checks.Add("White-jade upward ribbons, helix trails and thin base debris: "+wind.name);
            }
            report.after=winds.Select(Read).ToList();
            if(!report.before.Select(JsonUtility.ToJson).SequenceEqual(report.after.Select(JsonUtility.ToJson)))throw new InvalidOperationException("A wind gameplay contract changed.");
            report.checks.Add("All seven original visual refs, world refs, IDs, prerequisites, lift speeds, hover heights, transforms and complete collider configurations retained.");
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();report.checks.Add("Saved only assigned C2 scene; no runtime script or package change.");
        }
        catch(Exception e){report.failures.Add(e.ToString());throw;}
        finally{UnityEngine.Object.DestroyImmediate(template);Directory.CreateDirectory("docs/reports");File.WriteAllText(Evidence,JsonUtility.ToJson(report,true));}
    }
}
