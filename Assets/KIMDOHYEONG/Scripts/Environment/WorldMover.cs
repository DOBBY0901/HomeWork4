using UnityEngine;

public class WorldMover : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float destroyZ = 10f;

    private void Update()
    {
        transform.position += Vector3.forward * moveSpeed * Time.deltaTime;

        if (transform.position.z >= destroyZ)
        {
            Destroy(gameObject);
        }
    }
}