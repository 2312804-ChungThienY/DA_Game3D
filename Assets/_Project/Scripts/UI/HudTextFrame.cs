using TMPro;
using UnityEngine;

// Khung nhắc chỉ hiện khi nhãn bên trong đang bật và có chữ. Bề rộng do ContentSizeFitter lo.
[DefaultExecutionOrder(260)]
[RequireComponent(typeof(CanvasGroup))]
public class HudTextFrame : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private CanvasGroup group;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.interactable = group.blocksRaycasts = false;
    }

    private void LateUpdate()
    {
        float alpha = label != null && label.enabled && !string.IsNullOrEmpty(label.text) ? 1f : 0f;
        if (group.alpha != alpha) group.alpha = alpha;
    }
}
