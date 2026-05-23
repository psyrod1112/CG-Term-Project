using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatRun : MonoBehaviour
{
    // Start is called before the first frame update
    Animator anim;

    public Camera mainCam;
    public bool startMove;
    public Transform holdingCake;
    GameObject madeCake;
    bool dontMove;
    Vector3 front = new Vector3(1f, 0, 0);

    private void Start()
    {
        anim = GetComponent<Animator>();
        GameObject[] cakes = GameObject.FindGameObjectsWithTag("Cake");
        foreach (GameObject cake in cakes)
        {
            madeCake = cake;
            
        }

        if (madeCake != null)
        {
            GameObject newCake = Instantiate(madeCake, holdingCake.position, holdingCake.rotation);
            newCake.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f); // 원하는 크기
            newCake.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            newCake.transform.SetParent(holdingCake);   // ★ 이 한 줄 추가!
        }
    }

    void Update()
    {
        if (!dontMove && startMove)
        {
            Move();
        }
        else
        {
            anim.SetBool("isWalk", false); // 멈출 때 애니 멈춤
        }
    }

    void Move()
    {
        transform.position += front * 2f * Time.deltaTime;
        anim.SetBool("isWalk", true);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            dontMove = true;
            Animator camAnim = mainCam.GetComponent<Animator>();
            camAnim.SetTrigger("Meet");
            Debug.Log("Passed");
        }
    }

}
