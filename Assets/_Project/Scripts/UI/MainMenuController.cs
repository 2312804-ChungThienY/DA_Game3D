using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    private Button aboutButton;
    private GameObject aboutPanel;
    private bool canContinue;

    private void Awake()
    {
        if (newGameButton == null || continueButton == null || settingsButton == null || quitButton == null)
        {
            Debug.LogError($"{name}: MainMenuController thiếu nút.", this);
            enabled = false;
            return;
        }

        newGameButton.onClick.AddListener(OnNewGame);
        continueButton.onClick.AddListener(() => AppRoot.Instance.Session.Continue());
        settingsButton.onClick.AddListener(() => AppRoot.Instance.UI.OpenSettings());
        quitButton.onClick.AddListener(() => AppRoot.Instance.Session.QuitGame());
        BuildAbout();
    }

    private void Start()
    {
        // Tiếp tục chỉ bật khi có bản lưu hợp lệ.
        canContinue = SaveService.HasValidSave();
        continueButton.interactable = canContinue;
        if (continueButton.interactable)
        {
            continueButton.Select();
            return;
        }

        TMP_Text label = continueButton.GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            Color color = label.color;
            color.a = 0.5f;
            label.color = color;
        }
        newGameButton.Select();
    }

    private void BuildAbout()
    {
        Transform menu = quitButton.transform.parent;
        Transform lotus = menu.Find("MainMenu_Lotus");
        if (lotus != null) lotus.gameObject.SetActive(false);
        var font = quitButton.GetComponentInChildren<TMP_Text>(true);
        var quitRect = (RectTransform)quitButton.transform;
        aboutButton = DongSonUi.Button("BTN_About", menu, font, "About", 0, 0, 448, 84);
        var aboutRect = (RectTransform)aboutButton.transform;
        aboutRect.anchorMin = quitRect.anchorMin;
        aboutRect.anchorMax = quitRect.anchorMax;
        aboutRect.pivot = quitRect.pivot;
        var aboutLabel = aboutButton.GetComponentInChildren<TMP_Text>(true);
        aboutLabel.alignment = font.alignment;
        aboutLabel.fontSize = font.fontSize;
        aboutLabel.rectTransform.anchorMin = font.rectTransform.anchorMin;
        aboutLabel.rectTransform.anchorMax = font.rectTransform.anchorMax;
        aboutLabel.rectTransform.offsetMin = font.rectTransform.offsetMin;
        aboutLabel.rectTransform.offsetMax = font.rectTransform.offsetMax;
        aboutRect.sizeDelta = quitRect.sizeDelta;
        var buttons = new[] { continueButton, newGameButton, settingsButton, aboutButton, quitButton };
        Vector2 first = ((RectTransform)continueButton.transform).anchoredPosition;
        for (int i = 0; i < buttons.Length; i++)
        {
            var buttonRect = (RectTransform)buttons[i].transform;
            buttonRect.anchoredPosition = first + Vector2.down * (104 * i);
            buttonRect.sizeDelta = new Vector2(450, 90);
            DongSonUi.Skin(buttons[i]);
        }

        var overlay = new GameObject("Giới thiệu", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)overlay.transform;
        rect.SetParent(menu, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        overlay.GetComponent<Image>().color = new Color(0, .025f, .02f, .82f);
        aboutPanel = overlay;
        var card = DongSonUi.Card(rect, 1120, 572);
        DongSonUi.Heading(card, font, "DEVELOPMENT TEAM", 218, 660);
        AddAboutRow(card, font, 126, "Name", "Student ID", "Role", "Contribution");
        AddAboutRow(card, font, 47, "Nguyễn Thăn Thiêng", "2312755", "Team Lead", "Developed Chapters 3 and 4");
        AddAboutRow(card, font, -39, "Nguyễn Ngọc Bảo Thịnh", "2312757", "Team Member", "Developed Chapter 5");
        AddAboutRow(card, font, -125, "Chung Thiện Ý", "", "Team Member", "Developed Chapters 1 and 2");
        Button back = DongSonUi.Button("BTN_About_Back", card, font, "Back", 0, -224, 240, 64);
        aboutButton.onClick.AddListener(() => { SetAbout(true); back.Select(); });
        back.onClick.AddListener(() => SetAbout(false));
        aboutPanel.SetActive(false);
    }

    private static void AddAboutRow(Transform card, TMP_Text font, float y, string name, string id, string role, string work)
    {
        DongSonUi.Label("Tên", card, font, name, -385, y, 252, 68, 21, TextAlignmentOptions.MidlineLeft);
        DongSonUi.Label("MSSV", card, font, id, -183, y, 125, 68, 21);
        DongSonUi.Label("Vai trò", card, font, role, -38, y, 155, 68, 21);
        DongSonUi.Label("Phân công", card, font, work, 269, y, 428, 68, 21, TextAlignmentOptions.MidlineLeft);
    }

    private void SetAbout(bool open)
    {
        aboutPanel.SetActive(open);
        newGameButton.interactable = settingsButton.interactable = aboutButton.interactable = quitButton.interactable = !open;
        continueButton.interactable = !open && canContinue;
        if (!open) aboutButton.Select();
    }

    private void Update()
    {
        if (aboutPanel != null && aboutPanel.activeSelf && AppRoot.Instance.Input.UICancel.WasPressedThisFrame())
            SetAbout(false);
    }

    private void OnNewGame()
    {
        if (SaveService.HasValidSave())
        {
            AppRoot.Instance.UI.ShowConfirm(
                "Starting a new game will erase your saved progress. Continue?",
                () => AppRoot.Instance.Session.NewGame());
        }
        else
        {
            AppRoot.Instance.Session.NewGame();
        }
    }
}
