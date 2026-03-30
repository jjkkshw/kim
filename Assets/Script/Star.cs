using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Star : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("스테이지 클리어!");

            // 다시 충돌 안 하게 콜라이더 비활성화
            GetComponent<Collider2D>().enabled = false;

            // 다음 씬으로 이동
            StartCoroutine(LoadNextScene());
        }
    }

    IEnumerator LoadNextScene()
    {
        // 1초 대기 (타임스케일 영향 없음)
        yield return new WaitForSecondsRealtime(1f);

        // 다음 씬으로 이동 (씬 이름 정확히!)
        SceneManager.LoadScene("Stage2");

        // 또는 자동 다음 씬:
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}