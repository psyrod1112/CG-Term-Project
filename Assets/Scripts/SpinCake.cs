using UnityEngine;

public class SpinCake : MonoBehaviour
{
    public float spinSpeed = 5f;

   void Update()
    {
        //1. shift 키가 눌려있을때만 회전이 동작하게 
        if(Input.GetKey(KeyCode.LeftShift))
        {
            //2. 마우스 이동량(Input.GetAxix)
            //"Mouse X": 마우스 좌우로 움직일때 값이 변함 ( 왼쪽 -, 오른쪽 +)
            //"Mouse Y": 마우스 상하로 움직일떄 값이 변함( 아래-, 위+)
            float mouseX = Input.GetAxis("Mouse X");

            //3케이크를 Y축 기준으로 회전 ( 좌우 회전)
            //Vector3.up=(0,1,0)=> y축 방향 벡터
            //Space.World=>월드 좌표계 기준으로 회전 ( 카메라 방향 상관 없음)
            transform.Rotate(Vector3.up, mouseX * spinSpeed, Space.World);

          
        }
    }

}