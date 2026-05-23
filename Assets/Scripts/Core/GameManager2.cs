using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   // 점수 텍스트용

// ─────────────────────────────────────
// 토핑 요구사항 (타입 + 개수)
// ─────────────────────────────────────

/// <summary>
/// //////////////////////////////////////////////////////////////////////////////////////////
/// </summary>
//[System.Serializable]
//public struct ToppingRequirement
//{
//    public ToppingType type;
//    public int count;
//}

// ─────────────────────────────────────
// 모든 씬에서 공유할 전역 매니저
// ─────────────────────────────────────
public class GameManager2 : MonoBehaviour
{
    public static GameManager2 Instance { get; private set; }

    // ▼ 현재 만든 케이크 상태 (신3에서 채움)
    [Header("Current Cake State")]
    public CakeShape currentShape;
    public BaseCreamColor currentCream;
    public int lastScore;

    // ▼ 파밍해서 얻은 것들 (신2에서 채움, 지금은 디버그용으로 바로 넣음)
    [Header("Unlocked Data (Debug)")]
    public HashSet<CakeShape> unlockedShapes = new HashSet<CakeShape>();
    public HashSet<BaseCreamColor> unlockedCreams = new HashSet<BaseCreamColor>();
    public HashSet<ToppingType> unlockedToppings = new HashSet<ToppingType>();

    // ▼ 이번 라운드 목표 케이크 정보
    [Header("Target Cake Settings")]
    public CakeShape targetShape = CakeShape.Heart;
    public BaseCreamColor targetCream = BaseCreamColor.Brown;
    public List<ToppingRequirement> targetToppings = new List<ToppingRequirement>();

    // ▼ 점수 표시용 UI
    [Header("UI")]
    public Text scoreText;    // "Score : 80" 같은 텍스트
    public Text detailText;   // 세부 설명 (선택사항)

    [Header("Cover Cream State")]
    public CoverCreamColor currentCoverCream = CoverCreamColor.None;
    public CoverCreamColor targetCoverCream = CoverCreamColor.None;

    public void SetCurrentCoverCream(CoverCreamColor cream)
    {
        currentCoverCream = cream;
    }

    // ─────────────────────────────────────
    // 싱글톤 세팅 + 디버그용 초기값
    // ─────────────────────────────────────
    private void Awake()
    {
        // 싱글톤 + 씬 전환 시 유지
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 임시로 디버그용 파밍/목표 값 넣어둠
        InitDebugData();
    }

    private void InitDebugData()
    {
        // ★ 지금은 신3만 사용할 거라 테스트용으로 모두 해금해도 됨
        unlockedShapes.Add(CakeShape.Round);
        unlockedShapes.Add(CakeShape.Heart);

        unlockedCreams.Add(BaseCreamColor.White);
        unlockedCreams.Add(BaseCreamColor.Brown);
        unlockedCreams.Add(BaseCreamColor.Pink);
        unlockedCreams.Add(BaseCreamColor.Yellow);
        unlockedCreams.Add(BaseCreamColor.Green);
        unlockedCreams.Add(BaseCreamColor.Orange);

        unlockedToppings.Add(ToppingType.Strawberry);
        unlockedToppings.Add(ToppingType.Apple);
        unlockedToppings.Add(ToppingType.Kiwi);
        unlockedToppings.Add(ToppingType.Orange);
        unlockedToppings.Add(ToppingType.Cherry);
        unlockedToppings.Add(ToppingType.ChocolatePiece);

        // 목표: 하트 + 초코 크림 + 딸기 3개 (임시)
        targetShape = CakeShape.Heart;
        targetCream = BaseCreamColor.Brown;
        targetCoverCream = CoverCreamColor.White;
        targetToppings.Clear();
        targetToppings.Add(new ToppingRequirement { type = ToppingType.Strawberry, count = 3 });
        // 필요하면 여기서 다른 토핑 요구사항도 계속 추가하면 됨
    }

    // ─────────────────────────────────────
    // 현재 케이크 상태 기록용 (DragController에서 호출)
    // ─────────────────────────────────────
    public void SetCurrentShape(CakeShape shape)
    {
        currentShape = shape;
    }

    public void SetCurrentCream(BaseCreamColor cream)
    {
        currentCream = cream;
    }

