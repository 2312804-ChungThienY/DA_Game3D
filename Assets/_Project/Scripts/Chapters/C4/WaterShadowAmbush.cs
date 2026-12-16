using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Hắc Ảnh Nước (spec C4 mục 3): An vào vùng lần đầu thì từng con trồi lên từ kênh, vọt vào lối đi rồi mới đuổi đánh.
// Trong lúc trồi không có collider nên không bị đánh và không gây hại. Không lưu.
public class WaterShadowAmbush : MonoBehaviour
{
    [SerializeField] private Bounds trigger;
    [Tooltip("Gốc địch đặt sẵn ở chỗ đáp trên lối đi.")]
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] risePoints;
    [SerializeField] private ParticleSystem[] splashes;
    [SerializeField] private float depth = 2f;
    [SerializeField] private float riseTime = 1f;
    [SerializeField] private float stagger = 1.2f;

    private Transform player;

    public bool Triggered { get; private set; }
    public int Risen { get; private set; }

    private void Awake()
    {
        bool ok = enemies != null && enemies.Length > 0 && risePoints != null && risePoints.Length == enemies.Length &&
                  splashes != null && splashes.Length == enemies.Length;
        if (!ok)
        {
            Debug.LogError($"{name}: WaterShadowAmbush thiếu địch hoặc điểm trồi.", this);
            enabled = false;
            return;
        }
        foreach (GameObject e in enemies) e.SetActive(false);
    }

    private void Start()
    {
        PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
        if (motor != null) player = motor.transform;
    }

    private void Update()
    {
        if (Triggered || player == null || !trigger.Contains(player.position)) return;
        Triggered = true;
        for (int i = 0; i < enemies.Length; i++) StartCoroutine(Rise(i));
    }

    private IEnumerator Rise(int i)
    {
        yield return new WaitForSeconds(stagger * i);
        splashes[i].Play();   // mặt nước sủi trước khi trồi
        yield return new WaitForSeconds(0.6f);
        GameObject enemy = enemies[i];
        Transform body = enemy.transform;
        EnemyBrain brain = enemy.GetComponent<EnemyBrain>();
        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        Collider[] colliders = enemy.GetComponentsInChildren<Collider>(true);
        Vector3 land = body.position;
        Vector3 from = risePoints[i].position + Vector3.down * depth, over = risePoints[i].position + Vector3.up * 2.4f;
        brain.enabled = agent.enabled = false;
        foreach (Collider c in colliders) c.enabled = false;
        enemy.SetActive(true);   // EnemyBrain.Awake nhớ chỗ đáp làm gốc tuần, nên bật trước rồi mới dời xuống nước
        body.position = from;
        SoundscapeRuntime.Play(SoundCue.Ghost, risePoints[i].position, 0.7f, 0.8f);
        for (float t = 0f; t < riseTime; t += Time.deltaTime)
        {
            float k = t / riseTime;
            // Đường cong bậc hai: lên khỏi nước rồi đổ vào lối đi.
            Vector3 p = Vector3.Lerp(Vector3.Lerp(from, over, k), Vector3.Lerp(over, land, k), k);
            body.position = p;
            Vector3 look = player.position - p;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f) body.rotation = Quaternion.LookRotation(look);
            yield return null;
        }
        body.position = land;
        foreach (Collider c in colliders) c.enabled = true;
        agent.enabled = true;
        brain.enabled = true;
        splashes[i].Stop();
        Risen++;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(trigger.center, trigger.size);
    }
}
