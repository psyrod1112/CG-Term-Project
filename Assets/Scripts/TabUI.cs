using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.Rendering;

public class TabUI : MonoBehaviour
{
    public GameObject uiPanel;
    public CameraLook cameraLookScript;
    public Texture2D cursorTexture;
    public Vector2 hotspot = Vector2.zero;//뭔소리야

    private bool uiActive = false;

    void Start()
    {
        //커서 이미지 적용
        Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
        
        uiPanel.SetActive(false); //처음에는 안보이게
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;//자유롭게
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            uiActive = !uiActive;
            uiPanel.SetActive(uiActive);

            //tab 누를때마다 카메라 회전 on/pff
            cameraLookScript.enabled = !uiActive;
        }
    }
}
