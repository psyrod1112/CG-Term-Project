using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    public st1_GM GM;
    // Start is called before the first frame update
    public GameObject[] Items;

    public int curItemIdx = 0;

    public GameObject curMonster;
    public Transform[] SpawnerPos;
    Transform curMonsterPos;

    bool doBoss = false;
    public bool inRange;

    void Awake()
    {
        //curMonster = GM.SetMonster(SpawnerPos);
        if (curMonster != null)
        {
            curMonsterPos = curMonster.transform;
            
        }
        
    }


    public void MonsterDeadEvent()
    {
        if (!doBoss)
        {
            if (curMonster != null)
                Destroy(curMonster);

            Debug.Log("Monster Destroyed");

            
            int randomIdx = Random.Range(0, SpawnerPos.Length);
            GM.SetMonster(SpawnerPos[randomIdx]);
            randomIdx = Random.Range(0, SpawnerPos.Length);
            GM.SetMonster(SpawnerPos[randomIdx]);

        }

        else
        {
            //보스 등장....
        }
        
    }

}
