using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-160)]
public sealed class EscapeSequence : MonoBehaviour
{
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private Chapter05P5Progress progress;
    [SerializeField] private SaveService save;
    [SerializeField] private Chapter05P6Entry entry;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private PlayerVitals vitals;
    [SerializeField] private FallingRockSpawner rockSpawner;
    [SerializeField] private EscapeChallengeProof earthProof, waterProof;
    [SerializeField] private EscapeWindProof windProof;
    [SerializeField] private EndingController ending;
    [SerializeField] private BoxCollider startVolume, exitVolume;
    [SerializeField] private GameObject timerCanvas, windRoot;
    [SerializeField] private TMP_Text timerText;
    private readonly EscapeRunState flow = new EscapeRunState();
    private GameSession session;
    private uint restoreVersion;
    private bool enteredE1;
    public EscapeRunState Flow => flow;
    public PlayerMotor Player => player;
    public bool BossDefeated => worldState && worldState.Has(StateSet.Bosses, Chapter05P5Progress.BossId) && worldState.GetInt(Chapter05P5Progress.PhaseKey) == 4;
    public bool CanAdvance => isActiveAndEnabled && flow.State == EscapeRunState.RunState.Running && CanAct;
    public bool ExitValidated { get; private set; }
    private bool CanAct => Time.timeScale > 0 && session && session.State == GameSession.SessionState.Playing && vitals && !vitals.IsDead && !entry.ResumeInProgress;
    public bool DependenciesReady => earthProof && earthProof.IsReady && waterProof && waterProof.IsReady;
    private void Awake()
    {
        if (!worldState || !progress || !save || !entry || !player || !vitals || !rockSpawner || !windProof || !ending || !startVolume || !exitVolume || !timerCanvas || !timerText || !windRoot)
        { Debug.LogError($"{name}: thiếu tham chiếu P6.", this); enabled = false; }
    }
    private void OnEnable()
    {
        if (!enabled) return;
        restoreVersion = worldState.RestoreVersion; worldState.Changed += ApplyWorld;
        session = AppRoot.Instance ? AppRoot.Instance.Session : null;
        if (session) session.StateChanged += SessionChanged;
        ResetAttempt();
    }
    private void OnDisable()
    { if (worldState) worldState.Changed -= ApplyWorld; if (session) session.StateChanged -= SessionChanged; ResetAttempt(); }
    private void Start() => ResetAttempt();
    public bool TryStart()
    {
        // Do not save/start an escape attempt that cannot satisfy the real Earth/Water stages.
        // The official C3/C4 proof components unlock this gate when they are integrated.
        if (!DependenciesReady || !isActiveAndEnabled || !CanAct || !BossDefeated || flow.State == EscapeRunState.RunState.Running || flow.State == EscapeRunState.RunState.Exited || !startVolume.bounds.Contains(player.transform.position + Vector3.up * .9f) || Mathf.Abs(player.transform.position.y - 7) > .6f) return false;
        progress.EnsureServices();
        if (!progress.IsReady || !save.SaveAt(Chapter05P5Progress.EscapeCheckpoint)) return false;
        ResetAttempt(); bool started = flow.Start(BossDefeated); ApplyPresentation(); return started;
    }
    public bool EnterE1()
    {
        if (!CanAdvance || flow.Completed != 0 || player.transform.position.z < 132 || player.transform.position.z > 133.5f || Mathf.Abs(player.transform.position.y - 7) > .6f) return false;
        enteredE1 = true; return true;
    }
    public bool VerifyStage(int stage)
    {
        if (!CanAdvance) return false;
        Vector3 p = player.transform.position; bool verified = false;
        if (stage == 1) verified = enteredE1 && p.z >= 150.5f && p.z <= 151.7f && Mathf.Abs(p.y - 7) < 1.3f;
        if (stage == 2) verified = earthProof && earthProof.IsReady && earthProof.IsSatisfied && p.z >= 153 && p.z <= 155.5f;
        if (stage == 3) verified = waterProof && waterProof.IsReady && waterProof.IsSatisfied && p.z >= 162 && p.z <= 164;
        if (stage == 4) verified = windProof && windProof.IsSatisfied;
        return flow.Complete(stage, verified);
    }
    public bool TryExit()
    {
        if (!CanAdvance || !BossDefeated || flow.Completed != 4 || !exitVolume.bounds.Contains(player.transform.position + Vector3.up * .9f) || !player.IsGrounded || Mathf.Abs(player.transform.position.y - 17) > .4f) return false;
        ExitValidated = true;
        if (!ending.Play()) { ExitValidated = false; return false; }
        flow.Exit(true); rockSpawner.ResetAttempt(); ApplyPresentation(); return true;
    }
    private void Update()
    {
        if (flow.Tick(Time.deltaTime, CanAct)) { rockSpawner.ResetAttempt(); vitals.Kill(); }
        ApplyPresentation();
    }
    private void ApplyPresentation()
    {
        bool show = isActiveAndEnabled && flow.State == EscapeRunState.RunState.Running;
        if (timerCanvas && timerCanvas.activeSelf != show) timerCanvas.SetActive(show);
        if (show && timerText) timerText.text = $"Thoát hang · {Mathf.CeilToInt(flow.Remaining):00} giây";
        bool windEnabled = BossDefeated && show;
        if (windRoot && windRoot.activeSelf != windEnabled) windRoot.SetActive(windEnabled);
    }
    private void ApplyWorld()
    {
        if (restoreVersion == worldState.RestoreVersion) return;
        restoreVersion = worldState.RestoreVersion;
        if (!ending.IsCommitting) ResetAttempt();
    }
    public void ResetAttempt()
    {
        flow.Reset(BossDefeated); enteredE1 = ExitValidated = false;
        if (rockSpawner) rockSpawner.ResetAttempt();
        if (earthProof) earthProof.ResetAttempt(); if (waterProof) waterProof.ResetAttempt(); if (windProof) windProof.ResetAttempt();
        ApplyPresentation();
    }
    private void SessionChanged(GameSession.SessionState state)
    {
        if (state != GameSession.SessionState.Dead || !BossDefeated || !progress.IsReady || (flow.State != EscapeRunState.RunState.Running && flow.State != EscapeRunState.RunState.Failed)) return;
        rockSpawner.ResetAttempt();
    }
}
