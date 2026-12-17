using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Mảnh đá vỡ / mặt nạ rơi: chỉ là hình, không Rigidbody, không collider. Tách khỏi địch nên sống lâu hơn lúc địch bị xóa.
public sealed class FolkDebris : MonoBehaviour
{
    [SerializeField] private float life = 2.2f;
    [SerializeField] private float outward = 1.7f;
    [SerializeField] private float upward = 2.4f;
    [SerializeField] private float gravity = 11f;
    [SerializeField] private float bounce = 0.36f;
    [SerializeField] private float spin = 320f;
    [SerializeField] private float pieceRadius = 0.07f;
    [Tooltip("Có gán: mờ dần bằng vật liệu này. Để trống: thu nhỏ rồi biến mất.")]
    [SerializeField] private Material fadeMaterial;

    public void Launch(Vector3 push, Transform ignore)
    {
        float ground = float.NegativeInfinity;
        foreach (RaycastHit hit in Physics.RaycastAll(transform.position + Vector3.up * 0.5f, Vector3.down, 6f, (1 << 0) | (1 << 3), QueryTriggerInteraction.Ignore))
            if (!ignore || !hit.transform.IsChildOf(ignore)) ground = Mathf.Max(ground, hit.point.y);
        if (float.IsNegativeInfinity(ground)) ground = transform.position.y;
        StartCoroutine(Run(push, ground));
    }

    private IEnumerator Run(Vector3 push, float ground)
    {
        Renderer[] parts = GetComponentsInChildren<Renderer>();
        int n = parts.Length;
        var velocity = new Vector3[n];
        var axis = new Vector3[n];
        var scale = new Vector3[n];
        var rate = new float[n];
        Vector3 center = transform.position + Vector3.up * 0.45f;
        for (int i = 0; i < n; i++)
        {
            Vector3 away = parts[i].bounds.center - center;
            away.y *= 0.4f;
            Vector3 dir = away.sqrMagnitude > 0.0001f ? away.normalized : Random.onUnitSphere;
            velocity[i] = dir * (outward * Random.Range(0.6f, 1.2f)) + Vector3.up * (upward * Random.Range(0.45f, 1.1f)) + push;
            axis[i] = Random.onUnitSphere;
            rate[i] = spin * Random.Range(0.4f, 1.1f);
            scale[i] = parts[i].transform.localScale;
        }

        MaterialPropertyBlock block = null;
        float fadeAt = life * 0.62f;
        for (float t = 0f; t < life; t += Time.deltaTime)
        {
            float dt = Time.deltaTime, k = Mathf.InverseLerp(fadeAt, life, t);
            for (int i = 0; i < n; i++)
            {
                Transform part = parts[i].transform;
                velocity[i].y -= gravity * dt;
                Vector3 p = part.position + velocity[i] * dt;
                if (p.y < ground + pieceRadius && velocity[i].y < 0f)
                {
                    p.y = ground + pieceRadius;
                    velocity[i] = new Vector3(velocity[i].x * 0.55f, -velocity[i].y * bounce, velocity[i].z * 0.55f);
                    if (velocity[i].y < 0.5f) velocity[i].y = 0f;
                    rate[i] *= 0.45f;
                }
                part.position = p;
                part.Rotate(axis[i], rate[i] * dt, Space.World);
                if (!fadeMaterial) part.localScale = scale[i] * (1f - k * k);
            }
            if (fadeMaterial && k > 0f)
            {
                if (block == null)
                {
                    block = new MaterialPropertyBlock();
                    foreach (Renderer r in parts) r.sharedMaterial = fadeMaterial;
                }
                block.SetColor("_BaseColor", new Color(1f, 1f, 1f, 1f - k));
                foreach (Renderer r in parts) r.SetPropertyBlock(block);
            }
            yield return null;
        }
        Destroy(gameObject);
    }
}
