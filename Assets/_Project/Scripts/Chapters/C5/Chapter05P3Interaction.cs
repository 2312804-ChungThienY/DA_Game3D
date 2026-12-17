using System.Collections;
using UnityEngine;

// Collider-facing C5 gate; delegates content and atomic rewards to the existing native components.
public sealed class Chapter05P3Interaction : MonoBehaviour, IInteractable
{
    [SerializeField] private Chapter05P3Progress progress;
    [SerializeField] private QuizPedestal pedestal;
    [SerializeField] private LoreStele lore;
    private bool busy;
    public string Prompt => progress && progress.PendingSave ? "Thử lưu lại tiến trình Chiến Lũy" : lore ? lore.Prompt : pedestal ? pedestal.Prompt : string.Empty;
    public bool CanInteract(GameObject actor) => isActiveAndEnabled && !busy && progress && progress.isActiveAndEnabled && progress.Cleared &&
        (progress.PendingSave || lore || (pedestal && pedestal.CanInteract(actor)));
    public void Interact(GameObject actor)
    { if (CanInteract(actor)) StartCoroutine(Delegate(actor)); }
    private IEnumerator Delegate(GameObject actor)
    {
        busy = true;
        uint ticket = progress.RestoreVersion;
        try
        {
            progress.EnsureServices();
            float deadline = Time.realtimeSinceStartup + 5;
            while (!progress.IsReady && ticket == progress.RestoreVersion && Time.realtimeSinceStartup < deadline) yield return null;
            bool valid = isActiveAndEnabled && actor && actor.activeInHierarchy &&
                actor.TryGetComponent<PlayerVitals>(out var vitals) && !vitals.IsDead &&
                ticket == progress.RestoreVersion && Vector3.Distance(actor.transform.position, transform.position) < 4 &&
                AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing && Time.timeScale > 0 && progress.Cleared;
            if (valid && progress.IsReady)
            {
                if (progress.PendingSave) progress.TrySave();
                else if (lore) lore.Interact(actor);
                else if (pedestal) pedestal.Interact(actor);
            }
        }
        finally { busy = false; }
    }
    private void OnDisable() { StopAllCoroutines(); busy = false; }
}