    // 다른 스크립트에서 "목표 토핑 개수"가 필요할 때 쓸 수 있는 함수
    public int GetTargetToppingCount(ToppingType type)
    {
        foreach (var t in targetToppings)
        {
            if (t.type == type) return t.count;
        }
        return 0;
    }

    // ─────────────────────────────────────
    // [버튼에서 호출] 케이크 평가 & 점수 계산
    // ─────────────────────────────────────
    public void EvaluateCake()
    {
        int score = 0;

        // 1) 모양 (최대 20점)
        if (currentShape == targetShape)
            score += 20;

        // 2) 바탕 크림 색 (최대 20점)
        if (currentCream == targetCream)
            score += 20;

        // 3) 덮는 크림 색 (최대 20점)
        if (currentCoverCream == targetCoverCream)
            score += 20;

        // 4) 토핑 (최대 40점)
        int toppingPoints = EvaluateToppings(40);
        score += toppingPoints;

        lastScore = score;

        if (scoreText != null)
            scoreText.text = $"Score : {score}";

        if (detailText != null)
            detailText.text = BuildDetailText(score, toppingPoints);

        Debug.Log($"최종 점수: {score}점 (토핑 {toppingPoints}점 포함)");

    }

    public void GenerateRandomRecipe()
    {
        // 1) 모양 랜덤 (unlockedShapes 안에서만)
        var shapeList = new List<CakeShape>(unlockedShapes);
        if (shapeList.Count > 0)
        {
            int idx = Random.Range(0, shapeList.Count);
            targetShape = shapeList[idx];
        }

        // 2) 베이스 크림 랜덤 (케이크다운 색 위주로 몇 개만)
        var creamCandidates = new List<BaseCreamColor>();
        foreach (var c in unlockedCreams)
        {
            // 너무 촌스럽지 않은 색 몇 개만 쓰고 싶으면 여기서 필터
            if (c == BaseCreamColor.White ||
                c == BaseCreamColor.Brown ||
                c == BaseCreamColor.Pink)
            {
                creamCandidates.Add(c);
            }
        }
        if (creamCandidates.Count == 0)
            creamCandidates.Add(BaseCreamColor.White);

        targetCream = creamCandidates[Random.Range(0, creamCandidates.Count)];

        // 3) 덮는 크림 (지금은 White / Brown / 안 바르기 정도만 사용)
        CoverCreamColor[] coverCandidates = { CoverCreamColor.None, CoverCreamColor.White, CoverCreamColor.Brown };
        targetCoverCream = coverCandidates[Random.Range(0, coverCandidates.Length)];

        // 4) 토핑 랜덤
        //    - 토핑 종류 1~2개
        //    - 각 토핑 개수는 1~3개
        //    - 총 개수는 6개(슬롯 수) 이내로 제한
        var toppingTypes = new List<ToppingType>(unlockedToppings);
        if (toppingTypes.Count == 0)
            return;

        int toppingTypeCount = Mathf.Min(2, toppingTypes.Count); // 최대 2종류
        int totalSlots = 6;
        int usedSlots = 0;

        targetToppings.Clear();

        // 임시로 리스트 섞기
        for (int i = 0; i < toppingTypes.Count; i++)
        {
            int swap = Random.Range(i, toppingTypes.Count);
            (toppingTypes[i], toppingTypes[swap]) = (toppingTypes[swap], toppingTypes[i]);
        }

        for (int i = 0; i < toppingTypeCount; i++)
        {
            if (usedSlots >= totalSlots) break;

            ToppingType t = toppingTypes[i];
            int maxCanUse = totalSlots - usedSlots;
            int count = Random.Range(1, Mathf.Min(3, maxCanUse) + 1); // 1~3, 남은 슬롯 안에서

            targetToppings.Add(new ToppingRequirement
            {
                type = t,
                count = count
            });

            usedSlots += count;
        }

        Debug.Log("랜덤 레시피 생성 완료: " +
            $"Shape={targetShape}, BaseCream={targetCream}, Cover={targetCoverCream}, " +
            $"Toppings={targetToppings.Count}종류");
    }

