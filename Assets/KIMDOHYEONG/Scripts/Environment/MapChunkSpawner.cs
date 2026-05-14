using UnityEngine;

public class MapChunkSpawner : MonoBehaviour
{
    [SerializeField] private GameObject mapChunkPrefab;
    [SerializeField] private MapChunk currentChunk;

    private bool hasSpawned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasSpawned) return;
        if (!other.CompareTag("Player")) return;

        hasSpawned = true;

        GameObject newMap = Instantiate(mapChunkPrefab);

        MapChunk newChunk = newMap.GetComponent<MapChunk>();

        Vector3 offset = currentChunk.EndPoint.position - newChunk.StartPoint.position;
        newMap.transform.position += offset;
    }
}