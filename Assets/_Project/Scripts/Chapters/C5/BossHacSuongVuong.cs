using System.Collections;
using UnityEngine;

// Trùm cuối Hắc Sương Vương (hồ sơ C5 mục 3, 4.1). Lớp điều khiển giữ máu, pha, hồi chiêu, sát thương và cửa sổ choáng;
// bộ chọn chiêu (PPO hoặc FSM dự phòng) chỉ được hỏi giữa hai đòn. Mọi khung hình tính ở 30 FPS.
// Khắc chế: cột gió né Sóng Địa Chấn, khối Ấn Núi chắn Tia Hủy Diệt, Ngọc Nước rửa Vũng Tà Khí, Đèn Sen soi ảo ảnh và làm choáng lộ lõi.
public class BossHacSuongVuong : BossBase, IBossRules
{
    public enum VuongState { Waiting, Awaken, Hover, Moving, Quake, Beam, Corrosion, Storm, Clones, Stun, StunRecover, Dead }
    public const int ActMove = 0, ActQuake = 1, ActBeam = 2, ActCorrosion = 3, ActStorm = 4, ActClones = 5;
    public const int StrafeLeft = 0, StrafeRight = 1, Backstep = 2, Approach = 3;
    public const float QuakeRadius = 14f, BeamLength = 16f;
    private const float Fps = 30f;

    [Header("Đấu trường")]
    [SerializeField] private Transform arenaCenter;
    [SerializeField] private float roamRadius = 10.5f;
    [SerializeField] private float poolLimit = 11.5f;
    [SerializeField] private CorrosivePool poolPrefab;
    [SerializeField] private LayerMask beamBlockers = 1 << 3;

    [Header("Bộ não")]
    [SerializeField] private BossHybridBrain brain;

    [Header("Thân")]
    [SerializeField] private Animator animator;
    [SerializeField] private BossAnimEvents animEvents;
    [SerializeField] private BossVfx vfx;
    [SerializeField] private BossBeam beam;
    [SerializeField] private Transform core;
    [SerializeField] private HacSuongFocusReceiver focus;
    [SerializeField] private HacSuongIllusion[] illusions;
    [Tooltip("Bốn mảnh vòng trống bay ra ở Bão Vòng Trống.")]
    [SerializeField] private Transform[] ringPieces;
    [SerializeField] private GameObject[] hideOnDeath;
    [SerializeField] private FolkDebris[] deathDebris;
    [SerializeField] private Transform[] deathDebrisAt;

    [Header("Chỉ số")]
    [SerializeField] private float phaseTwoHealth = 160f;
    [SerializeField] private float quakeDamage = 24f;
    [SerializeField] private float beamDamage = 26f;
    [SerializeField] private float stormDamage = 22f;
    [SerializeField] private float stunTime = 4f;
    [SerializeField] private float stunDamageCap = 75f;
    [SerializeField] private float stunImmunity = 3f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 200f;
    [SerializeField] private float settleTime = 0.7f;
    [SerializeField] private float[] cooldowns = { 0f, 5f, 6f, 10f, 8f, 24f };
    [Tooltip("Sau chừng này đòn khác, chiêu bị bỏ quên phải được dùng khi đủ điều kiện.")]
    [SerializeField, Min(3)] private int rotateAfter = 5;

    private readonly float[] readyAt = new float[6];
    private readonly int[] since = new int[6];
    private int attackCount, movesInRow;
    private bool choosing, stunRequested, clonesOpened, attackHit;
    private float immuneUntil, lastHealth, hurtShown, ringSpin;
    private Vector3 beamDirection;

    public VuongState State { get; private set; } = VuongState.Waiting;
    public bool PhaseTwo => health != null && health.Current <= phaseTwoHealth;
    public float Health => health != null ? health.Current : 0f;
    public float MaxHealth => health != null ? health.Max : 1f;
    public bool IsStunned => State == VuongState.Stun;
    public bool StunImmune => Time.time < immuneUntil;
    public bool CanBeStunned => IsActive && !stunRequested && !StunImmune && State != VuongState.Awaken && State != VuongState.Stun &&
                                State != VuongState.StunRecover && State != VuongState.Dead;
    public float FocusProgress => focus != null ? focus.Progress : 0f;
    public BossHybridBrain Brain => brain;
    public PlayerVitals Target => player;
    public Vector3 ArenaCenter => arenaCenter.position;
    public Vector3 CorePosition => core != null ? core.position : transform.position + Vector3.up * 2.9f + transform.forward * 0.5f;
    public Vector3 BeamDirection => beamDirection;
    public float TargetDistance => player != null ? Flat(PlayerPosition - transform.position).magnitude : 99f;
    public float CooldownRatio(int action) => Mathf.Clamp01((readyAt[action] - Time.time) / Mathf.Max(0.01f, cooldowns[action]));
    public bool HasClones { get { if (illusions != null) foreach (HacSuongIllusion i in illusions) if (i != null && i.Shown) return true; return false; } }

