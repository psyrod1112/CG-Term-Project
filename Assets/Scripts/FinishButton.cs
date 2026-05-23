using UnityEngine;

public class FinishButton : MonoBehaviour
{
    public ObjectCounter counter; //케이크 정보수집
    public CakeEvaluator evaluator; //점수계산

    public void OnFinishClicked()
    {
        Debug.Log("종료버튼 클릭됨->케이크 상태 분석시작");

        //케이크 상태 수집
        counter.ScanScene();

        //평가 실행
        evaluator.Evaluate(
            counter.toppingCounts,
            counter.cakeColor,
            counter.hasCream,
            counter.creamColor
        );
    }
}
