using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [SerializeField] private int startingMoney = 50;
    public int Money { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Money = startingMoney;
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        Debug.Log("Money: " + Money);
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0) return true;
        if (Money >= amount)
        {
            Money -= amount;
            Debug.Log("Money: " + Money);
            return true;
        }
        Debug.Log("Not enough money. Have: " + Money + ", need: " + amount);
        return false;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 20), "Money: " + Money);
    }
}