    public event System.Action<VuongState> StateChanged;
    public event System.Action HitPlayer;
    // Chiêu vừa xong (1..5) và có trúng không: cho huấn luyện và đo lường.
    public event System.Action<int, bool> AttackEnded;

    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    private float FloorY => arenaCenter.position.y;

    protected override void Awake()
    {
        base.Awake();
        bool ok = arenaCenter != null && brain != null && cooldowns != null && cooldowns.Length == 6 &&
                  (brain.Headless || animator != null && animEvents != null && vfx != null && beam != null && core != null && focus != null &&
                   poolPrefab != null && illusions?.Length == 2 && ringPieces?.Length == 4);
        if (!ok)
        {
            Debug.LogError($"{name}: BossHacSuongVuong thiếu tham chiếu đấu trường, thân hoặc bộ não.", this);
            enabled = false;
            return;
        }
        brain.Bind(this);
        HidePieces();
    }

    // ------------------------------------------------------------ luật chọn chiêu
    public int ActionCount => 6;
    public int PointCount => 4;

    private bool Usable(int action)
    {
        if (Time.time < readyAt[action]) return false;
        switch (action)
        {
            case ActQuake: return TargetDistance <= QuakeRadius;
            case ActBeam: return TargetDistance >= 2.5f;
            case ActCorrosion: return CorrosivePool.CountNear(ArenaCenter, 20f) < 4;
            case ActStorm: return PhaseTwo && TargetDistance <= 10f;
            case ActClones: return PhaseTwo && !HasClones;
            default: return false;
        }
    }

    public bool CanAction(int action)
    {
        if (!choosing) return action == ActMove;
        // Vừa sang pha 2: mở màn bằng Phân Thân.
        if (PhaseTwo && !clonesOpened) return action == ActClones;
        bool any = false;
        int overdue = -1;
        for (int i = 1; i < 6; i++)
        {
            if (!Usable(i)) continue;
            any = true;
            if (since[i] >= rotateAfter && (overdue < 0 || since[i] > since[overdue])) overdue = i;
        }
        if (overdue > 0) return action == overdue;
        if (action == ActMove) return !any || movesInRow < 2 && !brain.MustStrikeSoon;
        return Usable(action);
    }

    public bool CanPoint(int point)
    {
        if (point == Approach) return TargetDistance > 4.5f;
        if (point == Backstep) return TargetDistance < 10f && Flat(transform.position - ArenaCenter).magnitude < roamRadius - 1f;
        return point >= 0 && point < PointCount;
    }

    private IEnumerator Choose()
    {
        choosing = true;
        brain.Ask();
        while (!brain.Ready) yield return null;
        choosing = false;
    }

    private void Update()
    {
        if (!IsActive || !CanAct) return;
        if (health.Current < lastHealth && (State == VuongState.Hover || State == VuongState.Moving) && Time.time > hurtShown)
        {
            hurtShown = Time.time + 1.4f;
            PlayClip("Hurt", 0.05f);
            Sound(SoundCue.Ghost, 0.7f, 0.6f);
        }
        lastHealth = health.Current;
        brain.Tick(Time.deltaTime, State == VuongState.Stun || State == VuongState.StunRecover || State == VuongState.Awaken);
    }

