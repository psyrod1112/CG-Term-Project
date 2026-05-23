using UnityEngine;

public class HelpPanelController : MonoBehaviour
{
    public GameObject HelpPanel;

    // 게임 설명 버튼 눌렀을 때 실행
    public void ShowHelpPanel()
    {
        HelpPanel.SetActive(true);
    }

    // 닫기 버튼 눌렀을 때 실행
    public void HideHelpPanel()
    {
        HelpPanel.SetActive(false);
    }
}
