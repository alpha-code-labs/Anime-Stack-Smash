using UnityEngine;
using System.Collections;

public class PlatformUpMover : MonoBehaviour
{
    private Rigidbody rigidbody;
    private MeshRenderer meshRenderer;
    private Collider collider;
    private StackController stackController;
    private Vector3 originalScale;
    private bool isBallTouching = false;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();
        meshRenderer = GetComponent<MeshRenderer>(); // Add this line
        stackController = transform.parent.GetComponent<StackController>();

    }

    void Start()
    {
        originalScale = transform.localScale;
    }
    public void Shatter()
    {
        // Animate self scale pop
        LeanTween.scale(gameObject, transform.localScale * 1.2f, 0.1f)
                 .setEase(LeanTweenType.easeOutBack)
                 .setOnComplete(() =>
                 {
                     LeanTween.scale(gameObject, transform.localScale, 0.1f)
                              .setEase(LeanTweenType.easeInBack);
                 });

        rigidbody.isKinematic = false;
        collider.enabled = false;

        Vector3 forcePoint = transform.parent.position;
        float parentXpos = transform.parent.position.x;
        float xPos = GetComponent<Renderer>().bounds.center.x;

        Vector3 subDir = (parentXpos - xPos < 0) ? Vector3.right : Vector3.left;
        Vector3 dir = (Vector3.up * 1.5f + subDir).normalized;

        float force = Random.Range(20, 25);
        float torque = Random.Range(110, 180);

        rigidbody.AddForceAtPosition(dir * force, forcePoint, ForceMode.Impulse);
        rigidbody.velocity = Vector3.down;
    }


    public void RemoveAllchilds()
    {
        for(int i =0;i< transform.childCount; i++)
        {
            transform.GetChild(i).SetParent(null);
            i--;
        }
    }

    private void OnCollisionEnter(Collision collision)
{
    if (collision.gameObject.CompareTag("Ball")) // Or "Ball" tag if you use it
    {
        isBallTouching = true;

        // Scale up
        LeanTween.scale(gameObject, originalScale * 1.2f, 0.1f).setEase(LeanTweenType.easeOutBack);
    }
}

private void OnCollisionExit(Collision collision)
{
    if (collision.gameObject.CompareTag("Ball"))
    {
        isBallTouching = false;

        // Scale back to normal
        LeanTween.scale(gameObject, originalScale, 0.1f).setEase(LeanTweenType.easeInBack);
    }
}

}
