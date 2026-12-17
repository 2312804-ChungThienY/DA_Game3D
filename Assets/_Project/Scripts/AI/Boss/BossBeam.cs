using UnityEngine;

// Tia thủy pháo: lõi sáng, vỏ nước và hai dải xoắn quanh tia, kèm cột nước ở điểm chạm.
public class BossBeam : MonoBehaviour
{
    [SerializeField] private LineRenderer[] cores;
    [SerializeField] private LineRenderer[] swirls;
    [SerializeField] private ParticleSystem impact;
    [SerializeField] private ParticleSystem spray;
    [SerializeField] private Light glow;
    [SerializeField] private float swirlRadius = 0.38f;
    [SerializeField] private float swirlTurns = 3.2f;
    [SerializeField] private float flow = 14f;

    private const int Points = 28;
    private float shown;

    private void Awake()
    {
        foreach (LineRenderer l in cores) l.positionCount = 2;
        foreach (LineRenderer l in swirls) l.positionCount = Points;
        Toggle(false);
    }

    public void Show(Vector3 from, Vector3 to)
    {
        if (!enabled) return;
        if (shown <= 0f) { Toggle(true); impact.Play(true); spray.Play(true); }
        shown += Time.deltaTime;
        float open = Mathf.Clamp01(shown / 0.08f);
        Vector3 end = Vector3.Lerp(from, to, open);
        foreach (LineRenderer l in cores) { l.SetPosition(0, from); l.SetPosition(1, end); l.widthMultiplier = 1f + 0.12f * Mathf.Sin(Time.time * 60f); }
        Quaternion look = Quaternion.LookRotation(end - from);
        for (int s = 0; s < swirls.Length; s++)
            for (int i = 0; i < Points; i++)
            {
                float k = i / (Points - 1f), a = (k * swirlTurns + (float)s / swirls.Length) * Mathf.PI * 2f - Time.time * flow;
                float r = swirlRadius * Mathf.Lerp(0.45f, 1.3f, k);
                swirls[s].SetPosition(i, Vector3.Lerp(from, end, k) + look * new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f));
            }
        impact.transform.position = end;
        spray.transform.SetPositionAndRotation(from, look);
        if (glow != null) glow.transform.position = Vector3.Lerp(from, end, 0.7f) + Vector3.up;
    }

    public void Hide()
    {
        if (shown <= 0f) return;
        shown = 0f;
        Toggle(false);
        impact.Stop(true);
        spray.Stop(true);
    }

    private void Toggle(bool on)
    {
        foreach (LineRenderer l in cores) l.enabled = on;
        foreach (LineRenderer l in swirls) l.enabled = on;
        if (glow != null) glow.enabled = on;
    }
}
