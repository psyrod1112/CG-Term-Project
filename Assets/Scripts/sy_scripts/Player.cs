
using UnityEngine.XR;

using System.Collections; 
using System.Collections.Generic; 
using Unity.VisualScripting; 
using UnityEditor; 
using UnityEngine; 
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{

    public Transform cam;

    public float speed;
    public float attackSpeed;
    public int hp;
    public int score;
    public int coin;

    public float jumpPower;
    public float rotationSpeed;
    public float maxSpeed;
    public float maxHp;
    public float maxJumpPower;
    public float followRad;

    public int cakeCnt;
    float waitAttack;
    float hAxis;
    float vAxis;

    bool spaceDown;
    bool shiftDown;
    bool FDown;
    bool rotateDown;
    bool fireReady;

    Vector3 moveVec;
    Vector3 attackVec;
    Vector3 reloadVec;
    Vector3 throwVec;


    bool isInvincible;
    bool isDead;
    public bool isJump;
    bool isAttack;
    bool isReload;
    bool hasCakes;
    bool isAttacked;
    bool hasKey;
    public GameObject castingUI;
    public bool[] hasItems;
    public GameObject[] ItemsUI;
    public bool ForceMoving;

    Animator anim;
    Rigidbody rig;
    Monster mon;
    GameObject colMon;
    Monster colMonScript;
    SkinnedMeshRenderer[] meshes;
    Item obtainedItem;

    public GameObject equipedCake;
    public GameObject throwCake;
    public GameObject equipedKey;
    public GameObject throwKey;
    public Transform cakePos;
    

    void Awake()
    {

        Debug.Log("Player on!!");
        cakeCnt = 5;
        hasCakes = true;
        anim = GetComponent<Animator>();
        rig = GetComponent<Rigidbody>();
        meshes = GetComponentsInChildren<SkinnedMeshRenderer>();

        cam = Camera.main.transform;
    }

    void Update()
    {
        if (isDead) return;
        if (ForceMoving) return;
        InputKey();
        looking();
        
        Jump();
        Attack();
    }

    private void FixedUpdate()
    {
        if (ForceMoving) return;
        if (isDead) return;
        Move();
    }


    void InputKey()
    {
        hAxis = Input.GetAxis("Horizontal");
        vAxis = Input.GetAxis("Vertical");
        spaceDown = Input.GetButtonDown("Jump");
        shiftDown = Input.GetButton("Run");
        FDown = Input.GetButton("Fire1");
        rotateDown = Input.GetButton("Fire2");
    }

    void looking()
    {
        if (moveVec != Vector3.zero)
        {
            if (!rotateDown && !isReload) transform.forward = moveVec;
            else if (isReload)
            {
                Vector3 reloadVec = -cam.forward; reloadVec.y = 0;
                transform.forward = reloadVec;
            }
        }
    }

    void Move()
    {
        Vector3 forward = cam.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 right = cam.right;
        right.y = 0;
        right.Normalize();

        moveVec = (forward * vAxis + right * hAxis);

        Vector3 targetPos = transform.position +
                            moveVec.normalized * speed * (shiftDown ? 2f : 1f) * Time.fixedDeltaTime;

        rig.MovePosition(targetPos);

        anim.SetBool("isWalk", moveVec != Vector3.zero);
        anim.SetBool("isRun", shiftDown);
    }





    void Jump()
    {
        if (spaceDown && !isJump && !isReload)
        {
            rig.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            isJump = true;
            anim.SetBool("isJump", true);
            anim.SetTrigger("doJump");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Monster")
        {
            mon = other.GetComponent<Monster>();
            if (!mon.isDead) mon.FollowTarget();
        }

        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Monster")
        {
            mon = other.GetComponent<Monster>();
            if (!mon.isDead) mon.FollowTargetOut();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            isJump = false;
            anim.SetBool("isJump", false);
        }

        if (collision.gameObject.tag == "Item")
        {
            int idx = collision.gameObject.GetComponent<Item>().ItemIdx;
            hasItems[idx] = true;
            ItemsUI[idx].SetActive(true);


            Destroy(collision.gameObject);
            
        }
        if (collision.gameObject.tag == "Key")
        {
            castingUI.SetActive(true);
            equipedCake.SetActive(false);
            equipedKey.SetActive(true);
            hasKey = true;

            Destroy(collision.gameObject);



        }

        if (collision.gameObject.tag == "Monster")
        {
            if (isInvincible) return;  // �����̸� ������ ����


            colMon = collision.gameObject;


            if (colMon != null && colMon.layer == 8)
            {
                colMonScript = colMon.GetComponent<Monster>();
                if (colMonScript == null) return;
                colMonScript.Attack();
            }
            else return;

                hp -= 10;
            if (hp <= 0)
            {
                isDead = true;
                hp = 0;
                Die();
                return;
            }

            if (!isInvincible)
            {
                isInvincible = true; // ���� ����
                if (!isAttacked) StartCoroutine(OnDamaged());
            }
            

        }
        if (collision.gameObject.tag == "Door"){
            
        }
    }

    IEnumerator OnDamaged()
    {
        isAttacked = true;

        if (colMon == null) yield break;

        Vector3 hitVec = transform.position - colMon.transform.position;
        hitVec.y = 0;
        hitVec = hitVec.normalized;

        float knockbackStrength = 3f;
        rig.AddForce(hitVec * knockbackStrength, ForceMode.Impulse);

        // 색 변화
        foreach (SkinnedMeshRenderer mesh in meshes)
            mesh.material.color = Color.red;

        yield return new WaitForSeconds(0.3f);

        foreach (SkinnedMeshRenderer mesh in meshes)
            mesh.material.color = Color.white;

        yield return new WaitForSeconds(1f);

        isInvincible = false;
        isAttacked = false;
    }


    void Die()
    {
        foreach (SkinnedMeshRenderer mesh in meshes) { mesh.material.color = Color.gray; }
        anim.SetTrigger("doDie");
        gameObject.layer = 7;
    }


    void Reload()
    {
        if (!isAttack && !isReload)
        {
            isReload = true;
            Vector3 reloadVec = -transform.forward; reloadVec.y = 0;
            transform.forward = reloadVec;
            anim.SetTrigger("doReload");
            Invoke("ReloadOut", 2f);
        }
    }

    void ReloadOut()
    {
        isReload = false;
        cakeCnt = 5;
        hasCakes = true;
        reloadVec = cam.forward; reloadVec.y = 0;
        transform.forward = reloadVec;
    }

    void Attack()
    {
        waitAttack += Time.deltaTime;
        fireReady = waitAttack >= attackSpeed;
        if (FDown && hasCakes && !isAttack && fireReady)
        {
            attackVec = cam.forward; attackVec.y = 0;
            transform.forward = attackVec;
            anim.SetTrigger("doAttack");
            if (!hasKey)
            {
                GameObject InstCake = Instantiate(throwCake, cakePos.position, cakePos.rotation);
                Rigidbody cakeRig = InstCake.GetComponent<Rigidbody>();
                throwVec = cam.forward.normalized; throwVec.y = 0;
                cakeRig.AddForce(throwVec * 30 + Vector3.up.normalized * 5, ForceMode.Impulse);
                cakeCnt--;
            }
            else
            {
                GameObject InstKey = Instantiate(throwKey, cakePos.position, cakePos.rotation);
                Rigidbody keyRig = InstKey.GetComponent<Rigidbody>();
                throwVec = cam.forward.normalized; throwVec.y = 0;
                keyRig.AddForce(throwVec * 30 + Vector3.up.normalized * 5, ForceMode.Impulse);
            }

            waitAttack = 0f;
        }
        isAttack = true;
        Invoke("AttackOut", 0.3f);
    }

    void AttackOut()
    {
        isAttack = false;
        if (cakeCnt > 0) hasCakes = true;
        else
        {
            hasCakes = false;
            Reload();
        }
    }
}
