using UnityEngine;

// The boss FSM owns root movement. This component poses the visual pivots.
public sealed class ChimLacPresentation : MonoBehaviour
{
    [SerializeField] BossChimLac boss;
    [SerializeField] Transform leftWing, rightWing, neck, stars, tail;
    private float sweep, lift, neckPitch, tailPitch, phase;

    private void LateUpdate()
    {
        if (!boss) return;
        var state = boss.State;
        bool stunned = state == BossChimLac.ChimState.Stunned;
        if (stars)
        {
            if (stars.gameObject.activeSelf != stunned) stars.gameObject.SetActive(stunned);
            if (stunned) stars.localRotation = Quaternion.Euler(0, Time.time * 90f, 0);
        }

        // Scenes that still use the earlier display retain its original pose.
        if (!tail)
        {
            bool flying = state == BossChimLac.ChimState.FlyToPerch || state == BossChimLac.ChimState.Gust;
            float flap = flying ? Mathf.Sin(Time.time * (boss.GustIsActive ? 18f : 10f)) * 28f : stunned ? -18f : 8f;
            leftWing.localRotation = Quaternion.Euler(0, 0, -flap);
            rightWing.localRotation = Quaternion.Euler(0, 0, flap);
            neck.localRotation = Quaternion.Euler(stunned ? 58 : state == BossChimLac.ChimState.Dive ? 25 : 0, 0, 0);
            return;
        }

        float targetSweep = 60f, targetLift = 8f, targetNeck = 0f, targetTail = 0f;
        switch (state)
        {
            case BossChimLac.ChimState.FlyToPerch:
            case BossChimLac.ChimState.Gust:
                phase += Time.deltaTime * (boss.GustIsActive ? 18f : 10f);
                targetSweep = boss.GustIsActive ? 4f : 12f;
                targetLift = Mathf.Sin(phase) * (boss.GustIsActive ? 42f : 30f);
                targetNeck = boss.GustIsActive ? 14f : 7f;
                targetTail = Mathf.Sin(phase - .8f) * 11f;
                break;
            case BossChimLac.ChimState.DiveTelegraph:
                targetSweep = 8f;
                targetLift = 25f;
                targetNeck = 15f;
                break;
            case BossChimLac.ChimState.Dive:
                targetSweep = 43f;
                targetLift = -12f;
                targetNeck = 54f;
                targetTail = -19f;
                break;
            case BossChimLac.ChimState.Landed:
                targetSweep = 55f;
                targetLift = 5f;
                targetNeck = 11f;
                break;
            case BossChimLac.ChimState.Stunned:
                targetSweep = 19f;
                targetLift = -15f;
                targetNeck = 53f;
                targetTail = 16f;
                break;
        }

        float blend = 1f - Mathf.Exp(-Time.deltaTime * 15f);
        sweep = Mathf.Lerp(sweep, targetSweep, blend);
        lift = Mathf.Lerp(lift, targetLift, blend);
        neckPitch = Mathf.Lerp(neckPitch, targetNeck, blend);
        tailPitch = Mathf.Lerp(tailPitch, targetTail, blend);
        leftWing.localRotation = Quaternion.Euler(0, -sweep, -lift);
        rightWing.localRotation = Quaternion.Euler(0, sweep, lift);
        neck.localRotation = Quaternion.Euler(neckPitch, 0, 0);
        tail.localRotation = Quaternion.Euler(tailPitch, 0, 0);
    }
}
