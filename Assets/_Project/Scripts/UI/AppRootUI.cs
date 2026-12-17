using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Các bảng dùng chung cho mọi scene: tạm dừng, cài đặt, màn chết, hộp xác nhận, thông báo ngắn.
public class AppRootUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private GameObject confirmPanel;

    [Header("Pause")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseSettingsButton;
    [SerializeField] private Button pauseMenuButton;

    [Header("Death")]
    [SerializeField] private Button respawnButton;
    [SerializeField] private Button deathMenuButton;

    [Header("Settings")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Button settingsBackButton;

    [Header("Confirm")]
    [SerializeField] private TMP_Text confirmText;
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;

    [Header("Toast")]
    [SerializeField] private TMP_Text toastText;
    [SerializeField] private GameObject toastGroup;

    private Action pendingConfirm;
    private Coroutine toastRoutine;
    private CanvasGroup suspendedMenu;
    private GameObject menuSelection;
    private readonly Dictionary<Slider, TMP_Text> reliefSliderValues = new Dictionary<Slider, TMP_Text>();

    private static GameSession Session => AppRoot.Instance != null ? AppRoot.Instance.Session : null;
    private static SettingsService Settings => AppRoot.Instance != null ? AppRoot.Instance.Settings : null;

    private void Awake()
    {
        if (pausePanel == null || settingsPanel == null || deathPanel == null || confirmPanel == null ||
            resumeButton == null || pauseSettingsButton == null || pauseMenuButton == null ||
            respawnButton == null || deathMenuButton == null || volumeSlider == null ||
            sensitivitySlider == null || fullscreenToggle == null || settingsBackButton == null ||
            confirmText == null || confirmYesButton == null || confirmNoButton == null || toastText == null)
        {
            Debug.LogError($"{name}: AppRootUI thiếu tham chiếu.", this);
            enabled = false;
            return;
        }

        resumeButton.onClick.AddListener(() => Session?.Resume());
        pauseSettingsButton.onClick.AddListener(OpenSettings);
        pauseMenuButton.onClick.AddListener(() => Session?.ReturnToMainMenu());
        respawnButton.onClick.AddListener(() => Session?.Respawn());
        deathMenuButton.onClick.AddListener(() => Session?.ReturnToMainMenu());
        settingsBackButton.onClick.AddListener(CloseSettings);
        confirmYesButton.onClick.AddListener(ConfirmYes);
        confirmNoButton.onClick.AddListener(CloseConfirm);

        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        sensitivitySlider.minValue = SettingsService.MinSensitivity;
        sensitivitySlider.maxValue = SettingsService.MaxSensitivity;
        volumeSlider.onValueChanged.AddListener(v => Settings?.SetMasterVolume(v));
        if(musicSlider!=null){musicSlider.minValue=0;musicSlider.maxValue=1;musicSlider.onValueChanged.AddListener(v=>Settings?.SetMusicVolume(v));}
        if(sfxSlider!=null){sfxSlider.minValue=0;sfxSlider.maxValue=1;sfxSlider.onValueChanged.AddListener(v=>Settings?.SetSfxVolume(v));}
        if(qualityDropdown!=null)qualityDropdown.onValueChanged.AddListener(v=>Settings?.SetQuality(v));
        sensitivitySlider.onValueChanged.AddListener(v => Settings?.SetMouseSensitivity(v));
        fullscreenToggle.onValueChanged.AddListener(v => Settings?.SetFullscreen(v));

        BuildReliefPanels();
        HideAll();
    }

    private void BuildReliefPanels()
    {
        TMP_Text font = settingsBackButton.GetComponentInChildren<TMP_Text>(true);
        var settingsCard = DongSonUi.Card(settingsPanel.transform, 880, 720);
        DongSonUi.Heading(settingsCard, font, "SETTINGS", 292, 480);
        PlaceSlider(settingsCard, font, volumeSlider, "Master Volume", 184, true);
        PlaceSlider(settingsCard, font, musicSlider, "Music", 106, true);
        PlaceSlider(settingsCard, font, sfxSlider, "Sound Effects", 28, true);
        PlaceSlider(settingsCard, font, sensitivitySlider, "Mouse Sensitivity", -50, false);
        if (qualityDropdown != null)
        {
            DongSonUi.Label("Chất lượng", settingsCard, font, "Graphics Quality", -238, -131, 245, 50, 25, TextAlignmentOptions.MidlineLeft);
            if (qualityDropdown.options.Count == 2)
            {
                qualityDropdown.options[0].text = "Low";
                qualityDropdown.options[1].text = "Medium";
                qualityDropdown.RefreshShownValue();
            }
            DongSonUi.Place((RectTransform)qualityDropdown.transform, settingsCard, 124, -131, 420, 53);
            DongSonUi.Paint(qualityDropdown.targetGraphic as Image, "ButtonPressed");
            if (qualityDropdown.captionText != null)
                DongSonUi.Place(qualityDropdown.captionText.rectTransform, qualityDropdown.transform, 2, 0, 267, 40);
        }
        DongSonUi.Place((RectTransform)fullscreenToggle.transform, settingsCard, -235, -210, 250, 62);
        DongSonUi.Paint(fullscreenToggle.targetGraphic as Image, "Slot");
        DongSonUi.Paint(fullscreenToggle.graphic as Image, "Lotus");
        if (fullscreenToggle.targetGraphic != null)
            DongSonUi.Place(fullscreenToggle.targetGraphic.rectTransform, fullscreenToggle.transform, -104, 0, 37, 37);
        var fullLabel = fullscreenToggle.GetComponentInChildren<TMP_Text>(true);
        if (fullLabel != null)
        {
            fullLabel.text = "Fullscreen";
            DongSonUi.Place(fullLabel.rectTransform, fullscreenToggle.transform, 27, 0, 199, 50);
            fullLabel.alignment = TextAlignmentOptions.MidlineLeft;
        }
        DongSonUi.Place((RectTransform)settingsBackButton.transform, settingsCard, 0, -285, 240, 64);
        if (font != null) font.text = "Back";
        DongSonUi.Skin(settingsBackButton);
        DongSonUi.HidePrevious(settingsPanel.transform, settingsCard);

        var deathCard = DongSonUi.Card(deathPanel.transform, 820, 520);
        DongSonUi.Heading(deathCard, font, "LINH MẠCH CHƯA TẮT", 195, 650);
        DongSonUi.Label("Thông báo hồi sinh", deathCard, font, "Trở lại mốc đã lưu để tiếp tục hành trình.", 0, 20, 680, 100, 26);
        DongSonUi.Place((RectTransform)respawnButton.transform, deathCard, -142, -157, 248, 62);
        DongSonUi.Place((RectTransform)deathMenuButton.transform, deathCard, 142, -157, 248, 62);
        DongSonUi.Skin(respawnButton);
        DongSonUi.Skin(deathMenuButton);
        DongSonUi.HidePrevious(deathPanel.transform, deathCard);
    }

    private void PlaceSlider(Transform card, TMP_Text font, Slider slider, string title, float y, bool percent)
    {
        if (slider == null) return;
        DongSonUi.Label(title, card, font, title, -238, y, 245, 50, 25, TextAlignmentOptions.MidlineLeft);
        DongSonUi.Place((RectTransform)slider.transform, card, 124, y, 420, 28);
        if (slider.transform.Find("Background") is RectTransform background)
        {
            DongSonUi.Place(background, slider.transform, 0, 0, 420, 12);
            DongSonUi.Paint(background.GetComponent<Image>(), "Track");
        }
        else
        {
            var track = DongSonUi.Image("Đường trượt", slider.transform, "Track", 0, 0, 420, 12);
            track.transform.SetAsFirstSibling();
        }
        if (slider.fillRect != null && slider.fillRect.TryGetComponent<Image>(out var fill))
        {
            DongSonUi.Paint(fill, "Track");
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = slider.normalizedValue;
            fill.color = new Color(1f, .88f, .60f);
        }
        if (slider.handleRect != null)
        {
            slider.handleRect.sizeDelta = new Vector2(32, 32);
            DongSonUi.Paint(slider.handleRect.GetComponent<Image>(), "Lotus");
        }
        var value = DongSonUi.Label("Giá trị " + title, card, font, "", 304, y + 25, 67, 24, 18);
        reliefSliderValues.Add(slider, value);
        string Format(float number) => percent ? number.ToString("P0") : number.ToString("0.00");
        value.text = Format(slider.value);
        slider.onValueChanged.AddListener(number => value.text = Format(number));
    }

    public void HideAll()
    {
        if (!enabled) return;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        deathPanel.SetActive(false);
        confirmPanel.SetActive(false);
        pendingConfirm = null;
        RestoreMenuSelection();
        if(toastGroup!=null)toastGroup.SetActive(false);
    }

    public void ShowPause(bool show)
    {
        if (!enabled) return;
        if (pausePanel.activeSelf != show)
            SoundscapeRuntime.Play(show ? SoundCue.PanelOpen : SoundCue.PanelClose);
        settingsPanel.SetActive(false);
        pausePanel.SetActive(show);
    }

    public void ShowDeath(bool show)
    {
        if (!enabled) return;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        deathPanel.SetActive(show);
    }

    public void OpenSettings()
    {
        if (!enabled) return;
        if (!settingsPanel.activeSelf) SoundscapeRuntime.Play(SoundCue.PanelOpen);
        SettingsService settings = Settings;
        if (settings != null)
        {
            volumeSlider.SetValueWithoutNotify(settings.MasterVolume);
            if(musicSlider!=null)musicSlider.SetValueWithoutNotify(settings.MusicVolume);
            if(sfxSlider!=null)sfxSlider.SetValueWithoutNotify(settings.SfxVolume);
            if(qualityDropdown!=null)qualityDropdown.SetValueWithoutNotify(settings.QualityLevel);
            sensitivitySlider.SetValueWithoutNotify(settings.MouseSensitivity);
            fullscreenToggle.SetIsOnWithoutNotify(settings.Fullscreen);
        }
        foreach (var row in reliefSliderValues)
            row.Value.text = row.Key.value.ToString(row.Key == sensitivitySlider ? "0.00" : "P0");
        settingsPanel.SetActive(true);
        FocusMenuModal(settingsBackButton);
    }

    public void CloseSettings()
    {
        if (!enabled) return;
        if (settingsPanel.activeSelf) SoundscapeRuntime.Play(SoundCue.PanelClose);
        Settings?.Flush();
        settingsPanel.SetActive(false);
        RestoreMenuSelection();
    }

    public void ShowConfirm(string message, Action onYes)
    {
        if (!enabled) return;
        confirmText.text = message;
        pendingConfirm = onYes;
        confirmPanel.SetActive(true);
        FocusMenuModal(confirmNoButton);
    }

    // Đóng lớp trên cùng. Trả về false nếu không có lớp phụ nào để đóng.
    public bool HandleBack()
    {
        if (!enabled) return false;
        if (confirmPanel.activeSelf)
        {
            CloseConfirm();
            return true;
        }
        if (settingsPanel.activeSelf)
        {
            CloseSettings();
            return true;
        }
        return false;
    }

    public void ShowToast(string message, float seconds = 2f)
    {
        if (!enabled) return;
        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastRoutine = StartCoroutine(ToastRoutine(message, seconds));
    }

    private IEnumerator ToastRoutine(string message, float seconds)
    {
        toastText.text = message;
        toastText.gameObject.SetActive(true);
        if(toastGroup!=null)toastGroup.SetActive(true);
        yield return new WaitForSecondsRealtime(seconds);
        toastText.gameObject.SetActive(false);
        if(toastGroup!=null)toastGroup.SetActive(false);
        toastRoutine = null;
    }

    private void ConfirmYes()
    {
        Action action = pendingConfirm;
        CloseConfirm();
        action?.Invoke();
    }

    private void CloseConfirm()
    {
        pendingConfirm = null;
        confirmPanel.SetActive(false);
        RestoreMenuSelection();
    }

    private void FocusMenuModal(Button defaultButton)
    {
        GameObject selected = EventSystem.current?.currentSelectedGameObject;
        if (selected == null) return;

        MainMenuController menu = selected.GetComponentInParent<MainMenuController>();
        if (menu == null || !menu.TryGetComponent(out CanvasGroup canvasGroup)) return;

        suspendedMenu = canvasGroup;
        menuSelection = selected;
        suspendedMenu.interactable = false;
        suspendedMenu.blocksRaycasts = false;
        defaultButton.Select();
    }

    private void RestoreMenuSelection()
    {
        if (suspendedMenu != null)
        {
            suspendedMenu.interactable = true;
            suspendedMenu.blocksRaycasts = true;
            if (menuSelection != null && menuSelection.activeInHierarchy)
                EventSystem.current?.SetSelectedGameObject(menuSelection);
        }

        suspendedMenu = null;
        menuSelection = null;
    }
}
