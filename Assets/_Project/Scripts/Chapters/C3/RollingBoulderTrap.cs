using System.Collections;
using UnityEngine;

// Bẫy Hành Lang Đá Lăn (spec C3 mục 3b): An ở trong vùng thì máng thả đá theo nhịp, báo trước 1 giây
// bằng máng lóe đỏ, bụi, vạch nứt mảnh hai mép làn, tiếng đá và rung camera. Không dùng vòng đỏ phẳng.
public class RollingBoulderTrap : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string disabledByBossId = WorldIds.BossRetDa;
    [SerializeField] private BoxCollider zone;
    [SerializeField] private Transform chute;
    [SerializeField] private RollingBoulder[] pool;
    [SerializeField] private EarthTile[] laneTiles;

    [Header("Nhịp")]
    [SerializeField] private float interval = 4.5f;
    [SerializeField] private float telegraph = 1f;
    [SerializeField] private float speed = 7f;
    [SerializeField] private float endZ = 57f;
    [SerializeField] private float laneY = -2f;

    [Header("Sát thương")]
    [SerializeField] private int playerDamage = 20;
    [SerializeField] private int enemyDamage = 40;
    [SerializeField] private float knockback = 6f;
    [SerializeField] private int stopLevel = 2;

    [Header("Báo trước")]
    [SerializeField] private Light warningLight;
    [SerializeField] private float warningIntensity = 14f;
    [SerializeField] private ParticleSystem dust;
    [SerializeField] private GameObject laneMarks;
    [SerializeField] private GameObject waitingBoulder;

    private PlayerVitals player;
    private float nextDrop, baseLight;
    private bool warning;

    public float Speed => speed;
    public float EndZ => endZ;
    public float LaneY => laneY;
    public int PlayerDamage => playerDamage;
    public int EnemyDamage => enemyDamage;
    public float Knockback => knockback;
    public int DropCount { get; private set; }
    public bool IsWarning => warning;
    public bool PlayerInZone { get; private set; }

    private void Awake()
    {
        bool ok = worldState != null && zone != null && zone.isTrigger && chute != null && pool != null && pool.Length > 0 &&
                  laneTiles != null && warningLight != null && laneMarks != null && WorldIds.IsKnown(StateSet.Bosses, disabledByBossId);
        if (!ok)
        {
            Debug.LogError($"{name}: RollingBoulderTrap thiếu tham chiếu.", this);
            enabled = false;
            return;
        }
        baseLight = warningLight.intensity;
        laneMarks.SetActive(false);
    }

    private void Start() => player = FindAnyObjectByType<PlayerVitals>();

    private void OnDisable()
    {
        StopAllCoroutines();
        EndWarning();
    }

    private void Update()
    {
        bool inside = player != null && !player.IsDead && !worldState.Has(StateSet.Bosses, disabledByBossId) &&
                      (AppRoot.Instance == null || AppRoot.Instance.Session.State == GameSession.SessionState.Playing) &&
                      zone.bounds.Contains(player.transform.position + Vector3.up * 0.9f);
        // Vừa bước vào: viên đầu tới sau một nhịp ngắn để kịp nhìn máng đá.
        if (inside && !PlayerInZone) nextDrop = Mathf.Max(nextDrop, Time.time + 0.8f);
        PlayerInZone = inside;
        if (!inside || warning || Time.time < nextDrop) return;
        RollingBoulder boulder = FreeBoulder();
        if (boulder == null) return;
        nextDrop = Time.time + interval;
        StartCoroutine(Drop(boulder));
    }

    private IEnumerator Drop(RollingBoulder boulder)
    {
        warning = true;
        laneMarks.SetActive(true);
        if (dust != null) dust.Emit(24);
        SoundscapeRuntime.Play(SoundCue.Stone, chute.position, 1f, 0.5f);
        CameraRumble.Shake(0.5f, telegraph);
        for (float t = 0f; t < telegraph; t += Time.deltaTime)
        {
            warningLight.intensity = Mathf.Lerp(baseLight, warningIntensity, 0.5f + 0.5f * Mathf.Sin(t * 18f));
            yield return null;
        }
        EndWarning();
        // Đã báo trước thì đá vẫn rơi dù An vừa lùi khỏi vùng.
        boulder.Launch(this, new Vector3(chute.position.x, laneY + 1.2f, chute.position.z - 0.1f), "boulder_p4_" + ++DropCount);
        if (waitingBoulder == null) yield break;
        waitingBoulder.SetActive(false);
        yield return new WaitForSeconds(Mathf.Max(0.2f, interval - telegraph - 1f));
        waitingBoulder.SetActive(true);
    }

    private void EndWarning()
    {
        warning = false;
        if (warningLight != null) warningLight.intensity = baseLight;
        if (laneMarks != null) laneMarks.SetActive(false);
    }

    private RollingBoulder FreeBoulder()
    {
        foreach (RollingBoulder b in pool)
            if (b != null && !b.IsBusy) return b;
        return null;
    }

    // Đá chạm ô làn đủ cao: mặt bắc của ô, hoặc đá đang nằm trên ô vừa được nâng.
    public bool IsBlocked(float z, float radius)
    {
        foreach (EarthTile tile in laneTiles)
            if (tile != null && tile.Level >= stopLevel && OverTile(tile, z, radius)) return true;
        return false;
    }

    public float LaneBump(float z, float radius)
    {
        foreach (EarthTile tile in laneTiles)
            if (tile != null && tile.Level > 0 && tile.Level < stopLevel && OverTile(tile, z, radius * 0.6f))
                return Mathf.Max(0f, tile.transform.position.y - laneY);
        return 0f;
    }

    private static bool OverTile(EarthTile tile, float z, float margin) =>
        Mathf.Abs(z - tile.transform.position.z) <= tile.Footprint.y * 0.5f + margin;
}
