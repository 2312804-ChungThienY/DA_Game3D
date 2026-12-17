using System;
using UnityEngine;

// Địch bị đèn làm khựng: mọi nơi hỏi "đang choáng không" dùng chung giao diện này.
public interface ILanternStunned { bool IsStunned { get; } }

// Choáng ngắn khi ánh sáng Focus vừa chạm quái thường. LanternFocusScanner đã lọc tầm, góc và vật che trước khi gọi.
// Có khoảng hồi nên giữ đèn liên tục không khóa cứng được địch. Trùm không dùng.
[Serializable]
public class LanternFlinch
{
    [SerializeField] private bool enabled = true;
    [Tooltip("Thời gian khựng mỗi lần (giây).")]
    [SerializeField, Range(0.25f, 0.5f)] private float duration = 0.35f;
    [Tooltip("Thời gian miễn choáng sau mỗi lần khựng (giây).")]
    [SerializeField, Min(0.5f)] private float cooldown = 2.5f;

    private float until = float.NegativeInfinity, nextAllowed = float.NegativeInfinity;

    public bool Active => Time.time < until;
    public float Remaining => Mathf.Max(0f, until - Time.time);
    public float Duration => duration;
    public float Cooldown => cooldown;
    public int Count { get; private set; }

    public void Touch(Component owner)
    {
        if (!enabled || Time.time < nextAllowed || owner.GetComponent<IArenaBoss>() != null) return;
        until = Time.time + duration;
        nextAllowed = until + cooldown;
        Count++;
    }

    // Choáng dài (soi đủ lâu) vừa dùng: lùi lượt khựng kế tiếp ra sau nó.
    public void HoldOff(float time) => nextAllowed = Mathf.Max(nextAllowed, time + cooldown);
}
