using System.Collections;
using UnityEngine;

// Bệ Ngọc Nước của Trục Linh Mạch: xả mạch nước rửa trôi tà khí. Ở đấu trường rửa các vũng của trùm rồi hồi sức;
// ở Hành Lang Tứ Linh rửa màn sương chặn đường (lưu bằng puzzleId).
public class CleansingShrine : MonoBehaviour, IInteractable
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private string puzzleId;
    [SerializeField] private Transform washCenter;
    [SerializeField] private float washRadius = 20f;
    [SerializeField] private float cooldown = 10f;
    [SerializeField] private Light glow;
    [Tooltip("Làn nước trào từ bệ, chạy một lần.")]
    [SerializeField] private ParticleSystem[] flow;
    [Tooltip("Vòng nước lan trên sàn, phóng to từ tâm rửa.")]
    [SerializeField] private Transform wave;

    private float readyAt, glowBase;
    private Coroutine running;

    public float CooldownRemaining => Mathf.Max(0f, readyAt - Time.time);
    public bool Done => !string.IsNullOrEmpty(puzzleId) && worldState.Has(StateSet.Puzzles, puzzleId);
    private bool HasAbility => worldState.Has(StateSet.Abilities, WorldIds.AbilityWater);

    public string Prompt => !HasAbility ? "Bệ nước – cần Ngọc Nước"
        : CooldownRemaining > 0f ? $"Ngọc Nước hồi sức: {Mathf.CeilToInt(CooldownRemaining)}s" : "Xả mạch nước rửa tà khí";

    private void Awake()
    {
        if (worldState == null || washCenter == null || !string.IsNullOrEmpty(puzzleId) && !WorldIds.IsKnown(StateSet.Puzzles, puzzleId))
        {
            Debug.LogError($"{name}: CleansingShrine thiếu tham chiếu hoặc ID sai.", this);
            enabled = false;
            return;
        }
        if (glow != null) glowBase = glow.intensity;
        if (wave != null) wave.gameObject.SetActive(false);
    }

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled && running == null && !Done && CooldownRemaining <= 0f &&
        (AppRoot.Instance == null || AppRoot.Instance.Session.State == GameSession.SessionState.Playing);

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!HasAbility) { if (AppRoot.Instance != null && AppRoot.Instance.UI != null) AppRoot.Instance.UI.ShowToast("Cần Ngọc Nước của Thủy Tinh."); return; }
        running = StartCoroutine(Flow());
    }

    private IEnumerator Flow()
    {
        readyAt = Time.time + cooldown;
        foreach (ParticleSystem p in flow) if (p != null) p.Play(true);
        SoundscapeRuntime.Play(SoundCue.Dive, transform.position, 0.9f, 0.9f);
        SoundscapeRuntime.Play(SoundCue.Ability, transform.position, 0.6f);
        if (wave != null) wave.gameObject.SetActive(true);
        for (float t = 0f; t < 1.1f; t += Time.deltaTime)
        {
            float r = Mathf.Lerp(1f, washRadius, Mathf.Sqrt(t / 1.1f));
            if (wave != null) { wave.position = washCenter.position + Vector3.up * 0.06f; wave.localScale = new Vector3(r, 1f, r); }
            CorrosivePool.Wash(washCenter.position, r);
            yield return null;
        }
        if (wave != null) wave.gameObject.SetActive(false);
        if (!string.IsNullOrEmpty(puzzleId)) { worldState.TryAdd(StateSet.Puzzles, puzzleId); SoundscapeRuntime.Play(SoundCue.Success, transform.position); }
        running = null;
    }

    private void Update()
    {
        if (glow != null) glow.intensity = glowBase * (Done ? 0.5f : CooldownRemaining > 0f ? 0.25f : 1f + 0.2f * Mathf.Sin(Time.time * 2.4f));
    }

    private void OnDisable()
    {
        running = null;
        if (wave != null) wave.gameObject.SetActive(false);
    }
}
