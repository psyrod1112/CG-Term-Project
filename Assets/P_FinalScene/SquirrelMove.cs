using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SocialPlatforms.Impl;

public class SquirrelMove : MonoBehaviour
{
    public GameObject endingUI;
    public Text text;
    Animator anim;
    public int score;
    // Start is called before the first frame update
    void Awake()
    {
        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void wait()
    {
        int i = 1;
    }
    void OnTriggerEnter(Collider other)
    {
        Invoke("wait", 1f);
        if (other.gameObject.tag == "Player")
        {
            if (score > 75)
            {
                anim.SetTrigger("Happy");
            }
            else if (score <= 75 && score > 35)
            {
                anim.SetTrigger("Soso");
            }
            else if (score <= 35)
            {
                anim.SetTrigger("Bad");
            }
        }
        Invoke("UIShow", 2f);
        
    }


    void UIShow()
    {
        endingUI.SetActive(true);
        text.text = score.ToString();
    }
}
