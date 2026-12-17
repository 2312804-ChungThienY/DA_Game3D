using UnityEngine;

// Con sóng của cú quất đuôi: dâng lên, chạy dọc làn 10 m rồi đổ xuống.
public class BossWave : MonoBehaviour
{
    [SerializeField] private Transform crest;
    [SerializeField] private float length = 10f;
    [SerializeField] private float travelTime = 0.34f;
    [SerializeField] private float fallTime = 0.45f;

    private float time;

    private void Update()
    {
        time += Time.deltaTime;
        float go = Mathf.Clamp01(time / travelTime), fall = Mathf.Clamp01((time - travelTime) / fallTime);
        crest.localPosition = Vector3.forward * (length * Mathf.Lerp(0.05f, 0.92f, go) + fall * 0.8f);
        float height = Mathf.Sin(Mathf.Clamp01(time / 0.14f) * Mathf.PI * 0.5f) * (1f - fall * fall);
        crest.localScale = new Vector3(1f + 0.25f * go + 0.4f * fall, Mathf.Max(0.02f, height), 1f + 0.5f * fall);
        if (fall >= 1f && crest.gameObject.activeSelf) crest.gameObject.SetActive(false);
    }
}
