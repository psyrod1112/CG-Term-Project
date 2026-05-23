using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // 버튼에서 호출할 함수
    public void LoadMapScene()
    {
        SceneManager.LoadScene("CakeStage1");
    }
}
