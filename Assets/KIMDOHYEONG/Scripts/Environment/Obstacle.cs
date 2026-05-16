using UnityEngine;
using TMPro;

public class Obstacle : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] private int maxHp = 10;
    [SerializeField] private TMP_Text hpText;

    [Header("Move")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float destroyZ = 10f;

    [Header("Preview Item")]
    [SerializeField] private Transform previewPoint;
    [SerializeField] private GameObject previewItemPrefab;

    private int currentHp;

    private void Start()
    {
        currentHp = maxHp;
        SpawnPreviewItem();
        UpdateHpText();
    }

    private void Update()
    {
        transform.position += Vector3.forward * moveSpeed * Time.deltaTime;

        if (transform.position.z >= destroyZ)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Max(0, currentHp);

        UpdateHpText();

        if (currentHp <= 0)
        {
            BreakObstacle();
        }
    }

    private void BreakObstacle()
    {
        AllyShooter shooter = FindFirstObjectByType<AllyShooter>();

        if (shooter != null)
        {
            shooter.ChangeToPowerArrow();
        }

        Destroy(gameObject);
    }

    private void SpawnPreviewItem()
    {
        if (previewPoint == null) return;
        if (previewItemPrefab == null) return;

        Instantiate(previewItemPrefab, previewPoint.position, previewPoint.rotation, previewPoint);
    }

    private void UpdateHpText()
    {
        if (hpText == null) return;
        hpText.text = currentHp.ToString();
    }
}