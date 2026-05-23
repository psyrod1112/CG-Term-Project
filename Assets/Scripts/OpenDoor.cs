using System.Runtime.CompilerServices;
using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    public float openAngle = -120f; //얼마나 열릴지;
    public float rotateSpeed = 2f;

    private bool isOpen = false;
    private float currentAngle = 0f;
    private float targetAngle = 0f;

    void Start()
    {
       
    }

    private void OnMouseDown()
    {

        isOpen = !isOpen;
        if(isOpen)
        {
            targetAngle = openAngle;
        }
        else
        {
            targetAngle = 0f;
        }
    }

    void Update()
    {   //목표각도로 현재각도를 이동
        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * rotateSpeed);
       
        //Y축 기준으로 회전
        transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);

    }

   

}
