using System;
using UnityEngine;

// Nhận Animation Event của clip trùm (30 FPS) và chuyển cho lớp điều khiển: mở/đóng hitbox, hiệu ứng, tiếng.
public class BossAnimEvents : MonoBehaviour
{
    public bool HitboxOpen { get; private set; }
    public event Action<string> Fired;

    public void AE_HitboxOn() => HitboxOpen = true;
    public void AE_HitboxOff() => HitboxOpen = false;
    public void AE_Cue(string id) => Fired?.Invoke(id);
    public void CloseHitbox() => HitboxOpen = false;
}
