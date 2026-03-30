using UnityEngine;

public class Player_move : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 5f; // 이동 속도

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        // 오브젝트의 Rigidbody2D 컴포넌트를 가져옵니다.
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. 입력 받기 (WASD 또는 화살표 키)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // 입력 값을 벡터로 결합하고 정규화(대각선 이동 속도 일정 유지)
        moveInput = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        // 2. 물리 연산 (입력 방향 * 속도에 맞춰 위치 이동)
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
