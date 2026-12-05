using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class HacSuongShieldPhase : HacSuongCombatPhase
{
    [SerializeField] private HacSuongLightDome dome;
    [SerializeField] private GameObject shieldVisual, orbWarning;
    [SerializeField] private HacSuongFogOrb orbTemplate;
    [SerializeField] private Transform projectileContainer;
    private readonly List<HacSuongFogOrb> projectiles = new List<HacSuongFogOrb>();
    private float openUntil = float.NegativeInfinity;
    private int serial;
    private readonly string attackOwner = System.Guid.NewGuid().ToString("N");
    protected override int PhaseNumber => 1;
    public GameObject BossObject => boss.gameObject;
    public bool ShieldClosed => !Running || Time.time >= openUntil;
    public override bool CanReceiveDamage => CanTick && !ShieldClosed;
    public override bool IsReady => base.IsReady && dome && shieldVisual && orbTemplate && orbWarning && projectileContainer;
    public int OrbsLaunched { get; private set; }
    public int CleavesLaunched { get; private set; }
    public string ActionState { get; private set; } = "Waiting";
    public void BreakShield() { if (CanTick && ShieldClosed) { openUntil = Time.time + 8; shieldVisual.SetActive(false); } }
    protected override IEnumerator Run()
    {
        openUntil = float.NegativeInfinity; shieldVisual.SetActive(true); float nextOrb = Time.time + 3, nextCleave = 0;
        while (Running)
        {
            if (!CanTick) { yield return null; continue; }
            if (shieldVisual.activeSelf != ShieldClosed) shieldVisual.SetActive(ShieldClosed);
            Vector3 d = target.transform.position - boss.transform.position; d.y = 0;
            if (Time.time >= nextOrb)
            {
                nextOrb = Time.time + 3; ActionState = "OrbTelegraph"; Face(target.transform.position); orbWarning.SetActive(true); yield return WaitActive(.6f);
                if (!CanTick) continue;
                Vector3 from = boss.transform.position + Vector3.up * 2 + boss.transform.forward * 1.1f;
                var orb = Instantiate(orbTemplate, projectileContainer); orb.transform.position = from;
                orb.Launch(this, dome, target.transform.position + Vector3.up * .9f - from, $"c5_orb_{attackOwner}_{++serial}"); orb.gameObject.SetActive(true); projectiles.Add(orb); OrbsLaunched++;
                orbWarning.SetActive(false); ActionState = "Chase";
            }
            else if (d.magnitude <= 3.5f && Time.time >= nextCleave)
            {
                ActionState = "CleaveTelegraph"; Face(target.transform.position); attacks.ShowBox(boss.transform.position, boss.transform.rotation);
                yield return WaitActive(.8f); if (!CanTick) continue;
                attacks.FireBox(boss.transform.position, boss.transform.rotation, $"c5_cleave_{attackOwner}_{++serial}"); CleavesLaunched++;
                ActionState = "CleaveActive"; yield return WaitActive(.25f); nextCleave = Time.time + 1.6f;
            }
            else { ActionState = "Chase"; if (d.magnitude > 2) WalkTowards(target.transform.position, 1.5f); }
            yield return null;
        }
    }
    protected override void Cleanup()
    {
        openUntil = float.NegativeInfinity; ActionState = "Waiting";
        if (shieldVisual) shieldVisual.SetActive(false); if (orbWarning) orbWarning.SetActive(false);
        foreach (var orb in projectiles) if (orb) orb.Abort(); projectiles.Clear();
    }
}
