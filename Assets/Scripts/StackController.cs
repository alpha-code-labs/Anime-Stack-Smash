using System.Collections;
using UnityEngine;

public class StackController : MonoBehaviour
{
    private PlatformUpMover[] platformUpMovers;

    private void Awake()
    {
        // Populate the array with all PlatformUpMover components in this object's children.
        platformUpMovers = GetComponentsInChildren<PlatformUpMover>();

        if (platformUpMovers == null || platformUpMovers.Length == 0)
        {
            Debug.LogWarning("No PlatformUpMover components found in children of " + gameObject.name);
        }
    }

    public void ShatterAllPart()
    {
        if (transform.parent != null)
        {
            transform.parent = null;
        }
        foreach (PlatformUpMover mover in platformUpMovers)
        {
            mover.Shatter();
        }
        StartCoroutine(RemoveAllPart());
    }

    IEnumerator RemoveAllPart()
    {
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }
}
