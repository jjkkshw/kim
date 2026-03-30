using UnityEngine;

public class MoveSpin : MonoBehaviour
{

    void Update()
    {
        float rotationSpeed = 80f; // 회전 속도

        float input = Input.GetAxis("Horizontal"); // ← → 키 입력

        // Z축 기준으로 회전 (2D니까 Z축)
        transform.Rotate(0, 0, input * rotationSpeed * Time.deltaTime);
    }
}