using UnityEngine;

public class StartUIManager : MonoBehaviour
{
    public GameObject menuPanel;    // 시작 화면 패널
    public GameObject prologPanel;  // 프롤로그 패널

    // 게임 시작 버튼에서 호출할 함수
    public void ShowProlog()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);   // 시작 화면 숨기기

        if (prologPanel != null)
            prologPanel.SetActive(true);  // 프롤로그 패널 보이기
    }
}
