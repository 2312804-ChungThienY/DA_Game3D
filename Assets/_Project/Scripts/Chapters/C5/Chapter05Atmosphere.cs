using System;
using UnityEngine;

// Sương và ánh sáng nền theo khu. Hắc Sương tím (#1E122A) loãng dần khi trùm đã hạ; nhánh lên ngả vàng bình minh,
// nhánh xuống ngả tím đen. Chỉ đổi RenderSettings.
public sealed class Chapter05Atmosphere : MonoBehaviour
{
    [Serializable]
    public struct Zone
    {
        public string title;
        public Bounds area;
        public Color fog;
        public float density;
        public Color ambient;
    }

    [SerializeField] private Transform player;
    [SerializeField] private WorldStateStore worldState;
    [Tooltip("Khu sau đè khu trước khi chồng lên nhau.")]
    [SerializeField] private Zone[] zones;
    [SerializeField] private Color dawnFog = new Color(1f, 0.925f, 0.627f);
    [SerializeField] private Color dawnAmbient = new Color(1f, 0.86f, 0.62f);
    [SerializeField] private Color sealFog = new Color(0.36f, 0.26f, 0.14f);
    [SerializeField] private Color sealAmbient = new Color(0.62f, 0.48f, 0.26f);
    [SerializeField] private float blendSpeed = 0.9f;

    private Color fog, ambient;
    private float density, ending;
    private bool dawn;
    public int Current { get; private set; }
    public string Title => zones[Current].title;
    public int ZoneCount => zones.Length;

    private void Awake()
    {
        if (player == null || worldState == null || zones == null || zones.Length == 0)
        {
            Debug.LogError($"{name}: Chapter05Atmosphere thiếu tham chiếu.", this);
            enabled = false;
        }
    }

    private void Start() { Pick(); Target(out fog, out density, out ambient); Apply(); }

    public void EndingWeight(bool isDawn, float weight) { dawn = isDawn; ending = weight; }

    private void Pick()
    {
        for (int i = zones.Length - 1; i >= 0; i--)
            if (zones[i].area.Contains(player.position)) { Current = i; return; }
    }

    private void Target(out Color f, out float d, out Color a)
    {
        Zone z = zones[Current];
        bool freed = worldState.Has(StateSet.Bosses, WorldIds.BossHacSuong);
        f = z.fog; a = z.ambient; d = z.density * (freed ? 0.72f : 1f);
        if (ending <= 0f) return;
        f = Color.Lerp(f, dawn ? dawnFog : sealFog, ending * (dawn ? 0.75f : 0.6f));
        a = Color.Lerp(a, dawn ? dawnAmbient : sealAmbient, ending);
        d *= Mathf.Lerp(1f, 0.6f, ending);
    }

    private void LateUpdate()
    {
        Pick();
        Target(out Color f, out float d, out Color a);
        float k = 1f - Mathf.Exp(-Time.deltaTime * (ending > 0f ? 6f : blendSpeed));
        fog = Color.Lerp(fog, f, k);
        ambient = Color.Lerp(ambient, a, k);
        density = Mathf.Lerp(density, d, k);
        Apply();
    }

    private void Apply()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fog;
        RenderSettings.fogDensity = density;
        RenderSettings.ambientSkyColor = ambient;
        RenderSettings.ambientEquatorColor = ambient * 0.8f;
        RenderSettings.ambientGroundColor = ambient * 0.55f;
    }
}
