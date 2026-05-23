using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("HP 설정")]
    public int maxHP = 200;             // 보스 최대 체력 (필요하면 조절)
    private int currentHP;

    [Header("데미지 감소 계수")]
    [Range(0f, 1f)]
    public float damageMultiplier = 0.5f;


    [Header("체력바 UI")]
    public HealthBarUI healthBarUI;

    void Start()
    {
        // 시작할 때 현재 HP를 최대로 맞춰줌
        currentHP = maxHP;

        // 체력바에도 초기값 적용
        if (healthBarUI != null)
            healthBarUI.SetMaxHP(maxHP);
    }

    public void TakeDamage(int amount)
    {
        // 들어온 데미지에 보스용 계수 적용
        float scaled = amount * damageMultiplier;

        // 최소 1은 깎이게
        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(scaled));

        currentHP -= finalDamage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (healthBarUI != null)
            healthBarUI.SetHP(currentHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (healthBarUI != null)
            healthBarUI.SetHP(currentHP);
    }

    private void Die()
    {
        // TODO: 보스 사망 연출 / 애니메이션 / 보상 처리 등
        // 예시: Destroy(gameObject);
    }
}
