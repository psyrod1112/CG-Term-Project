using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
// using static Unity.Burst.Intrinsics.Arm;

public class st1_GM : MonoBehaviour
{
    public MonsterController monsterController;
    public GameObject playerGO;
    public GameObject monsterGO;


    public GameObject curPlayerGO;
    public Player curPlayer;
    public Transform curPlayerPos;
    public List<Monster> curMonsters = new List<Monster>();

    public MouseCamera mouseCam;

    public Transform playerTF;
    public Transform monsterTF;
    public Transform forcePos;

    public GameObject MainCam;
    public GameObject MenuCam;
    public GameObject NextCam;

    public GameObject MainPanel;
    public GameObject prologPanel;
    public GameObject MenuPanel;
    public GameObject GameoverPanel;
    public GameObject HelpPanel;
    public GameObject castingUI;

    public GameObject[] ItemsUI;

    public Text HpTxt;
    public Text cakeCntTxt;

    public bool goThrough;

    public Transform[] SpawnerPos;

    bool bossNow = false;
    public GameObject BossGO;
    public Boss curBoss;
    public GameObject curBossGO;

    bool gameStart;

    public Door door;

    public void GameStart()
    {
        Cursor.lockState = CursorLockMode.Locked;
        gameStart = true;
        mouseCam.gameover = false;

        MenuCam.SetActive(false);
        MainCam.SetActive(true);

        MenuPanel.SetActive(false);
        MainPanel.SetActive(true);

        foreach (Monster m in curMonsters)
        {
            Destroy(m.gameObject);
        }

        door.GM = this;

        SetPlayer();
        SetMonster(SpawnerPos[0]);

    }

    public void Clear_ForceEnter()
    {
        curPlayer.ForceMoving = true;
        MainCam.SetActive(false);
        NextCam.SetActive(true);
        MainPanel.SetActive(false);
        curPlayerGO.transform.position = forcePos.position;
        curPlayerGO.transform.rotation = forcePos.rotation;

        Animator doorAnim = door.GetComponent<Animator>();
        doorAnim.SetTrigger("DoorOpen");

        goThrough = true;
        

        Invoke("Stage2_Enter", 4f);
    }

    public void Stage2_Enter()
    {
        SceneManager.LoadScene(1);
        Cursor.lockState = CursorLockMode.None;
        goThrough = false;
    }

    public void SetPlayer()
    {
        if (curPlayerGO != null) Destroy(curPlayerGO);

        curPlayerGO = Instantiate(playerGO, playerTF.position, playerTF.rotation);

        curPlayer = curPlayerGO.GetComponent<Player>();

        
        curPlayer.cam = Camera.main.transform;
        mouseCam.target = curPlayer.transform;

        foreach (GameObject itemUI in ItemsUI)
        {
            itemUI.SetActive(false);
        }
        for (int i = 0;i<curPlayer.hasItems.Length;i++)
        {
            curPlayer.hasItems[i] = false;
        }
        curPlayer.castingUI = castingUI;

        curPlayer.ItemsUI = ItemsUI;
        playerGO.SetActive(true);

        
    }



    public void SetMonster(Transform pos)
    {

        GameObject newMon = null;
        Monster monScript = null;
        newMon = Instantiate(monsterGO, pos.position, pos.rotation);
            
        if (newMon != null) {
            monScript = newMon.GetComponent<Monster>();
            
        }
        int curItemIdx = -1;
        int tries = 0;

        do
        {
            curItemIdx = Random.Range(0, 6);
            tries++;

            if (tries > 20) // 6번 이상 도는 순간 이상한 상황임
            {
                Debug.LogWarning("모든 아이템이 이미 활성화되어 있음!");
                break;
            }

        } while (ItemsUI[curItemIdx].activeSelf);


        monScript.EquipItem = monScript.Items[curItemIdx];
        monScript.EquipItem.SetActive(true);

        monScript.target = curPlayerGO.transform;
        monScript.player = curPlayer;

        curMonsters.Add(monScript);

    }

    public void SetBoss(Transform pos)
    {
        bossNow = true;

        curBossGO = Instantiate(BossGO, pos.position +new Vector3(0, 3, 0), pos.rotation);

        if (curBossGO != null)
        {
            curBoss = curBossGO.GetComponent<Boss>();

        }

        //bossScript.target = curPlayerGO.transform;
        //bossScript.player = curPlayer;
    }

    public void Explain()
    {
        MenuPanel.SetActive(false);
        HelpPanel.SetActive(true);
    }

    public void ExplainOut()
    {
        HelpPanel.SetActive(false);
        MenuPanel.SetActive(true);
    }

    public void Restart()
    {
        gameStart = false;

        MainCam.SetActive(false);
        MenuCam.SetActive(true);

        GameoverPanel.SetActive(false);
        MenuPanel.SetActive(true);
    }

    public void PrologStart()
    {
        SceneManager.LoadScene(1);
        //씬넘어감
    }

    void Gameover()
    {
        Cursor.lockState = CursorLockMode.None;
        mouseCam.gameover = true;
        MainPanel.SetActive(false);
        GameoverPanel.SetActive(true);
    }
    public void MonsterDeadEvent(GameObject Monster)
    {
        if (!bossNow)
        {
            if (Monster != null)
                curMonsters.Remove(Monster.GetComponent<Monster>());
                Destroy(Monster);

            Debug.Log("Monster Destroyed");
            int randomIdx;
            int randomCount = Random.Range(1, 3);
            for(int i = 0; i < randomCount; i++)
            {
                randomIdx = Random.Range(0, SpawnerPos.Length);
                SetMonster(SpawnerPos[randomIdx]);
            }
            
        }


    }

    bool CheckisALLItems()
    {
        foreach(GameObject itemUI in ItemsUI)
        {
            if (itemUI.activeSelf == false) return false;
        }
        return true;
    }

    void Update()
    {
        if (curPlayer != null)
        {
            HpTxt.text = string.Format("{0:n0}", curPlayer.hp);
           


            mouseCam.target = curPlayerGO.transform;

            if (curPlayer.hp <= 0 && gameStart)
            {
                gameStart = false;
                Invoke("Gameover", 3);
            }
        }

        if (goThrough) curPlayerGO.transform.position += curPlayerGO.transform.forward * 4f * Time.deltaTime;

        if (CheckisALLItems() && !bossNow)
        {
            foreach(Monster m in curMonsters)
            {
                curMonsters.Remove(m);
                Destroy(m.gameObject);
            }

            int randInt = Random.Range(0, SpawnerPos.Length - 1);
            SetBoss(SpawnerPos[randInt]);
        }


    }

    void LateUpdate()
    {
        if (curPlayer != null) cakeCntTxt.text = string.Format("{0:n0}", curPlayer.cakeCnt);
    }
}
