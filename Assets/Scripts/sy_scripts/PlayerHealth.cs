using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 100;
    private int currentHP;

    public HealthBarUI healthBarUI;

    void Start()
    {
        // 처음 체력 자동 설정
        currentHP = maxHP;

        // 체력바 UI에도 초기값 적용
        if (healthBarUI != null)
            healthBarUI.SetMaxHP(maxHP);
    }

    public void TakeDamage(int amount)
    {
        currentHP -= amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (healthBarUI != null)
            healthBarUI.SetHP(currentHP);
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (healthBarUI != null)
            healthBarUI.SetHP(currentHP);
    }
}
