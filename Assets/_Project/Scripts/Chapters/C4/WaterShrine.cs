using System;
using System.Collections;
using UnityEngine;

// Đền nước (spec C4 mục 2, 2b). Cycle: E đổi mức Thấp → Giữa → Cao; lowHoldTime > 0 thì mức Thấp tự dâng lại (Triều Ngầm).
// DrainOnly: trong đấu trường chỉ rút nước, giữ vài giây rồi nước tự về mức Giữa.
public class WaterShrine : MonoBehaviour, IInteractable
{
    public enum ShrineMode { Cycle, DrainOnly }
    public enum ShrinePhase { Idle, Moving, Holding, Refilling, Cooldown }

    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private WaterBody target;
    [SerializeField] private ShrineMode mode;
    [SerializeField] private string requiredBossTool;
    [SerializeField] private float moveDuration = 1.5f;

    [Header("Triều Ngầm (Cycle, 0 = không giới hạn)")]
    [SerializeField] private float lowHoldTime;
    [SerializeField] private float lowWarningTime = 3f;
    [SerializeField] private float lowRefillDuration = 3f;

    [Header("Đấu trường (DrainOnly)")]
    [SerializeField] private float drainDuration = 1f;
    [SerializeField] private float drainHoldTime = 7f;
    [SerializeField] private float drainWarningTime = 1f;
    [SerializeField] private float refillDuration = 3f;
    [SerializeField] private float cooldown = 10f;

    [Header("Hình")]
    [SerializeField] private Light glow;
    [Tooltip("Cánh sen quanh đền tắt dần theo thời gian còn lại.")]
    [SerializeField] private GameObject[] petals;

    private const int RefillLevel = 1;
    private float glowBase, holdEnd, cooldownEnd;
    private Coroutine routine;

    public ShrinePhase Phase { get; private set; }
    public WaterBody Target => target;
    public float HoldRemaining => Phase == ShrinePhase.Holding ? Mathf.Max(0f, holdEnd - Time.time) : 0f;
    public bool IsWarning => Phase == ShrinePhase.Holding && HoldRemaining <= (mode == ShrineMode.Cycle ? lowWarningTime : drainWarningTime);
    public float CooldownRemaining => Phase == ShrinePhase.Cooldown ? Mathf.Max(0f, cooldownEnd - Time.time) : 0f;
    public event Action Drained;
    public event Action Refilling;

    private bool HasAbility => worldState.Has(StateSet.Abilities, WorldIds.AbilityWater);
    private bool HasTool => string.IsNullOrEmpty(requiredBossTool) || worldState.Has(StateSet.BossTools, requiredBossTool);
    private int Next => (target.Level + 1) % 3;

    public bool CanUseNow => HasAbility && HasTool && Phase == ShrinePhase.Idle && !target.IsAnyRaftOccupied();

    public string Prompt
    {
        get
        {
            if (!HasAbility) return "Đền nước – cần Ngọc Nước";
            if (!HasTool) return "Đền giữa vực – cần Ngọc Triều";
            switch (Phase)
            {
                case ShrinePhase.Moving: return "Mực nước đang đổi…";
                case ShrinePhase.Holding: return "Nước đang rút, sắp dâng lại";
                case ShrinePhase.Refilling: return "Nước đang dâng…";
                case ShrinePhase.Cooldown: return $"Ngọc Triều hồi sức: {Mathf.CeilToInt(CooldownRemaining)}s";
            }
            if (target.IsAnyRaftOccupied()) return "Rời khỏi bè rồi mới đổi được mực nước";
            return mode == ShrineMode.DrainOnly ? "Rút nước"
                : $"Đổi mực nước: {WaterBody.LevelNames[target.Level]} → {WaterBody.LevelNames[Next]}";
        }
    }

    private void Awake()
    {
        if (worldState == null || target == null ||
            (!string.IsNullOrEmpty(requiredBossTool) && !WorldIds.IsKnown(StateSet.BossTools, requiredBossTool)))
        {
            Debug.LogError($"{name}: WaterShrine thiếu tham chiếu hoặc ID sai.", this);
            enabled = false;
            return;
        }
        if (glow != null) glowBase = glow.intensity;
    }

    private void OnEnable() { if (worldState != null) worldState.Changed += OnWorld; }