    // ------------------------------------------------------------ vòng đời
    protected override IEnumerator RunAI()
    {
        lastHealth = health.Current;
        Enter(VuongState.Awaken);
        Invulnerable = true;
        PlayClip("Awaken", 0.1f);
        yield return Wait(60f / Fps);
        Invulnerable = false;
        while (true)
        {
            Enter(VuongState.Hover);
            PlayClip("HoverIdle", 0.2f);
            for (float t = 0f; t < (PhaseTwo ? settleTime * 0.75f : settleTime) && !stunRequested; t += Step()) { Turn(1f); yield return null; }
            if (!stunRequested)
            {
                yield return Choose();
                BossChoice choice = brain.Take();
                switch (choice.Action)
                {
                    case ActQuake: yield return Attack(VuongState.Quake, ActQuake, Quake()); break;
                    case ActBeam: yield return Attack(VuongState.Beam, ActBeam, Beam()); break;
                    case ActCorrosion: yield return Attack(VuongState.Corrosion, ActCorrosion, Corrosion()); break;
                    case ActStorm: yield return Attack(VuongState.Storm, ActStorm, Storm()); break;
                    case ActClones: yield return Attack(VuongState.Clones, ActClones, Clones()); break;
                    default: yield return Move(choice.Point); break;
                }
            }
            if (stunRequested) yield return Stun();
        }
    }

    // Thời gian trôi của trận; 0 khi An chết hoặc tạm dừng.
    private float Step() => CanAct ? Time.deltaTime : 0f;

    private IEnumerator Attack(VuongState state, int action, IEnumerator body)
    {
        movesInRow = 0;
        attackCount++;
        attackHit = false;
        for (int i = 1; i < 6; i++) since[i]++;
        since[action] = 0;
        brain.NotifyAttack();
        Enter(state);
        if (animEvents != null) animEvents.CloseHitbox();
        yield return body;
        if (animEvents != null) animEvents.CloseHitbox();
        Loop("Gather", false);
        readyAt[action] = Time.time + cooldowns[action] * (PhaseTwo ? 0.8f : 1f);
        AttackEnded?.Invoke(action, attackHit);
    }

    // Cửa sổ đánh do Animation Event mở; cảnh huấn luyện không có hình thì theo khung.
    private bool Open(float frame, float from, float to) =>
        animEvents != null ? animEvents.HitboxOpen && frame <= to + 3f : frame >= from && frame <= to;

    // Chiêu 1, 60 khung: co nén tà khí 1–22, đập và lan sóng R 14 m 23–34, hồi 35–60.
    private IEnumerator Quake()
    {
        PlayClip("SongDiaChan", 0.12f);
        Loop("Gather", true);
        float previous = 0f;
        for (float t = 0f; t * Fps < 60f && !stunRequested; t += Step())
        {
            float frame = t * Fps;
            if (frame < 18f) Turn(0.7f);
            if (Open(frame, 23f, 34f))
            {
                float reached = Mathf.Clamp01((frame - 22f) / 12f) * QuakeRadius, d = TargetDistance;
                // Sóng chạy sát sàn: đứng trên đỉnh cột gió là thoát.
                if (!attackHit && d <= reached + 0.4f && d >= previous - 0.9f && PlayerPosition.y - FloorY < 1.7f) attackHit = Hurt(quakeDamage, "quake");
                previous = reached;
            }
            yield return null;
        }
    }

    // Chiêu 2, 66 khung: tụ năng lượng ngực 1–24, phóng tia 16 m 25–44, hồi 45–66. Khối Ấn Núi nâng lên chắn được tia.
    private IEnumerator Beam()
    {
        PlayClip("TiaHuyDiet", 0.12f);
        Loop("Gather", true);
        EarthTile struck = null;
        for (float t = 0f; t * Fps < 66f && !stunRequested; t += Step())
        {
            float frame = t * Fps;
            if (frame < 20f) { Turn(1f); Aim(360f); }
            if (Open(frame, 25f, 44f))
            {
                Aim(16f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(Flat(beamDirection)), 60f * Step());
                Vector3 from = CorePosition, end = from + beamDirection * BeamLength;
                if (Physics.Raycast(from, beamDirection, out RaycastHit wall, BeamLength, beamBlockers, QueryTriggerInteraction.Ignore))
                {
                    end = wall.point;
                    EarthTile tile = wall.collider.GetComponentInParent<EarthTile>();
                    if (tile != null && tile.Level > 0) struck = tile;
                }
                if (beam != null) beam.Show(from, end);
                if (!attackHit && Along(from, end, PlayerPosition + Vector3.up * 0.95f) < 0.95f) attackHit = Hurt(beamDamage, "beam");
            }
            else if (beam != null) beam.Hide();
            yield return null;
        }
        if (beam != null) beam.Hide();
        if (struck != null) struck.Lower();
    }

