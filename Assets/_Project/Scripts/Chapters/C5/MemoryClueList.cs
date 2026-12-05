using System.Text;
using TMPro;
using UnityEngine;

// Adds C5 notes to the existing journal view; points remain derived from QuizFirstTry.
public sealed class MemoryClueList : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private JournalPanel journal;
    [SerializeField] private TMP_Text knowledgeText;
    private string baseText, lastRendered;
    private int lastPoints = -1;
    public static string BuildClues(int points)
    {
        var text = new StringBuilder();
        if (points >= 5) text.Append("\nTrống còn một vành chưa từng được khắc trên đàn.");
        if (points >= 10) text.Append("\nVành ấy chỉ hiện nơi bốn ánh sáng Linh Thần gặp nhau.");
        if (points >= 15) text.Append("\nBốn ánh sáng chỉ thắp lên khi trống bốn vành đã vang.");
        if (points >= 20) text.Append("\nĐứng giữa giao điểm, rọi đèn vào phiến đá không chữ sau đàn.");
        return text.Length == 0 ? string.Empty : "\n\n<b>Ghi chú bên lề</b>" + text;
    }
    private void LateUpdate()
    {
        if (!journal || !journal.IsOpen || !knowledgeText || !worldState) return;
        int points = worldState.Count(StateSet.QuizFirstTry);
        bool refreshed = knowledgeText.text != lastRendered;
        if (refreshed) baseText = knowledgeText.text;
        if (!refreshed && lastPoints == points) return;
        lastPoints = points; lastRendered = baseText + BuildClues(points); knowledgeText.text = lastRendered;
    }
}
