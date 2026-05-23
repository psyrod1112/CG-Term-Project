using UnityEngine;

public class RandomCakeSpawner : MonoBehaviour
{

    void Awake()
{
    Debug.Log("🔥 Awake 실행됨");
}

void Start()
{
    Debug.Log("🔥 Start 실행됨");
    SpawnRandomCake();
}
    public GameObject[] cakePrefabs;
    public Transform spawnPoint;

    private GameObject spawnedCake;


    public GameObject SpawnRandomCake()
    {
        if (cakePrefabs == null || cakePrefabs.Length == 0)
        {
            Debug.LogError("❌ 케이크 프리팹이 없음!");
            return null;
        }

        int index = Random.Range(0, cakePrefabs.Length);

        spawnedCake = Instantiate(
            cakePrefabs[index],
            spawnPoint.position,
            spawnPoint.rotation
        );
        Debug.Log("🎯 Spawned cake: " + spawnedCake);
        CakeIdentity id = spawnedCake.GetComponentInChildren<CakeIdentity>();
        Debug.Log("🎯 Found CakeIdentity? " + id);

        if (id != null)
        {
            id.DebugCheckAll(); // ← 이걸 반드시 실행해야 콘솔에 뜸
        }
        else
        {
            Debug.LogError("CakeIdentity 스크립트를 찾을 수 없음!");
        }

        return spawnedCake;
    }

    public GameObject GetSpawnedCake()
    {
        return spawnedCake;
    }
    }

