using UnityEngine;

public class AllyShooter : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private AllyFormationManager allyFormationManager;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Fire Settings")]
    [SerializeField] private float fireInterval = 0.5f;

    private float fireTimer;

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
        if (projectilePrefab == null) return;
        if (firePoint == null) return;

        int count = allyFormationManager.ProjectileCount;

        int bulletsPerRow = 5;   // 한 줄당 5발
        float spacingX = 0.5f;   // 좌우 간격
        float spacingZ = 0.5f;   // 줄 간격

        for (int i = 0; i < count; i++)
        {
            int row = i / bulletsPerRow;
            int col = i % bulletsPerRow;

            // 현재 줄에 들어갈 실제 발사 개수
            int startIndex = row * bulletsPerRow;
            int bulletsInThisRow = Mathf.Min(
                bulletsPerRow,
                count - startIndex
            );

            // 중앙 정렬
            float x = (col - (bulletsInThisRow - 1) * 0.5f) * spacingX;

            // 뒤쪽 줄일수록 살짝 뒤에서 생성
            float z = -row * spacingZ;

            Vector3 spawnPos =
                firePoint.position +
                firePoint.right * x +
                firePoint.forward * z;

            Instantiate(
                projectilePrefab,
                spawnPos,
                firePoint.rotation
            );
        }
    }
}