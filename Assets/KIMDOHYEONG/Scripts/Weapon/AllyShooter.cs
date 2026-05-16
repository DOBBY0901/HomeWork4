using UnityEngine;

public class AllyShooter : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private AllyFormationManager allyFormationManager;
    [SerializeField] private Transform firePoint;

    [Header("Arrow Prefabs")]
    [SerializeField] private GameObject normalArrowPrefab;
    [SerializeField] private GameObject powerArrowPrefab;

    [Header("Fire Settings")]
    [SerializeField] private float fireInterval = 0.5f;
    [SerializeField] private int arrowsPerRow = 5;
    [SerializeField] private float spacingX = 0.5f;
    [SerializeField] private float spacingZ = 0.5f;

    private float fireTimer;
    private GameObject currentArrowPrefab;

    private void Start()
    {
        currentArrowPrefab = normalArrowPrefab;
    }

    private void Update()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            Fire();
        }
    }

    private void Fire()
    {
        if (allyFormationManager == null) return;
        if (currentArrowPrefab == null) return;
        if (firePoint == null) return;

        int count = allyFormationManager.AllyCount;

        for (int i = 0; i < count; i++)
        {
            int row = i / arrowsPerRow;
            int col = i % arrowsPerRow;

            int startIndex = row * arrowsPerRow;
            int arrowsInThisRow = Mathf.Min(arrowsPerRow, count - startIndex);

            float x = (col - (arrowsInThisRow - 1) * 0.5f) * spacingX;
            float z = -row * spacingZ;

            Vector3 spawnPos =
                firePoint.position +
                firePoint.right * x +
                firePoint.forward * z;

            Instantiate(
                currentArrowPrefab,
                spawnPos,
                firePoint.rotation
            );
        }
    }

    public void ChangeToPowerArrow()
    {
        if (powerArrowPrefab != null)
        {
            currentArrowPrefab = powerArrowPrefab;
        }
    }
}