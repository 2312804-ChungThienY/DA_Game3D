using UnityEngine;

// Khối đá xoay khi bay; chỉ là hình.
public sealed class ProjectileTumble : MonoBehaviour
{
    [SerializeField] private Vector3 degreesPerSecond = new Vector3(420f, 160f, 90f);
    private void Update() => transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
}
