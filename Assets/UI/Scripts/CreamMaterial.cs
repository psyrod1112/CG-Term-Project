using UnityEngine;
using UnityEngine.UI;

public class CreamMaterial : MonoBehaviour
{
    public Button WhiteCream_Button;
    public Button BrownCream_Button;
    public Button OrangeCream_Button;
    public Button GreenCream_Button;
    public Button YellowCream_Button;
    public Button PinkCream_Button;
    public Renderer creamRenderer;

    public Material whiteCream_Material;
    public Material BrownCream_Material;
    public Material OrangeCream_Material;
    public Material PinkCream_Material;
    public Material GreenCream_Material;
    public Material YellowCream_Material;

    void Start()
    {
        //오류방지
        if (WhiteCream_Button == null || BrownCream_Button == null || creamRenderer == null)
        {
            Debug.LogError("버튼or렌더러가 연결 X");
            return;
        }

        // 각 버튼에 함수 연결
        WhiteCream_Button.onClick.AddListener(SetWhiteCream);
        BrownCream_Button.onClick.AddListener(SetBrownCream);
        OrangeCream_Button.onClick.AddListener(SetOrangeCream);
        PinkCream_Button.onClick.AddListener(SetPinkCream);
        GreenCream_Button.onClick.AddListener(SetGreenCream);
        YellowCream_Button.onClick.AddListener(SetYellowCream);

    }

    void SetWhiteCream()
    {
        creamRenderer.material = whiteCream_Material;
        Debug.Log("흰색크림성공");
    }

    void SetBrownCream()
    {
        creamRenderer.material = BrownCream_Material;
        Debug.Log("갈색크림성공");
    }
    void SetOrangeCream()
    {
        creamRenderer.material = OrangeCream_Material;
        Debug.Log("오렌지색크림성공");
    }

    void SetPinkCream()
    {
        creamRenderer.material = PinkCream_Material;
        Debug.Log("갈색크림성공");
    }

    void SetGreenCream()
    {
        creamRenderer.material = GreenCream_Material;
        Debug.Log("녹색크림성공");
    }
    void SetYellowCream()
    {
        creamRenderer.material = YellowCream_Material;
        Debug.Log("노란색크림성공");
    }
}
