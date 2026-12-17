using System;
using System.Collections;
using UnityEngine;

// Đền nước thu gọn cho cảnh huấn luyện: cùng nhịp với đền thật (rút 1 s, giữ 6 s, dâng 3 s, hồi 10 s), không có mặt nước.
public class TrainingTide : MonoBehaviour
{
    [SerializeField] private float drain = 1f, hold = 6f, refill = 3f, cooldown = 10f;

    private float readyAt;
    private Coroutine routine;

    public bool CanUse => routine == null;
    public float CooldownRemaining => routine != null ? Mathf.Clamp(readyAt - Time.time, 0f, cooldown) : 0f;
    public event Action Drained;
    public event Action Refilling;

    public void Use()
    {
        if (!CanUse) return;
        readyAt = Time.time + drain + hold + refill + cooldown;
        routine = StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        Drained?.Invoke();
        yield return new WaitForSeconds(drain + hold);
        Refilling?.Invoke();
        yield return new WaitForSeconds(refill + cooldown);
        routine = null;
    }

    public void ResetTide()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
    }
}
