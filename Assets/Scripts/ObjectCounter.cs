using System.Collections.Generic;
using UnityEngine;

public class ObjectCounter : MonoBehaviour
{

    //케이크 및 크림 오브젝트 연결
    public GameObject cakeObject;//케이크 색깔
    public GameObject creamObject; //크림 오브젝트(유무+색)

    // 재료 정보
    public Dictionary<string, int> toppingCounts = new Dictionary<string, int>();

    // 케이크 정보
    public string cakeColor;
    public bool hasCream;
    public string creamColor;

    // 메인 실행
    public void ScanScene()
    {
        CountTopping();  // 재료 개수 세기
        DetectCakeColor();   // 케이크 색상 감지
        DetectCream();       // 크림 유무 및 색상 감지

        Debug.Log("ObjectCounter.ScanScene() 완료");
        PrintDebug();
    }

    void CountTopping() // tag == topping 지정
    {
        toppingCounts.Clear();
        GameObject[] toppings = GameObject.FindGameObjectsWithTag("Topping");

        foreach (GameObject topping in toppings)
        {
            if (cakeObject != null)
            {
                Transform parent = topping.transform.parent;

                if (parent==cakeObject.transform || parent ==cakeObject.transform.parent)
                {
                    string nameKey = topping.name.Split('_')[0];


                    if (toppingCounts.ContainsKey(nameKey))
                        toppingCounts[nameKey]++;
                    else
                        toppingCounts[nameKey] = 1;
                }
             
            }
        }
    }


    void DetectCakeColor()
    {
        // 케이크 오브젝트의 Renderer에서 material.color 이름 읽기
        if (cakeObject == null) return;

        Renderer renderer = cakeObject.GetComponent<Renderer>();
        if (renderer != null && renderer.material != null)
        {
            cakeColor = renderer.material.name.Replace(" (Instance) ", "");
        }
        else
        {
            cakeColor = "None";

        }
    }

    void DetectCream()
    {
        // 크림 오브젝트 활성화 여부, 색상 체크
        if (creamObject == null)
        {
            hasCream = false;
            creamColor = "None";
            return;
        }

        hasCream = creamObject.activeSelf;

        if (hasCream)
        {
            Renderer renderer = creamObject.GetComponent<Renderer>();
            if (renderer != null && renderer.material != null)
                creamColor = renderer.material.name.Replace(" (Instance) ", "");
            else
                creamColor = "UnKnown";
        }
        else
        {
            creamColor = "None";
        }

    }

    //디버그 출력용
    void PrintDebug()
    {
        string toppingInfo = "";
        foreach (var pair in toppingCounts)
        {
            toppingInfo += $"{pair.Key}: {pair.Value}, ";
        }

        Debug.Log($" 토핑: {toppingInfo}");
        Debug.Log($" 케이크 색상: {cakeColor}");
        Debug.Log($" 크림 여부: {hasCream}, 크림 색상: {creamColor}");
    }
}
