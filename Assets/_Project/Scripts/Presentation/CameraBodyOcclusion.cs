using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(10000)]
public sealed class CameraBodyOcclusion : MonoBehaviour
{
    [SerializeField] private Camera view;

    private SkinnedMeshRenderer[] body;
    private ShadowCastingMode[] defaults;
    private bool hidden;
    private bool firstPerson;

    private void Awake()
    {
        body = GetComponentsInChildren<SkinnedMeshRenderer>(true);
        defaults = new ShadowCastingMode[body.Length];
        for (int i = 0; i < body.Length; i++) defaults[i] = body[i].shadowCastingMode;
    }

    private void OnEnable() => Application.onBeforeRender += Refresh;
    private void LateUpdate() => Refresh();

    private void OnDisable()
    {
        Application.onBeforeRender -= Refresh;
        SetHidden(false);
    }

    public void SetFirstPerson(bool enabled)
    {
        firstPerson = enabled;
        if (isActiveAndEnabled) Refresh();
    }

    private void Refresh()
    {
        Vector3 eye = transform.position + Vector3.up * 1.35f;
        float threshold = hidden ? 1.1f : 0.85f;
        SetHidden(firstPerson || (view && Vector3.Distance(view.transform.position, eye) < threshold));
    }

    private void SetHidden(bool hide)
    {
        if (body == null || hidden == hide) return;
        hidden = hide;
        for (int i = 0; i < body.Length; i++)
            if (body[i]) body[i].shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : defaults[i];
    }
}
