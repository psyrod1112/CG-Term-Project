using UnityEngine;

public class CakeSlots : MonoBehaviour
{
    public Transform[] slots;
    private GameObject[] occupied;

    void Awake()
    {
        if (slots == null) return;
        occupied = new GameObject[slots.Length];
    }

    public bool PlaceTopping(GameObject topping)
    {
        if (slots == null || slots.Length == 0) return false;
        if (occupied == null || occupied.Length != slots.Length)
            occupied = new GameObject[slots.Length];

        int bestIndex = -1;
        float bestDist = float.MaxValue;
        Vector3 pos = topping.transform.position;

        for (int i = 0; i < slots.Length; i++)
        {
            if (occupied[i] != null) continue; // 이미 토핑 있음

            float d = Vector3.SqrMagnitude(slots[i].position - pos);
            if (d < bestDist)
            {
                bestDist = d;
                bestIndex = i;
            }
        }

        if (bestIndex == -1)
        {
            // 빈 슬롯 없음
            return false;
        }

        topping.transform.position = slots[bestIndex].position;
        topping.transform.SetParent(this.transform);
        occupied[bestIndex] = topping;
        return true;
    }

    // 🔥 새로 추가: 이 토핑이 차지하고 있던 슬롯 비우기
    public void RemoveTopping(GameObject topping)
    {
        if (occupied == null) return;

        for (int i = 0; i < occupied.Length; i++)
        {
            if (occupied[i] == topping)
            {
                occupied[i] = null;
                break;
            }
        }
    }
}
