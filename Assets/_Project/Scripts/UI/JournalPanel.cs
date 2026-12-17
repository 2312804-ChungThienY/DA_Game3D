using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Nhật ký (phím J): mục tiêu hiện tại, các bia đã đọc (mục Tri thức) và Điểm Tri Thức.
// Điểm suy ra từ tập QuizFirstTry, không lưu bộ đếm riêng (spec phần 44).
public class JournalPanel : MonoBehaviour, IUiPauseOwner
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text objectiveSource;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text knowledgeText;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private Button closeButton;
    [SerializeField] private LoreDefinition[] allLore;

    private InputReader input;

    public bool IsOpen => panel != null && panel.activeSelf;

    private void Awake()
    {
        if (worldState == null || panel == null || objectiveText == null || knowledgeText == null ||
            pointsText == null || closeButton == null || allLore == null)
        {
            Debug.LogError($"{name}: JournalPanel thiếu tham chiếu.", this);
            enabled = false;
            return;
        }
        closeButton.onClick.AddListener(Close);
        var card = DongSonUi.Card(panel.transform, 860, 620, 42);
        DongSonUi.Heading(card, objectiveText, "NHẬT KÝ HÀNH TRÌNH", 250, 642);
        DongSonUi.Place(objectiveText.rectTransform, card, -241, 72, 301, 303);
        objectiveText.alignment = TextAlignmentOptions.TopLeft;
        objectiveText.fontSize = 22;
        DongSonUi.Place(pointsText.rectTransform, card, -241, -152, 301, 83);
        pointsText.alignment = TextAlignmentOptions.MidlineLeft;
        pointsText.fontSize = 20;
        DongSonUi.ScrollBody(knowledgeText, card, 159, 9, 456, 388);
        DongSonUi.Place((RectTransform)closeButton.transform, card, 0, -252, 200, 44);
        DongSonUi.Skin(closeButton);
        DongSonUi.HidePrevious(panel.transform, card);
        panel.SetActive(false);
    }

    private void Start() => input = AppRoot.Instance != null ? AppRoot.Instance.Input : null;

    private void Update()
    {
        if (input == null || !input.IsReady || !input.Journal.WasPressedThisFrame()) return;
        if (IsOpen) Close();
        else if (input.GameplayEnabled) Open();
    }

    public void Open()
    {
        GameSession session = AppRoot.Instance != null ? AppRoot.Instance.Session : null;
        if (!enabled || IsOpen || session == null || !session.PushUiPause(this)) return;

        // Gameplay đã tắt; bật riêng phím J để đóng bằng chính phím mở.
        input.Journal.Enable();
        panel.SetActive(true);
        SoundscapeRuntime.Play(SoundCue.PanelOpen);
        Refresh();
        Canvas.ForceUpdateCanvases();
        var scroll=knowledgeText.GetComponentInParent<ScrollRect>();
        if(scroll){scroll.StopMovement();scroll.verticalNormalizedPosition=1;}
    }

    public void Close()
    {
        if (!IsOpen) return;
        SoundscapeRuntime.Play(SoundCue.PanelClose);
        panel.SetActive(false);
        if (AppRoot.Instance != null) AppRoot.Instance.Session.PopUiPause(this);
        if (input != null && !input.GameplayEnabled) input.Journal.Disable();
    }

    public void CloseFromBack() => Close();

    private void Refresh()
    {
        string objective = objectiveSource != null ? objectiveSource.text.Replace("MỤC TIÊU\n", string.Empty) : string.Empty;
        objectiveText.text = $"<b>Mục tiêu</b>\n{objective}";

        StringBuilder text = new StringBuilder("<b>Tri thức</b>\n");
        int read = 0;
        foreach (LoreDefinition lore in allLore)
        {
            if (lore == null || !worldState.Has(StateSet.Lore, lore.loreId)) continue;
            read++;
            text.Append($"\n<b>{lore.title}</b> <i>({ContentTagText.Label(lore.tag)})</i>\n{lore.body}\n");
        }
        if (read == 0) text.Append("\nChưa đọc bia nào. Bật đèn (F) và lại gần bia đá để đọc.");
        text.Append("\n\n<b>Manh mối khám phá</b>\n");
        int clues=0;
        foreach(string id in PuzzleCluePickup.AllClueIds)if(worldState.Has(StateSet.Flags,id)){clues++;text.Append("\n<b>"+PuzzleCluePickup.Title(id)+"</b>\n"+PuzzleCluePickup.Body(id)+"\n");}
        if(clues==0)text.Append("Tìm lời nhắn ở Trại Giếng Trời và các bản chép dọc hành trình.");
        if(worldState.Has(StateSet.Puzzles,"c2_linhthan_done"))
            text.Append("\n\n<b>"+ChapterMemoryNotes.ChimLacTitle+"</b> <i>(Hư cấu)</i>\n"+ChapterMemoryNotes.ChimLacBody+"\n");
        if(worldState.Has(StateSet.Puzzles,WorldIds.LinhThanDoneC3))
            text.Append("\n\n<b>"+ChapterMemoryNotes.SonTinhTitle+"</b> <i>(Hư cấu)</i>\n"+ChapterMemoryNotes.SonTinhBody+"\n");
        if(worldState.Has(StateSet.Puzzles,WorldIds.LinhThanDoneC4))
            text.Append("\n\n<b>"+ChapterMemoryNotes.ThuyTinhTitle+"</b> <i>(Hư cấu)</i>\n"+ChapterMemoryNotes.ThuyTinhBody+"\n");
        if(worldState.Has(StateSet.Flags,WorldIds.Ending1)||worldState.Has(StateSet.Flags,WorldIds.Ending2))
        {
            text.Append("\n\n<b>Thành tựu</b>\n");
            if(worldState.Has(StateSet.Flags,WorldIds.Ending1))text.Append("\n<b>"+EndingController.Title1+"</b>\n"+EndingController.Note1+"\n");
            if(worldState.Has(StateSet.Flags,WorldIds.Ending2))text.Append("\n<b>"+EndingController.Title2+"</b>\n"+EndingController.Note2+"\n");
        }
        JourneyGuidance.AppendNotes(text, worldState, input);
        JourneyFieldNotes.AppendRead(text, worldState);
        knowledgeText.text = text.ToString();
        pointsText.text = $"Bia đã đọc: {read}/{allLore.Length}\nĐiểm Tri Thức: {worldState.Count(StateSet.QuizFirstTry)}";
    }
}
