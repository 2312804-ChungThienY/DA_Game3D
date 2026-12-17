using System.Collections;
using UnityEngine;

// Owns only the physical body/An pair. Both colliders remain enabled for combat queries.
// Lives on the boss so phase cancellation can defer restoration until separation is safe.
[DisallowMultipleComponent, DefaultExecutionOrder(-110)]
public sealed class HacSuongBodyCollisionGuard : MonoBehaviour
{
    private CapsuleCollider body;
    private CharacterController player;
    private bool requested, ownsPair, originalIgnored;
    private Coroutine disabledRelease;

    public bool PairSuppressed => ownsPair;
    public bool ReleasePending => ownsPair && !requested;

    public bool Bind(CapsuleCollider bossBody, CharacterController actor)
    {
        if (!bossBody || !actor || bossBody.isTrigger || bossBody.gameObject.scene != actor.gameObject.scene)
            return false;
        if (ownsPair && (body != bossBody || player != actor)) return false;
        body = bossBody;
        player = actor;
        return true;
    }

    public void BeginDescent()
    {
        if (!body || !player) return;
        if (!ownsPair)
        {
            originalIgnored = Physics.GetIgnoreCollision(body, player);
            ownsPair = true;
        }
        requested = true;
        TickPair();
    }

    public void EndDescent()
    {
        requested = false;
        TickPair();
    }

    private void Update() => TickPair();
    private void OnEnable()
    {
        if (disabledRelease != null) { StopCoroutine(disabledRelease); disabledRelease = null; }
        TickPair();
    }

    private void OnDisable()
    {
        EndDescent();
        // A disabled phase must not restore contact while its body still intersects An.
        // Coroutines can finish on a disabled Behaviour while its GameObject stays active.
        if (ownsPair && gameObject.activeInHierarchy && disabledRelease == null)
            disabledRelease = StartCoroutine(ReleaseWhenSeparated());
    }

    private IEnumerator ReleaseWhenSeparated()
    {
        while (ownsPair && !requested) { TickPair(); yield return null; }
        disabledRelease = null;
    }

    private void OnDestroy() => EndDescent();

    private void TickPair()
    {
        if (!ownsPair) return;
        if (!body || !player) { ownsPair = requested = false; return; }
        if (!body.enabled || !player.enabled || !body.gameObject.activeInHierarchy || !player.gameObject.activeInHierarchy)
            return; // Unity resets disabled collider pairs; re-evaluate when active again.
        if (!requested && (originalIgnored || BodiesSeparated()))
        {
            Physics.IgnoreCollision(body, player, originalIgnored);
            ownsPair = false;
            return;
        }
        if (!Physics.GetIgnoreCollision(body, player)) Physics.IgnoreCollision(body, player, true);
    }

    private bool BodiesSeparated()
    {
        // Conservative capsule AABBs from current transforms, independent of physics sync cadence.
        // Deferring a little longer is safe; restoring inside overlap would recreate the crush.
        var bossBounds = CapsuleBounds(body.transform, body.center, body.radius, body.height, body.direction);
        bossBounds.Expand(2f * Mathf.Max(.02f, player.skinWidth));
        return !bossBounds.Intersects(CapsuleBounds(player.transform, player.center, player.radius, player.height, 1));
    }

    private static Bounds CapsuleBounds(Transform owner, Vector3 center, float radius, float height, int direction)
    {
        Vector3 scale = owner.lossyScale;
        scale = new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
        Vector3 localAxis = direction == 0 ? Vector3.right : direction == 2 ? Vector3.forward : Vector3.up;
        float axial = direction == 0 ? scale.x : direction == 2 ? scale.z : scale.y;
        float radial = direction == 0 ? Mathf.Max(scale.y, scale.z) : direction == 2 ? Mathf.Max(scale.x, scale.y) : Mathf.Max(scale.x, scale.z);
        float worldRadius = radius * radial;
        Vector3 axis = owner.TransformDirection(localAxis).normalized;
        axis = new Vector3(Mathf.Abs(axis.x), Mathf.Abs(axis.y), Mathf.Abs(axis.z));
        Vector3 extents = axis * Mathf.Max(0f, height * axial * .5f - worldRadius) + Vector3.one * worldRadius;
        return new Bounds(owner.TransformPoint(center), extents * 2f);
    }
}
