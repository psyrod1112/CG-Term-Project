using UnityEngine;

public class CoverCreamObjectIdentity : MonoBehaviour
{
    public bool isApplied = false;              // 커버 크림 올라갔는지
    public CoverCreamColor appliedColor;        // 적용된 커버 크림 색

    // DragController가 커버크림 material을 적용하면,
    // 이 오브젝트가 활성화되면서 자동으로 색을 읽어서 저장함.
    void OnEnable()
    {
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer == null)
        {
            isApplied = false;
            appliedColor = CoverCreamColor.None;
            return;
        }

        Material mat = renderer.material;
        string matName = mat.name.Replace(" (Instance)", "");

        // 머티리얼 이름 기준으로 색 판별
        if (matName.Contains("CoverWhite"))
            appliedColor = CoverCreamColor.White;

        else if (matName.Contains("CoverBrown"))
            appliedColor = CoverCreamColor.Brown;

        else
            appliedColor = CoverCreamColor.None;

        isApplied = true;
    }
}
