using UnityEngine;

// Swings the imported bronze bell and chain around their hanger, leaving the interaction collider still.
public sealed class BellSway : MonoBehaviour
{
    [SerializeField] private Transform bellBody;
    [SerializeField] private Transform chain;
    [SerializeField] private Transform hanger;
    [SerializeField] private float duration = 1.25f;
    [SerializeField] private float maxAngle = 10f;

    private Vector3 bodyPosition;
    private Quaternion bodyRotation;
    private Vector3 chainPosition;
    private Quaternion chainRotation;
    private float elapsed = float.PositiveInfinity;

    private void Awake()
    {
        if (bellBody == null || hanger == null) { enabled = false; return; }
        bodyPosition = bellBody.localPosition;
        bodyRotation = bellBody.localRotation;
        if (chain != null) { chainPosition = chain.localPosition; chainRotation = chain.localRotation; }
    }

    public void Strike()
    {
        if (bellBody == null || hanger == null) return;
        elapsed = 0f;
    }

    private void LateUpdate()
    {
        if (elapsed >= duration || bellBody == null || hanger == null) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
        float angle = maxAngle * Mathf.Sin(t * Mathf.PI * 7f) * Mathf.Pow(1f - t, 1.6f);
        Quaternion swing = Quaternion.AngleAxis(angle, hanger.forward);
        Apply(bellBody, bodyPosition, bodyRotation, swing);
        if (chain != null) Apply(chain, chainPosition, chainRotation, swing);
        if (t >= 1f) Restore();
    }

    private void Apply(Transform part, Vector3 localPosition, Quaternion localRotation, Quaternion swing)
    {
        Transform parent = part.parent;
        Vector3 restWorld = parent.TransformPoint(localPosition);
        part.position = hanger.position + swing * (restWorld - hanger.position);
        part.rotation = swing * parent.rotation * localRotation;
    }

    private void OnDisable() => Restore();

    private void Restore()
    {
        if (bellBody == null) return;
        bellBody.localPosition = bodyPosition;
        bellBody.localRotation = bodyRotation;
        if (chain != null) { chain.localPosition = chainPosition; chain.localRotation = chainRotation; }
        elapsed = float.PositiveInfinity;
    }
}
