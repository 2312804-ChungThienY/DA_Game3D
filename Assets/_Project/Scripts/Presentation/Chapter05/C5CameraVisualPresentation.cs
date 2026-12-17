using UnityEngine;
using UnityEngine.Rendering;

// C5 camera-driven visibility only: body flags per render, one static floor across cache frames.
// Never moves a camera, changes lens/collision, or edits An's rig.
[DisallowMultipleComponent]
[DefaultExecutionOrder(2000)]
public sealed class C5CameraVisualPresentation : MonoBehaviour
{
    [SerializeField] private Camera view;
    [SerializeField] private Transform player;
    [SerializeField] private Renderer[] playerBody;
    [SerializeField] private Renderer[] bossBody;
    [SerializeField] private Collider bossOccluder;
    [SerializeField] private float closeBodyDistance = 1.6f;
    private bool[] playerDefaults, bossDefaults;
    private bool applied;
    // B09: the existing B03 annulus can surround a compressed gameplay camera.
    // Query its actual closed vertical surface column, including the pool/ramp cutouts.
    // These are read-only references; collider, player and camera remain untouched.
    private MeshCollider floorBoundary;
    private Renderer floorSurface;
    private bool floorDefault;
    private bool floorApplied;
    private Renderer stagingMarker, memorySurface;
    private Collider memoryBoundary;
    private bool stagingDefault, stagingApplied, memoryDefault, memoryApplied;
    public bool LastMemoryHidden { get; private set; }
    public bool LastStagingHidden { get; private set; }
    public bool LastFloorHidden { get; private set; }
    public int FloorOcclusionFrames { get; private set; }
    public bool LastPlayerHidden { get; private set; }
    public bool LastBossHidden { get; private set; }
    public int CloseCameraFrames { get; private set; }

