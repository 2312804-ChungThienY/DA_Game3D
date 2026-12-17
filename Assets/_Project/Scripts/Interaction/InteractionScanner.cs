using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionScanner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera viewCamera;
    [SerializeField] private Transform interactionOrigin;
    [SerializeField] private TMP_Text promptText;

    private InputAction interactAction;
    private InputReader input;
    private PlayerActionState actions;
    private IInteractable currentTarget;

    public event System.Action Interacted;
    public IInteractable CurrentTarget => currentTarget;

    [Header("Detection")]
    [SerializeField, Min(0.1f)] private float interactDistance = 3f;
    [SerializeField, Min(1f)] private float cameraRayDistance = 25f;

    // Bao gồm vật tương tác và vật cản; loại Player.
    [SerializeField] private LayerMask detectionMask;

    private void Awake()
    {
        actions = GetComponent<PlayerActionState>();
        if (viewCamera == null ||
            interactionOrigin == null ||
            promptText == null)
        {
            Debug.LogError(
                $"{name}: InteractionScanner thiếu tham chiếu.",
                this);

            enabled = false;
        }

        ClearPrompt();
    }

    private void Start()
    {
        input = AppRoot.Instance != null ? AppRoot.Instance.Input : null;
        interactAction = input != null && input.IsReady ? input.Interact : null;

        if (interactAction == null)
        {
            Debug.LogError($"{name}: Không tìm thấy action Interact trong InputReader.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        currentTarget = null;
        Scan();
        string text = currentTarget != null ? $"[E] {currentTarget.Prompt}" : string.Empty;
        if (promptText != null && promptText.text != text) promptText.text = text;
    }

    private void Scan()
    {

        if ((actions != null && !actions.CanInteract) || !InputReader.HasFocus ||
            Time.timeScale == 0f ||
            interactAction == null ||
            !interactAction.enabled)
        {
            return;
        }

        // Tìm collider hợp lệ đầu tiên ở giữa màn hình.
        Ray cameraRay = viewCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));
        Vector3 aimForward = cameraRay.direction;
        aimForward.y = 0f;

        if (!RaycastIgnoringRearEarthTiles(
                cameraRay,
                cameraRayDistance,
                aimForward,
                out RaycastHit hit))
        {
            return;
        }

        IInteractable target =
            hit.collider.GetComponentInParent<IInteractable>();

        if (target == null || !target.CanInteract(gameObject))
        {
            return;
        }

        // Đo từ An, không đo từ camera phía sau.
        Vector3 toTarget = hit.point - interactionOrigin.position;
        float distance = toTarget.magnitude;

        // Vật tương tác có thể quy định tầm riêng (ví dụ ô đất điều khiển từ xa).
        float maxDistance = target is IInteractRange range
            ? range.MaxInteractDistance
            : interactDistance;

        if (distance > maxDistance)
        {
            return;
        }

        // Kiểm tra vật cản từ An đến điểm đang ngắm.
        if (distance > 0.01f &&
            RaycastIgnoringRearEarthTiles(
                new Ray(interactionOrigin.position, toTarget.normalized),
                distance,
                aimForward,
                out RaycastHit blocker))
        {
            IInteractable visibleTarget =
                blocker.collider.GetComponentInParent<IInteractable>();

            if (visibleTarget != target)
            {
                return;
            }
        }

        currentTarget = target;

        if (input.WasPressed(interactAction))
        {
            target.Interact(gameObject);
            Interacted?.Invoke();
            currentTarget = null;
        }
    }

    private bool RaycastIgnoringRearEarthTiles(Ray ray, float distance, Vector3 aimForward, out RaycastHit hit)
    {
        if (!Physics.Raycast(ray, out hit, distance, detectionMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        if (!IsRearEarthTile(hit.collider, aimForward))
        {
            return true;
        }

        // RaycastAll trả kết quả không theo thứ tự. Giữ vật cản gần nhất còn lại.
        float nearestDistance = float.PositiveInfinity;
        foreach (RaycastHit candidate in Physics.RaycastAll(ray, distance, detectionMask, QueryTriggerInteraction.Ignore))
        {
            if (candidate.distance >= nearestDistance || IsRearEarthTile(candidate.collider, aimForward))
            {
                continue;
            }

            hit = candidate;
            nearestDistance = candidate.distance;
        }

        return nearestDistance < float.PositiveInfinity;
    }

    private bool IsRearEarthTile(Collider collider, Vector3 aimForward)
    {
        EarthTile tile = collider.GetComponentInParent<EarthTile>();
        // So tâm ô với vị trí An theo hướng ngắm ngang, vì camera nằm sau An.
        return tile != null && Vector3.Dot(tile.transform.position - transform.position, aimForward) < 0f;
    }

    private void OnDisable()
    {
        ClearPrompt();
    }

    private void ClearPrompt()
    {
        if (promptText != null)
        {
            promptText.text = string.Empty;
        }
    }
}
