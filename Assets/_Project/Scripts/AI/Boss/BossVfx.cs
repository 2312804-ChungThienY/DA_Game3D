using System;
using System.Collections.Generic;
using UnityEngine;

// Bảng hiệu ứng theo tên của một trùm: sinh một lần, bật/tắt hiệu ứng gắn sẵn, và mức phát sáng của thân.
public class BossVfx : MonoBehaviour
{
    [Serializable] public class Shot { public string id; public GameObject prefab; }
    [Serializable] public class Loop { public string id; public ParticleSystem system; public Light light; public float intensity; }

    [SerializeField] private Shot[] shots;
    [SerializeField] private Loop[] loops;
    [SerializeField] private Renderer[] glowRenderers;
    [SerializeField, Min(0.1f)] private float glowRate = 5f;

    private static readonly int Emission = Shader.PropertyToID("_EmissionColor");
    private readonly Dictionary<string, GameObject> byId = new Dictionary<string, GameObject>(StringComparer.Ordinal);
    private MaterialPropertyBlock block;
    private Color glow = Color.white, glowTarget = Color.white;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
        foreach (Shot s in shots) if (s.prefab != null) byId[s.id] = s.prefab;
        foreach (Loop l in loops) Set(l, false, true);
    }

    public void Play(string id, Vector3 at, Quaternion rotation)
    {
        if (byId.TryGetValue(id, out GameObject prefab)) Destroy(Instantiate(prefab, at, rotation), 5f);
    }

    public void SetLoop(string id, bool on)
    {
        foreach (Loop l in loops) if (l.id == id) Set(l, on, false);
    }

    public void StopLoops() { foreach (Loop l in loops) Set(l, false, false); }

    private static void Set(Loop l, bool on, bool clear)
    {
        if (l.system != null)
        {
            if (on) { if (!l.system.isEmitting) l.system.Play(true); }
            else l.system.Stop(true, clear ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting);
        }
        if (l.light != null) { l.light.intensity = l.intensity; l.light.enabled = on; }
    }

    public void SetGlow(Color color, bool instant = false)
    {
        glowTarget = color;
        if (instant) { glow = color; Apply(); }
    }

    private void Update()
    {
        if (glow == glowTarget) return;
        glow = Color.Lerp(glow, glowTarget, 1f - Mathf.Exp(-glowRate * Time.deltaTime));
        if (Mathf.Abs(glow.r - glowTarget.r) + Mathf.Abs(glow.g - glowTarget.g) + Mathf.Abs(glow.b - glowTarget.b) < 0.01f) glow = glowTarget;
        Apply();
    }

    private void Apply()
    {
        foreach (Renderer r in glowRenderers)
        {
            r.GetPropertyBlock(block);
            block.SetColor(Emission, glow);
            r.SetPropertyBlock(block);
        }
    }
}
