using UnityEngine;

public class PlatformController : MonoBehaviour
{
    public float rotationSpeed = 50f;
    public bool isMoving = false;
    public float movingSpeed = 2f;

    void Update()
    {
        // Rotate platform
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);

        // Move platform if enabled
        if (isMoving)
        {
            float moveX = Mathf.Sin(Time.time * movingSpeed) * 2f;
            transform.position = new Vector3(moveX, transform.position.y, transform.position.z);
        }
    }
    public void SetSafePlatform()
    {
        // Make platform safe (no colored sections)
        // Modify materials/colors as needed
    }

    public void SetDangerousPlatform(Color dangerColor, int coloredSections)
    {
        // Set up dangerous sections with specified color
        // Modify materials/colors as needed
    }
}