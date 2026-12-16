using TMPro;
using UnityEngine;

// Đổi cách hiển thị của một nhãn mà không đổi TMP_Text.text, vì Nhật ký và các bài kiểm còn đọc chuỗi gốc.
[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class HudLabelFormat : MonoBehaviour, ITextPreprocessor
{
    public enum Mode { Objective, BossTitle, LanternHint }

    [SerializeField] private Mode mode;

    private const string ObjectiveHeader = "MỤC TIÊU\n";

    private void OnEnable()
    {
        TMP_Text label = GetComponent<TMP_Text>();
        label.textPreprocessor = this;
        label.SetAllDirty();
    }

    private void OnDisable()
    {
        TMP_Text label = GetComponent<TMP_Text>();
        if (ReferenceEquals(label.textPreprocessor, this)) label.textPreprocessor = null;
    }

    public string PreprocessText(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        switch (mode)
        {
            case Mode.Objective: return text.StartsWith(ObjectiveHeader) ? text.Substring(ObjectiveHeader.Length) : text;
            case Mode.BossTitle: return text.Replace("  ", " · ").ToUpper(System.Globalization.CultureInfo.InvariantCulture);
            default: return text == "Giữ chuột phải để chiếu tập trung" ? "Chuột phải · Chiếu tập trung" : text;
        }
    }
}
