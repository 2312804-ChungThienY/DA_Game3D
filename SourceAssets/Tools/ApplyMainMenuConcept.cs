// Run with Unity Editor script eval_file while 01_MainMenu is open and clean.
const string scenePath = "Assets/_Project/Scenes/01_MainMenu.unity";
const string art = "Assets/_Project/UI/Approved/MainMenu/";
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode || scene.path != scenePath || scene.isDirty ||
    UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
    throw new System.InvalidOperationException("Open the clean main menu scene in Edit Mode before applying its layout.");

var menu = System.Array.Find(scene.GetRootGameObjects(), go => go.name == "Canvas_MainMenu");
if (menu == null) throw new System.InvalidOperationException("Canvas_MainMenu is missing.");
var root = menu.transform;
var ivory = new UnityEngine.Color32(247, 230, 193, 255);
var bronze = new UnityEngine.Color32(218, 162, 100, 255);

void Position(UnityEngine.RectTransform rect, float x, float y, float width, float height)
{
    rect.anchorMin = rect.anchorMax = new UnityEngine.Vector2(0, 1);
    rect.pivot = new UnityEngine.Vector2(0, 1);
    rect.anchoredPosition = new UnityEngine.Vector2(x, -y);
    rect.sizeDelta = new UnityEngine.Vector2(width, height);
}

UnityEngine.Sprite ButtonSurface(string name, UnityEngine.Color outline, UnityEngine.Color bottom,
    UnityEngine.Color top, bool selected)
{
    const int width = 450, height = 90;
    const float inset = 3f, bevel = 14f;
    string path = art + name + ".png";
    var texture = new UnityEngine.Texture2D(width, height, UnityEngine.TextureFormat.RGBA32, false);
    var pixels = new UnityEngine.Color[width * height];
    for (int y = 0; y < height; y++)
    for (int x = 0; x < width; x++)
    {
        float side = UnityEngine.Mathf.Min(x, width - 1 - x) - inset;
        float end = UnityEngine.Mathf.Min(y, height - 1 - y) - inset;
        float edge = UnityEngine.Mathf.Min(side, end, (side + end - bevel) * 0.7071f);
        var fill = UnityEngine.Color.Lerp(bottom, top, y / (float)(height - 1));
        var pixel = UnityEngine.Color.Lerp(outline, fill, UnityEngine.Mathf.Clamp01(edge - 1.3f));
        pixel.a *= UnityEngine.Mathf.Clamp01(edge + 0.5f);
        if (selected && edge < 0f)
        {
            pixel = outline;
            pixel.a = 0.22f * UnityEngine.Mathf.Clamp01(1f + edge / 4f);
        }
        if (selected && System.Math.Abs(x - 45) + System.Math.Abs(y - 45) < 14)
            pixel = UnityEngine.Color.Lerp(bronze, ivory, (y - 31) / 40f);
        pixels[y * width + x] = pixel;
    }
    texture.SetPixels(pixels);
    texture.Apply();
    System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
    UnityEngine.Object.DestroyImmediate(texture);
    UnityEditor.AssetDatabase.ImportAsset(path, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
    var importer = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
    importer.textureType = UnityEditor.TextureImporterType.Sprite;
    importer.spriteImportMode = UnityEditor.SpriteImportMode.Single;
    importer.alphaIsTransparency = true;
    importer.mipmapEnabled = false;
    importer.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
    importer.SaveAndReimport();
    return UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>(path);
}

UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.ForceSynchronousImport);
string backgroundPath = art + "SonDoong_MenuBackdrop.png";
var backdropImporter = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(backgroundPath);
if (backdropImporter == null) throw new System.InvalidOperationException("The menu backdrop is missing.");
backdropImporter.npotScale = UnityEditor.TextureImporterNPOTScale.None;
backdropImporter.mipmapEnabled = false;
backdropImporter.wrapMode = UnityEngine.TextureWrapMode.Clamp;
backdropImporter.SaveAndReimport();
var background = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(backgroundPath);
var sourceFont = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Font>(art + "NotoSerif.ttf");
var lotus = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>("Assets/_Project/UI/Approved/Lotus_Gold.png");
if (background == null || sourceFont == null || lotus == null)
    throw new System.InvalidOperationException("Menu backdrop, Noto Serif, or the lotus sprite failed to import.");

string fontPath = art + "NotoSerif_Menu SDF.asset";
var font = UnityEditor.AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(fontPath);
string[] labels = { "Tiếp tục", "Chơi mới", "Cài đặt", "Thoát" };
const string title = "SƠN ĐOÒNG";
const string subtitle = "CÕI MỘNG KỲ THẦN";
if (font == null)
{
    font = TMPro.TMP_FontAsset.CreateFontAsset(sourceFont, 90, 9,
        UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 512, 512, TMPro.AtlasPopulationMode.Dynamic, false);
    if (font == null || !font.TryAddCharacters(title + subtitle + string.Concat(labels), out _))
        throw new System.InvalidOperationException("Noto Serif could not supply every menu glyph.");
    font.name = "NotoSerif_Menu SDF";
    font.atlasPopulationMode = TMPro.AtlasPopulationMode.Static;
    UnityEditor.AssetDatabase.CreateAsset(font, fontPath);
    UnityEditor.AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
    UnityEditor.AssetDatabase.AddObjectToAsset(font.material, font);
    UnityEditor.EditorUtility.SetDirty(font);
}

