using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShapeSpawn : MonoBehaviour
{
    public GameObject shapePrefab; // Assign your cube prefab


    public GameObject coinPrefab;  // Assign your coin prefab
    public int totalShapes = 20;   // Number of shapes to spawn
    public float shapeYOffset = 1f; // Distance between shapes
    public float coinYOffset = 0.5f; // Height of coins above shape
    public float coinSpawnRadius = 1.5f; // Random placement radius for coins
    public float baseRotationY = -30.641f;   // Starting rotation for the first shape
    public float rotationYIncrement = -7.859f; // How much each subsequent shape rotates more
    void Start()
    {
        SpawnStack();
    }

    void SpawnStack()
    {
        Vector3 spawnPosition = transform.position; // Start at spawner's position

        for (int i = 0; i < totalShapes; i++)
        {
            // Calculate this shape's Y rotation
            float currentRotationY = baseRotationY + (i * rotationYIncrement);

            // Spawn Shape with the calculated rotation
            GameObject spawnedShape = Instantiate(
                shapePrefab,
                spawnPosition,
                Quaternion.Euler(0f, currentRotationY, 0f) // Y rotation
            );

            // Randomly Position Coin on the Spawned Shape
            SpawnCoinOnShape(spawnedShape);

            // Move down for the next shape
            spawnPosition.y -= shapeYOffset;
        }
    }


    void SpawnCoinOnShape(GameObject shape)
    {
        if (coinPrefab == null) return; // Safety check

        // Get the shape's position
        Vector3 shapePosition = shape.transform.position;

        // Generate a random offset within the specified radius
        float randomX = Random.Range(-coinSpawnRadius, coinSpawnRadius);
        float randomZ = Random.Range(-coinSpawnRadius, coinSpawnRadius);

        // Set the final position above the shape
        Vector3 coinPosition = new Vector3(shapePosition.x + randomX, shapePosition.y + coinYOffset, shapePosition.z + randomZ);

        // Spawn the coin
        Instantiate(coinPrefab, coinPosition, Quaternion.identity);
    }
}
