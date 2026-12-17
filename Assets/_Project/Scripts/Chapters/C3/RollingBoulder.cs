using System.Collections.Generic;
using UnityEngine;

// Một viên đá của Hành Lang Đá Lăn (spec C3 mục 3b). RollingBoulderTrap thả; viên đá tự lăn,
// gây sát thương mỗi mục tiêu một lần rồi vỡ. Không lưu trạng thái.
public class RollingBoulder : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private Transform fragments;
    [SerializeField] private ParticleSystem shatterDust;
    [SerializeField] private float radius = 1.2f;
    [SerializeField] private float shatterSeconds = 1.4f;

    private readonly HashSet<Component> struck = new HashSet<Component>();
    private readonly Collider[] hits = new Collider[12];
    private RollingBoulderTrap trap;
    private string attackId;
    private PlayerMotor pushed;
    private float pushUntil, shatterUntil, hop;
    private Vector3[] pieceHome, pieceVelocity;
    private Quaternion[] pieceHomeRotation;

    public bool IsRolling { get; private set; }
    public bool IsBusy => IsRolling || Time.time < shatterUntil;

    private void Awake()
    {
        if (visual == null || fragments == null)
        {
            Debug.LogError($"{name}: RollingBoulder thiếu hình đá hoặc mảnh vỡ.", this);
            enabled = false;
            return;
        }
        int n = fragments.childCount;
        pieceHome = new Vector3[n];
        pieceHomeRotation = new Quaternion[n];
        pieceVelocity = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            pieceHome[i] = fragments.GetChild(i).localPosition;
            pieceHomeRotation[i] = fragments.GetChild(i).localRotation;
        }
        visual.gameObject.SetActive(false);
        fragments.gameObject.SetActive(false);
    }

    public void Launch(RollingBoulderTrap owner, Vector3 start, string id)
    {
        trap = owner;
        attackId = id;
        struck.Clear();
        pushed = null;
        hop = 0f;
        transform.position = start;
        fragments.gameObject.SetActive(false);
        visual.gameObject.SetActive(true);
        IsRolling = true;
        SoundscapeRuntime.Play(SoundCue.Stone, start, 1f, 0.6f);
    }

    private void Update()
    {
        if (trap == null || Time.deltaTime <= 0f) return;
        if (pushed != null && Time.time < pushUntil) pushed.AddExternalVelocity(Vector3.back * trap.Knockback);
        if (!IsRolling) { TickFragments(); return; }

        float step = trap.Speed * Time.deltaTime;
        Vector3 p = transform.position + Vector3.back * step;
        // Ô mức 1 chỉ làm đá nảy qua; ô từ stopLevel trở lên làm đá vỡ.
        hop = Mathf.MoveTowards(hop, trap.LaneBump(p.z, radius), 7f * Time.deltaTime);
        p.y = trap.LaneY + radius + hop;
        transform.position = p;
        visual.Rotate(Vector3.right, -step / radius * Mathf.Rad2Deg, Space.World);
        HitActors(p);
        if (trap.IsBlocked(p.z, radius) || p.z - radius <= trap.EndZ) Shatter();
    }

    private void HitActors(Vector3 center)
    {
        int count = Physics.OverlapSphereNonAlloc(center, radius, hits, (1 << 6) | (1 << 7), QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            PlayerVitals player = hits[i].GetComponentInParent<PlayerVitals>();
            if (player != null)
            {
                if (!struck.Add(player)) continue;
                bool hurt = player.TryTakeDamage(new DamageInfo(gameObject, trap.PlayerDamage, DamageTeam.Enemy) { AttackId = attackId });
                if (!hurt || player.IsDead) continue;
                pushed = player.GetComponent<PlayerMotor>();
                pushUntil = Time.time + 0.35f;
                CameraRumble.Shake(0.8f, 0.35f);
                continue;
            }
            // EnemyHealth chỉ nhận phe Player; người chơi dụ quái vào bẫy nên đá tính cho phe này.
            EnemyHealth enemy = hits[i].GetComponentInParent<EnemyHealth>();
            if (enemy != null && struck.Add(enemy))
                enemy.TryTakeDamage(new DamageInfo(gameObject, trap.EnemyDamage, DamageTeam.Player) { AttackId = attackId });
        }
    }

    private void Shatter()
    {
        IsRolling = false;
        visual.gameObject.SetActive(false);
        fragments.gameObject.SetActive(true);
        shatterUntil = Time.time + shatterSeconds;
        for (int i = 0; i < pieceHome.Length; i++)
        {
            Transform piece = fragments.GetChild(i);
            piece.localPosition = pieceHome[i];
            piece.localRotation = pieceHomeRotation[i];
            Vector3 away = (piece.position - transform.position).normalized;
            pieceVelocity[i] = new Vector3(away.x * 1.6f, 1.5f + Random.value * 2f, Mathf.Abs(away.z) * 1.5f + 1f);
        }
        if (shatterDust != null)
        {
            shatterDust.transform.position = transform.position;
            shatterDust.Play();
        }
        SoundscapeRuntime.Play(SoundCue.Slam, transform.position, 0.8f, 0.85f);
        CameraRumble.Shake(0.45f, 0.3f);
    }

    private void TickFragments()
    {
        if (!fragments.gameObject.activeSelf) return;
        if (Time.time >= shatterUntil) { fragments.gameObject.SetActive(false); return; }
        float floor = trap.LaneY + 0.25f;
        for (int i = 0; i < pieceVelocity.Length; i++)
        {
            Transform piece = fragments.GetChild(i);
            pieceVelocity[i] += Vector3.down * (14f * Time.deltaTime);
            Vector3 p = piece.position + pieceVelocity[i] * Time.deltaTime;
            if (p.y < floor)
            {
                p.y = floor;
                pieceVelocity[i] = new Vector3(pieceVelocity[i].x * 0.5f, 0f, pieceVelocity[i].z * 0.5f);
            }
            else piece.Rotate(new Vector3(140f, 90f, 40f) * Time.deltaTime, Space.World);
            piece.position = p;
        }
    }
}
