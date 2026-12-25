using UnityEngine;

public class RepairPickupSpawner : MonoBehaviour
{
    public GameObject repairPickupPrefab;
    public GameManager gameManager;

    public float spawnInterval = 15f;
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 4.5f;

    void Start()
    {
        InvokeRepeating("SpawnRepairPickup", 10f, spawnInterval);
    }

    void SpawnRepairPickup()
    {
        if (gameManager.hasWon || gameManager.hasLost)
        {
            return;
        }

        float randomX = Random.Range(minX, maxX);
        Vector2 spawnPosition = new Vector2(randomX, spawnY);

        Instantiate(repairPickupPrefab, spawnPosition, Quaternion.identity);
    }
}