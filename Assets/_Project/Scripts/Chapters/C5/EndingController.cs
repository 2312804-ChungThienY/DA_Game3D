using System;
using System.Collections;
using UnityEngine;

// Hai kết cục của Trục Linh Mạch. Hạ trùm xong, An tự chọn nhánh: lên bệ trống đón nắng giếng trời (Kết 1)
// hoặc xuống miệng Vết Nứt Thời Gian (Kết 2). E chạy đoạn diễn 90 khung, ghi cờ, lưu ở ngã rẽ rồi hiện thẻ kết.
// "Tiếp tục" đưa An về ngã rẽ để đi nhánh còn lại.
[DefaultExecutionOrder(-6)]
public sealed class EndingController : MonoBehaviour, IInteractable
{
    public enum EndingKind { BinhMinh, PhongAn }
    public const string Title1 = "Thiên Quang Đại Nguyện";
    public const string Note1 = "Đặt Lồng Đèn Sen lên Trống Đồng dưới giếng trời; Rùa Vàng, Chim Lạc, Sơn Tinh và Thủy Tinh trở về với ánh sáng.";
    public const string Title2 = "Vĩnh Hằng Trầm Luân";
    public const string Note2 = "Nâng Lồng Đèn Sen trước Vết Nứt Thời Gian, ở lại làm người giữ ấn để Hắc Sương không bao giờ trở lại.";
    private const float Fps = 30f, Frames = 90f;

    [Serializable]
    private struct Riser
    {
        public Transform body;
        public Vector3 to;
        [Tooltip("Khung bắt đầu bay lên.")] public float from;
        [Tooltip("Vòng xoắn quanh tâm giếng trời, tính bằng độ.")] public float swirl;
    }

    [SerializeField] private EndingKind kind;
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private SaveService saveService;
    [SerializeField] private StoryCardPanel storyPanel;
    [SerializeField] private Camera cineCamera;
    [SerializeField] private Transform camFrom;
    [SerializeField] private Transform camTo;
    [SerializeField] private Transform actorMark;
    [SerializeField] private GameObject handLantern;
    [Tooltip("HUD chơi ẩn đi trong lúc diễn.")]
    [SerializeField] private Canvas[] hudCanvases;
    [SerializeField] private Chapter05Atmosphere atmosphere;
    [SerializeField] private ParticleSystem[] startFx;
    [SerializeField] private ParticleSystem[] climaxFx;
    [SerializeField] private Light[] lights;
    [SerializeField] private float lightGain = 2.4f;

    [Header("Kết 1: Bình Minh")]
    [SerializeField] private GameObject placedLantern;
    [SerializeField] private Riser[] spirits;
    [SerializeField] private Transform swirlCenter;

    [Header("Kết 2: Phong Ấn")]
    [SerializeField] private Transform[] chains;
    [SerializeField] private Transform seal;
    [SerializeField] private Transform rift;
    [SerializeField] private Renderer riftRenderer;

    [SerializeField, TextArea(4, 9)] private string endBody;

    private PlayerMotor motor;
    private Animator actor;
    private Camera gameCamera;
    private float frame = -1f;
    private bool playing;
    private Vector3[] spiritHome, chainScale;
    private float[] lightBase;
    private Vector3 sealScale;
    private MaterialPropertyBlock block;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    public static bool IsPlaying { get; private set; }
    public bool Playing => playing;
    public float Frame => frame;
    private string FlagId => kind == EndingKind.BinhMinh ? WorldIds.Ending1 : WorldIds.Ending2;
    private bool Unlocked => worldState.Has(StateSet.Bosses, WorldIds.BossHacSuong);

    public string Prompt => !Unlocked ? "Hắc Sương còn phủ lối, hãy hạ Hắc Sương Vương trước"
        : kind == EndingKind.BinhMinh ? "Đặt Lồng Đèn Sen lên Trống Đồng" : "Nâng Lồng Đèn Sen trấn yểm vết nứt";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => IsPlaying = false;

