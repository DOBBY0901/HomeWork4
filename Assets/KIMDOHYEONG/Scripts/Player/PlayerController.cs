using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float sideSpeed = 8f;      // 좌우 이동 속도

    [Header("Rotation")]
    [SerializeField] private Vector3 fixedRotation = new Vector3(0f, 180f, 0f);

    private float moveX;

    private void Update()
    {
        HandleInput();
        Move();

        // 항상 같은 방향을 바라보도록 고정
        transform.rotation = Quaternion.Euler(fixedRotation);
    }

    // A / D 입력 처리
    private void HandleInput()
    {
        moveX = 0f;

        if (Keyboard.current == null) return;

        if (Keyboard.current.aKey.isPressed)
        {
            moveX = 1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            moveX = -1f;
        }
    }

    private void Move()
    {
        // 좌우 이동
        transform.position += Vector3.right * moveX * sideSpeed * Time.deltaTime;

        // 좌우 이동 제한
        float clampedX = Mathf.Clamp(transform.position.x, -6f, 6.5f);

        transform.position = new Vector3(
            clampedX,
            transform.position.y,
            transform.position.z
        );
    }

}