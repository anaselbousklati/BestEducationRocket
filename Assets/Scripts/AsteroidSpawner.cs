using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public GameObject collectiblePrefab;

    public float asteroidSpawnRate = 1.5f;
    public float collectibleSpawnRate = 2.5f;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();

        InvokeRepeating(nameof(SpawnAsteroid), 1f, asteroidSpawnRate);
        InvokeRepeating(nameof(SpawnCollectible), 1.5f, collectibleSpawnRate);
    }

    void SpawnAsteroid()
    {
        if (gameManager != null && !gameManager.gameIsRunning) return;

        float cameraX = Camera.main.transform.position.x;
        float cameraY = Camera.main.transform.position.y;

        float randomX = Random.Range(cameraX - 8f, cameraX + 8f);
        Vector3 spawnPos = new Vector3(randomX, cameraY + 7f, 0f);

        GameObject asteroid = Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);

        AsteroidMovement move = asteroid.GetComponent<AsteroidMovement>();
        if (move != null && gameManager != null)
        {
            move.speed = 4f + gameManager.difficultyBonus;
        }
    }

    void SpawnCollectible()
    {
        if (gameManager != null && !gameManager.gameIsRunning) return;

        float cameraX = Camera.main.transform.position.x;
        float cameraY = Camera.main.transform.position.y;

        float randomX = Random.Range(cameraX - 8f, cameraX + 8f);
        Vector3 spawnPos = new Vector3(randomX, cameraY + 7f, 0f);

        Instantiate(collectiblePrefab, spawnPos, Quaternion.identity);
    }
}