    private void Awake()
    {
        bool ok = worldState != null && saveService != null && storyPanel != null && cineCamera != null && camFrom != null && camTo != null && actorMark != null &&
                  (kind == EndingKind.BinhMinh ? placedLantern != null && spirits?.Length == 4 && swirlCenter != null : chains?.Length > 0 && seal != null && rift != null);
        if (!ok)
        {
            Debug.LogError($"{name}: EndingController thiếu tham chiếu.", this);
            enabled = false;
            return;
        }
        block = new MaterialPropertyBlock();
        lightBase = Array.ConvertAll(lights, l => l.intensity);
        if (kind == EndingKind.BinhMinh) spiritHome = Array.ConvertAll(spirits, s => s.body.position);
        else { chainScale = Array.ConvertAll(chains, c => c.localScale); sealScale = seal.localScale; }
        cineCamera.enabled = false;
        ResetStage();
    }

    private void ResetStage()
    {
        if (kind == EndingKind.BinhMinh) { placedLantern.SetActive(false); return; }
        foreach (Transform c in chains) c.gameObject.SetActive(false);
        seal.gameObject.SetActive(false);
    }

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && !IsPlaying &&
        AppRoot.Instance != null && AppRoot.Instance.Session.State == GameSession.SessionState.Playing;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!Unlocked) { AppRoot.Instance.UI?.ShowToast("Phải hạ Hắc Sương Vương trước đã."); return; }
        motor = interactor.GetComponentInParent<PlayerMotor>();
        if (motor == null) motor = FindAnyObjectByType<PlayerMotor>();
        actor = motor.GetComponentInChildren<Animator>();
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        playing = IsPlaying = true;
        AppRoot.Instance.Input.SetGameplayEnabled(false);
        gameCamera = Camera.main;
        motor.Teleport(actorMark.position, actorMark.rotation);
        foreach (Canvas c in hudCanvases) if (c != null) c.enabled = false;
        cineCamera.enabled = true;
        if (gameCamera != null) gameCamera.enabled = false;
        foreach (ParticleSystem p in startFx) if (p != null) p.Play(true);
        SoundscapeRuntime.Play(SoundCue.Ability, transform.position, 0.8f);
        bool climax = false;
        for (float t = 0f; t * Fps < Frames; t += Time.deltaTime)
        {
            AppRoot.Instance.Input.SetGameplayEnabled(false);
            frame = t * Fps;
            Stage(frame);
            if (!climax && frame >= 46f)
            {
                climax = true;
                foreach (ParticleSystem p in climaxFx) if (p != null) p.Play(true);
                SoundscapeRuntime.Play(SoundCue.Success, transform.position);
                SoundscapeRuntime.Play(kind == EndingKind.BinhMinh ? SoundCue.Bird : SoundCue.Stone, transform.position, 0.8f, 0.8f);
            }
            yield return null;
        }
        frame = Frames;
        Stage(frame);
        worldState.TryAdd(StateSet.Flags, FlagId);
        bool saved = saveService.SaveAt("c5_cp_fork");
        AppRoot.Instance.UI?.ShowToast("THÀNH TỰU: " + (kind == EndingKind.BinhMinh ? Title1 : Title2), 3f);
        for (float t = 0f; t < 2.6f; t += Time.deltaTime)
        {
            AppRoot.Instance.Input.SetGameplayEnabled(false);
            Stage(Frames + t * Fps);
            yield return null;
        }
        string title = kind == EndingKind.BinhMinh ? "Bình Minh Linh Mạch" : "Phong Ấn Vĩnh Hằng";
        string body = endBody + $"\n\nThành tựu: {(kind == EndingKind.BinhMinh ? Title1 : Title2)}" + (saved ? "" : "\n\nChưa ghi được bản lưu.");
        foreach (Canvas c in hudCanvases) if (c != null) c.enabled = true;
        storyPanel.ShowChapterEnd(title, body);
    }

    private static float Ease(float f, float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, f));

    private void Stage(float f)
    {
        float k = Ease(f, 0f, 112f);
        cineCamera.transform.SetPositionAndRotation(Vector3.Lerp(camFrom.position, camTo.position, k), Quaternion.Slerp(camFrom.rotation, camTo.rotation, k));
        float glow = Ease(f, 34f, 74f);
        for (int i = 0; i < lights.Length; i++) lights[i].intensity = lightBase[i] * Mathf.Lerp(1f, lightGain, glow);
        if (atmosphere != null) atmosphere.EndingWeight(kind == EndingKind.BinhMinh, glow);
        if (kind == EndingKind.BinhMinh) Dawn(f); else Seal(f);
    }

    private void Dawn(float f)
    {
        placedLantern.SetActive(f >= 34f);
        for (int i = 0; i < spirits.Length; i++)
        {
            Riser r = spirits[i];
            float k = Mathf.Clamp01((f - r.from) / 88f);
            if (k <= 0f) continue;
            float e = k * k * (3f - 2f * k);
            Vector3 c = swirlCenter.position, at = Vector3.Lerp(spiritHome[i], r.to, e), d = at - c;
            float y = d.y;
            d.y = 0f;
            Vector3 next = c + Quaternion.Euler(0f, r.swirl * e, 0f) * d + Vector3.up * y;
            Vector3 heading = next - r.body.position;
            r.body.position = next;
            heading.y *= 0.35f;
            if (heading.sqrMagnitude > 1e-6f) r.body.rotation = Quaternion.Slerp(r.body.rotation, Quaternion.LookRotation(heading), Time.deltaTime * 3f);
        }
    }

    private void Seal(float f)
    {
        for (int i = 0; i < chains.Length; i++)
        {
            float k = Ease(f, 30f + i * 3f, 52f + i * 3f);
            chains[i].gameObject.SetActive(k > 0.01f);
            chains[i].localScale = new Vector3(chainScale[i].x, chainScale[i].y * Mathf.Max(k, 0.01f), chainScale[i].z);
        }
        float s = Ease(f, 48f, 72f);
        seal.gameObject.SetActive(s > 0.01f);
        seal.localScale = sealScale * Mathf.Lerp(1.7f, 1f, s);
        seal.Rotate(0f, 0f, Mathf.Lerp(140f, 14f, s) * Time.deltaTime, Space.Self);
        rift.Rotate(0f, 0f, -Mathf.Lerp(70f, 4f, s) * Time.deltaTime, Space.Self);
        if (riftRenderer == null) return;
        block.SetColor(BaseColor, Color.Lerp(Color.white, new Color(0.22f, 0.16f, 0.3f, 0.9f), s));
        riftRenderer.SetPropertyBlock(block);
    }

    // Tư thế tay trái cầm đèn: chỉ đặt sau khi Animator đã tính xong khung hình.
    private void LateUpdate()
    {
        if (!playing || actor == null || !actor.isHuman) return;
        float w = kind == EndingKind.BinhMinh ? Ease(frame, 6f, 30f) * (1f - Ease(frame, 44f, 66f)) : Ease(frame, 8f, 34f);
        Vector3 fwd = actor.transform.forward, side = -actor.transform.right;
        bool dawn = kind == EndingKind.BinhMinh;
        Bend(HumanBodyBones.Spine, dawn ? 9f * w : -5f * w);
        Reach(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, dawn ? fwd + Vector3.up * 0.05f + side * 0.1f : fwd * 0.75f + Vector3.up * 0.85f + side * 0.15f, w);
        Reach(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, dawn ? fwd + Vector3.up * 0.12f : fwd * 0.45f + Vector3.up, w);
        if (!dawn)
        {
            Reach(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, fwd * 0.6f + Vector3.up * 0.35f - side * 0.5f, w * 0.9f);
            Reach(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, fwd * 0.7f + Vector3.up * 0.8f, w * 0.9f);
        }
        if (dawn && frame >= 34f && handLantern != null) handLantern.SetActive(false);
    }

    private void Bend(HumanBodyBones bone, float degrees)
    {
        Transform b = actor.GetBoneTransform(bone);
        if (b != null) b.rotation = Quaternion.AngleAxis(degrees, actor.transform.right) * b.rotation;
    }

    private void Reach(HumanBodyBones from, HumanBodyBones to, Vector3 direction, float weight)
    {
        Transform a = actor.GetBoneTransform(from), b = actor.GetBoneTransform(to);
        if (a == null || b == null) return;
        Quaternion turn = Quaternion.FromToRotation(b.position - a.position, direction);
        a.rotation = Quaternion.Slerp(Quaternion.identity, turn, weight) * a.rotation;
    }

    private void OnDisable()
    {
        if (!playing) return;
        playing = IsPlaying = false;
        if (gameCamera != null) gameCamera.enabled = true;
        if (cineCamera != null) cineCamera.enabled = false;
    }
}
