using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SoundCue
{
    Click, Hover, Pickup, Success, Hit, Stone, Door, Drum, Ghost, Wind, Bell, Bird,
    Slash, Lunge, Roll, Jump, Hurt, Heal, Craft, Checkpoint, Lantern, Focus, FocusEmpty,
    PuzzleWrong, QuizCorrect, PanelOpen, PanelClose, Restored, Ability, Victory, Death,
    Wingbeat, Gust, Dive, Slam, Throw, ProjectileImpact, Stunned
}

// Audio follows gameplay state without writing it.
public sealed class SoundscapeRuntime : MonoBehaviour
{
    private const float FadeSeconds = .95f;
    private const int WorldVoiceCount = 12;
    public static SoundscapeRuntime Instance { get; private set; }
    public SoundPalette Palette { get; private set; }
    public AudioSource MusicA { get; private set; }
    public AudioSource MusicB { get; private set; }
    public AudioSource Ambience { get; private set; }
    public AudioSource Ui { get; private set; }

    private readonly AudioSource[] worldVoices = new AudioSource[WorldVoiceCount];
    private readonly int[] variants = new int[System.Enum.GetValues(typeof(SoundCue)).Length];
    private AudioSource feedback;
    private SoundPalette defaultPalette;
    private WorldStateStore world;
    private PlayerMotor player;
    private GameSession session;
    private uint restoreVersion;
    private int relics, puzzles, bosses;
    private int nextWorldVoice;
    private bool sceneObserved, bound, combat, targetB;
    private float fade = 1f;
    private float outgoingStart;
    private float nextCombatCheck;
    private float musicLevel;
    private float nextHover;
    private AudioClip wanted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    private void Awake()
    {
        Instance = this;
        Palette = defaultPalette = Resources.Load<SoundPalette>("C1SoundPalette");
        if (!Palette) return;

        MusicA = CreateSource("Music_Exploration", Palette.music, true, true);
        MusicB = CreateSource("Music_Crossfade", Palette.music, true, true);
        Ambience = CreateSource("Ambience_Cave", Palette.sfx, true, false);
        Ui = CreateSource("UI_Feedback", Palette.ui, false, true);
        feedback = CreateSource("Game_Feedback", Palette.sfx, false, true);
        session = AppRoot.Instance.Session;
        SceneManager.sceneLoaded += OnScene;
        session.StateChanged += OnState;
    }

