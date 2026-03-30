using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Star2 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("스테이지 클리어!");

            // 다시 충돌 안 하게 콜라이더 비활성화
            GetComponent<Collider2D>().enabled = false;

        }
    }

    
}