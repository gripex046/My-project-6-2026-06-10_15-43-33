using UnityEngine;

public class BuyTowers : MonoBehaviour
{
    [SerializeField] private GameObject[] towerPrefabs = new GameObject[2];
    [SerializeField] private int[] towerCosts = new int[2];
    [SerializeField] private Transform towersParent;

    public bool TryBuyAndPlace(int index, Vector3 worldPos)
    {
        if (index < 0 || index >= towerPrefabs.Length) return false;
        int cost = index < towerCosts.Length ? towerCosts[index] : 0;
        if (MoneyManager.Instance == null) return false;
        if (!MoneyManager.Instance.TrySpend(cost)) return false;

        GameObject prefab = towerPrefabs[index];
        if (prefab == null) return false;

        Instantiate(prefab, worldPos, Quaternion.identity, towersParent);
        return true;
    }
}