    private void OnDisable()
    {
        if (worldState != null) worldState.Changed -= OnWorld;
        Stop();
    }

    // Tải lại bản lưu giữa lúc nước đang rút: bỏ nhịp đếm cũ, WaterBody tự đặt lại mức.
    private uint restoreVersion;
    private void Start() => restoreVersion = worldState.RestoreVersion;
    private void OnWorld()
    {
        if (worldState.RestoreVersion == restoreVersion) return;
        restoreVersion = worldState.RestoreVersion;
        Stop();
    }

    private void Stop()
    {
        if (routine != null) StopCoroutine(routine);
        End();
    }

    public bool CanInteract(GameObject interactor) => isActiveAndEnabled;

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        if (!HasAbility) { Toast("Cần nhận Ngọc Nước trước khi gọi nước."); return; }
        if (!HasTool) { Toast("Cần Ngọc Triều để rút nước giữa vực."); return; }
        if (Phase != ShrinePhase.Idle) { Toast(Prompt); return; }
        if (target.IsAnyRaftOccupied()) { Toast("Hãy rời khỏi bè rồi mới đổi mực nước."); return; }

        if (mode == ShrineMode.DrainOnly)
        {
            if (!target.TrySetLevel(0, drainDuration)) return;
            routine = StartCoroutine(Tide(drainHoldTime, refillDuration, cooldown));
            Drained?.Invoke();
        }
        else
        {
            int next = Next;
            bool timed = next == 0 && lowHoldTime > 0f;
            if (!target.TrySetLevel(next, moveDuration, timed ? RefillLevel : -1)) return;
            routine = StartCoroutine(timed ? Tide(lowHoldTime, lowRefillDuration, 0f) : Settle());
        }
        SoundscapeRuntime.Play(SoundCue.Gust, transform.position, 0.9f, 0.7f);
    }

    private IEnumerator Settle()
    {
        Phase = ShrinePhase.Moving;
        while (target.IsMoving) yield return null;
        End();
    }

    private IEnumerator Tide(float hold, float refillTime, float rest)
    {
        Phase = ShrinePhase.Moving;
        while (target.IsMoving) yield return null;
        Phase = ShrinePhase.Holding;
        holdEnd = Time.time + hold;
        bool warned = false;
        while (Time.time < holdEnd)
        {
            float share = (holdEnd - Time.time) / hold;
            ShowPetals(share);
            if (glow != null) glow.intensity = glowBase * Mathf.Lerp(2.6f, 1f, share);
            if (IsWarning && !warned)
            {
                warned = true;
                SoundscapeRuntime.Play(SoundCue.Stone, transform.position, 1f, 0.5f);
                CameraRumble.Shake(0.35f, HoldRemaining);
            }
            yield return null;
        }
        // Có người trên bè thì nước chờ, thử lại liên tục.
        while (!target.TrySetLevel(RefillLevel, refillTime)) yield return new WaitForSeconds(0.25f);
        Phase = ShrinePhase.Refilling;
        Refilling?.Invoke();
        SoundscapeRuntime.Play(SoundCue.Gust, transform.position, 1f, 0.5f);
        while (target.IsMoving) yield return null;
        if (rest > 0f)
        {
            Phase = ShrinePhase.Cooldown;
            cooldownEnd = Time.time + rest;
            if (glow != null) glow.intensity = glowBase * 0.35f;
            while (Time.time < cooldownEnd) { ShowPetals(1f - CooldownRemaining / rest); yield return null; }
            SoundscapeRuntime.Play(SoundCue.Focus, transform.position, 0.8f);
        }
        End();
    }

    private void End()
    {
        Phase = ShrinePhase.Idle;
        routine = null;
        if (glow != null && glowBase > 0f) glow.intensity = glowBase;
        ShowPetals(1f);
    }

    private void ShowPetals(float share)
    {
        if (petals == null) return;
        int on = Mathf.CeilToInt(Mathf.Clamp01(share) * petals.Length);
        for (int i = 0; i < petals.Length; i++)
            if (petals[i] != null && petals[i].activeSelf != i < on) petals[i].SetActive(i < on);
    }

    private static void Toast(string message)
    {
        if (AppRoot.Instance != null && AppRoot.Instance.UI != null) AppRoot.Instance.UI.ShowToast(message, 2.5f);
    }
}
