using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject enemyPrefab2;
    [SerializeField] private GameObject enemyPrefab3;

    [SerializeField] private Transform[] waypoints;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private int enemiesPerWave = 5;
    [SerializeField] private bool loopWaves = false;

    private float timer;
    private int currentWave = 0; 
    private int spawnedThisWave = 0;
    private bool finished = false;

    private void Update()
    {
        if (finished) return;

        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnEnemyForCurrentWave();
            timer = 0f;
        }
    }

    private void SpawnEnemyForCurrentWave()
    {
        GameObject prefabToSpawn = SelectPrefabForWave(currentWave);
        if (prefabToSpawn == null || spawnPoint == null)
            return;

        GameObject newEnemy = Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);
        EnemyMove enemyMove = newEnemy.GetComponent<EnemyMove>();
        if (enemyMove != null)
            enemyMove.Initialize(waypoints);

        spawnedThisWave++;
        if (spawnedThisWave >= enemiesPerWave)
            AdvanceWave();
    }

    private GameObject SelectPrefabForWave(int wave)
    {
        return wave switch
        {
            0 => enemyPrefab,
            1 => enemyPrefab2,
            2 => enemyPrefab3,
            3 => Random.value < 0.5f ? enemyPrefab : enemyPrefab2,
            _ => null
        };
    }

    private void AdvanceWave()
    {
        spawnedThisWave = 0;
        currentWave++;
        if (currentWave > 3)
        {
            if (loopWaves)
                currentWave = 0;
            else
                finished = true;
        }
    }
}
