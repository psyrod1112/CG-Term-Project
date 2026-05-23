using UnityEngine;

public class HelpPageController : MonoBehaviour
{
    // 보여 줄 페이지들을 드래그해서 넣을 배열
    public GameObject[] pages;

    // 현재 몇 번째 페이지인지
    int currentIndex = 0;

    void Start()
    {
        ShowPage(0);   // 시작할 때 0번(첫 페이지)만 보이게
    }

    void ShowPage(int index)
    {
        // 모든 페이지를 돌면서
        for (int i = 0; i < pages.Length; i++)
        {
            // index에 해당하는 페이지만 보이고 나머지는 숨기기
            pages[i].SetActive(i == index);
        }

        currentIndex = index;
    }

    // 다음 버튼에서 호출할 함수
    public void OnNext()
    {
        int newIndex = currentIndex + 1;

        // 마지막 페이지보다 더 넘어가면 마지막 페이지에서 멈추게
        if (newIndex >= pages.Length)
            newIndex = pages.Length - 1;

        ShowPage(newIndex);
    }

    // 이전 버튼에서 호출할 함수
    public void OnPrev()
    {
        int newIndex = currentIndex - 1;

        // 0 페이지보다 더 앞으로 못 가게
        if (newIndex < 0)
            newIndex = 0;

        ShowPage(newIndex);
    }
}
