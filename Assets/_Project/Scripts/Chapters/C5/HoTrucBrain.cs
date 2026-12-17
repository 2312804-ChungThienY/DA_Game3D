using UnityEngine;

// Hắc Ảnh Hộ Trục (tinh anh, 110 HP): đuổi, chém xéo, bổ dọc phá đất; bị chém trực diện thì có lúc chặn rồi phản đòn.
public class HoTrucBrain : C5EnemyBrain
{
    private enum Mode { Free, Slash, Chop, Counter, Hurt }

    [SerializeField] private float slashDamage = 20f;
    [SerializeField] private float slashRadius = 2.4f;
    [SerializeField] private float chopDamage = 24f;
    [SerializeField] private float chopRadius = 2.6f;
    [SerializeField] private float counterCooldown = 5f;
    [SerializeField, Range(0f, 1f)] private float counterChance = 0.6f;

    private Mode mode;
    private float time, nextAttack, nextCounter;
    private bool hit, chopNext;
    private string id;

    public bool Blocking => mode == Mode.Counter && time * Fps < 12f;

    protected override void Awake()
    {
        base.Awake();
        health.DamageFilter = Filter;
    }

    // Chặn giáp tay ở khung 1–12 của đòn phản; chém từ sau lưng vẫn trúng.
    private float Filter(float amount)
    {
        if (player == null || stunned || dead) return amount;
        bool front = Vector3.Angle(transform.forward, ToPlayer) < 80f;
        if (Blocking && front) { Blocked(); return 0f; }
        if (mode == Mode.Free && front && Time.time > nextCounter && Random.value < counterChance)
        {
            nextCounter = Time.time + counterCooldown;
            Begin(Mode.Counter, "Counter");
            Blocked();
            return 0f;
        }
        return amount;
    }

    private void Blocked()
    {
        vfx.Play("Block", transform.position + transform.forward * 0.7f + Vector3.up * 1.6f, transform.rotation);
        SoundscapeRuntime.Play(SoundCue.Bell, transform.position, 0.7f, 1.4f);
    }

    protected override void Struck()
    {
        if (mode != Mode.Free) return;
        Begin(Mode.Hurt, "Hurt");
    }

    protected override void Interrupted() => mode = Mode.Free;

    private void Begin(Mode next, string state)
    {
        mode = next;
        time = 0f;
        hit = false;
        id = NewAttack();
        events.CloseHitbox();
        Stop();
        Play(state, 0.08f);
    }

    protected override void Think()
    {
        if (mode != Mode.Free) { Tick(); return; }
        if (!Alert) { Roam("Move"); return; }
        float d = Distance;
        if (d < 2.3f && ClearTo(transform.position + Vector3.up * 1.6f))
        {
            Stop();
            Face(300f);
            if (Time.time >= nextAttack)
            {
                // Bổ dọc khi An đứng yên thẳng trước mặt, còn lại xen kẽ hai đòn.
                Begin(chopNext ? Mode.Chop : Mode.Slash, chopNext ? "BoDoc" : "ChemXeo");
                chopNext = !chopNext;
                SoundscapeRuntime.Play(SoundCue.Ghost, transform.position, 0.6f, 0.6f);
            }
            else Play("Idle", 0.2f, true);
            return;
        }
        Go(player.transform.position, definition.chaseSpeed);
        Play("Move", 0.15f, true);
    }

    private void Tick()
    {
        time += Time.deltaTime;
        float frame = time * Fps, length = mode == Mode.Slash ? 42f : mode == Mode.Chop ? 48f : mode == Mode.Counter ? 26f : 12f;
        if (frame < (mode == Mode.Chop ? 16f : mode == Mode.Hurt ? 0f : 12f)) Face(220f);
        if (events.HitboxOpen && !hit)
        {
            bool chop = mode == Mode.Chop;
            hit = Strike(chop ? chopRadius : slashRadius, chop ? 55f : 95f, chop ? chopDamage : slashDamage, id);
        }
        if (frame < length) return;
        events.CloseHitbox();
        if (mode != Mode.Hurt) nextAttack = Time.time + definition.attackCooldown;
        mode = Mode.Free;
    }

    protected override void OnCue(string cue)
    {
        base.OnCue(cue);
        if (cue == "Slash") SoundscapeRuntime.Play(SoundCue.Slash, transform.position, 0.9f, 0.7f);
        else if (cue == "Chop") { SoundscapeRuntime.Play(SoundCue.Slam, transform.position, 0.8f, 0.9f); CameraRumble.Shake(0.35f, 0.25f); }
    }
}
