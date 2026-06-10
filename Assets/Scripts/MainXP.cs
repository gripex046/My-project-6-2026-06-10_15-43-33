using UnityEngine;

public class MainXP : MonoBehaviour
{
    [SerializeField] GameObject lossePanel;
    [SerializeField] private int maxXP = 100;
    public int currentXP { get; private set; }

    void Start()
    {
        currentXP = maxXP;
        Debug.Log("Player XP: " + currentXP);
    }

    public void LoseXP(int amount)
    {
        currentXP -= amount;
        if (currentXP < 0)
            currentXP = 0;
        Debug.Log("Player XP: " + currentXP);

        if (currentXP == 0)
        {
            Debug.Log("Game Over!");
            lossePanel.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyXP enemy = other.GetComponent<EnemyXP>();
            if (enemy != null)
            {
                LoseXP(enemy.ContactDamage);
                Destroy(other.gameObject);
            }
        }
    }
}
