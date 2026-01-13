using TMPro;
using UnityEngine;
using UnityEngine.UI; // Only needed if you are displaying the timer using a UI Text or TextMeshProUGUI

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float totalTime = 60f; // 60 seconds total

    [Header("UI References")]
    // If you use TextMeshPro, replace 'Text' with 'TextMeshProUGUI' (and import TMPro namespace).
    public TextMeshProUGUI timerText;

    private float remainingTime;
    private bool isTimerRunning = false;

    void Start()
    {
        // Initialize remaining time with the total time
        remainingTime = totalTime;
        // Start the timer
        isTimerRunning = true;
    }

    void Update()
    {
        if (isTimerRunning)
        {
            // Decrease remaining time by the time elapsed since last frame
            remainingTime -= Time.deltaTime;

            if (remainingTime <= 0f)
            {
                // Clamp the time to zero and stop the timer
                remainingTime = 0f;
                isTimerRunning = false;

                // You could trigger a "time's up" event here, e.g.:
                // GameOver();
            }

            UpdateTimerText(remainingTime);
        }
    }

    // Updates the displayed time in mm:ss format
    void UpdateTimerText(float timeToDisplay)
    {
        // Convert remaining time to an integer (flooring by default)
        int seconds = Mathf.FloorToInt(timeToDisplay);

        // Display only the seconds as an integer (e.g., "60", "59", "58"...)
        timerText.text = seconds.ToString();
    }

    // Example method if you need to manually start/resume the timer
    public void StartTimer()
    {
        isTimerRunning = true;
    }

    // Example method if you need to stop/pause the timer
    public void StopTimer()
    {
        isTimerRunning = false;
    }
}
