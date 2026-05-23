using UnityEngine;

public class CakeIdentitiy : MonoBehaviour
{
    [Header("프리팹 고정정보")]
    public CakeBaseIdentity CakeShape;
    //public CreamIdentity CreamColor;
    public string creamColor;

    [Header("프리팹마다의 기본재료")]
    public string[] baseTopping;

}
