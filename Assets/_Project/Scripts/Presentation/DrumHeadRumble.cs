using UnityEngine;

// Moves only the engraved drumhead. The puzzle root and its collider stay fixed.
public sealed class DrumHeadRumble : MonoBehaviour
{
    [SerializeField] private Transform drumhead;
    [SerializeField] private float duration = 0.65f;
    [SerializeField] private float displacement = 0.035f;

    private Vector3 restPosition;
    private Vector3 restScale;
    private float elapsed = float.PositiveInfinity;

    private void Awake()
    {
        if (drumhead == null) { enabled = false; return; }
        restPosition = drumhead.localPosition;
        restScale = drumhead.localScale;
    }

    public void Strike()
    {
        if (drumhead == null) return;
        elapsed = 0f;
    }

    private void LateUpdate()
    {
        if (elapsed >= duration || drumhead == null) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
        float envelope = (1f - t) * (1f - t);
        float wave = Mathf.Sin(t * Mathf.PI * 12f) * envelope;
        drumhead.localPosition = restPosition + drumhead.parent.InverseTransformVector(Vector3.up * (displacement * wave));
        float pulse = 1f + 0.012f * wave;
        drumhead.localScale = new Vector3(restScale.x * pulse, restScale.y * pulse, restScale.z);
        if (t >= 1f) Restore();
    }

    private void OnDisable() => Restore();

    private void Restore()
    {
        if (drumhead == null) return;
        drumhead.localPosition = restPosition;
        drumhead.localScale = restScale;
        elapsed = float.PositiveInfinity;
    }
}
