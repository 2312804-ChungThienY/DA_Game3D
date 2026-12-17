using UnityEngine;

// Bè nổi: gốc bè nằm ngang mặt nước. Đền nước không đổi mực khi An đứng trên bè,
// nên bè không bao giờ di chuyển dưới chân An.
public class FloatingPlatform : MonoBehaviour
{
    [SerializeField] private Collider deck;
    [Tooltip("Bè không chìm thấp hơn mức này (chạm đáy hồ).")]
    [SerializeField] private float lowestY = -100f;
    [SerializeField] private LayerMask playerMask = 1 << 6;

    public float TopY => deck.bounds.max.y;

    public bool IsOccupied
    {
        get
        {
            if (deck == null) return false;
            Bounds b = deck.bounds;
            Vector3 center = new Vector3(b.center.x, b.max.y + 0.35f, b.center.z);
            return Physics.CheckBox(center, new Vector3(b.extents.x, 0.35f, b.extents.z), Quaternion.identity, playerMask, QueryTriggerInteraction.Ignore);
        }
    }

    private void Awake()
    {
        if (deck == null) Debug.LogError($"{name}: FloatingPlatform thiếu mặt bè.", this);
    }

    public void FollowSurface(float y)
    {
        Vector3 p = transform.position;
        p.y = Mathf.Max(lowestY, y);
        transform.position = p;
        Physics.SyncTransforms();
    }
}
