using UnityEngine;

public class DragController : MonoBehaviour
{
    public GameObject roundCakePrefab;
    public GameObject heartCakePrefab;

    public Transform cakeSpawnPoint;

    public GameObject strawberryPrefab;
    public GameObject applePrefab;
    public GameObject kiwiPrefab;
    public GameObject orangePrefab;
    public GameObject cherryPrefab;
    public GameObject chocolatePiecePrefab;

    [Header("Cream Materials (Base Cream)")]
    public Material BrownCreamMat;
    public Material PinkCreamMat;
    public Material WhiteCreamMat;
    public Material OrangeCreamMat;
    public Material GreenCreamMat;
    public Material YellowCreamMat;

    [Header("Cover Cream Materials")]
    public Material coverWhiteMat;
    public Material coverBrownMat;

    // 덮는 크림 제어용
    private GameObject currentCoverCreamObj;
    private CoverCreamColor currentCoverCreamColor = CoverCreamColor.None;

    private Camera cam;
    private GameObject selectedObject;
    private float dragDistance;
    private float fixedY;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryPickObject();
        }
        else if (Input.GetMouseButton(0) && selectedObject != null)
        {
            DragObject();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            DropObject();
        }
    }

    // ─────────────────────────────────────
    // CoverCream 이름으로 찾기 (Prefab 구조 상관 X)
    // ─────────────────────────────────────
    Transform FindCoverCreamTransform(GameObject cake)
    {
        Transform[] allChildren = cake.GetComponentsInChildren<Transform>(true);
        foreach (var child in allChildren)
        {
            if (child.name == "CoverCream")
                return child;
        }
        return null;
    }

    // ─────────────────────────────────────
    // 클릭 처리
    // ─────────────────────────────────────
    void TryPickObject()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            GameObject hitObj = hit.collider.gameObject;

            // 1) 아이콘들
            if (hitObj.CompareTag("CakeBaseIcon"))
            {
                SpawnCake(hitObj);
                return;
            }

            if (hitObj.CompareTag("ToppingIcon"))
            {
                SpawnTopping(hitObj);
                return;
            }

            // ★ 베이스 크림 팔레트
            if (hitObj.CompareTag("CreamIcon"))
            {
                SpawnCream(hitObj);
                return;
            }

            // ★ 커버 크림 팔레트
            if (hitObj.CompareTag("CoverCreamIcon"))
            {
                ApplyCoverCream(hitObj);
                return;
            }

            // 2) 드래그 가능한 토핑
            if (hitObj.CompareTag("Draggable"))
            {
                // 슬롯에 있던 토핑이면 슬롯 비우기
                Ray downRay = new Ray(hitObj.transform.position + Vector3.up * 0.2f, Vector3.down);
                RaycastHit[] hits = Physics.RaycastAll(downRay, 2);

                foreach (var h in hits)
                {
                    if (h.collider.CompareTag("Cake"))
                    {
                        CakeSlots slots = h.collider.GetComponent<CakeSlots>();
                        if (slots != null)
                            slots.RemoveTopping(hitObj);

                        break;
                    }
                }

                selectedObject = hitObj;
                dragDistance = Vector3.Distance(cam.transform.position, hit.point);
                fixedY = selectedObject.transform.position.y;
            }
        }
    }

    // ─────────────────────────────────────
    // 커버 크림 적용
    // ─────────────────────────────────────
    void ApplyCoverCream(GameObject icon)
    {
        if (currentCoverCreamObj == null)
        {
            Debug.LogWarning("현재 케이크에 CoverCream 오브젝트가 없습니다.");
            return;
        }

        CoverCreamIconIdentity identity = icon.GetComponent<CoverCreamIconIdentity>();
        if (identity == null)
        {
            Debug.LogWarning("CoverCreamIcon에 CoverCreamIdentity가 없습니다.");
            return;
        }

        currentCoverCreamObj.SetActive(true);

        Material mat = null;
        switch (identity.color)
        {
            case CoverCreamColor.White:
                mat = coverWhiteMat;
                break;
            case CoverCreamColor.Brown:
                mat = coverBrownMat;
                break;
            default:
                Debug.LogWarning("CoverCream은 White/Brown만 사용합니다.");
                return;
        }

        MeshRenderer renderer = currentCoverCreamObj.GetComponent<MeshRenderer>();
        if (renderer != null && mat != null)
        {
            renderer.material = mat;
        }

        currentCoverCreamColor = identity.color;

        if (GameManager.Instance != null)
            GameManager.Instance.SetCurrentCoverCream(identity.color);

        Debug.Log($"덮는 크림 변경 → {identity.color}");
    }

    // ─────────────────────────────────────
    // 드래그 / 드롭
    // ─────────────────────────────────────
    void DragObject()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = dragDistance;

        Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);
        worldPos.y = fixedY;

        selectedObject.transform.position = worldPos;
    }

    void DropObject()
    {
        if (selectedObject == null)
            return;

        GameObject dropped = selectedObject;
        selectedObject = null;

        if (!dropped.CompareTag("Draggable"))
            return;

        Ray ray = new Ray(dropped.transform.position + Vector3.up * 0.2f, Vector3.down);
        RaycastHit[] hits = Physics.RaycastAll(ray, 2.0f);

        CakeSlots targetSlots = null;

        foreach (var h in hits)
        {
            if (h.collider.CompareTag("Cake"))
            {
                targetSlots = h.collider.GetComponent<CakeSlots>();
                if (targetSlots != null)
                    break;
            }
        }

        if (targetSlots != null)
        {
            bool placed = targetSlots.PlaceTopping(dropped);
            if (!placed)
                Destroy(dropped);
            return;
        }

        // 케이크 위가 아니면 삭제
        Destroy(dropped);
    }

    // ─────────────────────────────────────
    // 베이스 크림용 MeshRenderer 찾기
    // ─────────────────────────────────────
    MeshRenderer GetCakeRenderer()
    {
        GameObject cake = GameObject.FindGameObjectWithTag("Cake");
        if (cake == null) return null;

        // 1) 자식 중에 이름이 BaseCream인 MeshRenderer가 있으면 그걸 사용
        MeshRenderer[] renderers = cake.GetComponentsInChildren<MeshRenderer>(true);
        foreach (var r in renderers)
        {
            if (r.gameObject.name == "BaseCream")
                return r;
        }

        // 2) 없으면 가장 첫 번째 MeshRenderer 사용 (비상용)
        if (renderers.Length > 0)
            return renderers[0];

        return null;
    }

    // ─────────────────────────────────────
    // 토핑 프리팹 선택
    // ─────────────────────────────────────
    GameObject GetToppingPrefab(ToppingType type)
    {
        switch (type)
        {
            case ToppingType.Strawberry: return strawberryPrefab;
            case ToppingType.Apple: return applePrefab;
            case ToppingType.Kiwi: return kiwiPrefab;
            case ToppingType.Orange: return orangePrefab;
            case ToppingType.Cherry: return cherryPrefab;
            case ToppingType.ChocolatePiece: return chocolatePiecePrefab;
        }
        return null;
    }

    // ─────────────────────────────────────
    // 케이크 생성
    // ─────────────────────────────────────
    void SpawnCake(GameObject icon)
    {
        CakeBaseIdentity baseIdentity = icon.GetComponent<CakeBaseIdentity>();
        if (baseIdentity == null) return;

        GameObject existing = GameObject.FindGameObjectWithTag("Cake");
        if (existing != null)
            Destroy(existing);

        GameObject prefabToSpawn = null;

        if (baseIdentity.shape == CakeShape.Round)
            prefabToSpawn = roundCakePrefab;
        else if (baseIdentity.shape == CakeShape.Heart)
            prefabToSpawn = heartCakePrefab;

        if (prefabToSpawn == null) return;

        GameObject cake = Instantiate(prefabToSpawn, cakeSpawnPoint.position, cakeSpawnPoint.rotation);
        cake.tag = "Cake";

        if (GameManager.Instance != null)
            GameManager.Instance.SetCurrentShape(baseIdentity.shape);

        Transform cover = FindCoverCreamTransform(cake);

        if (cover != null)
        {
            currentCoverCreamObj = cover.gameObject;
            currentCoverCreamObj.SetActive(false);   // 처음엔 숨김
        }
        else
        {
            currentCoverCreamObj = null;
            Debug.LogWarning("CoverCream 오브젝트를 찾지 못했습니다. Prefab 구조를 확인하세요.");
        }
    }

    // ─────────────────────────────────────
    // 토핑 생성
    // ─────────────────────────────────────
    void SpawnTopping(GameObject icon)
    {
        ToppingIdentity identity = icon.GetComponent<ToppingIdentity>();
        if (identity == null) return;

        GameObject prefab = GetToppingPrefab(identity.type);
        if (prefab == null) return;

        Vector3 spawnPos = icon.transform.position + Vector3.up * 0.5f;
        GameObject topping = Instantiate(prefab, spawnPos, Quaternion.identity*prefab.transform.rotation);
        topping.tag = "Draggable";

        selectedObject = topping;
        dragDistance = Vector3.Distance(cam.transform.position, spawnPos);
        fixedY = spawnPos.y;
    }

    // ─────────────────────────────────────
    // 베이스 크림 변경
    // ─────────────────────────────────────
    void SpawnCream(GameObject icon)
    {
        BaseCreamIdentity identity = icon.GetComponent<BaseCreamIdentity>();
        if (identity == null) return;

        MeshRenderer renderer = GetCakeRenderer();
        if (renderer == null)
        {
            Debug.LogWarning("케이크가 존재하지 않습니다! 먼저 케이크를 선택하세요.");
            return;
        }

        Material targetMat = null;

        switch (identity.color)
        {
            case BaseCreamColor.Brown:   targetMat = BrownCreamMat;   break;
            case BaseCreamColor.Pink:    targetMat = PinkCreamMat;    break;
            case BaseCreamColor.White:   targetMat = WhiteCreamMat;   break;
            case BaseCreamColor.Orange:  targetMat = OrangeCreamMat;  break;
            case BaseCreamColor.Green:   targetMat = GreenCreamMat;   break;
            case BaseCreamColor.Yellow:  targetMat = YellowCreamMat;  break;
        }

        if (targetMat == null)
        {
            Debug.LogWarning("크림 머티리얼이 비어 있습니다. DragController에 머티리얼을 연결했는지 확인하세요.");
            return;
        }

        renderer.material = targetMat;

        if (GameManager.Instance != null)
            GameManager.Instance.SetCurrentCream(identity.color);

        Debug.Log($"베이스 크림 변경 → {identity.color}");
    }
}
