using System.Collections;
using UnityEngine;

// Existing URP particle prefabs, reused per actor. Visual only: no collider, damage or timing authority.
public sealed class AttackVisualEffects : MonoBehaviour
{
    [SerializeField] private GameObject primaryPrefab;
    [SerializeField] private GameObject secondaryPrefab;
    [SerializeField] private float primaryScale = 1f;
    [SerializeField] private float secondaryScale = 1f;
    [SerializeField] private float visibleSeconds = 1f;

    private GameObject primary;
    private GameObject secondary;
    private Coroutine primaryStop;
    private Coroutine secondaryStop;

    public void PlayPrimary(Vector3 position, Quaternion rotation) => Play(primaryPrefab, ref primary, ref primaryStop, primaryScale, position, rotation);
    public void PlaySecondary(Vector3 position, Quaternion rotation) => Play(secondaryPrefab, ref secondary, ref secondaryStop, secondaryScale, position, rotation);

    private void Play(GameObject prefab, ref GameObject instance, ref Coroutine stopRoutine, float scale, Vector3 position, Quaternion rotation)
    {
        if (prefab == null || !isActiveAndEnabled) return;
        if (instance == null)
        {
            instance = Instantiate(prefab, transform);
            instance.name = "VIS_Attack_" + prefab.name;
            foreach (Collider collider in instance.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
        }
        if (stopRoutine != null) StopCoroutine(stopRoutine);
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.transform.localScale = prefab.transform.localScale * Mathf.Max(0.01f, scale);
        instance.SetActive(true);
        foreach (ParticleSystem particle in instance.GetComponentsInChildren<ParticleSystem>(true))
        {
            particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particle.Play(true);
        }
        stopRoutine = StartCoroutine(StopLater(instance));
    }

    private IEnumerator StopLater(GameObject instance)
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, visibleSeconds));
        if (instance != null)
        {
            foreach (ParticleSystem particle in instance.GetComponentsInChildren<ParticleSystem>(true))
                particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            instance.SetActive(false);
        }
    }
}
