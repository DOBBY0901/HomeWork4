using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float sideSpeed = 4f;      // 좌우 이동 속도
    [SerializeField] private float forwardSpeed = 5f;   // 자동 전진 속도
    [SerializeField] private float xLimit = 4f;         // 좌우 이동 제한

    [Header("Rotation")]
    [SerializeField] private Vector3 fixedRotation = new Vector3(0f, 180f, 0f);

    private float moveX;

    private void Update()
    {
        HandleInput();
        Move();
        // 캐릭터 회전 고정
        transform.rotation = Quaternion.Euler(fixedRotation);
    }

    // A / D 입력 처리
    private void HandleInput()
    {
        moveX = 0f;

        if (Keyboard.current == null) return;

        if (Keyboard.current.aKey.isPressed)
        {
            moveX = -1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            moveX = 1f;
        }
    }

    // 자동 전진 + 좌우 이동
    private void Move()
    {
        // 앞으로 이동 (-Z 방향)
        transform.position += Vector3.back * forwardSpeed * Time.deltaTime;

        // 좌우 이동
        transform.position += Vector3.left * moveX * sideSpeed * Time.deltaTime;

        // 좌우 범위 제한
        float clampedX = Mathf.Clamp(transform.position.x, -xLimit, xLimit);

        transform.position = new Vector3(
            clampedX,
            transform.position.y,
            transform.position.z
        );
    }

}