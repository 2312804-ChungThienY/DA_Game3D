using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static partial class Chapter02ApprovedWorld
{
    [MenuItem("Tools/Son Doong/Chapter 02 Approved/Polish Stone Palette and Houses")]
    public static void PolishPalette() => Run("polish",(s,r)=>
    {
        var approved=Find(s,"ENV_C2_ApprovedWorld");
        if(approved.Find("Carved_House_Details"))throw new InvalidOperationException("Palette/house polish already authored.");
        Chapter01CompletionArt.Folder(Art+"/Textures");
        var source=RockMat.mainTexture;
        var rt=RenderTexture.GetTemporary(128,128,0,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;
        var sample=new Texture2D(128,128,TextureFormat.RGB24,false);
        try
        {Graphics.Blit(source,rt);RenderTexture.active=rt;sample.ReadPixels(new Rect(0,0,128,128),0,0);sample.Apply();}
        finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
        // A low-contrast, painted derivative from the existing 1K source, with broad moss patches.
        // Keep the imported source and all shared C1 materials untouched.
        var pixels=new Color[1024*1024];
        for(int y=0;y<1024;y++)for(int x=0;x<1024;x++)
        {
            var p=sample.GetPixelBilinear((x+.5f)/1024,(y+.5f)/1024);
            float value=p.r*.2126f+p.g*.7152f+p.b*.0722f;
            float moss=Mathf.Clamp01((p.g-p.r-.012f)*9)*.48f;
            var color=Color.Lerp(new Color(.67f,.70f,.65f),new Color(.40f,.49f,.33f),moss)*Mathf.Lerp(.92f,1.06f,value);
            color.a=1;pixels[y*1024+x]=color;
        }
        var texture=new Texture2D(1024,1024,TextureFormat.RGB24,false);texture.SetPixels(pixels);texture.Apply();
        string texturePath=Art+"/Textures/Limestone_Painted_1K.png";File.WriteAllBytes(texturePath,texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);UnityEngine.Object.DestroyImmediate(sample);AssetDatabase.ImportAsset(texturePath);
        var importer=(TextureImporter)AssetImporter.GetAtPath(texturePath);importer.maxTextureSize=1024;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Repeat;importer.SaveAndReimport();
        var painted=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        var pale=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Chapter02Approved/Environment/Limestone_Pale.mat");pale.SetTexture("_BaseMap",painted);pale.SetColor("_BaseColor",Color.white);EditorUtility.SetDirty(pale);
        var oldPath=Load("Worn_Path_Stone");
        var soil=PaletteMaterial("Cave_Path_Muted",oldPath,painted,new Color(.67f,.70f,.57f));
        var bridge=PaletteMaterial("Bridge_Stone_Muted",oldPath,painted,new Color(.85f,.84f,.72f));
        var p4=Find(s,RoomNames[3]);var p5=Find(s,RoomNames[4]);
        foreach(var renderer in All<MeshRenderer>(s))
        {
            bool high=renderer.transform.IsChildOf(p4)||renderer.transform.IsChildOf(p5)||renderer.name.StartsWith("Bridge_");
            if(renderer.sharedMaterials.Contains(oldPath))renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>m==oldPath?(high?bridge:soil):m).ToArray();
        }
        var details=Group("Carved_House_Details",approved);
        foreach(var house in All<Transform>(s).Where(t=>t.name.StartsWith("House_")&&t.parent&&t.parent.name==RoomNames[2]))
        {
            var floor=house.Find("Floor");if(!floor)continue;floor.GetComponent<MeshRenderer>().sharedMaterial=bridge;
            var top=floor.GetComponent<BoxCollider>().bounds.max.y;
            foreach(float x in new[]{-.72f,.72f})foreach(float z in new[]{-.72f,.72f})
            {
                var foot=house.position+new Vector3(x,top-house.position.y+.006f,z);
                var tile=Chapter01CompletionArt.Model("Assets/_Project/Art/Vendor/Imported/A10 - Ultimate Modular Ruins Pack/FBX/Floor_Standard_Half.fbx","Carved_Stone_HouseFloor",details,foot,.035f,0,bridge);
                Fit(tile,new Vector3(1.4f,.035f,1.4f),foot);
            }
        }
        var slab=Find(s,"Relief_C2_Order").Find("Slab");if(slab)slab.GetComponent<MeshRenderer>().sharedMaterial=pale;
        foreach(var t in details.GetComponentsInChildren<Transform>(true))t.gameObject.layer=2;
        r.checks.Add("Existing limestone source converted to a muted, painted 1024x1024 derivative for C2 only.");
        r.checks.Add("Stone/soil/bridge palette and three house floor surfaces refined without collision or gameplay changes.");
        r.notes.Add("This visual-only pass follows the 44-check Play Mode regression. Final Editor captures reflect this palette; earlier Game View captures retain the previous palette.");
    });
    static Material PaletteMaterial(string name,Material source,Texture2D texture,Color color)
    {
        string path="Assets/_Project/Materials/Chapter02Approved/Environment/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!material){material=new Material(source);material.name=name;AssetDatabase.CreateAsset(material,path);}
        material.SetTexture("_BaseMap",texture);material.SetColor("_BaseColor",color);material.SetFloat("_Smoothness",.16f);EditorUtility.SetDirty(material);return material;
    }
}