    // ─────────────────────────────────────
    // 토핑 점수 계산
    // maxPoints: 토핑 파트가 차지하는 전체 점수 (예: 50점)
    // ─────────────────────────────────────
    int EvaluateToppings(int maxPoints)
    {
        // 현재 케이크 찾기
        GameObject cake = GameObject.FindGameObjectWithTag("Cake");
        if (cake == null)
            return 0;

        // 케이크 자식들에서 토핑 종류/개수 세기
        Dictionary<ToppingType, int> actualCounts = new Dictionary<ToppingType, int>();

        foreach (Transform child in cake.transform)
        {
            ToppingIdentity topping = child.GetComponent<ToppingIdentity>();
            if (topping == null) continue;

            if (!actualCounts.ContainsKey(topping.type))
                actualCounts[topping.type] = 0;

            actualCounts[topping.type]++;
        }

        if (targetToppings == null || targetToppings.Count == 0)
            return 0;

        // 타입 존재 여부 + 개수 일치 여부를 반반 비중으로 계산
        int perTypePresentScore = targetToppings.Count;   // 타입 존재 여부
        int perTypeCountScore = targetToppings.Count;   // 개수 일치 여부
        int maxRaw = perTypePresentScore + perTypeCountScore;

        int rawScore = 0;

        foreach (var req in targetToppings)
        {
            actualCounts.TryGetValue(req.type, out int actual);

            // ① 이 토핑 타입이 하나라도 있으면 +1
            if (actual > 0) rawScore++;

            // ② 개수가 정확히 일치하면 +1
            if (actual == req.count) rawScore++;
        }

        float ratio = (float)rawScore / maxRaw;  // 0~1
        int points = Mathf.RoundToInt(maxPoints * ratio);
        return points;
    }

    // ─────────────────────────────────────
    // 점수 상세 설명 텍스트 생성 (선택적으로 UI에 표시)
    // ─────────────────────────────────────
    string BuildDetailText(int totalScore, int toppingScore)
    {
        string shapeStr = (currentShape == targetShape) ? "OK" : "Mismatch";
        string creamStr = (currentCream == targetCream) ? "OK" : "Mismatch";
        string coverStr = (currentCoverCream == targetCoverCream) ? "OK" : "Mismatch";

        return
            $"Shape : {shapeStr}\n" +
            $"Base Cream : {creamStr}\n" +
            $"Cover Cream : {coverStr}\n" +
            $"Topping : {toppingScore} / 40";
    }

}


//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;   // 점수 텍스트용

//// ─────────────────────────────────────
//// 토핑 요구사항 (타입 + 개수)
//// ─────────────────────────────────────
//[System.Serializable]
//public struct ToppingRequirement
//{
//    public ToppingType type;
//    public int count;
//}

//// ─────────────────────────────────────
//// 모든 씬에서 공유할 전역 매니저
//// ─────────────────────────────────────
//public class GameManager2 : MonoBehaviour
//{
//    public static GameManager2 Instance { get; private set; }

//    // ▼ 현재 만든 케이크 상태 (신3에서 채움)
//    [Header("Current Cake State")]
//    public CakeShape currentShape;
//    public CreamColor currentCream;
//    public int lastScore;

//    // ▼ 파밍해서 얻은 것들 (신2에서 채움, 지금은 디버그용으로 바로 넣음)
//    [Header("Unlocked Data (Debug)")]
//    public HashSet<CakeShape> unlockedShapes = new HashSet<CakeShape>();
//    public HashSet<CreamColor> unlockedCreams = new HashSet<CreamColor>();
//    public HashSet<ToppingType> unlockedToppings = new HashSet<ToppingType>();

//    // ▼ 이번 라운드 목표 케이크 정보
//    [Header("Target Cake Settings")]
//    public CakeShape targetShape = CakeShape.Heart;
//    public CreamColor targetCream = CreamColor.Brown;
//    public List<ToppingRequirement> targetToppings = new List<ToppingRequirement>();

//    // ▼ 점수 표시용 UI
//    [Header("UI")]
//    public Text scoreText;    // "Score : 80" 같은 텍스트
//    public Text detailText;   // 세부 설명 (선택사항)

//    [Header("Cover Cream State")]
//    public CreamColor currentCoverCream = CreamColor.None;
//    public CreamColor targetCoverCream = CreamColor.None;

//    public void SetCurrentCoverCream(CreamColor cream)
//    {
//        currentCoverCream = cream;
//    }

//    // ─────────────────────────────────────
//    // 싱글톤 세팅 + 디버그용 초기값
//    // ─────────────────────────────────────
//    private void Awake()
//    {
//        // 싱글톤 + 씬 전환 시 유지
//        if (Instance != null && Instance != this)
//        {
//            Destroy(gameObject);
//            return;
//        }
//        Instance = this;
//        DontDestroyOnLoad(gameObject);

