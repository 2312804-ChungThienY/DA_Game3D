using UnityEngine;
using UnityEngine.UI;

// Vẽ một thanh HUD bằng Image Filled. Tỉ lệ đọc từ anchorMax.x của "source",
// là RectTransform mà HudBars, BossBase, StoneGuardian vốn đã cập nhật, nên các script đó không phải đổi.
[DefaultExecutionOrder(250)]
public class HudFillBar : MonoBehaviour
{
    [SerializeField] private RectTransform source;
    [SerializeField] private Image mainFill;
    [SerializeField] private Image trailFill;
    [SerializeField, Min(0.05f)] private float trailSeconds = 0.35f;
    [Tooltip("Phần ảnh MainFill nằm trong lòng khung, tính theo bề ngang ảnh: 0% và 100% máu.")]
    [SerializeField] private Vector2 mainRange = new Vector2(0f, 1f);

    private float trail = -1f, speed, last;

    private void OnEnable() => trail = -1f;

    private void LateUpdate()
    {
        if (source == null || mainFill == null) return;
        float ratio = Mathf.Clamp01(source.anchorMax.x);
        bool dropped = ratio < last;
        last = ratio;
        mainFill.fillAmount = Mathf.Lerp(mainRange.x, mainRange.y, ratio);
        if (trailFill == null) return;

        if (trail < 0f || ratio >= trail) { trail = ratio; speed = 0f; }
        else
        {
            // Mỗi lần tụt, phần vàng ngà đuổi kịp trong trailSeconds.
            if (dropped) speed = Mathf.Max(speed, (trail - ratio) / trailSeconds);
            trail = Mathf.MoveTowards(trail, ratio, speed * Time.unscaledDeltaTime);
        }
        trailFill.fillAmount = trail;
    }
}