    private void OnEnable()
    {
        playerDefaults = new bool[playerBody == null ? 0 : playerBody.Length];
        bossDefaults = new bool[bossBody == null ? 0 : bossBody.Length];
        var floor = GameObject.Find("World_Geometry/P5_LoiHacSuong/Floor_P5_Annulus_R12_PoolR4");
        if (floor && floor.scene == gameObject.scene)
        {
            floorBoundary = floor.GetComponent<MeshCollider>();
            var visual = floor.transform.Find("VisualRoot_Surface_B03");
            floorSurface = visual ? visual.GetComponent<Renderer>() : null;
        }
        // B09.1: isolated position-only debug cube, not the functional ending shrine.
        var marker = GameObject.Find("Gameplay/P5/EndingShrine_PositionOnly/Marker");
        if (marker && marker.scene == gameObject.scene) stagingMarker = marker.GetComponent<Renderer>();
        var memory = GameObject.Find("Gameplay/P4/MemoryStele");
        if (memory && memory.scene == gameObject.scene)
        {
            memoryBoundary = memory.GetComponent<Collider>();
            var stone = memory.transform.Find("VisualRoot_B02/UnmarkedMemoryStone/VisualMesh/SM_C5_P4_BlankStele_LOD0");
            memorySurface = stone ? stone.GetComponent<Renderer>() : null;
        }
        RenderPipelineManager.beginCameraRendering += BeginCamera;
        RenderPipelineManager.endCameraRendering += EndCamera;
    }
    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= BeginCamera;
        RenderPipelineManager.endCameraRendering -= EndCamera;
        Restore();
        RestoreFloor();
        RestoreAdditionalSurfaces();
    }
    private void LateUpdate()
    {
        if (!view || gameObject.scene.name != "06_TrucLinhMach") { RestoreFloor(); RestoreAdditionalSurfaces(); return; }
        // Keep the P5 position-only marker out of the shipping presentation.
        // The actual ending shrine, its interaction and all colliders are untouched.
        LastStagingHidden = stagingMarker && stagingMarker.enabled && stagingMarker.gameObject.activeInHierarchy;
        SetSurfaceHidden(stagingMarker, LastStagingHidden, ref stagingDefault, ref stagingApplied);
        LastMemoryHidden = MemoryBlocksP5View();
        SetSurfaceHidden(memorySurface, LastMemoryHidden, ref memoryDefault, ref memoryApplied);
        LastFloorHidden = ContainsFloorSurface(view.transform.position + view.transform.forward * view.nearClipPlane);
        if (!LastFloorHidden) { RestoreFloor(); return; }
        if (!floorApplied) { floorDefault = floorSurface.forceRenderingOff; floorApplied = true; }
        // Static GPU-driven batches consume renderer state before beginCameraRendering.
        // Keep this one surface suppressed across the frame boundary while inside it.
        // Restoring at endCameraRendering would leave the static batch visible.
        if (!floorSurface.forceRenderingOff) floorSurface.forceRenderingOff = true;
        FloorOcclusionFrames++;
    }
    private void BeginCamera(ScriptableRenderContext context, Camera camera)
    {
        if (camera != view || !player || gameObject.scene.name != "06_TrucLinhMach") return;
        Restore();
        LastPlayerHidden = Vector3.Distance(camera.transform.position, player.position + Vector3.up * 1.35f) < closeBodyDistance;
        if (LastPlayerHidden) CloseCameraFrames++;
        LastBossHidden = false;
        for (int i = 0; i < playerDefaults.Length; i++)
        {
            if (!playerBody[i]) continue;
            playerDefaults[i] = playerBody[i].forceRenderingOff;
            playerBody[i].forceRenderingOff |= LastPlayerHidden;
        }
        for (int i = 0; i < bossDefaults.Length; i++)
        {
            if (!bossBody[i]) continue;
            bossDefaults[i] = bossBody[i].forceRenderingOff;
            Vector3 probe = camera.transform.position + camera.transform.forward * camera.nearClipPlane;
            bool inside = bossBody[i].gameObject.activeInHierarchy && bossOccluder &&
                bossOccluder.enabled && bossOccluder.gameObject.activeInHierarchy &&
                (bossOccluder.ClosestPoint(probe) - probe).sqrMagnitude < .0025f;
            bossBody[i].forceRenderingOff |= inside;
            LastBossHidden |= inside;
        }
        applied = true;
    }
    private void EndCamera(ScriptableRenderContext context, Camera camera)
    {
        if (camera == view) Restore();
    }
    private bool ContainsFloorSurface(Vector3 probe)
    {
        if (!floorBoundary || !floorSurface || !floorBoundary.enabled || floorBoundary.isTrigger ||
            !floorBoundary.gameObject.activeInHierarchy || !floorSurface.enabled ||
            !floorSurface.gameObject.activeInHierarchy) return false;
        var bounds = floorBoundary.bounds;
        if (!bounds.Contains(probe)) return false;
        float reach = bounds.size.y + .2f;
        var above = new Vector3(probe.x, bounds.max.y + .1f, probe.z);
        var below = new Vector3(probe.x, bounds.min.y - .1f, probe.z);
        RaycastHit top, bottom;
        // A bounds-only check would incorrectly hide the ring while looking from the open pool.
        // Two collider-local queries preserve that opening and the sloped entrances.
        return floorBoundary.Raycast(new Ray(above, Vector3.down), out top, reach) &&
               floorBoundary.Raycast(new Ray(below, Vector3.up), out bottom, reach) &&
               probe.y < top.point.y - .002f && probe.y > bottom.point.y + .002f;
    }
    private void RestoreFloor()
    {
        if (floorApplied && floorSurface) floorSurface.forceRenderingOff = floorDefault;
        floorApplied = false;
        LastFloorHidden = false;
    }
    private bool MemoryBlocksP5View()
    {
        // Only when An is on the P5 side of the entrance. P4 interaction views stay intact.
        if (!view || !player || player.position.z < 105f || player.position.z > 130f ||
            !memoryBoundary || !memoryBoundary.enabled || memoryBoundary.isTrigger ||
            !memoryBoundary.gameObject.activeInHierarchy || !memorySurface ||
            !memorySurface.enabled || !memorySurface.gameObject.activeInHierarchy) return false;
        Vector3 origin = view.transform.position;
        Vector3 target = player.position + Vector3.up * 1.35f;
        Vector3 offset = target - origin;
        if (offset.sqrMagnitude < .01f) return false;
        RaycastHit hit;
        return (memoryBoundary.ClosestPoint(origin) - origin).sqrMagnitude < .000001f ||
               memoryBoundary.Raycast(new Ray(origin, offset.normalized), out hit, offset.magnitude);
    }
    private static void SetSurfaceHidden(Renderer surface, bool hidden, ref bool original, ref bool active)
    {
        if (hidden && surface)
        {
            if (!active) { original = surface.forceRenderingOff; active = true; }
            if (!surface.forceRenderingOff) surface.forceRenderingOff = true;
        }
        else
        {
            if (active && surface) surface.forceRenderingOff = original;
            active = false;
        }
    }
    private void RestoreAdditionalSurfaces()
    {
        SetSurfaceHidden(stagingMarker, false, ref stagingDefault, ref stagingApplied);
        SetSurfaceHidden(memorySurface, false, ref memoryDefault, ref memoryApplied);
        LastMemoryHidden = LastStagingHidden = false;
    }
    private void Restore()
    {
        if (!applied) return;
        for (int i = 0; i < playerDefaults.Length; i++)
            if (playerBody[i]) playerBody[i].forceRenderingOff = playerDefaults[i];
        for (int i = 0; i < bossDefaults.Length; i++)
            if (bossBody[i]) bossBody[i].forceRenderingOff = bossDefaults[i];
        applied = false;
    }
}
