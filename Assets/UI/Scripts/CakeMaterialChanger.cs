using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CakeMaterialChanger : MonoBehaviour
{
    //케이크오브젝트
    public Renderer cakeRenderer;

    //버튼
    public Button brownButton;
    public Button pinkButton;
    public Button yellowButton;
    public Button greenButton;
    public Button orangeButton;
    public Button whiteButton;
    //재질
    public Material brownMat;
    public Material pinkMat;
    public Material yellowMat;
    public Material greenMat;
    public Material orangeMat;
    public Material whiteMat;
    void Start()
    {
        
        UnityEngine.Debug.Log("✅ CakeMaterialChanger.Start() 실행됨");

        brownButton.onClick.AddListener(() => ChangeMaterial(brownMat));
        pinkButton.onClick.AddListener(() => ChangeMaterial(pinkMat));
        yellowButton.onClick.AddListener(()=> ChangeMaterial(yellowMat));
        greenButton.onClick.AddListener(() => ChangeMaterial(greenMat));
        orangeButton.onClick.AddListener(() => ChangeMaterial(orangeMat));
        whiteButton.onClick.AddListener(() => ChangeMaterial(whiteMat));
    }

    void ChangeMaterial(Material mat)
    {
      if(cakeRenderer ==null || mat == null)
        {
            Debug.LogError("오류");
                return; 
        }
        Debug.Log("실행됨");
        cakeRenderer.material = mat;
    }


}
