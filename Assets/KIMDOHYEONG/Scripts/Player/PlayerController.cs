using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float sideSpeed = 4f;    // 좌우 이동 속도
    [SerializeField] private float forwardSpeed = 5f; // 앞으로 이동 속도
    [SerializeField] private float xLimit = 4f;       // 좌우 이동 제한

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string moveXParam = "MoveX";

    private float moveX;

    private void Update()
    {
        
        HandleInput();
        Move();
        UpdateAnimation();
    }

    // A/D 입력 받기
    private void HandleInput()
    {
      
            moveX = 0f;

        if (Keyboard.current.aKey.isPressed)
        {
            moveX = -1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            moveX = 1f;
        
        }
    }

    //좌우 이동
    private void Move()
    {
        transform.position += Vector3.back * Time.deltaTime * forwardSpeed; // 앞으로 계속 이동
        transform.position += Vector3.left * moveX * sideSpeed * Time.deltaTime;

        // 좌우 이동 범위 제한
        float clampedX = Mathf.Clamp(transform.position.x, -xLimit, xLimit);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    // Animator에 좌우 입력값 전달
    private void UpdateAnimation()
    {
        if (animator == null) return;

        animator.SetFloat(moveXParam, moveX);
    }
}