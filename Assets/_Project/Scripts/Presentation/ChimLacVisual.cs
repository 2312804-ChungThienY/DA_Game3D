using System.Collections;
using UnityEngine;

// Trùm Chim Lạc: ba đòn WingSlash, DiveSwoop, Storm theo H29–H31 và cảnh thanh tẩy 60 khung:
// khói Hắc Sương rời thân, hai bộ vật liệu đổi nhau dưới ánh vàng.
public sealed class ChimLacVisual : DongSonCreatureVisual
{
    [SerializeField] private Renderer[] body;
    [SerializeField] private Renderer[] feathers;
    [SerializeField] private Material pureBody, pureFeathers;
    [SerializeField] private ParticleSystem corruptSmoke;
    [SerializeField] private GameObject slashFx, stormFx, diveFx, burstFx, purifyFx;
    [SerializeField] private Transform stars;
    [SerializeField] private TrailRenderer[] wingTips;

    [Header("Hồ sơ ML-Agents")]
    [SerializeField] private GameObject gustFx;
    [SerializeField] private GameObject enrageFx;
    [SerializeField] private GameObject takeoffFx;

    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
    private BossChimLac boss;
    private BossChimLac.ChimState last = BossChimLac.ChimState.Dead;
    private float stateTime;
    private bool landing;

    protected override string Prefix => "ChimLac_";
    protected override bool Attacking => boss && boss.State != BossChimLac.ChimState.Perched && boss.State != BossChimLac.ChimState.Waiting;
    protected override SoundCue HitCue => SoundCue.Bird;
    protected override float HurtFrames => 14f;
    protected override bool IsStunned => false;   // trùm choáng theo ChimState riêng

    protected override void Bind() { boss = health.GetComponent<BossChimLac>(); Trail(wingTips, false); Stars(false); }

    protected override void Tick(float dt)
    {
        BossChimLac.ChimState s = boss.State;
        stateTime += dt;
        if (s != last)
        {
            BossChimLac.ChimState from = last;
            last = s;
            stateTime = 0f;
            landing = false;
            Stars(s == BossChimLac.ChimState.Stunned);
            Trail(wingTips, s == BossChimLac.ChimState.Dive || s == BossChimLac.ChimState.WingSlash || s == BossChimLac.ChimState.Gust);
            switch (s)
            {
                case BossChimLac.ChimState.Takeoff: PlayOnce("CL_Takeoff", 36f, 0.08f, 17f); Sound(SoundCue.Bird, 0.9f, 0.85f); break;
                case BossChimLac.ChimState.WingSlash: PlayOnce("WingSlash", 48f, 0.08f); break;
                case BossChimLac.ChimState.Gust: PlayOnce("CL_Gust", 36f, 0.08f); break;
                case BossChimLac.ChimState.DiveTelegraph: Play("DiveSwoop", 0.10f); Sound(SoundCue.Bird, 0.8f, 0.8f); break;
                case BossChimLac.ChimState.Dive: if (Clip != "DiveSwoop" || ClipFrame < 17f || ClipFrame > 23f) Play("DiveSwoop", 0.05f, 20f); Spawn(diveFx, ActorPosition + Vector3.up, ActorRotation); break;
                case BossChimLac.ChimState.Landed: PlayOnce("CL_Landed", 45f, 0.06f); Spawn(burstFx, ActorPosition + Vector3.up * 0.04f, ActorRotation); break;
                case BossChimLac.ChimState.FocusCrash: PlayOnce("CL_FocusCrash", 18f, 0.05f); Sound(SoundCue.Bird, 1f, 1.25f); break;
                case BossChimLac.ChimState.Stunned: PlayOnce("CL_Stunned", 120f, 0.06f); break;
                case BossChimLac.ChimState.StunRecovery: PlayOnce("CL_StunRecovery", 36f, 0.10f); break;
                case BossChimLac.ChimState.Enrage: PlayOnce("CL_Phase2Enrage", 36f, 0.10f); break;
                case BossChimLac.ChimState.FlyToPerch:
                    if (from == BossChimLac.ChimState.Dive) Spawn(burstFx, ActorPosition + Vector3.up * 0.04f, ActorRotation);
                    Play("CL_FlyToPerch", 0.14f);
                    break;
            }
        }
        switch (s)
        {
            case BossChimLac.ChimState.FlyToPerch:
                // Vòng đập cánh lặp theo quãng bay thật; 13 khung cuối mới xòe cánh đáp.
                if (!landing && boss.FlyRemaining <= 13f / Fps) { landing = true; PlayOnce("Land", 24f, 0.10f); }
                break;
            case BossChimLac.ChimState.Waiting: Loop("CL_Waiting", 0.2f); break;
            case BossChimLac.ChimState.Perched: if (!Busy) Loop("Perched", 0.22f); break;
        }
        if (stars && stars.gameObject.activeSelf) stars.localRotation = Quaternion.Euler(0f, Time.time * 90f, 0f);
    }

