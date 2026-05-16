using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Prefab")]
    [SerializeField] private GameObject obstaclePrefab;

    [Header("Lane X")]
    [SerializeField] private float leftLaneX = -2.5f;
    [SerializeField] private float centerLaneX = 0f;
    [SerializeField] private float rightLaneX = 2.5f;

    [Header("Spawn Times")]
    [SerializeField] private float[] spawnTimes = { 15f, 30f, 45f };

    private int spawnIndex = 0;
    private float elapsedTime = 0f;

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        if (spawnIndex < spawnTimes.Length &&
            elapsedTime >= spawnTimes[spawnIndex])
        {
            SpawnObstacle();
            spawnIndex++;
        }
    }

    private void SpawnObstacle()
    {
        if (obstaclePrefab == null) return;

        float[] lanes =
        {
            leftLaneX,
            centerLaneX,
            rightLaneX
        };

        float selectedX = lanes[Random.Range(0, lanes.Length)];

        Vector3 spawnPos = transform.position;
        spawnPos.x = selectedX;

        Instantiate(
            obstaclePrefab,
            spawnPos,
            Quaternion.identity
        );
    }
}