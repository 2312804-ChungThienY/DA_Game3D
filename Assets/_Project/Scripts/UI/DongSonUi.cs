using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class DongSonUi
{
    private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    public static readonly Color Ivory = new Color32(247, 228, 183, 255);

    public static Sprite Sprite(string key)
    {
        if (!sprites.TryGetValue(key, out Sprite sprite))
        {
            sprite = Resources.Load<Sprite>("DongSonUI/" + key);
            sprites[key] = sprite;
        }
        return sprite;
    }

    public static void Paint(Image image, string sprite)
    {
        if (image == null || string.IsNullOrEmpty(sprite) || Sprite(sprite) == null) return;
        image.overrideSprite = null;
        image.sprite = Sprite(sprite);
        image.color = Color.white;
        image.type = image.sprite.border.sqrMagnitude > 0 ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
    }

    public static void Skin(Button button)
    {
        if (button == null || button.image == null || Sprite("ButtonIdle") == null) return;
        Paint(button.image, "ButtonIdle");
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState
        {
            highlightedSprite = Sprite("ButtonHover"),
            pressedSprite = Sprite("ButtonPressed"),
            selectedSprite = Sprite("ButtonHover"),
            disabledSprite = Sprite("ButtonPressed")
        };
        var label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.color = Ivory;
    }

    public static void Place(RectTransform child, Transform parent, float x, float y, float w, float h)
    {
        if (child.parent != parent) child.SetParent(parent, false);
        child.anchorMin = child.anchorMax = new Vector2(.5f, .5f);
        child.pivot = new Vector2(.5f, .5f);
        child.localScale = Vector3.one;
        child.anchoredPosition = new Vector2(x, y);
        child.sizeDelta = new Vector2(w, h);
    }

    public static Image Image(string name, Transform parent, string sprite, float x, float y, float w, float h)
    {
        var result = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        Place(result.rectTransform, parent, x, y, w, h);
        result.raycastTarget = false;
        Paint(result, sprite);
        return result;
    }

    public static TMP_Text Label(string name, Transform parent, TMP_Text source, string text, float x, float y, float w, float h, float size,
                                 TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var label = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        if (source != null) label.font = source.font;
        LabelStyle(label, size, alignment);
        Place(label.rectTransform, parent, x, y, w, h);
        label.text = text;
        return label;
    }

    private static void LabelStyle(TMP_Text label, float size, TextAlignmentOptions alignment)
    {
        label.color = Ivory;
        label.fontSize = size;
        label.enableAutoSizing = false;
        label.alignment = alignment;
        label.raycastTarget = false;
    }

    public static Button Button(string name, Transform parent, TMP_Text font, string title, float x, float y, float w, float h)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(UIButtonSound));
        var button = obj.GetComponent<Button>();
        button.targetGraphic = obj.GetComponent<Image>();
        Place((RectTransform)obj.transform, parent, x, y, w, h);
        Label("Label", obj.transform, font, title, 0, 0, w - 32, h, 24);
        Skin(button);
        return button;
    }

    public static RectTransform Card(Transform parent, float width, float height, int corner = 48)
    {
        var card = Image("Phù điêu Đông Sơn", parent, "JadeBackground", 0, 0, width, height).rectTransform;
        var borderImage = Image("Viền phù điêu", card, "Frame", 0, 0, width, height);
        if (borderImage.sprite != null && corner != 48)
        {
            string key = "Frame:" + corner;
            if (!sprites.TryGetValue(key, out var variant))
            {
                var sprite = borderImage.sprite;
                variant = UnityEngine.Sprite.Create(sprite.texture, sprite.rect, Vector2.one * .5f,
                    sprite.pixelsPerUnit, 0, SpriteMeshType.FullRect, Vector4.one * corner);
                sprites[key] = variant;
            }
            borderImage.sprite = variant;
        }
        var border = borderImage.rectTransform;
        border.anchorMin = Vector2.zero;
        border.anchorMax = Vector2.one;
        border.offsetMin = border.offsetMax = Vector2.zero;
        return card;
    }

    public static void Heading(Transform card, TMP_Text font, string title, float y, float width)
    {
        Image("Đĩa tiêu đề", card, "Header", 0, y + 6, width, 96);
        Label("Tiêu đề", card, font, title, 0, y - 6, width - 36, 40, 28);
    }

    public static void HidePrevious(Transform panel, Transform card)
    {
        foreach (Transform child in panel)
            if (child != card) child.gameObject.SetActive(false);
    }

    public static void ScrollBody(TMP_Text text, Transform card, float x, float y, float w, float h)
    {
        var scroll = new GameObject("Cuộn nội dung", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        var rect = (RectTransform)scroll.transform;
        Place(rect, card, x, y, w, h);
        scroll.GetComponent<Image>().color = new Color(.025f, .10f, .073f, .72f);
        var control = scroll.GetComponent<ScrollRect>();
        control.viewport = rect;
        control.content = text.rectTransform;
        control.horizontal = false;
        control.movementType = ScrollRect.MovementType.Clamped;
        control.scrollSensitivity = 36;
        text.transform.SetParent(rect, false);
        text.rectTransform.anchorMin = new Vector2(0, 1);
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.pivot = new Vector2(.5f, 1);
        text.rectTransform.anchoredPosition = Vector2.zero;
        text.rectTransform.sizeDelta = new Vector2(-32, 0);
        text.margin = new Vector4(0, 9, 0, 16);
        LabelStyle(text, 22, TextAlignmentOptions.TopLeft);
        var fitter = text.GetComponent<ContentSizeFitter>() ?? text.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    public static void StyleStory(GameObject panel, TMP_Text title, TMP_Text body, Button continueButton, bool campfire)
    {
        var card = panel.transform.Find("Phù điêu Đông Sơn") as RectTransform;
        if (card == null)
        {
            card = Card(panel.transform, 840, 540);
            Image("Đĩa tiêu đề", card, "Header", 0, 218, 575, 120);
            Image("Lư lửa", card, "Fire", 0, 83, 140, 140);
            Place(title.rectTransform, card, 0, 202, 525, 52);
            LabelStyle(title, 31, TextAlignmentOptions.Center);
            ScrollBody(body, card, 0, 4, 704, 325);
            Place((RectTransform)continueButton.transform, card, 0, -212, 266, 56);
            Skin(continueButton);
            HidePrevious(panel.transform, card);
        }
        card.sizeDelta = campfire ? new Vector2(780, 480) : new Vector2(840, 540);
        float half = card.sizeDelta.y / 2;
        Place(title.rectTransform, card, 0, half - 68, 525, 52);
        Place((RectTransform)card.Find("Đĩa tiêu đề"), card, 0, half - 52, 575, 120);
        card.Find("Lư lửa").gameObject.SetActive(campfire);
        Place((RectTransform)body.transform.parent, card, 0, campfire ? -56 : 4, campfire ? 638 : 704, campfire ? 130 : 325);
        body.alignment = campfire ? TextAlignmentOptions.Center : TextAlignmentOptions.TopLeft;
        Place((RectTransform)continueButton.transform, card, 0, -half + 58, 266, 56);
    }
}
