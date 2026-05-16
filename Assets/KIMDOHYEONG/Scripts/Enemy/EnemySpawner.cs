using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameObject normalEnemyPrefab;
    [SerializeField] private GameObject tankerEnemyPrefab;
    [SerializeField] private Transform target;

    [Header("Spawn Position")]
    [SerializeField] private float minX = -5f;
    [SerializeField] private float maxX = 5f;

    [Header("Spawn Chance")]
    [Range(0f, 1f)]
    [SerializeField] private float tankerChance = 0.15f; // 15% 확률

    [Header("Difficulty")]
    [SerializeField] private float startInterval = 2f;   // 시작 스폰 간격
    [SerializeField] private float minInterval = 0.5f;   // 최소 스폰 간격
    [SerializeField] private int startSpawnCount = 1;    // 시작 스폰 수
    [SerializeField] private int maxSpawnCount = 8;      // 최대 스폰 수
    [SerializeField] private float difficultyUpTime = 10f; // 몇 초마다 난이도 증가

    private float spawnTimer;
    private float difficultyTimer;

    private float currentInterval;
    private int currentSpawnCount;

    private void Start()
    {
        currentInterval = startInterval;
        currentSpawnCount = startSpawnCount;
    }

    private void Update()
    {
        UpdateDifficulty();
        UpdateSpawn();
    }

    private void UpdateDifficulty()
    {
        difficultyTimer += Time.deltaTime;

        if (difficultyTimer >= difficultyUpTime)
        {
            difficultyTimer = 0f;

            currentSpawnCount = Mathf.Min(currentSpawnCount + 1, maxSpawnCount);
            currentInterval = Mathf.Max(currentInterval - 0.2f, minInterval);
        }
    }

    private void UpdateSpawn()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= currentInterval)
        {
            spawnTimer = 0f;
            SpawnEnemies();
        }
    }

    private void SpawnEnemies()
    {
        for (int i = 0; i < currentSpawnCount; i++)
        {
            Vector3 spawnPos = transform.position;
            spawnPos.x = Random.Range(minX, maxX);

            // 탱커 또는 일반 적 선택
            GameObject selectedPrefab;

            if (Random.value < tankerChance)
            {
                selectedPrefab = tankerEnemyPrefab;
            }
            else
            {
                selectedPrefab = normalEnemyPrefab;
            }

            // 생성
            GameObject enemyObj = Instantiate(
                selectedPrefab,
                spawnPos,
                Quaternion.identity
            );

            // 타겟 설정
            Enemy enemy = enemyObj.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.SetTarget(target);
            }
        }
    }
}