var regular = ButtonSurface("MenuButton_Normal", new UnityEngine.Color32(150, 126, 78, 255),
    new UnityEngine.Color32(8, 29, 24, 235), new UnityEngine.Color32(21, 42, 32, 235), false);
var hovered = ButtonSurface("MenuButton_Hovered", new UnityEngine.Color32(223, 177, 96, 255),
    new UnityEngine.Color32(13, 44, 33, 249), new UnityEngine.Color32(27, 62, 44, 249), false);
var focused = ButtonSurface("MenuButton_Selected", new UnityEngine.Color32(255, 210, 126, 255),
    new UnityEngine.Color32(7, 46, 30, 253), new UnityEngine.Color32(17, 64, 41, 253), true);
var disabled = ButtonSurface("MenuButton_Disabled", new UnityEngine.Color32(106, 98, 68, 255),
    new UnityEngine.Color32(17, 30, 25, 225), new UnityEngine.Color32(27, 38, 31, 225), false);

void SetText(TMPro.TMP_Text text, string value, float size, UnityEngine.Color color)
{
    text.font = font;
    text.fontSharedMaterial = font.material;
    text.text = value;
    text.fontSize = size;
    text.enableAutoSizing = false;
    text.fontStyle = TMPro.FontStyles.Normal;
    text.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
    text.color = color;
    text.raycastTarget = false;
}

foreach (string old in new[] { "C1_MainMenu_Theme", "TXT_Title", "TXT_Subtitle", "Chapter", "Journey" })
    root.Find(old)?.gameObject.SetActive(false);

var backgroundImage = root.Find("MainMenu_Backdrop")?.GetComponent<UnityEngine.UI.RawImage>();
if (backgroundImage == null)
{
    var go = new UnityEngine.GameObject("MainMenu_Backdrop", typeof(UnityEngine.RectTransform),
        typeof(UnityEngine.UI.RawImage), typeof(UnityEngine.UI.AspectRatioFitter));
    go.transform.SetParent(root, false);
    go.transform.SetAsFirstSibling();
    backgroundImage = go.GetComponent<UnityEngine.UI.RawImage>();
}
backgroundImage.texture = background;
backgroundImage.raycastTarget = false;
var fitter = backgroundImage.GetComponent<UnityEngine.UI.AspectRatioFitter>();
fitter.aspectRatio = background.width / (float)background.height;
fitter.aspectMode = UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent;

var crest = root.Find("MainMenu_Lotus")?.GetComponent<UnityEngine.UI.Image>();
if (crest == null)
{
    var go = new UnityEngine.GameObject("MainMenu_Lotus", typeof(UnityEngine.RectTransform), typeof(UnityEngine.UI.Image));
    go.transform.SetParent(root, false);
    crest = go.GetComponent<UnityEngine.UI.Image>();
}
crest.sprite = lotus;
crest.preserveAspect = true;
crest.raycastTarget = false;
Position(crest.rectTransform, 116, 92, 112, 96);

var titleText = root.Find("Title_SonDoong").GetComponent<TMPro.TMP_Text>();
var subtitleText = root.Find("Subtitle").GetComponent<TMPro.TMP_Text>();
SetText(titleText, title, 96, ivory);
SetText(subtitleText, subtitle, 29, bronze);
subtitleText.characterSpacing = 13;
Position(titleText.rectTransform, 78, 183, 745, 125);
Position(subtitleText.rectTransform, 149, 313, 620, 54);

string[] names = { "BTN_Continue", "BTN_NewGame", "BTN_Settings", "BTN_Quit" };
for (int i = 0; i < names.Length; i++)
{
    var button = root.Find(names[i]).GetComponent<UnityEngine.UI.Button>();
    Position((UnityEngine.RectTransform)button.transform, 93, 425 + i * 116, 450, 90);
    button.image.sprite = regular;
    button.image.type = UnityEngine.UI.Image.Type.Simple;
    button.image.color = UnityEngine.Color.white;
    button.transition = UnityEngine.UI.Selectable.Transition.SpriteSwap;
    button.spriteState = new UnityEngine.UI.SpriteState
    {
        highlightedSprite = hovered,
        pressedSprite = hovered,
        selectedSprite = focused,
        disabledSprite = disabled
    };
    var label = button.GetComponentInChildren<TMPro.TMP_Text>();
    SetText(label, labels[i], 39, ivory);
    Position(label.rectTransform, 90, 0, 345, 90);
    label.margin = UnityEngine.Vector4.zero;
}

if (!menu.TryGetComponent<UnityEngine.CanvasGroup>(out _)) menu.AddComponent<UnityEngine.CanvasGroup>();
menu.GetComponent<UnityEngine.UI.CanvasScaler>().matchWidthOrHeight = 1f;
UnityEditor.AssetDatabase.SaveAssets();
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
if (!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene))
    throw new System.InvalidOperationException("Unable to save the main menu.");
return "Saved main menu concept with four live buttons and embedded Vietnamese glyphs.";