    private void Aim(float degreesPerSecond)
    {
        Vector3 to = (PlayerPosition + Vector3.up * 0.95f - CorePosition).normalized;
        beamDirection = degreesPerSecond >= 360f || beamDirection.sqrMagnitude < 0.5f ? to
            : Vector3.RotateTowards(beamDirection, to, degreesPerSecond * Mathf.Deg2Rad * Step(), 0f);
    }

    private static float Along(Vector3 a, Vector3 b, Vector3 p)
    {
        Vector3 d = b - a;
        float k = Mathf.Clamp01(Vector3.Dot(p - a, d) / Mathf.Max(0.01f, d.sqrMagnitude));
        return Vector3.Distance(p, a + d * k);
    }

    // Chiêu 3, 54 khung: dang áo choàng 1–18, thả vũng tà khí 19–32, hồi 33–54. Ngọc Nước rửa trôi các vũng.
    private IEnumerator Corrosion()
    {
        PlayClip("TaKhiAnMon", 0.12f);
        int dropped = 0;
        for (float t = 0f; t * Fps < 54f && !stunRequested; t += Step())
        {
            float frame = t * Fps;
            if (frame < 18f) Turn(0.8f);
            if (Open(frame, 19f, 32f) && dropped < 4 && frame >= 19f + dropped * 3.4f)
            {
                Vector3 at = PlayerPosition;
                if (dropped > 0) at += Quaternion.Euler(0f, dropped * 120f + Random.Range(-30f, 30f), 0f) * transform.forward * Random.Range(3.6f, 5.2f);
                DropPool(at);
                dropped++;
            }
            yield return null;
        }
    }

    private void DropPool(Vector3 at)
    {
        Vector3 d = Vector3.ClampMagnitude(Flat(at - ArenaCenter), poolLimit);
        CorrosivePool pool = poolPrefab != null ? Instantiate(poolPrefab) : new GameObject("Vung").AddComponent<CorrosivePool>();
        pool.transform.position = ArenaCenter + d + Vector3.up * 0.03f;
        pool.Begin(gameObject, () => HitPlayer?.Invoke());
    }