    protected override float Charge() =>
        last == BossChimLac.ChimState.Enrage ? 4f : last == BossChimLac.ChimState.DiveTelegraph ? 3.2f : last == BossChimLac.ChimState.Gust && !boss.GustIsActive ? 2.6f :
        last == BossChimLac.ChimState.WingSlash && stateTime < 0.6f ? 2.6f : last == BossChimLac.ChimState.Stunned ? 0.4f : boss.Enraged ? 1.7f : 1f;

    private void AE_Takeoff() { if (!dead && last == BossChimLac.ChimState.Takeoff) Spawn(takeoffFx, ActorPosition, ActorRotation); }

    // Lốc ngọc hướng về An, đúng lúc tia đèn bị cắt.
    private void AE_Gust()
    {
        if (dead || last != BossChimLac.ChimState.Gust || boss.Target == null) return;
        Vector3 to = boss.Target.transform.position + Vector3.up * 0.2f - ActorPosition;
        Spawn(gustFx, ActorPosition + Vector3.up * 0.4f, to.sqrMagnitude > 0.01f ? Quaternion.LookRotation(to) : ActorRotation);
    }

    private void AE_CrashDown() { if (!dead) Spawn(burstFx, new Vector3(ActorPosition.x, boss.FloorY + 0.04f, ActorPosition.z), ActorRotation); }

    private void AE_Enrage()
    {
        if (dead) return;
        Spawn(enrageFx, ActorPosition, ActorRotation);
        Sound(SoundCue.Bird, 1f, 0.6f);
    }

    private void Stars(bool on) { if (stars) stars.gameObject.SetActive(on); }

    private void AE_Slash()
    {
        if (dead || last != BossChimLac.ChimState.WingSlash) return;
        Spawn(slashFx, ActorPosition, ActorRotation);
    }

    private void AE_Wingbeat() { if (!dead && last == BossChimLac.ChimState.FlyToPerch) Sound(SoundCue.Wingbeat, 0.5f); }

    protected override void Died()
    {
        Stars(false);
        Trail(wingTips, false);
        Play("Purify", 0.15f);
        Sound(SoundCue.Restored, 0.9f);
        Spawn(purifyFx, transform.position, transform.rotation);
        if (corruptSmoke) corruptSmoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        foreach (RaycastHit hit in Physics.RaycastAll(transform.position + Vector3.up, Vector3.down, 14f, 1 << 3, QueryTriggerInteraction.Ignore))
            fallTo = Mathf.Max(fallTo, hit.point.y);
        StartCoroutine(Purify());
    }

    private float fallTo = float.NegativeInfinity;

    // F14–F34: thân sáng vàng dần, đổi vật liệu đúng lúc sáng nhất rồi lộ màu đồng–ngọc.
    private IEnumerator Purify()
    {
        Vector3 from = transform.position;
        var mpb = new MaterialPropertyBlock();
        bool swapped = false;
        Color gold = new Color(1f, 0.78f, 0.36f);
        for (float f = 0f; f < 60f; f += Time.deltaTime * Fps)
        {
            if (!float.IsNegativeInfinity(fallTo) && fallTo < from.y) transform.position = new Vector3(from.x, Mathf.Lerp(from.y, fallTo, Mathf.SmoothStep(0f, 1f, f / 8f)), from.z);
            if (!swapped && f >= 26f)
            {
                swapped = true;
                foreach (Renderer r in body) if (r) r.sharedMaterial = pureBody;
                foreach (Renderer r in feathers) if (r) r.sharedMaterial = pureFeathers;
            }
            float k = f < 26f ? Mathf.SmoothStep(0f, 1f, (f - 12f) / 14f) : 1f - Mathf.SmoothStep(0f, 1f, (f - 26f) / 18f);
            Color c = swapped ? Color.Lerp(Color.white, gold * 4.5f, k) : Color.Lerp(Color.white, gold * 6f, k);
            foreach (Renderer[] set in new[] { body, feathers })
                foreach (Renderer r in set)
                {
                    if (!r) continue;
                    r.GetPropertyBlock(mpb);
                    mpb.SetColor(EmissionId, c);
                    r.SetPropertyBlock(mpb);
                }
            yield return null;
        }
    }
}
