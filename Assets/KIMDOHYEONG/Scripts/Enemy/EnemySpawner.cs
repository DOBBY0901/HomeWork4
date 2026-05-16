using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform target;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private int spawnCount = 3;
    [SerializeField] private float minX = -5f;
    [SerializeField] private float maxX = 5f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemies();
        }
    }

    private void SpawnEnemies()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPos = transform.position;
            spawnPos.x = Random.Range(minX, maxX);

            GameObject enemyObj = Instantiate(
                enemyPrefab,
                spawnPos,
                Quaternion.identity
            );

            Enemy enemy = enemyObj.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.SetTarget(target);
            }
        }
    }
}