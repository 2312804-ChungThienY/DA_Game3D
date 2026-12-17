using UnityEngine;

// Giữ điểm treo đèn trong lòng bàn tay trái của An, đèn luôn buông thẳng. Chỉ là hình ảnh và nguồn sáng.
[DefaultExecutionOrder(-5)]
public sealed class LanternHandSocket : MonoBehaviour
{
    private Animator actor;
    private Transform hand, knuckle;

    private void Awake()
    {
        actor = GetComponentInParent<Animator>();
        if (actor == null || !actor.isHuman) { enabled = false; return; }
        hand = actor.GetBoneTransform(HumanBodyBones.LeftHand);
        knuckle = actor.GetBoneTransform(HumanBodyBones.LeftMiddleProximal);
        if (hand == null) enabled = false;
    }

    private void LateUpdate()
    {
        transform.SetPositionAndRotation(
            knuckle != null ? Vector3.Lerp(hand.position, knuckle.position, .75f) : hand.position,
            Quaternion.Euler(0f, actor.transform.eulerAngles.y, 0f));
    }
}
