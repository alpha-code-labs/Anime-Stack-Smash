using UnityEngine;

public class RotateShape : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Base speed of rotation.")]
    public float rotationSpeed = 100f;

    [Tooltip("If true, randomize clockwise or counter-clockwise rotation.")]
    public bool useRandomDirection = false;

    private float direction = 1f; // +1 for clockwise, -1 for counter-clockwise

    void Start()
    {
        if (useRandomDirection)
        {
            // Randomly pick direction: 50% chance clockwise, 50% chance counter-clockwise
            direction = Random.value > 0.5f ? 1f : -1f;
        }
        else
        {
            // Default direction: always clockwise (or you can choose -1f for always counter-clockwise)
            direction = 1f;
        }
    }

    void Update()
    {
        // Apply rotation in the chosen direction
        transform.Rotate(0, direction * rotationSpeed * Time.deltaTime, 0);
    }
}
