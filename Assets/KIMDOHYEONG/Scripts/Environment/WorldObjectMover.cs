using UnityEngine;

public class WorldObjectMover : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Loop")]
    [SerializeField] private float resetZ = 10f;     // 여기까지 오면
    [SerializeField] private float spawnZ = -60f;    // 다시 여기로 보냄

 
    private void Update()
    {
        transform.position += Vector3.forward * moveSpeed * Time.deltaTime;

        if (transform.position.z >= resetZ)
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        Vector3 pos = transform.position;

        pos.z = spawnZ;

        transform.position = pos;
    }
}