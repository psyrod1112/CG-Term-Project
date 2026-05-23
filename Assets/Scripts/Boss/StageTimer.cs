using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;   // TextMeshPro 사용

public class StageTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeLimit = 600f;      // 제한 시간 (초 단위) 예: 600초 = 10분
    private bool isGameOver = false;

    [Header("UI References")]
    public TMP_Text timerText;          // 상단 제한시간 텍스트 (TimerText)
    public GameObject gameOverPanel;    // GameOverPanel 오브젝트

    private void Start()
    {
        // 혹시 이전 씬에서 timeScale이 0이었던 경우를 대비
        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);   // 시작할 때 게임오버 패널 숨기기
    }

    private void Update()
    {
        if (isGameOver) return;              // 이미 게임오버면 타이머 멈춤

        timeLimit -= Time.deltaTime;         // 시간 감소

        if (timeLimit <= 0f)
        {
            timeLimit = 0f;
            TimeOver();                      // 시간 초과 처리
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int intTime = Mathf.CeilToInt(timeLimit);
        int minutes = intTime / 60;
        int seconds = intTime % 60;

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void TimeOver()
    {
        isGameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);   // 게임오버 패널 표시

        Time.timeScale = 0f;                 // 게임 정지
    }

    // -------- 버튼에서 호출할 함수 --------

    public void OnClickRetry()
    {
        Debug.Log("Retry Button Clicked");

        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}  
