#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Old movement/combat probes predate native C5 checkpoints. Keep them off normal saves.
public sealed class Chapter05CheckpointProbeBootstrap : MonoBehaviour
{
    private static bool requested;
    private static bool seedCheckpoint;
    private string slot;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CaptureRequest()
    {
        seedCheckpoint = SessionState.GetBool("SonDoong.C5.P1CombatProbe", false) || SessionState.GetBool("SonDoong.C5.P3WaveProbe", false);
        requested = seedCheckpoint || new[] { "P1ContentProbe", "P1InteractionProbe", "P4Probe", "P5AProbe", "P5BProbe", "P6Probe", "P6ContinueProbe", "SharedSaveProbe" }
            .Any(name => SessionState.GetBool("SonDoong.C5." + name, false));
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (!requested || SceneManager.GetActiveScene().path != Chapter05EditorEntry.ScenePath) return;
        requested = false;
        var go = new GameObject("C5_Checkpoint_OptIn_Fixture");
        DontDestroyOnLoad(go); go.AddComponent<Chapter05CheckpointProbeBootstrap>();
    }
    private void Awake()
    {
        slot = "P0_Regression_" + Guid.NewGuid().ToString("N") + ".json";
        SceneManager.sceneLoaded += Loaded;
        Configure();
    }
    private void Loaded(Scene scene, LoadSceneMode mode)
    { if (scene.path == Chapter05EditorEntry.ScenePath) Configure(); }
    private void Configure()
    {
        var altar = FindAnyObjectByType<Chapter05AltarState>();
        if (!altar || altar.ServicesActive) return;
        if (!altar.ConfigureEditorSaveSlot(slot)) throw new InvalidOperationException("Cannot isolate C5 regression checkpoint");
        if (seedCheckpoint)
        {
            var progress = FindAnyObjectByType<Chapter05P5Progress>();
            progress.EnsureServices(); StartCoroutine(InitialCheckpoint(progress));
        }
    }
    private IEnumerator InitialCheckpoint(Chapter05P5Progress progress)
    {
        while (progress && (!progress.IsReady || AppRoot.Instance.Session.State != GameSession.SessionState.Playing)) yield return null;
        if (progress && !SaveService.HasValidSave())
        {
            var save = FindAnyObjectByType<SaveService>();
            if (!save.SaveAt("c5_cp_start")) throw new InvalidOperationException("Cannot seed isolated regression checkpoint");
        }
    }
    private void OnDestroy() { SceneManager.sceneLoaded -= Loaded; }
}
#endif
