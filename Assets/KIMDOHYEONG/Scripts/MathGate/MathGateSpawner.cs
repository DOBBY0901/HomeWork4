using UnityEngine;

public class MathGateSpawner : MonoBehaviour
{
    [Header("Gate Prefabs")]
    [SerializeField] private GameObject blueGatePrefab; // +, x
    [SerializeField] private GameObject redGatePrefab;  // -, /

    [Header("Spawn Interval")]
    [SerializeField] private float minSpawnInterval = 2f; // 최소 생성 간격
    [SerializeField] private float maxSpawnInterval = 4f; // 최대 생성 간격

    [Header("Lane X Positions")]
    [SerializeField] private float leftLaneX = -2.5f;   // 왼쪽 게이트 X
    [SerializeField] private float rightLaneX = 2.5f;   // 오른쪽 게이트 X

    [Header("Gate Value Range")]
    [SerializeField] private int minValue = 2;
    [SerializeField] private int maxValue = 5;

    private float spawnTimer = 0f;
    private float nextSpawnTime;

    private void Start()
    {
        SetNextSpawnTime();
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= nextSpawnTime)
        {
            spawnTimer = 0f;

            int pattern = Random.Range(0, 3);

            if (pattern == 0)
            {
                SpawnGate(leftLaneX);
            }
            else if (pattern == 1)
            {
                SpawnGate(rightLaneX);
            }
            else
            {
                SpawnGate(leftLaneX);
                SpawnGate(rightLaneX);
            }

            SetNextSpawnTime();
        }
    }

    // 다음 생성 시간 랜덤 결정
    private void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(
            minSpawnInterval,
            maxSpawnInterval
        );
    }

    // 게이트 1개 생성
    private void SpawnGate(float laneX)
    {
        // 이번 게이트가 파란색인지 빨간색인지 결정
        bool spawnPositiveGate = Random.value > 0.5f;

        MathGate.GateType gateType;

        if (spawnPositiveGate)
        {
            // 파란 게이트: + 또는 x
            gateType = Random.value > 0.5f
                ? MathGate.GateType.Add
                : MathGate.GateType.Multiply;
        }
        else
        {
            // 빨간 게이트: - 또는 /
            gateType = Random.value > 0.5f
                ? MathGate.GateType.Subtract
                : MathGate.GateType.Divide;
        }

        // 숫자 랜덤
        int gateValue = Random.Range(minValue, maxValue + 1);

        // 프리팹 선택
        GameObject selectedPrefab = spawnPositiveGate
            ? blueGatePrefab
            : redGatePrefab;

        // 위치 설정
        Vector3 spawnPos = transform.position;
        spawnPos.x = laneX;

        // 생성
        GameObject gateObj = Instantiate(
            selectedPrefab,
            spawnPos,
            transform.rotation
        );

        // 타입/값 초기화
        MathGate gate = gateObj.GetComponent<MathGate>();

        if (gate != null)
        {
            gate.Init(gateType, gateValue);
        }
    }
}