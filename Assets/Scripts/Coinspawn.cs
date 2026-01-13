using UnityEngine;

public class Coinspawn : MonoBehaviour
{
    [Header("Coin Settings")]
    public GameObject coinPrefab;        // Coin prefab to spawn
    public int totalCoins = 10;          // Number of coins to spawn
    public float coinYOffset = 1f;       // Height offset for coin spawning
    public float coinSpawnRadius = 1.5f; // Random placement radius in XZ plane

    void Start()
    {
        SpawnCoins();
    }

    void SpawnCoins()
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("Coin Prefab is not assigned.");
            return;
        }

        for (int i = 0; i < totalCoins; i++)
        {
            // Get the spawner's position as a base
            Vector3 spawnPos = transform.position;

            // Generate a random offset within the specified radius for X and Z
            float randomX = Random.Range(-coinSpawnRadius, coinSpawnRadius);
            float randomZ = Random.Range(-coinSpawnRadius, coinSpawnRadius);

            // Apply the random XZ offset and the Y offset
            spawnPos += new Vector3(randomX, coinYOffset, randomZ);

            // Instantiate the coin
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }
    }
}
