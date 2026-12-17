using UnityEngine;

// Tàn Ảnh Khắc Cổ (tầm xa, 65 HP): giữ khoảng cách, ngắm rồi phóng tia linh lực 14 m/s; An áp sát thì quét ba mảnh đồng.
public class TanAnhBrain : C5EnemyBrain
{
    private enum Mode { Free, Aim, Shoot, Melee }

    [SerializeField] private EnemyProjectile projectile;
    [SerializeField] private Transform muzzle;
    [SerializeField] private float shootRange = 14f;
    [SerializeField] private float keepDistance = 6f;
    [SerializeField] private float projectileSpeed = 14f;
    [SerializeField] private float meleeRadius = 2f;
    [SerializeField] private float meleeDamage = 10f;

    private Mode mode;
    private float time, nextShot, nextMelee;
    private bool done;
    private string id;

    protected override string HurtClip => "Idle";
    protected override void Interrupted() => mode = Mode.Free;

    private void Begin(Mode next, string state)
    {
        mode = next;
        time = 0f;
        done = false;
        id = NewAttack();
        Stop();
        Play(state, 0.08f);
    }

    protected override void Think()
    {
        time += Time.deltaTime;
        float frame = time * Fps;
        switch (mode)
        {
            case Mode.Aim:
                Face(360f);
                if (frame >= 18f) Begin(Mode.Shoot, "PhongTia");
                return;
            case Mode.Shoot:
                if (frame < 10f) Face(240f);
                if (!done && events.HitboxOpen) { done = true; Fire(); }
                if (frame >= 32f) { mode = Mode.Free; nextShot = Time.time + definition.attackCooldown; }
                return;
            case Mode.Melee:
                if (!done && events.HitboxOpen) done = Strike(meleeRadius, 130f, meleeDamage, id);
                if (frame >= 18f) { mode = Mode.Free; nextMelee = Time.time + 1.4f; }
                return;
        }

        if (!Alert) { Roam("Idle"); return; }
        float d = Distance;
        if (d < meleeRadius && Time.time >= nextMelee) { Begin(Mode.Melee, "Melee"); SoundscapeRuntime.Play(SoundCue.Slash, transform.position, 0.6f, 1.2f); return; }
        bool clear = ClearTo(muzzle.position);
        if (d <= shootRange && clear && Time.time >= nextShot) { Begin(Mode.Aim, "Aim"); SoundscapeRuntime.Play(SoundCue.Focus, transform.position, 0.45f, 1.3f); return; }
        if (d < keepDistance)
        {
            // Vừa lùi vừa nhìn An.
            Face(300f);
            Stop();
            Push(-ToPlayer.normalized * definition.walkSpeed);
        }
        else if (d > shootRange * 0.85f || !clear) Go(player.transform.position, definition.chaseSpeed);
        else { Stop(); Face(240f); }
        Play("Idle", 0.2f, true);
    }

    private void Fire()
    {
        Vector3 target = player.transform.position + Vector3.up * 1f;
        EnemyProjectile p = Instantiate(projectile, muzzle.position, Quaternion.LookRotation(target - muzzle.position));
        p.Launch(target - muzzle.position, projectileSpeed, definition.damage, gameObject, id);
        SoundscapeRuntime.Play(SoundCue.Throw, muzzle.position, 0.9f, 1.1f);
    }
}
