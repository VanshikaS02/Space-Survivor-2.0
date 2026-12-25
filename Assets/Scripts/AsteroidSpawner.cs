using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public GameManager gameManager;

    public float spawnInterval = 2f;
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 5.5f;
    public float difficultyTime = 30f;
    private bool difficultyIncreased = false;

    void Start()
    {
        InvokeRepeating("SpawnAsteroid", 1f, spawnInterval);
    }

    void Update()
    {
        if (gameManager.hasWon || gameManager.hasLost)
        {
            return;
        }

        difficultyTime -= Time.deltaTime;

        if (difficultyTime <= 0 && !difficultyIncreased)
        {
            difficultyIncreased = true;

            CancelInvoke("SpawnAsteroid");
            InvokeRepeating("SpawnAsteroid", 0f, 0.5f);

            Debug.Log("DIFFICULTY INCREASED!");
        }
    }

    void SpawnAsteroid()
    {
        if (gameManager.hasWon || gameManager.hasLost)
        {
            return;
        }

        float randomX = Random.Range(minX, maxX);

        Vector2 spawnPosition = new Vector2(randomX, spawnY);

        Instantiate(asteroidPrefab, spawnPosition, Quaternion.identity);
    }
}