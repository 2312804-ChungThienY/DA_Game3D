using System.Collections;
using UnityEngine;

// Collider-facing adapter: starts the existing C5 services lazily, then delegates.
public sealed class Chapter05P1Interaction : MonoBehaviour, IInteractable
{
    [SerializeField] private Chapter05P1Progress progress;
    [SerializeField] private QuizPedestal pedestal;
    [SerializeField] private CheckpointAltar camp;
    [SerializeField] private LoreStele lore;
    private bool busy;
    public string Prompt => camp ? "Lưu tiến trình tại lửa trại Cửa Linh Mạch" : lore ? lore.Prompt :
        progress.PendingSave ? "Thử lưu lại phần thưởng P1" : pedestal.Prompt;
    public bool CanInteract(GameObject actor) => isActiveAndEnabled && !busy && progress &&
        (camp || lore || progress.PendingSave || (pedestal && pedestal.CanInteract(actor)));
    public void Interact(GameObject actor)
    {
        if (CanInteract(actor)) StartCoroutine(Delegate(actor));
    }
    private IEnumerator Delegate(GameObject actor)
    {
        busy = true; progress.EnsureServices();
        float deadline = Time.realtimeSinceStartup + 5;
        while (!progress.IsReady && Time.realtimeSinceStartup < deadline) yield return null;
        bool valid = actor && actor.activeInHierarchy &&
            Vector3.Distance(actor.transform.position, transform.position) < 4f &&
            AppRoot.Instance && AppRoot.Instance.Session.State == GameSession.SessionState.Playing;
        if (valid && progress.IsReady)
        {
            if (lore) lore.Interact(actor);
            else if (camp || progress.PendingSave) progress.TrySaveCamp();
            else pedestal.Interact(actor);
        }
        busy = false;
    }
}
