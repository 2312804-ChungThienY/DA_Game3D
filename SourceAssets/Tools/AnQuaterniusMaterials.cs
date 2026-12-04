if (UnityEditor.EditorApplication.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty || UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Editor must be stopped in a clean scene outside Prefab Stage.");
var dir = "Assets/_Project/Art/AnArchaeologist/";
var texDir = dir + "Source/Quaternius/Textures/";
var matDir = dir + "Materials";
if (!UnityEditor.AssetDatabase.IsValidFolder(matDir)) UnityEditor.AssetDatabase.CreateFolder(dir.TrimEnd('/'), "Materials");
var shader = UnityEngine.Shader.Find("Universal Render Pipeline/Lit");
if (!shader) throw new System.InvalidOperationException("URP Lit shader missing");
var specs = new (string name, string color, string normal, UnityEngine.Color tint, float smooth)[]
{
    ("M_An_Skin", "T_Superhero_Male_Dark.png", "T_Superhero_Male_Normal.png", UnityEngine.Color.white, .28f),
    ("M_An_Arms", "T_Regular_Male_Dark_BaseColor.png", null, UnityEngine.Color.white, .28f),
    ("M_An_FieldClothes", "T_Peasant_BaseColor.png", "T_Peasant_Normal.png", UnityEngine.Color.white, .18f),
    ("M_An_Hair_Black", "T_Hair_1_BaseColor.png", "T_Hair_1_Normal.png", new UnityEngine.Color(.12f, .13f, .14f, 1f), .24f),
    ("M_An_Eyes_Brown", "T_Eye_Brown.png", null, UnityEngine.Color.white, .4f),
};
foreach (var s in specs)
{
    foreach (var file in new[] { s.color, s.normal })
    {
        if (file == null) continue;
        var path = texDir + file;
        var imp = UnityEditor.AssetImporter.GetAtPath(path) as UnityEditor.TextureImporter;
        if (imp == null) throw new System.InvalidOperationException("Texture missing " + path);
        var normal = file == s.normal;
        var changed = imp.maxTextureSize != 2048 || (normal && imp.textureType != UnityEditor.TextureImporterType.NormalMap);
        imp.maxTextureSize = 2048;
        if (normal) imp.textureType = UnityEditor.TextureImporterType.NormalMap;
        if (changed) imp.SaveAndReimport();
    }
    var matPath = matDir + "/" + s.name + ".mat";
    var mat = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(matPath);
    if (!mat) { mat = new UnityEngine.Material(shader); UnityEditor.AssetDatabase.CreateAsset(mat, matPath); }
    mat.shader = shader;
    mat.SetTexture("_BaseMap", UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(texDir + s.color));
    mat.SetColor("_BaseColor", s.tint);
    mat.SetFloat("_Smoothness", s.smooth);
    if (s.normal != null)
    {
        mat.SetTexture("_BumpMap", UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(texDir + s.normal));
        mat.EnableKeyword("_NORMALMAP");
    }
    UnityEditor.EditorUtility.SetDirty(mat);
}
UnityEditor.AssetDatabase.SaveAssets();
return "created/updated " + specs.Length + " URP Lit materials; texture max 2K";
