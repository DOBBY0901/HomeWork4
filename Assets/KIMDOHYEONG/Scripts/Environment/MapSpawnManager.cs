using UnityEngine;

public class MapSpawnManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject mapPrefab; // »ý¼ºÇÒ ¸Ê ÇÁ¸®ÆÕ
    [SerializeField] private Transform spawnPoint; // ´ÙÀ½ ¸Ê »ý¼º À§Ä¡

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Entered: " + other.name);
        Instantiate(mapPrefab, spawnPoint.position,spawnPoint.rotation);
    }
}