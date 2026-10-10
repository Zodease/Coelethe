using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefab")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private int enemyCount = 2;
    [SerializeField] private float spawnSpacing = 2f;

    private bool hasSpawned;

    private void Start()
    {
        if (hasSpawned)
            return;

        hasSpawned = true;
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("Enemy Prefab is not assigned!", this);
            return;
        }

        Vector3 startPosition = spawnPoint != null
            ? spawnPoint.position
            : transform.position;

        for (int i = 0; i < enemyCount; i++)
        {
            Vector3 position = startPosition +
                Vector3.right * spawnSpacing * i;

            Instantiate(enemyPrefab, position, Quaternion.identity);
        }
    }
}
