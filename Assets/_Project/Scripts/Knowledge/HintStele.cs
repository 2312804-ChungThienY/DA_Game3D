using TMPro;
using UnityEngine;

// Bia gợi ý ở chỗ chơi: câu ví von khắc sẵn trên mặt đá, đọc được cả khi chưa bật đèn. E phóng to lời khắc.
// Trụ hướng dẫn trong danh mục lưu riêng với bia tri thức.
public sealed class HintStele : MonoBehaviour, IInteractable
{
    [SerializeField] private string title = "Lời đá";
    [SerializeField, TextArea(2, 6)] private string verse;
    [SerializeField] private TMP_Text text3D;
    [SerializeField] private StoryCardPanel readPanel;

    public string Title => title;
    public string Verse => verse;
    public string Prompt => $"Đọc lời đá: {title}";

    private void Awake()
    {
        if (string.IsNullOrWhiteSpace(verse) || text3D == null || readPanel == null)
        {
            Debug.LogError($"{name}: HintStele thiếu lời khắc, chữ 3D hoặc bảng đọc.", this);
            enabled = false;
            return;
        }
        text3D.text = verse;
    }

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && !readPanel.IsOpen;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!JourneyFieldNotes.TryFind(name, out var note))
        {
            readPanel.Show(title, Unwrap(verse));
            return;
        }
        var world = FindAnyObjectByType<WorldStateStore>();
        readPanel.TryShow(note.Title, note.Body, () => world?.TryAdd(StateSet.Flags, note.Id));
    }

    // Lời khắc ngắt dòng theo bề rộng mặt đá; trên bảng đọc thì nối lại, chỉ xuống dòng sau dấu câu.
    private static string Unwrap(string carved)
    {
        string[] lines = carved.Split('\n');
        string result = lines[0];
        for (int i = 1; i < lines.Length; i++)
        {
            string previous = lines[i - 1].TrimEnd();
            bool pause = previous.Length > 0 && ",.;:!?…".IndexOf(previous[previous.Length - 1]) >= 0;
            result += (pause ? "\n" : " ") + lines[i].Trim();
        }
        return result;
    }
}