//        // 임시로 디버그용 파밍/목표 값 넣어둠
//        InitDebugData();
//    }

//    private void InitDebugData()
//    {
//        // ★ 지금은 신3만 사용할 거라 테스트용으로 모두 해금해도 됨
//        unlockedShapes.Add(CakeShape.Round);
//        unlockedShapes.Add(CakeShape.Heart);

//        unlockedCreams.Add(CreamColor.White);
//        unlockedCreams.Add(CreamColor.Brown);
//        unlockedCreams.Add(CreamColor.Pink);
//        unlockedCreams.Add(CreamColor.Yellow);
//        unlockedCreams.Add(CreamColor.Green);
//        unlockedCreams.Add(CreamColor.Orange);

//        unlockedToppings.Add(ToppingType.Strawberry);
//        unlockedToppings.Add(ToppingType.Apple);
//        unlockedToppings.Add(ToppingType.Kiwi);
//        unlockedToppings.Add(ToppingType.Orange);
//        unlockedToppings.Add(ToppingType.Cherry);
//        unlockedToppings.Add(ToppingType.ChocolatePiece);

//        // 목표: 하트 + 초코 크림 + 딸기 3개 (임시)
//        targetShape = CakeShape.Heart;
//        targetCream = CreamColor.Brown;
//        targetCoverCream = CreamColor.White;
//        targetToppings.Clear();
//        targetToppings.Add(new ToppingRequirement { type = ToppingType.Strawberry, count = 3 });
//        // 필요하면 여기서 다른 토핑 요구사항도 계속 추가하면 됨
//    }

//    // ─────────────────────────────────────
//    // 현재 케이크 상태 기록용 (DragController에서 호출)
//    // ─────────────────────────────────────
//    public void SetCurrentShape(CakeShape shape)
//    {
//        currentShape = shape;
//    }

//    public void SetCurrentCream(CreamColor cream)
//    {
//        currentCream = cream;
//    }

//    // 다른 스크립트에서 "목표 토핑 개수"가 필요할 때 쓸 수 있는 함수
//    public int GetTargetToppingCount(ToppingType type)
//    {
//        foreach (var t in targetToppings)
//        {
//            if (t.type == type) return t.count;
//        }
//        return 0;
//    }

//    // ─────────────────────────────────────
//    // [버튼에서 호출] 케이크 평가 & 점수 계산
//    // ─────────────────────────────────────
//    public void EvaluateCake()
//    {
//        int score = 0;

//        // 1) 모양 (최대 20점)
//        if (currentShape == targetShape)
//            score += 20;

//        // 2) 바탕 크림 색 (최대 20점)
//        if (currentCream == targetCream)
//            score += 20;

//        // 3) 덮는 크림 색 (최대 20점)
//        if (currentCoverCream == targetCoverCream)
//            score += 20;

//        // 4) 토핑 (최대 40점)
//        int toppingPoints = EvaluateToppings(40);
//        score += toppingPoints;

//        lastScore = score;

//        if (scoreText != null)
//            scoreText.text = $"Score : {score}";

//        if (detailText != null)
//            detailText.text = BuildDetailText(score, toppingPoints);

//        Debug.Log($"최종 점수: {score}점 (토핑 {toppingPoints}점 포함)");

//    }

//    public void GenerateRandomRecipe()
//    {
//        // 1) 모양 랜덤 (unlockedShapes 안에서만)
//        var shapeList = new List<CakeShape>(unlockedShapes);
//        if (shapeList.Count > 0)
//        {
//            int idx = Random.Range(0, shapeList.Count);
//            targetShape = shapeList[idx];
//        }

//        // 2) 베이스 크림 랜덤 (케이크다운 색 위주로 몇 개만)
//        var creamCandidates = new List<CreamColor>();
//        foreach (var c in unlockedCreams)
//        {
//            // 너무 촌스럽지 않은 색 몇 개만 쓰고 싶으면 여기서 필터
//            if (c == CreamColor.White ||
//                c == CreamColor.Brown ||
//                c == CreamColor.Pink)
//            {
//                creamCandidates.Add(c);
//            }
//        }
//        if (creamCandidates.Count == 0)
//            creamCandidates.Add(CreamColor.White);

//        targetCream = creamCandidates[Random.Range(0, creamCandidates.Count)];

