using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Randomrotation : MonoBehaviour
{
    [Tooltip("Base speed of rotation")]
    public float rotationSpeed = 100f;

    private float direction; // +1 for clockwise, -1 for counter-clockwise

    void Start()
    {
        // Randomly pick direction: 50% chance clockwise, 50% chance counter-clockwise
        direction = Random.value > 0.5f ? 1f : -1f;
    }

    void Update()
    {
        // Apply rotation in the chosen direction
        transform.Rotate(0, direction * rotationSpeed * Time.deltaTime, 0);
    }
}


