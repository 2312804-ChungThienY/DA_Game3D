using UnityEngine;

// Swept blocker runs BEFORE the unchanged EnemyProjectile.Update can damage An.
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(EnemyProjectile))]
public sealed class HacSuongFogOrb : MonoBehaviour
{
    private HacSuongShieldPhase owner;
    private HacSuongLightDome dome;
    private EnemyProjectile projectile;
    private bool launched;
    public void Launch(HacSuongShieldPhase source, HacSuongLightDome blocker, Vector3 direction, string attackId)
    {
        owner = source; dome = blocker; projectile = GetComponent<EnemyProjectile>(); launched = true;
        projectile.Launch(direction, 8, 15, source.BossObject, attackId);
    }
    private void Update()
    {
        if (!launched) return;
        if (!owner || !owner.CanTick) { if (Time.timeScale <= 0 || (owner && owner.Running)) return; Abort(); return; }
        if (dome && dome.BlocksSegment(transform.position, transform.position + projectile.Velocity * Time.deltaTime, .3f))
        { dome.RegisterBlock(); Abort(); }
    }
    public void Abort() { gameObject.SetActive(false); Destroy(gameObject); }
}