    private void Start()
    {
        // An Editor may enter Play with a chapter already loaded.
        if (Palette && !sceneObserved)
            OnScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private AudioSource CreateSource(string label, UnityEngine.Audio.AudioMixerGroup mix, bool loop, bool ignorePause)
    {
        var child = new GameObject(label);
        child.transform.SetParent(transform, false);
        var source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.outputAudioMixerGroup = mix;
        source.ignoreListenerPause = ignorePause;
        return source;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnScene;
        if (world) world.Changed -= OnWorld;
        if (session) session.StateChanged -= OnState;
        if (Instance != this) return;
        Instance = null;
        AudioListener.pause = false;
    }

    private void OnScene(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        sceneObserved = true;
        StopAllCoroutines();
        StopWorldVoices();
        if (world) world.Changed -= OnWorld;
        world = null;
        player = null;
        bound = combat = false;
        Ambience.Stop();
        Palette = scene.name == GameSession.SecondChapterScene
            ? Resources.Load<SoundPalette>("C2SoundPalette") ?? defaultPalette
            : defaultPalette;
        StartCoroutine(BindScene(scene));
    }

    private IEnumerator BindScene(Scene scene)
    {
        // Saving and Continue apply their snapshot during the Loading state.
        yield return null;
        while (session && session.State == GameSession.SessionState.Loading)
            yield return null;
        if (SceneManager.GetActiveScene() != scene) yield break;

        world = FindAnyObjectByType<WorldStateStore>();
        player = FindAnyObjectByType<PlayerMotor>();
        if (world)
        {
            ReadCounts();
            world.Changed += OnWorld;
        }
        bound = true;
        Ambience.clip = player ? Palette.ambience : null;
        Ambience.volume = scene.name == GameSession.SecondChapterScene ? .16f : .20f;
        if (Ambience.clip) Ambience.Play();
        SelectMusic();
    }

    private int CompletedPuzzles() =>
        (world.HasSolvedPuzzle(WorldStateStore.DrumPuzzleId) ? 1 : 0) +
        (world.HasSolvedPuzzle(WorldStateStore.MirrorPuzzleId) ? 1 : 0) +
        (world.HasSolvedPuzzle("c2_pz_chuong_gio") ? 1 : 0) +
        (world.HasSolvedPuzzle(WorldIds.PuzzleDangNui) ? 1 : 0) +
        (world.HasSolvedPuzzle(WorldIds.PuzzleCuaVan) ? 1 : 0) +
        (world.HasSolvedPuzzle(WorldIds.PuzzleDenNgap) ? 1 : 0);

    private void ReadCounts()
    {
        restoreVersion = world.RestoreVersion;
        relics = world.RelicCount;
        puzzles = CompletedPuzzles();
        bosses = world.Count(StateSet.Bosses);
    }

    private void OnWorld()
    {
        if (restoreVersion == world.RestoreVersion && session.State == GameSession.SessionState.Playing)
        {
            if (world.RelicCount > relics) Play(SoundCue.Pickup);
            if (CompletedPuzzles() > puzzles) Play(SoundCue.Success);
            if (world.Count(StateSet.Bosses) > bosses) Play(SoundCue.Victory);
        }
        ReadCounts();
    }

    private void OnState(GameSession.SessionState state)
    {
        AudioListener.pause = state == GameSession.SessionState.Paused ||
            state == GameSession.SessionState.InMenu || state == GameSession.SessionState.Dead ||
            state == GameSession.SessionState.ChapterComplete;
        if (state == GameSession.SessionState.Loading) StopWorldVoices();
        if (!bound) return;

        if (state == GameSession.SessionState.Dead) Play(SoundCue.Death);
        if (state == GameSession.SessionState.ChapterComplete) Play(SoundCue.Restored, gain: .5f);
        SelectMusic();
    }

    private void SelectMusic()
    {
        bool ending = session.State == GameSession.SessionState.ChapterComplete ||
            (session.State != GameSession.SessionState.Dead && world &&
             (SceneManager.GetActiveScene().name == GameSession.SecondChapterScene && world.HasSolvedPuzzle("c2_linhthan_done") ||
              SceneManager.GetActiveScene().name == GameSession.ThirdChapterScene && world.HasSolvedPuzzle(WorldIds.LinhThanDoneC3) ||
              SceneManager.GetActiveScene().name == GameSession.FourthChapterScene && world.HasSolvedPuzzle(WorldIds.LinhThanDoneC4) ||
              SceneManager.GetActiveScene().name == GameSession.FifthChapterScene && world.Has(StateSet.Bosses, WorldIds.BossHacSuong)));
        var next = !player ? Palette.menuMusic :
            ending && Palette.endingMusic ? Palette.endingMusic :
            combat && session.State != GameSession.SessionState.Dead ? Palette.battleMusic : Palette.explorationMusic;
        if (next == wanted) return;
        wanted = next;

        // Keep the currently audible track on a quick reversal during a crossfade.
        var current = targetB ? MusicB : MusicA;
        var alternate = targetB ? MusicA : MusicB;
        outgoingStart = current.volume;
        targetB = !targetB;
        fade = 0f;
        if (alternate.clip == next && alternate.isPlaying)
        {
            fade = musicLevel > .001f ? Mathf.Clamp01(alternate.volume / musicLevel) : 0f;
            if (fade < 1f) outgoingStart /= 1f - fade;
            return;
        }
        alternate.Stop();
        alternate.clip = next;
        alternate.volume = 0f;
        if (next) alternate.Play();
    }

    private void Update()
    {
        if (!bound) return;
        if (Time.unscaledTime >= nextCombatCheck)
        {
            nextCombatCheck = Time.unscaledTime + .30f;
            combat = IsCombat();
            SelectMusic();
        }

        var targetLevel = AudioListener.pause && session.State != GameSession.SessionState.ChapterComplete ? .18f : .35f;
        musicLevel = Mathf.MoveTowards(musicLevel, targetLevel, Time.unscaledDeltaTime * .8f);
        fade = Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime / FadeSeconds);
        var incoming = targetB ? MusicB : MusicA;
        var outgoing = targetB ? MusicA : MusicB;
        incoming.volume = fade * musicLevel;
        outgoing.volume = (1f - fade) * outgoingStart;
        if (fade >= 1f && outgoing.isPlaying) outgoing.Stop();
    }

