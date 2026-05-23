using UnityEngine;
using UnityEngine.AI;

public class Boss : MonoBehaviour
{
    [Header("HP Settings")]
    public int maxHP = 300;
    public float damageMultiplier = 0.5f;
    int currentHP;
    public HealthBarUI bossHPBar;

    [Header("Player & Movement")]
    public float chaseRange = 25f;
    public float attackRange = 3f;
    public float chaseSpeed = 3.5f;
    public float wanderSpeed = 2f;

    [Header("Attack Settings")]
    public int baseAttackDamage = 20;
    public float attackCooldown = 2f;
    public bool useAreaAttack = false;
    public float skillRadius = 4f;

    [Header("Phase Settings")]
    public float phase2Threshold = 0.7f;
    public float phase3Threshold = 0.4f;
    public float phase2AttackCooldownMultiplier = 0.8f;
    public float phase3AttackCooldownMultiplier = 0.6f;
    public float phase2SpeedBonus = 1f;
    public float phase3SpeedBonus = 1.5f;
    public int phase3ExtraDamage = 10;

    [Header("Wander Settings")]
    public bool enableWander = true;
    public float wanderRadius = 10f;
    public float wanderInterval = 5f;

    [Header("Drop Item")]
    public GameObject keyPrefab;

    [Header("Animator Parameters")]
    public string walkParam = "isWalk";
    public string attackTrigger = "doAttack";
    public string dieTrigger = "doDie";
    public string hitTrigger = "doHit";

    Transform playerTransform;
    NavMeshAgent agent;
    Animator anim;
    bool isDead;
    bool isPhase2;
    bool isPhase3;
    float attackTimer;
    Vector3 wanderOrigin;
    float wanderTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        Player player = FindObjectOfType<Player>();
        if (player != null)
            playerTransform = player.transform;

        wanderOrigin = transform.position;
    }

    void Start()
    {
        currentHP = maxHP;

        if (agent != null)
        {
            agent.speed = chaseSpeed;
            agent.isStopped = false;
        }

        if (bossHPBar != null)
        {
            bossHPBar.SetMaxHP(maxHP);
            bossHPBar.SetHP(currentHP);
        }
    }

    void Update()
    {
        if (isDead) return;
        if (playerTransform == null || agent == null) return;

        attackTimer += Time.deltaTime;
        wanderTimer += Time.deltaTime;

        float dist = Vector3.Distance(transform.position, playerTransform.position);

        if (dist <= attackRange)
        {
            agent.isStopped = true;
            if (anim != null)
                anim.SetBool(walkParam, false);

            Vector3 look = playerTransform.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(look);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 5f);
            }

            if (attackTimer >= attackCooldown)
            {
                attackTimer = 0f;
                if (anim != null)
                {
                    anim.SetTrigger(attackTrigger);
                    OnAttackHit();
                }
                    

            }
        }
        else if (dist <= chaseRange)
        {
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            agent.SetDestination(playerTransform.position);

            if (anim != null)
                anim.SetBool(walkParam, true);

            Vector3 look = playerTransform.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(look);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 5f);
            }
        }
        else
        {
            if (enableWander)
                HandleWander();
            else
            {
                agent.isStopped = true;
                if (anim != null)
                    anim.SetBool(walkParam, false);
            }
        }
    }

    void HandleWander()
    {
        if (agent == null) return;

        if (wanderTimer >= wanderInterval || agent.remainingDistance <= agent.stoppingDistance)
        {
            Vector3 randomDir = Random.insideUnitSphere * wanderRadius;
            randomDir.y = 0f;
            Vector3 targetPos = wanderOrigin + randomDir;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(targetPos, out hit, 2f, NavMesh.AllAreas))
            {
                agent.isStopped = false;
                agent.speed = wanderSpeed;
                agent.SetDestination(hit.position);

                if (anim != null)
                    anim.SetBool(walkParam, true);
            }

            wanderTimer = 0f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cake"))
        {
            int rawDamage = Random.Range(20, 40);
            float scaled = rawDamage * damageMultiplier;
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(scaled));
            TakeDamage(finalDamage);
        }
    }


    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHP -= amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (bossHPBar != null)
            bossHPBar.SetHP(currentHP);

        float hpRate = (float)currentHP / maxHP;

        if (!isPhase2 && hpRate <= phase2Threshold)
            EnterPhase2();

        if (!isPhase3 && hpRate <= phase3Threshold)
            EnterPhase3();

        if (currentHP > 0 && anim != null && !string.IsNullOrEmpty(hitTrigger))
            anim.SetTrigger(hitTrigger);

        if (currentHP <= 0)
            Die();
    }

    void EnterPhase2()
    {
        isPhase2 = true;
        attackCooldown *= phase2AttackCooldownMultiplier;
        chaseSpeed += phase2SpeedBonus;
        wanderSpeed += phase2SpeedBonus;

        if (agent != null)
            agent.speed = chaseSpeed;
    }

    void EnterPhase3()
    {
        isPhase3 = true;
        attackCooldown *= phase3AttackCooldownMultiplier;
        baseAttackDamage += phase3ExtraDamage;
        chaseSpeed += phase3SpeedBonus;
        wanderSpeed += phase3SpeedBonus;

        if (agent != null)
            agent.speed = chaseSpeed;
    }

    public void OnAttackHit()
    {
        if (isDead) return;

        if (useAreaAttack)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, skillRadius);
            foreach (Collider hit in hits)
            {
                Player player = hit.GetComponent<Player>();
                if (player != null)
                    ApplyDamageToPlayer(player);
            }
        }
        else
        {
            if (playerTransform == null) return;

            float dist = Vector3.Distance(transform.position, playerTransform.position);
            if (dist <= attackRange + 0.5f)
            {
                Player player = playerTransform.GetComponent<Player>();
                if (player != null)
                    ApplyDamageToPlayer(player);
            }
        }
    }

    void ApplyDamageToPlayer(Player player)
    {
        int damage = baseAttackDamage;
        if (isPhase3)
            damage += phase3ExtraDamage;

        player.hp -= damage;
        if (player.hp < 0)
            player.hp = 0;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        gameObject.layer = 9;

        if (anim != null && !string.IsNullOrEmpty(dieTrigger))
            anim.SetTrigger(dieTrigger);

        if (keyPrefab != null)
            Instantiate(keyPrefab, transform.position + new Vector3(0, 5, 0), Quaternion.identity);

        Destroy(gameObject, 5f);
    }
}