    // Pha 2, 56 khung: cuộn bão 1–19, phóng bốn mảnh vòng theo quỹ đạo xoáy 14 m/s 20–38, thu hồi 39–56.
    private IEnumerator Storm()
    {
        PlayClip("BaoVong", 0.12f);
        ringSpin = Random.Range(0f, 90f);
        for (float t = 0f; t * Fps < 56f && !stunRequested; t += Step())
        {
            float frame = t * Fps;
            if (frame < 16f) Turn(0.8f);
            if (frame >= 20f)
            {
                float k = frame <= 38f ? (frame - 20f) / 18f : 1f - (frame - 38f) / 18f;
                float radius = Mathf.Lerp(1.3f, 8.8f, Mathf.Sin(k * Mathf.PI * 0.5f)), turn = (frame - 20f) * 4.6f;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 p = transform.position + Quaternion.Euler(0f, ringSpin + i * 90f + turn, 0f) * Vector3.forward * radius;
                    p.y = FloorY + Mathf.Lerp(3.1f, 1.05f, Mathf.Clamp01(k * 2.2f));
                    if (ringPieces != null && ringPieces.Length == 4 && ringPieces[i] != null)
                    {
                        if (!ringPieces[i].gameObject.activeSelf) ringPieces[i].gameObject.SetActive(true);
                        ringPieces[i].SetPositionAndRotation(p, Quaternion.Euler(76f, frame * 31f + i * 90f, 0f));
                    }
                    if (attackHit || frame > 54f) continue;
                    Vector3 to = PlayerPosition + Vector3.up * 0.95f - p;
                    if (Flat(to).magnitude < 1.05f && Mathf.Abs(to.y) < 1.5f) attackHit = Hurt(stormDamage, "storm");
                }
            }
            yield return null;
        }
        HidePieces();
    }

    private void HidePieces()
    {
        if (ringPieces != null) foreach (Transform p in ringPieces) if (p != null) p.gameObject.SetActive(false);
    }

    // Pha 2, 48 khung: tan vào khói rồi tách thể thật và hai ảo ảnh. Ảo ảnh không gây sát thương; Đèn Sen soi là tan.
    private IEnumerator Clones()
    {
        clonesOpened = true;
        PlayClip("PhanThan", 0.12f);
        bool split = false;
        for (float t = 0f; t * Fps < 48f && !stunRequested; t += Step())
        {
            if (!split && t * Fps >= 22f)
            {
                split = true;
                Shot("Smoke", transform.position);
                // Ba chỗ cách đều quanh tâm sân; thể thật vào một chỗ ngẫu nhiên.
                Vector3 toPlayer = Flat(PlayerPosition - ArenaCenter);
                float angle = Mathf.Atan2(toPlayer.x, toPlayer.z) * Mathf.Rad2Deg + 180f + 120f * Random.Range(0, 3);
                Vector3 p = ArenaCenter + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 7.5f;
                p.y = transform.position.y;
                transform.SetPositionAndRotation(p, Quaternion.LookRotation(Flat(PlayerPosition - p) + Vector3.forward * 0.001f));
                if (illusions != null) for (int i = 0; i < illusions.Length; i++) if (illusions[i] != null) illusions[i].Show(this, 120f * (i + 1));
                Shot("Smoke", transform.position);
            }
            yield return null;
        }
    }

    // ------------------------------------------------------------ di chuyển
    private IEnumerator Move(int point)
    {
        movesInRow++;
        Enter(VuongState.Moving);
        bool back = point == Backstep;
        PlayClip(back ? "Backstep" : point == StrafeLeft ? "StrafeL" : point == StrafeRight ? "StrafeR" : "HoverIdle", 0.15f);
        float time = back ? 22f / Fps : point == Approach ? 1.1f : 48f / Fps;
        for (float t = 0f; t < time && !stunRequested; t += Step())
        {
            if (point == Approach && TargetDistance < 3.6f) break;
            Turn(1f);
            Vector3 ahead = Flat(PlayerPosition - transform.position).normalized, side = Vector3.Cross(Vector3.up, ahead);
            Vector3 v = back ? -ahead * 1.5f : point == Approach ? ahead : point == StrafeLeft ? -side : side;
            Vector3 p = transform.position + v * (moveSpeed * Step()), d = Vector3.ClampMagnitude(Flat(p - ArenaCenter), roamRadius);
            transform.position = new Vector3(ArenaCenter.x + d.x, p.y, ArenaCenter.z + d.z);
            yield return null;
        }
    }

    private void Turn(float scale)
    {
        Vector3 to = Flat(PlayerPosition - transform.position);
        if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), turnSpeed * scale * Step());
    }

    // ------------------------------------------------------------ choáng lộ lõi
    // Đèn Sen rọi đủ 1,5 giây liên tục vào thể thật.
    public void Expose() { if (CanBeStunned) stunRequested = true; }

    private IEnumerator Stun()
    {
        stunRequested = false;
        if (beam != null) beam.Hide();
        HidePieces();
        if (vfx != null) vfx.StopLoops();
        ClearIllusions();
        Enter(VuongState.Stun);
        PlayClip("Stun", 0.12f);
        Sound(SoundCue.Stunned, 1f, 0.8f);
        Glow(new Color(2.6f, 1.9f, 1f));
        Loop("Core", true);
        StunDamageMultiplier = 1.5f;
        BeginStunWindow(stunTime, stunDamageCap);
        yield return Wait(stunTime);
        EndStun();
        immuneUntil = Time.time + 30f / Fps + stunImmunity;
        Enter(VuongState.StunRecover);
        PlayClip("StunRecover", 0.1f);
        Loop("Shield", true);
        yield return Wait(30f / Fps);
        StartCoroutine(DropShield());
    }

    private IEnumerator DropShield()
    {
        while (StunImmune) yield return null;
        Loop("Shield", false);
    }

    private void EndStun()
    {
        StunDamageMultiplier = 1f;
        BeginStunWindow(0f, 0f);
        Loop("Core", false);
        Glow(Color.white);
        if (focus != null) focus.ResetProgress();
    }

    private void ClearIllusions() { if (illusions != null) foreach (HacSuongIllusion i in illusions) if (i != null) i.Dissolve(); }

    // ------------------------------------------------------------ sát thương, hình, tiếng
    private bool Hurt(float damage, string kind)
    {
        if (!player.TryTakeDamage(new DamageInfo(gameObject, damage, DamageTeam.Enemy) { AttackId = $"hsv_{kind}_{attackCount}" })) return false;
        HitPlayer?.Invoke();
        return true;
    }

    private void Enter(VuongState next)
    {
        State = next;
        StateChanged?.Invoke(next);
    }

    private void PlayClip(string state, float fade)
    {
        if (animator == null) return;
        animator.CrossFadeInFixedTime(state, fade, 0, 0f);
        if (illusions != null) foreach (HacSuongIllusion i in illusions) if (i != null && i.Shown) i.Mirror(state, fade);
    }

    private void OnCue(string id)
    {
        switch (id)
        {
            case "Awaken": Shot("Smoke", transform.position); Sound(SoundCue.Drum, 1f, 0.6f); break;
            case "RingJoin": Sound(SoundCue.Bell, 0.8f, 0.6f); Shake(0.4f, 0.4f); break;
            case "Roar": Sound(SoundCue.Ghost, 1f, 0.45f); Shake(0.8f, 0.7f); break;
            case "Charge": Sound(SoundCue.Focus, 0.9f, 0.55f); Loop("Gather", true); break;
            case "QuakeHit":
                Loop("Gather", false);
                Shot("Quake", new Vector3(transform.position.x, FloorY + 0.05f, transform.position.z));
                Sound(SoundCue.Slam, 1f, 0.55f);
                Sound(SoundCue.Drum, 0.9f, 0.5f);
                Shake(1f, 0.55f);
                break;
            case "BeamGo": Loop("Gather", false); Sound(SoundCue.Dive, 1f, 0.5f); Shake(0.5f, 0.6f); break;
            case "Corrode": Shot("Corrode", transform.position); Sound(SoundCue.Ghost, 0.9f, 0.75f); break;
            case "StormGo": Sound(SoundCue.Gust, 1f, 0.7f); Sound(SoundCue.Bell, 0.7f, 0.8f); Shake(0.4f, 0.5f); break;
            case "Shatter": Shatter(); break;
        }
    }

    private void Shatter()
    {
        if (State != VuongState.Dead) return;
        if (hideOnDeath != null) foreach (GameObject g in hideOnDeath) if (g != null) g.SetActive(false);
        if (deathDebris != null)
            for (int i = 0; i < deathDebris.Length; i++)
            {
                if (deathDebris[i] == null) continue;
                Transform at = deathDebrisAt != null && i < deathDebrisAt.Length && deathDebrisAt[i] != null ? deathDebrisAt[i] : transform;
                Instantiate(deathDebris[i], at.position, transform.rotation).Launch(Vector3.up * 0.8f, transform);
            }
        Shot("GoldDust", CorePosition);
        Sound(SoundCue.Restored, 0.9f, 1f);
        Shake(0.8f, 0.6f);
    }

    private void Loop(string id, bool on) { if (vfx != null) vfx.SetLoop(id, on); }
    private void Shot(string id, Vector3 at) { if (vfx != null) vfx.Play(id, at, transform.rotation); }
    private void Glow(Color c) { if (vfx != null) vfx.SetGlow(c); }
    private void Sound(SoundCue cue, float gain, float pitch) { if (!brain.Headless) SoundscapeRuntime.Play(cue, transform.position, gain, pitch); }
    private void Shake(float strength, float time) { if (!brain.Headless) CameraRumble.Shake(strength, time); }

    protected override float DeathTime => 3.2f;
    protected override string DefeatText => "Hắc Sương Vương đã tan. Ngã Rẽ Định Mệnh đã mở";

    protected override void OnDefeated()
    {
        if (beam != null) beam.Hide();
        HidePieces();
        ClearIllusions();
        if (!TrainingScene) CorrosivePool.ClearAll();
        if (vfx != null) vfx.StopLoops();
        StunDamageMultiplier = 1f;
        PlayClip("Death", 0.08f);
        Enter(VuongState.Dead);
        Sound(SoundCue.Victory, 0.8f, 1f);
    }

    protected override void OnReset()
    {
        EndStun();
        if (beam != null) beam.Hide();
        HidePieces();
        ClearIllusions();
        if (!TrainingScene) CorrosivePool.ClearAll();
        for (int i = 0; i < 6; i++) { readyAt[i] = 0f; since[i] = 0; }
        attackCount = movesInRow = 0;
        stunRequested = choosing = clonesOpened = false;
        immuneUntil = 0f;
        brain.ResetBrain();
        Loop("Shield", false);
        PlayClip("HoverIdle", 0.1f);
        Enter(VuongState.Waiting);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (animEvents != null) animEvents.Fired += OnCue;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (animEvents != null) animEvents.Fired -= OnCue;
        HidePieces();
    }
}
