using System.Runtime.InteropServices;
using UnityEngine;

public class CameraLook : MonoBehaviour
{

    public static bool isDrag = false;

    //public float sensitivity = 0.009f;
    public float sensitivityX = 0.01f;
    public float sensitivityY = 0.005f;
    public float followStrength = 2f;
    public float maxSpeed = 1f;

    private float xRotation = 0f;
    private float yRotation = 0f;//상하 회전값
    private float currentX;
    private float currentY;

    //카메라 회전값 초기화
    private void Start()
    {
        Vector3 startRot = transform.eulerAngles;
        xRotation = startRot.x;
        yRotation = startRot.y;
        currentX = xRotation;
        currentY = yRotation;
    }

    void Update()
    {

        if (isDrag)
            return;

        //마우스 이동량 계산
        float mouseX = Mathf.Clamp(Input.GetAxis("Mouse X") * sensitivityX, -maxSpeed, maxSpeed);
        float mouseY = Mathf.Clamp(Input.GetAxis("Mouse Y") * sensitivityY, -maxSpeed, maxSpeed);

        yRotation += mouseX;
        xRotation -= mouseY;

        
        xRotation = Mathf.Clamp(xRotation, 45f, 50f);
       

        currentX = Mathf.Lerp(currentX, xRotation, Time.deltaTime * followStrength);
        currentY = Mathf.Lerp(currentY, yRotation, Time.deltaTime * followStrength);

        transform.rotation = Quaternion.Euler(currentX, currentY, 0f);
    }
}

