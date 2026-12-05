using System.Collections.Generic;
using UnityEngine;

public sealed class FallingRockSpawner : MonoBehaviour
{
    [SerializeField] private EscapeSequence sequence;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private GameObject warningTemplate, rockTemplate;
    [SerializeField] private Transform runtimeRoot;
    private sealed class Rock { public GameObject warning, visual; public Vector3 center; public float age; public bool fired; }
    private readonly List<Rock> rocks = new List<Rock>();
    private float spawnIn = 1.2f;
    private readonly string owner = System.Guid.NewGuid().ToString("N");
    private int serial;
    public int Spawned { get; private set; }
    public int Impacts { get; private set; }
    public int DamageCount { get; private set; }
    public int Pending => rocks.Count;
    public Vector3 LastSpawnPosition { get; private set; }
    private void Awake()
    { if (!sequence || !player || !warningTemplate || !rockTemplate || !runtimeRoot) { Debug.LogError($"{name}: thiếu đá rơi E1.", this); enabled = false; } }
    private void Update()
    {
        if (!sequence.CanAdvance) return;
        float dt = Time.deltaTime; Vector3 p = player.transform.position;
        if (p.z >= 132 && p.z <= 152 && Mathf.Abs(p.x) < 3)
        {
            spawnIn -= dt;
            if (spawnIn <= 0) { spawnIn += 1.2f; SpawnRock(p); }
        }
        for (int i = rocks.Count - 1; i >= 0; i--)
        {
            var rock = rocks[i]; rock.age += dt;
            if (rock.visual && !rock.fired) rock.visual.transform.position = Vector3.Lerp(rock.center + Vector3.up * 5, rock.center + Vector3.up * .5f, rock.age);
            if (!rock.fired && rock.age >= 1)
            {
                rock.fired = true; rock.warning.SetActive(false); Impacts++;
                var touched = new HashSet<PlayerVitals>();
                foreach (var c in Physics.OverlapSphere(rock.center + Vector3.up * .75f, 1.5f, 1 << 6, QueryTriggerInteraction.Ignore))
                {
                    var target = c.GetComponentInParent<PlayerVitals>(); if (!target || !touched.Add(target)) continue;
                    if (Physics.Linecast(rock.center + Vector3.up * .75f, target.transform.position + Vector3.up * .9f, 1 << 3, QueryTriggerInteraction.Ignore)) continue;
                    if (target.TryTakeDamage(new DamageInfo(gameObject, 20, DamageTeam.Enemy) { AttackId = $"c5_rock_{owner}_{++serial}" })) DamageCount++;
                    // Died/restore handlers can synchronously clear rocks during TryTakeDamage.
                    if (!sequence.CanAdvance) return;
                }
            }
            if (rock.age < 1.25f) continue;
            Destroy(rock.warning); Destroy(rock.visual); rocks.RemoveAt(i);
        }
    }
    private void SpawnRock(Vector3 position)
    {
        Vector3 forward = player.transform.forward; forward.y = 0; if (forward.sqrMagnitude < .01f) forward = Vector3.forward;
        forward.Normalize(); float distance = 3;
        // Shorten the ray at the corridor boundary; clamping a selected point could put it behind An.
        if (forward.x > .0001f) distance = Mathf.Min(distance, (3 - position.x) / forward.x);
        else if (forward.x < -.0001f) distance = Mathf.Min(distance, (-3 - position.x) / forward.x);
        if (forward.z > .0001f) distance = Mathf.Min(distance, (152 - position.z) / forward.z);
        else if (forward.z < -.0001f) distance = Mathf.Min(distance, (132 - position.z) / forward.z);
        position += forward * Random.Range(0f, Mathf.Max(0, distance)); position.y = 7.03f; LastSpawnPosition = position;
        var warning = Instantiate(warningTemplate, runtimeRoot); warning.transform.position = position; warning.SetActive(true);
        var visual = Instantiate(rockTemplate, runtimeRoot); visual.transform.position = position + Vector3.up * 5; visual.SetActive(true);
        rocks.Add(new Rock { center = position, warning = warning, visual = visual }); Spawned++;
    }
    public void ResetAttempt()
    { foreach (var r in rocks) { if (r.warning) Destroy(r.warning); if (r.visual) Destroy(r.visual); } rocks.Clear(); spawnIn = 1.2f; }
    private void OnDisable() => ResetAttempt();
}
