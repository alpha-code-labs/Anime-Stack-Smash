using UnityEngine;
using UnityEngine.UI;

public class FirstTimeButtonAnimator : MonoBehaviour
{
    public Button targetButton;
    public float bounceScale = 1.2f;
    public float bounceDuration = 0.4f;
    public float bounceInterval = 1.5f;

    private string firstTimeKey = "HasOpenedGame";

    private void Start()
    {
        if (targetButton == null)
        {
            Debug.LogError("❌ Button not assigned in FirstTimeButtonAnimator.");
            return;
        }

        if (!PlayerPrefs.HasKey(firstTimeKey))
        {
            // First time opening the game
            PlayerPrefs.SetInt(firstTimeKey, 1);
            PlayerPrefs.Save();

            // Start looping animation
            StartLoopingBounce();
        }
    }

    private void StartLoopingBounce()
    {
        // Optional: reset scale
        targetButton.transform.localScale = Vector3.one;

        // Looping bounce animation
        LeanTween.scale(targetButton.gameObject, Vector3.one * bounceScale, bounceDuration)
                 .setEaseOutBack()
                 .setLoopPingPong()
                 .setRepeat(-1)
                 .setDelay(bounceInterval / 2f); // slight delay before loop starts
    }
}

