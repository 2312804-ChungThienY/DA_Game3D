using UnityEngine;

// Cổng sang chương sau (spec chapters/00): hiện khi requiredPuzzleId đã có; E → GameSession.LoadChapter.
public class ChapterExit : MonoBehaviour, IInteractable
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string requiredPuzzleId = WorldIds.RelicRestoredC1;
    [SerializeField] private string revealPuzzleId;
    [SerializeField] private string nextScene = GameSession.SecondChapterScene;
    [SerializeField] private string nextCheckpointId = "c2_cp_start";
    [SerializeField] private string label = "Đi theo luồng gió sang chương 2";
    [SerializeField] private string guardianName = "Chim Lạc";
    [SerializeField] private GameObject portalVisual;

    [Header("Khi chương sau chưa có trong bản build")]
    [SerializeField] private StoryCardPanel storyPanel;
    [SerializeField] private string endTitle = "Chương hoàn thành";
    [SerializeField, TextArea(3, 8)] private string endBody = "Chương tiếp theo đang được xây dựng. Tiến trình đã được lưu.";
    [SerializeField] private SaveService saveService;
    [SerializeField] private string exitCheckpointId;
    private bool opening;

    public string Prompt => Visible && !Open ? $"Nghe lời {guardianName} trước khi rời chương" : label;

    private void Awake()
    {
        if (worldState == null || portalVisual == null || !WorldIds.IsKnown(StateSet.Puzzles, requiredPuzzleId) ||
            (!string.IsNullOrEmpty(revealPuzzleId) && !WorldIds.IsKnown(StateSet.Puzzles, revealPuzzleId)))
        {
            Debug.LogError($"{name}: ChapterExit thiếu tham chiếu hoặc ID sai.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (worldState != null) worldState.Changed += Apply;
    }

    private void OnDisable()
    {
        if (worldState != null) worldState.Changed -= Apply;
    }

    private void Start() => Apply();

    private bool Open => worldState.Has(StateSet.Puzzles, requiredPuzzleId);
    private bool Visible => Open || (!string.IsNullOrEmpty(revealPuzzleId) && worldState.Has(StateSet.Puzzles, revealPuzzleId));

    private void Apply() => portalVisual.SetActive(Visible);

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && Visible && !opening &&
        AppRoot.Instance!=null&&AppRoot.Instance.Session.State==GameSession.SessionState.Playing;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!Open) { AppRoot.Instance.UI?.ShowToast($"Hãy hoàn thành lời đáp của {guardianName} trước khi rời chương.", 4); return; }

        opening=true;
        try
        {
            if (!GameSession.CanLoadScene(nextScene)||WorldIds.SceneOfCheckpoint(nextCheckpointId)!=nextScene)
            {
                if(saveService!=null&&!string.IsNullOrEmpty(exitCheckpointId)&&!saveService.SaveAt(exitCheckpointId))
                {AppRoot.Instance.UI?.ShowToast("Chưa lưu được tiến trình. Hãy thử lại trước khi về menu.",4);return;}
                if (storyPanel != null) storyPanel.ShowChapterEnd(endTitle, endBody);
                else AppRoot.Instance.UI?.ShowToast("Chương tiếp theo chưa có trong bản này");
                return;
            }
            AppRoot.Instance.Session.LoadChapter(nextScene, nextCheckpointId);
        }
        finally{opening=false;}
    }
}