    private bool IsCombat()
    {
        if (!player || (session.State != GameSession.SessionState.Playing &&
                        session.State != GameSession.SessionState.InMenu &&
                        session.State != GameSession.SessionState.Paused)) return false;
        foreach (var enemy in EnemyHealth.Active)
        {
            if (!enemy || enemy.IsDead) continue;
            if (enemy.TryGetComponent<BossBase>(out var boss) && boss.IsActive) return true;
            if ((enemy.transform.position - player.transform.position).sqrMagnitude > 196f) continue;
            if (enemy.TryGetComponent<StoneGuardian>(out var guardian) &&
                guardian.State != StoneGuardian.GuardianState.Dormant) return true;
            if (enemy.TryGetComponent<EnemyBrain>(out var brain) &&
                (brain.State == EnemyState.Chase || brain.State == EnemyState.Attack)) return true;
            if (enemy.TryGetComponent<ThrowerBrain>(out var thrower) &&
                (thrower.State == ThrowerBrain.ThrowerState.Aim || thrower.State == ThrowerBrain.ThrowerState.Melee))
                return true;
        }
        return false;
    }

    public static void Play(SoundCue cue, Vector3? position = null, float gain = 1f, float pitch = 1f)
    {
        var runtime = Instance;
        if (!runtime || !runtime.Palette) return;
        if (position.HasValue && (!runtime.bound || !runtime.player ||
            runtime.session.State != GameSession.SessionState.Playing)) return;
        if (cue == SoundCue.Hover)
        {
            if (Time.unscaledTime < runtime.nextHover) return;
            runtime.nextHover = Time.unscaledTime + .08f;
        }

        int index = (int)cue;
        if ((uint)index >= (uint)runtime.variants.Length) return;
        var clip = runtime.Palette.Resolve(cue, runtime.variants[index], out float level);
        if (!clip && runtime.Palette != runtime.defaultPalette)
            clip = runtime.defaultPalette.Resolve(cue, runtime.variants[index], out level);
        if (!clip) return;
        runtime.variants[index] = (runtime.variants[index] + 1) % 1000;
        float volume = Mathf.Clamp01(gain) * level;
        if (!position.HasValue)
        {
            var isUi = cue == SoundCue.Click || cue == SoundCue.Hover || cue == SoundCue.PanelOpen || cue == SoundCue.PanelClose;
            (isUi ? runtime.Ui : runtime.feedback).PlayOneShot(clip, volume);
            return;
        }

        runtime.PlayWorld(clip, position.Value, volume, pitch);
    }

    private void PlayWorld(AudioClip clip, Vector3 position, float gain, float pitch)
    {
        var listenerPosition = Camera.main ? Camera.main.transform.position : player.transform.position;
        if ((listenerPosition - position).sqrMagnitude > 28f * 28f) return;

        for (int offset = 0; offset < WorldVoiceCount; offset++)
        {
            int slot = (nextWorldVoice + offset) % WorldVoiceCount;
            var source = worldVoices[slot];
            if (source && source.isPlaying) continue;
            if (!source)
            {
                worldVoices[slot] = source = CreateSource("World_SFX_" + slot, Palette.sfx, false, false);
                source.spatialBlend = 1f;
                source.minDistance = 1.7f;
                source.maxDistance = 28f;
                source.rolloffMode = AudioRolloffMode.Linear;
                source.dopplerLevel = 0f;
            }
            nextWorldVoice = (slot + 1) % WorldVoiceCount;
            source.transform.position = position;
            source.clip = clip;
            source.volume = gain;
            source.pitch = Mathf.Clamp(pitch, .60f, 1.6f);
            source.Play();
            return;
        }
    }

    private void StopWorldVoices()
    {
        foreach (var source in worldVoices)
        {
            if (!source) continue;
            source.Stop();
            source.clip = null;
        }
    }
}
