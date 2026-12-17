using UnityEngine;

// Cánh cổng đấu trường sập từ trên xuống mỗi khi ArenaGate bật cổng khóa.
public sealed class DropLeaf : MonoBehaviour
{
    [SerializeField] private Transform leaf;
    [SerializeField] private float height = 4.4f;
    [SerializeField] private float duration = 0.45f;
    private float time;
    private Vector3 home;
    private bool ready;

    private void OnEnable()
    {
        if (leaf == null) return;
        if (!ready) { home = leaf.localPosition; ready = true; }
        time = 0f;
        leaf.localPosition = home + Vector3.up * height;
        SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 1f, 0.6f);
    }

    private void Update()
    {
        if (leaf == null || time >= duration) return;
        time = Mathf.Min(duration, time + Time.deltaTime);
        float k = time / duration;
        leaf.localPosition = home + Vector3.up * (height * (1f - k * k));
    }
}
