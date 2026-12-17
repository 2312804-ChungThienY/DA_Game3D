using UnityEditor;
using UnityEngine;

public sealed class DongSonSpriteImport : AssetPostprocessor
{
    private const string Folder = "Assets/_Project/Resources/DongSonUI/";

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Folder)) return;
        Configure((TextureImporter)assetImporter);
    }

    [MenuItem("Tools/Son Doong/Nhập sprite phù điêu Đông Sơn")]
    private static void ImportExisting()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Folder.TrimEnd('/') }))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            Configure(importer);
            importer.SaveAndReimport();
        }
    }

    private static void Configure(TextureImporter importer)
    {
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.wrapMode = TextureWrapMode.Clamp;
        float border = importer.assetPath.EndsWith("Frame.png") ? 48 : importer.assetPath.EndsWith("Slot.png") ? 20 : 0;
        importer.spriteBorder = Vector4.one * border;
    }
}
