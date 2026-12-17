#if UNITY_EDITOR
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;

public sealed class Chapter05UiFontContractTests
{
    const string FontPath="Assets/_Project/UI/Chapter05/B07/F_C5_B07_NotoSans.asset";
    [TestCase("Ánh Sáng Trở Lại — Phong ấn; Ký Ức Không Tắt; Đàn Đồng Tế; Thủy Tinh; Sơn Tinh; Vành Ký Ức")]
    [TestCase("Văn Lang → Âu Lạc · 90 giây · Ấn Núi ≤ Ngọc Nước ≥ Kim Quy")]
    public void DedicatedStaticFontCoversVietnameseAndRequiredSymbols(string text)
    {
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);Assert.That(font,Is.Not.Null);Assert.That(font.atlasPopulationMode,Is.EqualTo(AtlasPopulationMode.Static));Assert.That(font.atlasWidth,Is.EqualTo(1024));Assert.That(font.isMultiAtlasTexturesEnabled,Is.False);
        Assert.That(font.HasCharacters(text,out uint[] missing,true,false),Is.True,"Missing U+"+string.Join(",",(missing??new uint[0]).Select(x=>x.ToString("X4"))));
        Assert.That(font.fallbackFontAssetTable.Single().atlasPopulationMode,Is.EqualTo(AtlasPopulationMode.Static));Assert.That(AssetDatabase.GetAssetPath(font.fallbackFontAssetTable.Single()),Does.Contain("/Chapter05/B07/"));
    }
    [Test]
    public void EveryC5QuizAndEndingTextHasStaticGlyphCoverage()
    {
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        foreach(var guid in AssetDatabase.FindAssets("t:ScriptableObject",new[]{"Assets/_Project/Data"}))
        {
            var path=AssetDatabase.GUIDToAssetPath(guid);var asset=AssetDatabase.LoadMainAssetAtPath(path);if(!asset||!asset.name.Contains("C5"))continue;
            var obj=new SerializedObject(asset);foreach(string name in new[]{"title","body","question","explanation"})
            {
                var p=obj.FindProperty(name);if(p==null||p.propertyType!=SerializedPropertyType.String)continue;
                string text=p.stringValue.Replace("\n","").Replace("\r","").Replace("\t","");Assert.That(font.HasCharacters(text,out uint[] missing,true,false),Is.True,path+":"+name+" missing "+string.Join(",",missing??new uint[0]));
            }
        }
    }
}
#endif
