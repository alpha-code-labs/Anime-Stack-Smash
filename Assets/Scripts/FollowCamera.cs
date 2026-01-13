using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;

    [Header("Smoothing Settings")]
    [SerializeField] private float smoothTime = 0.3f; // Time to reach target (frame-rate independent)
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -10);

    [Header("Advanced Settings")]
    [SerializeField] private bool useSmoothDamp = true; // More natural movement
    [SerializeField] private float maxSpeed = Mathf.Infinity;
    [SerializeField] private bool followY = true; // Option to disable Y-axis following

    // Private variables for SmoothDamp
    private Vector3 velocity = Vector3.zero;

    // Optional: Y-axis only following for helix-style games
    [Header("Helix Game Specific")]
    [SerializeField] private bool onlyFollowY = false; // Only follow Y axis like in helix ball

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = CalculateDesiredPosition();
        Vector3 smoothedPosition;

        if (useSmoothDamp)
        {
            // SmoothDamp provides more natural, frame-rate independent movement
            smoothedPosition = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                smoothTime,
                maxSpeed,
                Time.deltaTime
            );
        }
        else
        {
            // Frame-rate independent Lerp (alternative method)
            float smoothSpeed = 1f - Mathf.Exp(-10f * Time.deltaTime / smoothTime);
            smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        }

        transform.position = smoothedPosition;
    }

    private Vector3 CalculateDesiredPosition()
    {
        if (onlyFollowY)
        {
            // For helix-style games, only follow Y-axis
            Vector3 currentPos = transform.position;
            return new Vector3(currentPos.x, target.position.y + offset.y, currentPos.z);
        }
        else
        {
            Vector3 desiredPos = target.position + offset;

            // Option to disable Y-axis following
            if (!followY)
            {
                desiredPos.y = transform.position.y;
            }

            return desiredPos;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        // Reset velocity when changing target
        velocity = Vector3.zero;
    }

    // Method to instantly move camera to target (useful for scene transitions)
    public void SnapToTarget()
    {
        if (target != null)
        {
            transform.position = CalculateDesiredPosition();
            velocity = Vector3.zero;
        }
    }

    // Method to update camera settings at runtime
    public void UpdateCameraSettings(float newSmoothTime, Vector3 newOffset)
    {
        smoothTime = newSmoothTime;
        offset = newOffset;
    }
}