using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class EscapePassageTrigger : MonoBehaviour
{
    public enum Passage { Start, E1Entry, E1Exit, EarthExit, WaterExit, Exit }
    [SerializeField] private EscapeSequence sequence;
    [SerializeField] private Passage passage;
    private BoxCollider volume;
    private void Awake()
    { volume = GetComponent<BoxCollider>(); if (!sequence || !volume.isTrigger) { Debug.LogError($"{name}: thiếu trigger thoát hang.", this); enabled = false; } }
    private void OnTriggerStay(Collider other)
    {
        var motor = other.GetComponentInParent<PlayerMotor>();
        if (!enabled || !motor || motor != sequence.Player || !volume.bounds.Contains(motor.transform.position + Vector3.up * .9f)) return;
        switch (passage)
        {
            case Passage.Start: sequence.TryStart(); break;
            case Passage.E1Entry: sequence.EnterE1(); break;
            case Passage.E1Exit: sequence.VerifyStage(1); break;
            case Passage.EarthExit: sequence.VerifyStage(2); break;
            case Passage.WaterExit: sequence.VerifyStage(3); break;
            case Passage.Exit: sequence.TryExit(); break;
        }
    }
}
