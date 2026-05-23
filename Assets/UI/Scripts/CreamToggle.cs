using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;
using Toggle = UnityEngine.UI.Toggle;

public class CreamToggle : MonoBehaviour
{
    public Toggle creamToggle; //UI 토글 연결용 
    public GameObject cream; //크림 오브젝트 연결용
    public Sprite offSprite;
    public Sprite onSprite;

    private Image toggleImage;//토글 안의 Image 자동을 참조하는 명령어..
    private Material originalMaterial;//기본 재질 저장용


    void Start()
    {
        //오류방지
        if (cream == null || creamToggle == null)
        {
            Debug.LogError("크림이나 토글 연결 X");
            return;
        }


        //Toggle 안의 Image 컴포넌트를 자동으로 찾아옴.
        toggleImage = creamToggle.targetGraphic as Image;

        //시작 시 크림의 원래 재질 저장
        Renderer renderer = cream.GetComponent<Renderer>();
        if (renderer != null)
            originalMaterial = renderer.sharedMaterial;

        //시작시 상태 초기화
        bool state = creamToggle.isOn;
        cream.SetActive(state);
        ChangeImage(state);

        //토글이 켜져 있을때 기본 재질로 복원
        if (state && renderer != null)
            renderer.material = originalMaterial;

        //토글이 눌릴때마다 OnChanged 함수 호출
        creamToggle.onValueChanged.AddListener(OnChanged);
    }

    //on/off변경
    void OnChanged(bool isOn)
    {
        cream.SetActive(isOn); //크림상태변경
        ChangeImage(isOn);//image 변경 함수 호출

        //토글이 켜질때마다 원래재질로 복원
        if(isOn)
        {
            Renderer renderer = cream.GetComponent<Renderer>();
            if (renderer != null && originalMaterial != null)
                renderer.material = originalMaterial;
        }
    }

    void ChangeImage(bool isOn)
    {
        if (toggleImage == null) return;
        toggleImage.sprite = isOn ? onSprite : offSprite;
    }
}