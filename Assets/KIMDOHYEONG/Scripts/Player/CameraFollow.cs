using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target; // 따라갈 플레이어

    [Header("Position")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -10f);
    [SerializeField] private float followSpeed = 8f;

    [Header("Rotation")]
    [SerializeField] private Vector3 fixedRotation = new Vector3(60f, 0f, 0f);
    // 원하는 카메라 각도

    private float fixedX;

    private void Start()
    {
        // 카메라의 X 위치는 항상 고정
        fixedX = transform.position.x;

        // 시작 시 회전 고정
        transform.rotation = Quaternion.Euler(fixedRotation);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // X축은 고정하고 Y, Z만 따라감
        Vector3 targetPosition = new Vector3(
            fixedX,
            target.position.y + offset.y,
            target.position.z + offset.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );

        // 매 프레임 회전 고정
        transform.rotation = Quaternion.Euler(fixedRotation);
    }
}