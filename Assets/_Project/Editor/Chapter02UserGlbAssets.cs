using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Chapter02UserGlbAssets
{
    private const string Root = "Assets/_Project/Art/Chapter02Approved/UserGLB";
    private const string Models = Root + "/Models/";
    private const string Textures = Root + "/Textures/";
    private const string Materials = "Assets/_Project/Materials/Chapter02Approved/UserGLB/";
    private const string Prefabs = "Assets/_Project/Prefabs/Environment/Chapter02/UserGLB/";

    private static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        Folder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    private static Texture2D Texture(string file, bool normal = false, bool alpha = false)
    {
        string path = Textures + file;
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("Missing imported GLB texture: " + path);
        bool changed = false;
        if (importer.maxTextureSize != 1024) { importer.maxTextureSize = 1024; changed = true; }
        if (normal && importer.textureType != TextureImporterType.NormalMap) { importer.textureType = TextureImporterType.NormalMap; changed = true; }
        if (alpha && !importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; }
        if (changed) importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static Material Material(string name, string texture, Color tint, float metallic, float smoothness, bool transparent = false, bool cutout = false, string normal = null)
    {
        string path = Materials + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", tint);
        if (texture != null) material.SetTexture("_BaseMap", Texture(texture, alpha: transparent || cutout));
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        material.SetFloat("_Cull", 0);
        if (normal != null)
        {
            material.SetTexture("_BumpMap", Texture(normal, normal: true));
            material.EnableKeyword("_NORMALMAP");
        }
        if (transparent)
        {
            material.SetFloat("_Surface", 1);
            material.SetFloat("_Blend", 0);
            material.SetFloat("_SrcBlend", 5);
            material.SetFloat("_DstBlend", 10);
            material.SetFloat("_ZWrite", 0);
            material.SetFloat("_AlphaClip", 0);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHATEST_ON");
            material.renderQueue = 3000;
        }
        else if (cutout)
        {
            material.SetFloat("_Surface", 0);
            material.SetFloat("_AlphaClip", 1);
            material.SetFloat("_Cutoff", .34f);
            material.SetFloat("_ZWrite", 1);
            material.EnableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = 2450;
        }
        else
        {
            material.SetFloat("_Surface", 0);
            material.SetFloat("_AlphaClip", 0);
            material.SetFloat("_ZWrite", 1);
            material.DisableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = -1;
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void Prefab(string sourceFile, string targetName, Dictionary<string, Material> replacements)
    {
        var source = AssetDatabase.LoadAssetAtPath<GameObject>(Models + sourceFile);
        if (!source) throw new InvalidOperationException("Missing imported FBX: " + sourceFile);
        var preview = EditorSceneManager.NewPreviewScene();
        try
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(source, preview);
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
            {
                var old = renderer.sharedMaterials;
                var updated = new Material[old.Length];
                for (int i = 0; i < old.Length; i++)
                {
                    if (old[i] == null || !replacements.TryGetValue(old[i].name, out updated[i]))
                        throw new InvalidOperationException("Unmapped material " + old[i]?.name + " in " + sourceFile);
                }
                renderer.sharedMaterials = updated;
            }
            var path = Prefabs + targetName + ".prefab";
            if (!PrefabUtility.SaveAsPrefabAsset(instance, path)) throw new InvalidOperationException("Prefab save failed: " + path);
            UnityEngine.Object.DestroyImmediate(instance);
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
    }

    public static string Prepare()
    {
        Folder(Materials);
        Folder(Prefabs);
        var bell = new Dictionary<string, Material>
        {
            ["Campana_LR01"] = Material("C2_User_Bell_Bronze", "bell_image_0.jpg", new Color(.95f, .9f, .78f), .38f, .35f, normal: "bell_image_2.png"),
            ["Chain01"] = Material("C2_User_Bell_Chain", "bell_image_3.jpg", Color.white, .35f, .4f),
            ["Telaio_Baked01"] = Material("C2_User_Bell_Wood", "bell_image_4.jpg", Color.white, 0, .18f, normal: "bell_image_6.png")
        };
        var altar = new Dictionary<string, Material>
        {
            ["Wire"] = Material("C2_User_Peacock_Wire", null, new Color(.38f, .82f, .61f, .3f), 0, .1f, transparent: true),
            ["material"] = Material("C2_User_Peacock_Ink", "altar_image_0.png", new Color(.55f, .83f, .7f, .36f), 0, .05f, transparent: true),
            ["SoftHighlighter"] = Material("C2_User_Peacock_Highlight", "altar_image_1.png", new Color(.84f, 1f, .87f, .72f), 0, .1f, transparent: true),
            ["CoarseBristles"] = Material("C2_User_Peacock_Bristles", "altar_image_2.png", new Color(.78f, .96f, .8f), 0, .1f, cutout: true),
            ["VelvetInk"] = Material("C2_User_Peacock_Velvet", "altar_image_3.png", new Color(.45f, .78f, .6f, .5f), 0, .1f, transparent: true)
        };
        var floors = new Dictionary<string, Material>
        {
            ["eagle"] = Material("C2_User_Floor_Eagle", "floor_image_0.png", Color.white, 0, .15f, cutout: true),
            ["sparrow"] = Material("C2_User_Floor_Sparrow", "floor_image_1.png", Color.white, 0, .15f, cutout: true),
            ["fairy"] = Material("C2_User_Floor_Fairy", "floor_image_2.png", Color.white, 0, .15f, cutout: true)
        };
        Prefab("C2_User_BronzeBell.fbx", "PF_C2_User_BronzeBell", bell);
        Prefab("C2_User_AltarFeather.fbx", "PF_C2_User_AltarFeather", altar);
        foreach (var pair in floors)
            Prefab("C2_Floor_Feather_" + char.ToUpperInvariant(pair.Key[0]) + pair.Key.Substring(1) + ".fbx", "PF_C2_User_Floor_" + pair.Key, new Dictionary<string, Material> { [pair.Key] = pair.Value });
        AssetDatabase.SaveAssets();
        return "Prepared 5 URP Lit C2 user-model prefabs from copied GLB sources; current scene untouched.";
    }
}
