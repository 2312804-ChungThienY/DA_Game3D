using System.Collections.Generic;
using UnityEngine;

// Vụ Ảnh Linh Mạch (bầy đàn, 40 HP): lượn quanh An, thay phiên lao 7,5 m/s; bị vung đao hoặc rọi đèn thì né zig-zag 11 m/s.
public class VuAnhBrain : C5EnemyBrain
{
    private enum Mode { Free, Dash, Dodge }

    [SerializeField] private float dashSpeed = 7.5f;
    [SerializeField] private float hitRadius = 1.2f;
    [SerializeField] private float dodgeSpeed = 11f;
    [SerializeField] private float dodgeCooldown = 3.5f;
    [SerializeField] private int maxDashers = 2;

    private static readonly List<VuAnhBrain> Swarm = new List<VuAnhBrain>();
    private Mode mode;
    private float time, nextDash, nextDodge, orbit, turn;
    private Vector3 direction;
    private bool hit;
    private string id;
    private IBossFoe foe;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Swarm.Clear();

    protected override bool HasStunClip => false;
    protected override string HurtClip => "Idle";
    protected override void Interrupted() => mode = Mode.Free;

    protected override void Start()
    {
        base.Start();
        orbit = Random.Range(0f, 360f);
        turn = Random.value < 0.5f ? -1f : 1f;
        nextDash = Time.time + Random.Range(0.6f, 1.8f);
        if (player != null) foe = AnBossFoe.Of(player);
    }

    protected override void OnEnable() { base.OnEnable(); Swarm.Add(this); }
    protected override void OnDisable() { base.OnDisable(); Swarm.Remove(this); }

    private static int Dashing { get { int n = 0; foreach (VuAnhBrain v in Swarm) if (v.mode == Mode.Dash) n++; return n; } }

    protected override void Think()
    {
        time += Time.deltaTime;
        float frame = time * Fps;
        if (mode == Mode.Dash)
        {
            if (frame < 5f) { Face(540f); direction = ToPlayer.normalized; }
            else if (frame < 18f) Push(direction * dashSpeed);
            if (events.HitboxOpen && !hit) hit = Strike(hitRadius, 180f, definition.damage, id);
            if (frame >= 22f) { mode = Mode.Free; nextDash = Time.time + definition.attackCooldown * Random.Range(0.8f, 1.4f); }
            return;
        }
        if (mode == Mode.Dodge)
        {
            // Zig-zag: đổi bên mỗi 5 khung, vẫn lùi nhẹ ra xa.
            float side = (int)(frame / 5.4f) % 2 == 0 ? 1f : -1f;
            Push((direction * side + -ToPlayer.normalized * 0.45f).normalized * (dodgeSpeed * Mathf.Clamp01((17f - frame) / 4f)));
            if (frame >= 16f) mode = Mode.Free;
            return;
        }

        if (!Alert) { Roam("Idle"); return; }
        float d = Distance;
        bool threatened = foe != null && d < 3.2f && foe.Slashing || foe != null && foe.Focusing && d < 7f && Vector3.Angle(foe.LookDirection, -ToPlayer) < 25f && Random.value < 0.02f;
        if (threatened && Time.time > nextDodge)
        {
            nextDodge = Time.time + dodgeCooldown;
            direction = Vector3.Cross(Vector3.up, ToPlayer).normalized * (Random.value < 0.5f ? -1f : 1f);
            Begin(Mode.Dodge, "Dodge");
            SoundscapeRuntime.Play(SoundCue.Roll, transform.position, 0.5f, 1.5f);
            return;
        }
        if (d < 6.5f && Time.time >= nextDash && Dashing < maxDashers && ClearTo(transform.position + Vector3.up * 0.8f))
        {
            id = NewAttack();
            hit = false;
            Begin(Mode.Dash, "Dash");
            SoundscapeRuntime.Play(SoundCue.Ghost, transform.position, 0.5f, 1.5f);
            return;
        }
        orbit += turn * 38f * Time.deltaTime;
        Go(player.transform.position + Quaternion.Euler(0f, orbit, 0f) * Vector3.forward * 4.2f, definition.chaseSpeed);
        Face(240f);
        Play("Idle", 0.2f, true);
    }

    private void Begin(Mode next, string state)
    {
        mode = next;
        time = 0f;
        Stop();
        Play(state, 0.06f);
    }
}
