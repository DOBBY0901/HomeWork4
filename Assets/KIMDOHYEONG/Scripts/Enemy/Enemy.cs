using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int maxHp = 3;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int damage = 1;


    private int currentHp;
    private Transform target;
    public int Damage => damage;

    private void Start()
    {
        currentHp = maxHp;
    }

    private void Update()
    {
        MoveToTarget();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void MoveToTarget()
    {
        if (target == null) return;

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;

        transform.position += dir.normalized * moveSpeed * Time.deltaTime;

        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;

        if (currentHp <= 0)
        {
            Destroy(gameObject);
        }
    }
}