//        // 3) 덮는 크림 (지금은 White / Brown / 안 바르기 정도만 사용)
//        CreamColor[] coverCandidates = { CreamColor.None, CreamColor.White, CreamColor.Brown };
//        targetCoverCream = coverCandidates[Random.Range(0, coverCandidates.Length)];

//        // 4) 토핑 랜덤
//        //    - 토핑 종류 1~2개
//        //    - 각 토핑 개수는 1~3개
//        //    - 총 개수는 6개(슬롯 수) 이내로 제한
//        var toppingTypes = new List<ToppingType>(unlockedToppings);
//        if (toppingTypes.Count == 0)
//            return;

//        int toppingTypeCount = Mathf.Min(2, toppingTypes.Count); // 최대 2종류
//        int totalSlots = 6;
//        int usedSlots = 0;

//        targetToppings.Clear();

//        // 임시로 리스트 섞기
//        for (int i = 0; i < toppingTypes.Count; i++)
//        {
//            int swap = Random.Range(i, toppingTypes.Count);
//            (toppingTypes[i], toppingTypes[swap]) = (toppingTypes[swap], toppingTypes[i]);
//        }

//        for (int i = 0; i < toppingTypeCount; i++)
//        {
//            if (usedSlots >= totalSlots) break;

//            ToppingType t = toppingTypes[i];
//            int maxCanUse = totalSlots - usedSlots;
//            int count = Random.Range(1, Mathf.Min(3, maxCanUse) + 1); // 1~3, 남은 슬롯 안에서

//            targetToppings.Add(new ToppingRequirement
//            {
//                type = t,
//                count = count
//            });

//            usedSlots += count;
//        }

//        Debug.Log("랜덤 레시피 생성 완료: " +
//            $"Shape={targetShape}, BaseCream={targetCream}, Cover={targetCoverCream}, " +
//            $"Toppings={targetToppings.Count}종류");
//    }

//    // ─────────────────────────────────────
//    // 토핑 점수 계산
//    // maxPoints: 토핑 파트가 차지하는 전체 점수 (예: 50점)
//    // ─────────────────────────────────────
//    int EvaluateToppings(int maxPoints)
//    {
//        // 현재 케이크 찾기
//        GameObject cake = GameObject.FindGameObjectWithTag("Cake");
//        if (cake == null)
//            return 0;

//        // 케이크 자식들에서 토핑 종류/개수 세기
//        Dictionary<ToppingType, int> actualCounts = new Dictionary<ToppingType, int>();

//        foreach (Transform child in cake.transform)
//        {
//            ToppingIdentity topping = child.GetComponent<ToppingIdentity>();
//            if (topping == null) continue;

//            if (!actualCounts.ContainsKey(topping.type))
//                actualCounts[topping.type] = 0;

//            actualCounts[topping.type]++;
//        }

//        if (targetToppings == null || targetToppings.Count == 0)
//            return 0;

//        // 타입 존재 여부 + 개수 일치 여부를 반반 비중으로 계산
//        int perTypePresentScore = targetToppings.Count;   // 타입 존재 여부
//        int perTypeCountScore = targetToppings.Count;   // 개수 일치 여부
//        int maxRaw = perTypePresentScore + perTypeCountScore;

//        int rawScore = 0;

//        foreach (var req in targetToppings)
//        {
//            actualCounts.TryGetValue(req.type, out int actual);

//            // ① 이 토핑 타입이 하나라도 있으면 +1
//            if (actual > 0) rawScore++;

//            // ② 개수가 정확히 일치하면 +1
//            if (actual == req.count) rawScore++;
//        }

//        float ratio = (float)rawScore / maxRaw;  // 0~1
//        int points = Mathf.RoundToInt(maxPoints * ratio);
//        return points;
//    }

//    // ─────────────────────────────────────
//    // 점수 상세 설명 텍스트 생성 (선택적으로 UI에 표시)
//    // ─────────────────────────────────────
//    string BuildDetailText(int totalScore, int toppingScore)
//    {
//        string shapeStr = (currentShape == targetShape) ? "OK" : "Mismatch";
//        string creamStr = (currentCream == targetCream) ? "OK" : "Mismatch";
//        string coverStr = (currentCoverCream == targetCoverCream) ? "OK" : "Mismatch";

//        return
//            $"Shape : {shapeStr}\n" +
//            $"Base Cream : {creamStr}\n" +
//            $"Cover Cream : {coverStr}\n" +
//            $"Topping : {toppingScore} / 40";
//    }

//}


