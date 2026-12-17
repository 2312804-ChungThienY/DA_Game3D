using UnityEngine;

// Vùng sát thương của đòn đánh có hoạt ảnh. Animation Event mở/đóng; EnemyBrain vẫn là nơi quyết định và gây sát thương, mỗi đòn một lần.
// Collider chỉ bật trong lúc mở và là trigger nên không chặn đường, không cản đòn của An.
[RequireComponent(typeof(Collider))]
public sealed class EnemyAttackHitbox : MonoBehaviour
{
    private readonly Collider[] hits = new Collider[4];
    private Collider shape;
    private bool armed, pending;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        shape = GetComponent<Collider>();
        shape.isTrigger = true;
        shape.enabled = false;
    }

    private void OnDisable() => Cancel();

    // Script khác có thể bật hàng loạt collider (quái nước trồi lên): vùng đánh luôn theo trạng thái của nó.
    private void LateUpdate()
    {
        if (shape.enabled != IsOpen) shape.enabled = IsOpen;
    }

    // Bắt đầu một đòn mới.
    public void Arm()
    {
        Cancel();
        armed = true;
    }

    // Ngắt đòn: choáng, chết hoặc hết đòn.
    public void Cancel()
    {
        armed = pending = IsOpen = false;
        if (shape) shape.enabled = false;
    }

    public void Open()
    {
        if (!armed) return;
        IsOpen = pending = true;
        shape.enabled = true;
    }

    public void Close()
    {
        IsOpen = false;
        if (shape) shape.enabled = false;
    }

    // Khung hình chậm có thể mở rồi đóng trong cùng một frame: vẫn tính một lần kiểm.
    public bool Touches(PlayerVitals player, LayerMask mask)
    {
        if (!IsOpen && !pending) return false;
        pending = false;
        int count = 0;
        Transform t = transform;
        if (shape is SphereCollider sphere) count = Physics.OverlapSphereNonAlloc(t.TransformPoint(sphere.center), sphere.radius, hits, mask, QueryTriggerInteraction.Ignore);
        else if (shape is BoxCollider box) count = Physics.OverlapBoxNonAlloc(t.TransformPoint(box.center), box.size * 0.5f, hits, t.rotation, mask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
            if (hits[i].GetComponentInParent<PlayerVitals>() == player) return true;
        return false;
    }
}
