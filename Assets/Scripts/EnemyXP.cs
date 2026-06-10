using UnityEngine;

public class EnemyXP : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private int moneyPerKill = 10;

    public int currentHealth { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public int ContactDamage => currentHealth;

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (MoneyManager.Instance != null)
            MoneyManager.Instance.AddMoney(moneyPerKill);

        Destroy(gameObject);
    }
}
