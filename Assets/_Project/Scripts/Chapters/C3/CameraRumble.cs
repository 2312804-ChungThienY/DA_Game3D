using Unity.Cinemachine;
using UnityEngine;

// Rung camera nhẹ: tăng tạm biên độ noise sẵn có của camera theo An rồi trả về giá trị gốc.
public class CameraRumble : MonoBehaviour
{
    [SerializeField] private CinemachineBasicMultiChannelPerlin noise;
    [SerializeField] private float maxExtraAmplitude = 2.2f;
    [SerializeField] private float extraFrequency = 1.4f;

    private static CameraRumble instance;
    private float baseAmplitude, baseFrequency, strength, until, duration;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => instance = null;

    private void Awake()
    {
        if (noise == null)
        {
            Debug.LogError($"{name}: CameraRumble thiếu noise.", this);
            enabled = false;
            return;
        }
        baseAmplitude = noise.AmplitudeGain;
        baseFrequency = noise.FrequencyGain;
        instance = this;
    }

    private void OnDisable()
    {
        if (noise == null) return;
        noise.AmplitudeGain = baseAmplitude;
        noise.FrequencyGain = baseFrequency;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void Shake(float amount, float seconds)
    {
        if (instance == null || !instance.isActiveAndEnabled || seconds <= 0f) return;
        instance.strength = Mathf.Clamp01(amount);
        instance.duration = seconds;
        instance.until = Time.time + seconds;
    }

    private void Update()
    {
        float k = duration > 0f ? Mathf.Clamp01((until - Time.time) / duration) * strength : 0f;
        noise.AmplitudeGain = baseAmplitude + maxExtraAmplitude * k;
        noise.FrequencyGain = baseFrequency + extraFrequency * k;
    }
}
