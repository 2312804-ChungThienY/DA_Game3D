using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// C5 P3 only. Owns wave/gate lifetime, never an enemy motor or combat implementation.
[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]
public sealed class Chapter05WaveArena : MonoBehaviour
{
    public enum ArenaState { Ready, WaveOne, Intermission, WaveTwo, BlockedMissingEnemy, Completed, Resetting, BlockedMissingProgress }
    public const string ProgressId = "c5_pz_chien_luy";

    [Serializable]
    public sealed class SpawnSlot
    {
        public EnemyHealth template;
        public Transform spawn;
    }

    [SerializeField] private SpawnSlot[] waveOne = new SpawnSlot[3];
    [SerializeField] private SpawnSlot[] waveTwo = new SpawnSlot[4];
    [SerializeField] private Transform runtimeRoot;
    [SerializeField] private GameObject gateBehind;
    [SerializeField] private GameObject gateExit;
    [SerializeField] private Transform editorRestartSpawn;
    [SerializeField] private WorldStateStore worldState;
    [SerializeField, Min(0f)] private float intermissionSeconds = 2f;

    private sealed class Participant
    {
        public EnemyHealth health;
        public bool defeated;
        public Action<EnemyHealth> onDeath;
    }

    private readonly List<Participant> participants = new List<Participant>();
    private GameSession session;
    private float intermissionRemaining;
    private bool transitionPending;
    private uint restoreVersion;

    public ArenaState State { get; private set; } = ArenaState.Ready;
    public int ActiveWave { get; private set; }
    public int MissingEnemies { get; private set; }
    public bool ProgressRegistered { get; private set; }
    public int LivingEnemies
    {
        get
        {
            int count = 0;
            foreach (var p in participants) if (!p.defeated) count++;
            return count;
        }
    }
    public bool GatesLocked => gateBehind && gateBehind.activeSelf && gateExit && gateExit.activeSelf;

    private void Awake()
    {
        if (!GetComponent<BoxCollider>().isTrigger || !runtimeRoot || !gateBehind || !gateExit ||
            !editorRestartSpawn || !worldState || waveOne == null || waveOne.Length != 3 ||
            waveTwo == null || waveTwo.Length != 4)
        {
            Debug.LogError($"{name}: incomplete C5 P3 arena configuration.", this);
            enabled = false;
            return;
        }
        gateBehind.SetActive(false);
        gateExit.SetActive(false);
    }

    private void OnEnable()
    {
        if (!enabled || !AppRoot.Instance) return;
        session = AppRoot.Instance.Session;
        if (session) session.StateChanged += OnSessionState;
        restoreVersion = worldState.RestoreVersion;
        worldState.Changed += OnWorldChanged;
        RestoreProgress();
    }

    private void OnDisable()
    {
        if (session) session.StateChanged -= OnSessionState;
        if (worldState) worldState.Changed -= OnWorldChanged;
        ReleaseParticipants();
    }

    private void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerVitals>();
        if (!isActiveAndEnabled || State != ArenaState.Ready || !player || player.IsDead ||
            Time.timeScale <= 0f || !session || session.State != GameSession.SessionState.Playing) return;
        gateBehind.SetActive(true);
        gateExit.SetActive(true);
        SpawnWave(1);
    }

    private void SpawnWave(int number)
    {
        ReleaseParticipants();
        ActiveWave = number;
        State = number == 1 ? ArenaState.WaveOne : ArenaState.WaveTwo;
        MissingEnemies = 0;
        var slots = number == 1 ? waveOne : waveTwo;
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            if (slot == null || !slot.template || !slot.spawn)
            {
                MissingEnemies++;
                continue;
            }
            // Templates are inactive scene instances with C5-only overrides and internal refs.
            // Instantiate preserves those refs; Awake runs only after pose/name are configured.
            var go = Instantiate(slot.template.gameObject, slot.spawn.position, slot.spawn.rotation, runtimeRoot);
            go.SetActive(false);
            go.name = $"C5_P3_W{number}_{i + 1}_{slot.template.name}";
            var health = go.GetComponent<EnemyHealth>();
            var participant = new Participant { health = health };
            participant.onDeath = _ => OnEnemyDied(participant);
            participants.Add(participant);
            health.Died += participant.onDeath;
            go.SetActive(true);
            var agent = go.GetComponent<NavMeshAgent>();
            if (agent && !agent.isOnNavMesh)
            {
                MissingEnemies++;
                go.SetActive(false);
            }
            var boss = go.GetComponent<StoneGuardian>();
            if (boss) ((IArenaBoss)boss).Activate();
        }
        transitionPending = true;
    }

    private void OnEnemyDied(Participant participant)
    {
        if (participant.defeated) return;
        participant.defeated = true;
        transitionPending = true;
    }

    private void Update()
    {
        if (!session || session.State != GameSession.SessionState.Playing || Time.deltaTime <= 0f) return;
        if (State == ArenaState.Intermission)
        {
            intermissionRemaining -= Time.deltaTime;
            if (intermissionRemaining <= 0f) SpawnWave(2);
            return;
        }
        if (State != ArenaState.WaveOne && State != ArenaState.WaveTwo) return;
        foreach (var p in participants)
        {
            // Destruction/disabling without a Died event is not a legitimate victory.
            if (!p.defeated && (!p.health || !p.health.gameObject.activeInHierarchy))
            {
                State = ArenaState.BlockedMissingEnemy;
                return;
            }
        }
        if (!transitionPending) return;
        transitionPending = false;
        if (LivingEnemies != 0) return;
        if (MissingEnemies != 0)
        {
            State = ArenaState.BlockedMissingEnemy;
            return;
        }
        if (ActiveWave == 1)
        {
            State = ArenaState.Intermission;
            intermissionRemaining = intermissionSeconds;
        }
        else
        {
            // Gate completion requires real registered progression, never a RAM-only victory.
            ProgressRegistered = WorldIds.IsKnown(StateSet.Puzzles, ProgressId) &&
                (worldState.Has(StateSet.Puzzles, ProgressId) || worldState.TryAdd(StateSet.Puzzles, ProgressId));
            if (!ProgressRegistered) { State = ArenaState.BlockedMissingProgress; return; }
            RestoreProgress();
        }
    }

    private void OnSessionState(GameSession.SessionState state)
    {
        if (state != GameSession.SessionState.Dead || State == ArenaState.Ready || State == ArenaState.Completed) return;
        State = ArenaState.Resetting;
        ReleaseParticipants();
        gateBehind.SetActive(false);
        gateExit.SetActive(false);
    }

    private void OnWorldChanged()
    {
        if (restoreVersion == worldState.RestoreVersion) return;
        restoreVersion = worldState.RestoreVersion;
        RestoreProgress();
    }

    private void RestoreProgress()
    {
        ReleaseParticipants();
        ActiveWave = MissingEnemies = 0;
        ProgressRegistered = worldState && WorldIds.IsKnown(StateSet.Puzzles, ProgressId) && worldState.Has(StateSet.Puzzles, ProgressId);
        State = ProgressRegistered ? ArenaState.Completed : ArenaState.Ready;
        gateBehind.SetActive(false);
        gateExit.SetActive(false);
    }

    private void ReleaseParticipants()
    {
        foreach (var p in participants)
        {
            if (!p.health) continue;
            p.health.Died -= p.onDeath;
            p.health.gameObject.SetActive(false);
            Destroy(p.health.gameObject);
        }
        participants.Clear();
        transitionPending = false;
    }
}
