using UnityEngine;
using System.Collections;

public class AutoBreakMultiplier : MonoBehaviour
{
    [Header("Break Settings")]
    public float forceMin = 20f;
    public float forceMax = 25f;
    public float torqueMin = 110f;
    public float torqueMax = 180f;

    private Rigidbody rb;
    private Collider col;
    private MeshRenderer meshRenderer;
    private Vector3 originalScale;
    private static bool hasTriggered = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        meshRenderer = GetComponent<MeshRenderer>();

        // Since your rigidbody is not kinematic, we need to constrain it initially
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    void Start()
    {
        originalScale = transform.localScale;
        hasTriggered = false;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"OnTriggerEnter: {gameObject.name} triggered by {other.name} (Tag: {other.tag})");

        if (other.CompareTag("Ball") && !hasTriggered)
        {
            hasTriggered = true;

            Debug.Log($"Ball hit {gameObject.name}! Breaking all segments! No bonus coins.");

            // ✅ NEW: Play auto-break sound effect
            PlayAutoBreakSound();

            // Break all segments
            BreakAllSegments();
        }
    }

    // ✅ NEW: Play sound effect for auto-break
    void PlayAutoBreakSound()
    {
        if (AudioManager.instance != null)
        {
            // Use the existing stackbreak sound or add a new one
            AudioManager.instance.Stackbreak(AudioManager.instance.stackbreak);
            Debug.Log("🔊 Auto-break sound played!");
        }
        else
        {
            Debug.LogWarning("AudioManager instance not found!");
        }
    }

    void BreakAllSegments()
    {
        // Find ALL segments by tag "good" instead of hardcoded names
        GameObject[] segments = GameObject.FindGameObjectsWithTag("good");

        if (segments.Length == 0)
        {
            Debug.LogWarning("No segments found with tag 'good'!");
            return;
        }

        Debug.Log($"Found {segments.Length} segments with tag 'good'");

        foreach (GameObject segment in segments)
        {
            AutoBreakMultiplier segmentScript = segment.GetComponent<AutoBreakMultiplier>();
            if (segmentScript != null)
            {
                segmentScript.Shatter();
            }
        }
    }

    public void Shatter()
    {
        // Animate scale pop (just like PlatformUpMover)
        LeanTween.scale(gameObject, transform.localScale * 1.2f, 0.1f)
                 .setEase(LeanTweenType.easeOutBack)
                 .setOnComplete(() =>
                 {
                     LeanTween.scale(gameObject, transform.localScale, 0.1f)
                              .setEase(LeanTweenType.easeInBack);
                 });

        // Remove all constraints to allow physics
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.None;
        }

        // Turn off trigger so it becomes solid while falling
        if (col != null)
        {
            col.isTrigger = false;
        }

        // Calculate force direction (from parent or center)
        Vector3 forcePoint = transform.parent != null ? transform.parent.position : transform.position;
        float parentXpos = transform.parent != null ? transform.parent.position.x : 0f;
        float xPos = GetComponent<Renderer>().bounds.center.x;

        Vector3 subDir = (parentXpos - xPos < 0) ? Vector3.right : Vector3.left;
        Vector3 dir = (Vector3.up * 1.5f + subDir).normalized;

        // Apply forces (same as PlatformUpMover)
        float force = Random.Range(forceMin, forceMax);
        float torque = Random.Range(torqueMin, torqueMax);

        rb.AddForceAtPosition(dir * force, forcePoint, ForceMode.Impulse);
        rb.velocity = Vector3.down;

        // Add torque for rotation
        rb.AddTorque(Random.insideUnitSphere * torque);

        // Remove children if any
        RemoveAllChildren();

        // Destroy after delay
        Destroy(gameObject, 5f);
    }

    public void RemoveAllChildren()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).SetParent(null);
            i--;
        }
    }

    // Optional: Add scale animation on ball touch (like PlatformUpMover)
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball") && !hasTriggered)
        {
            // Scale up on touch
            LeanTween.scale(gameObject, originalScale * 1.2f, 0.1f).setEase(LeanTweenType.easeOutBack);

            // Then trigger the break
            OnTriggerEnter(collision.collider);
        }
    }
}

// ✅ UPDATED: Simple version with sound effects
public class SimpleAutoBreak : MonoBehaviour
{
    private static bool used = false;

    void Start()
    {
        used = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball") && !used)
        {
            used = true;

            Debug.Log($"🎯 Auto-break triggered! Breaking all segments (no bonus coins)");

            // ✅ NEW: Play auto-break sound effect
            PlayAutoBreakSound();

            // Break all segments with tag "good"
            GameObject[] segments = GameObject.FindGameObjectsWithTag("good");

            Debug.Log($"Breaking {segments.Length} segments with tag 'good'");

            foreach (GameObject seg in segments)
            {
                if (seg != null)
                {
                    // Get rigidbody
                    Rigidbody rb = seg.GetComponent<Rigidbody>();

                    // Remove constraints
                    if (rb != null)
                    {
                        rb.constraints = RigidbodyConstraints.None;
                    }

                    // Turn off trigger
                    Collider col = seg.GetComponent<Collider>();
                    if (col != null)
                    {
                        col.isTrigger = false;
                    }

                    // Apply downward force
                    if (rb != null)
                    {
                        rb.velocity = Vector3.down * 5f;
                        rb.AddTorque(Random.insideUnitSphere * 100f);
                    }

                    Destroy(seg, 5f);
                }
            }
        }
    }

    // ✅ NEW: Play sound effect for auto-break
    void PlayAutoBreakSound()
    {
        if (AudioManager.instance != null)
        {
            // Use the existing stackbreak sound
            AudioManager.instance.Stackbreak(AudioManager.instance.stackbreak);
            Debug.Log("🔊 Simple auto-break sound played!");
        }
        else
        {
            Debug.LogWarning("AudioManager instance not found!");
        }
    }
}