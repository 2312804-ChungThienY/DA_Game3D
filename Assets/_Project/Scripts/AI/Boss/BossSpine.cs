using System;
using System.Collections.Generic;
using UnityEngine;

// Uốn thân dài của trùm theo một đường trên nền: clip cho dáng (thân duỗi thẳng sau đầu), đường cho hướng đi.
// Mỗi khúc xương đọc khoảng cách sau đầu từ clip rồi đặt lên đường tại đúng quãng đó. Trọng số 0 = giữ nguyên dáng clip.
[DefaultExecutionOrder(100)]
public class BossSpine : MonoBehaviour
{
    [Tooltip("Gốc của trùm: gốc tọa độ của clip, trục Z hướng tới trước.")]
    [SerializeField] private Transform root;
    [SerializeField] private Animator animator;
    [Tooltip("Đầu trước, rồi các đốt và đuôi.")]
    [SerializeField] private Transform[] bones;
    [Tooltip("Mức bám đường của từng khúc (0..1), cùng thứ tự với xương.")]
    [SerializeField] private float[] share;
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private float keepLength = 16f;
    [Tooltip("Hướng của xương đầu ở tư thế nghỉ so với gốc; công cụ dựng prefab ghi sẵn.")]
    [SerializeField] private Quaternion headRest = Quaternion.identity;

    private readonly List<Vector3> path = new List<Vector3>();
    private float weight, target, rate = 4f, whole = 1f, wholeTarget = 1f;
    private bool visible = true;

    // Điểm trước cổ theo hướng mõm thật của đầu.
    public Vector3 HeadPoint(float ahead) => bones[0].position + bones[0].rotation * Quaternion.Inverse(headRest) * Vector3.forward * ahead;
    public bool Visible => visible;
    // Kéo dài/rút ngắn phần vươn tới trước của clip để cú bổ xuống đúng chỗ đã ngắm.
    public float Reach { get; set; } = 1f;

    // all = false: cổ và đầu giữ dáng clip (quay về phía An), phần thân sau mới nằm theo đường.
    public void Follow(float to, float seconds, bool all = true)
    {
        target = to;
        wholeTarget = all ? 1f : 0f;
        if (seconds <= 0f) { weight = to; whole = wholeTarget; } else rate = 1f / seconds;
    }

    public void SetVisible(bool on)
    {
        if (visible == on) return;
        visible = on;
        foreach (Renderer r in renderers) r.enabled = on;
    }

    // Đường mới nối từ chỗ thân đang nằm, để không khúc nào nhảy chỗ.
    public void SeedFromBody(Func<Vector3, float> ground)
    {
        path.Clear();
        path.Add(root.position);
        for (int i = 2; i < bones.Length; i++)
        {
            Vector3 p = bones[i].position;
            p.y = ground(p);
            if (Vector3.Distance(p, path[path.Count - 1]) > 0.2f) path.Add(p);
        }
    }

    public void SeedStraight(Vector3 head, Vector3 forward)
    {
        path.Clear();
        path.Add(head);
        path.Add(head - forward * keepLength);
    }

    public void SeedPath(IEnumerable<Vector3> points)
    {
        path.Clear();
        path.AddRange(points);
    }

    public void MoveHead(Vector3 to)
    {
        if (path.Count < 2) { SeedStraight(to, root.forward); return; }
        if (Vector3.Distance(path[0], path[1]) > 0.2f) path.Insert(0, to); else path[0] = to;
        float length = 0f;
        for (int i = 1; i < path.Count; i++)
        {
            length += Vector3.Distance(path[i - 1], path[i]);
            if (length > keepLength && i < path.Count - 1) { path.RemoveRange(i + 1, path.Count - i - 1); break; }
        }
    }

    private void LateUpdate()
    {
        if (!visible || animator == null || !animator.enabled || Time.deltaTime <= 0f) return;
        weight = Mathf.MoveTowards(weight, target, rate * Time.deltaTime);
        whole = Mathf.MoveTowards(whole, wholeTarget, rate * Time.deltaTime);
        Quaternion toLocal = Quaternion.Inverse(root.rotation);
        bool bend = weight > 0.001f && path.Count > 1;
        for (int i = 0; i < bones.Length; i++)
        {
            Vector3 local = toLocal * (bones[i].position - root.position);
            if (local.z > 0f && Reach != 1f) local.z *= Reach;
            Vector3 position = root.position + root.rotation * local;
            Quaternion rotation = bones[i].rotation;
            float k = bend ? weight * Mathf.Lerp(share[i], 1f, whole) : 0f;
            if (k > 0.001f)
            {
                Frame(Mathf.Max(0f, -local.z), out Vector3 at, out Vector3 forward);
                Quaternion frame = Quaternion.LookRotation(forward, Vector3.up);
                Vector3 bent = at + frame * new Vector3(local.x, local.y, Mathf.Max(0f, local.z));
                position = Vector3.Lerp(position, bent, k);
                rotation = Quaternion.Slerp(rotation, frame * (toLocal * rotation), k);
            }
            bones[i].SetPositionAndRotation(position, rotation);
        }
    }

    private void Frame(float distance, out Vector3 at, out Vector3 forward)
    {
        // Hướng lấy trên một đoạn 0,8 m quanh điểm để góc gấp của đường không làm khúc thân giật.
        at = Sample(distance);
        Vector3 d = Sample(Mathf.Max(0f, distance - 0.4f)) - Sample(distance + 0.4f);
        forward = d.sqrMagnitude > 1e-4f ? d.normalized : root.forward;
    }

    private Vector3 Sample(float distance)
    {
        for (int i = 1; i < path.Count; i++)
        {
            float step = Vector3.Distance(path[i - 1], path[i]);
            if (distance <= step || i == path.Count - 1)
                return step > 1e-4f ? Vector3.LerpUnclamped(path[i - 1], path[i], distance / step) : path[i];
            distance -= step;
        }
        return path[0];
    }
}
