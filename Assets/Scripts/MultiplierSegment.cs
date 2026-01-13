using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Attach this to each colored segment of your circle
public class CoinRewardSegment : MonoBehaviour
{
    [Header("Random Coin Reward Settings")]
    public int minCoins = 2; // ✅ CHANGED: Minimum 2 coins
    public int maxCoins = 6; // ✅ CHANGED: Maximum 6 coins
    [SerializeField] private int[] possibleCoinValues = { 2, 3, 4, 6 }; // ✅ CHANGED: Only these values
    public bool useRandomRange = false; // ✅ CHANGED: Use predefined values instead of range

    [Header("Flying Coins Settings")]
    public GameObject coinPrefab; // Drag your coin prefab here
    public Transform coinTarget; // ✅ DRAG YOUR TARGET TRANSFORM HERE (where coins should fly to)
    public float coinFlySpeed = 5f;
    public float coinFlyDuration = 1.5f;
    public float coinSpawnRadius = 0.5f;
    public AnimationCurve coinFlyEasing;

    [Header("🔊 Audio Settings")]
    [SerializeField] private bool playAutoBreakSound = true; // Enable/disable auto-break sound
    [SerializeField] private bool playLoudAutoBreak = false; // Use loud version for dramatic effect
    [SerializeField] private float audioDelay = 0.1f; // Small delay before playing auto-break sound

    private bool hasTriggered = false; // Only trigger once per segment
    private int actualCoinsToGive = 0; // Will be set randomly when triggered

    void Start()
    {
        // If no coin prefab assigned, try to find one in the scene
        if (coinPrefab == null)
        {
            GameObject existingCoin = GameObject.FindWithTag("Coin");
            if (existingCoin != null)
            {
                coinPrefab = existingCoin;
            }
        }

        // ✅ Try to find coin target automatically if not assigned
        if (coinTarget == null)
        {
            // Look for UI coin counter or create a target point
            GameObject coinUI = GameObject.FindWithTag("CoinUI");
            if (coinUI != null)
            {
                coinTarget = coinUI.transform;
            }
            else
            {
                // Create a default target above the segment
                GameObject targetObj = new GameObject("CoinTarget");
                targetObj.transform.position = transform.position + Vector3.up * 5f;
                coinTarget = targetObj.transform;
            }
        }

        // Create default easing curve if not set
        if (coinFlyEasing == null || coinFlyEasing.keys.Length == 0)
        {
            coinFlyEasing = new AnimationCurve();
            coinFlyEasing.AddKey(0f, 0f);
            coinFlyEasing.AddKey(0.5f, 1.2f); // Peak higher than target
            coinFlyEasing.AddKey(1f, 1f);
            // Set tangents for smooth arc effect
            Keyframe[] keys = coinFlyEasing.keys;
            keys[0].outTangent = 2f;
            keys[1].inTangent = 1f;
            keys[1].outTangent = -1f;
            keys[2].inTangent = -0.5f;
            coinFlyEasing.keys = keys;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball") && !hasTriggered)
        {
            Debug.Log("🎯 Ball entered coin segment trigger!");

            // Only trigger once
            hasTriggered = true;

            // ✅ Generate random coin amount when triggered
            GenerateRandomCoinAmount();

            // ✅ NEW: Play auto-break sound FIRST when ball touches
            PlayAutoBreakSoundEffect();

            // Process coin reward (with slight delay to let sound play)
            StartCoroutine(DelayedCoinReward(0.1f));
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball") && !hasTriggered)
        {
            Debug.Log("🎯 Ball collided with coin segment!");

            // Only trigger once
            hasTriggered = true;

            // ✅ Generate random coin amount when triggered
            GenerateRandomCoinAmount();

            // ✅ NEW: Play auto-break sound FIRST when ball touches
            PlayAutoBreakSoundEffect();

            // Process coin reward (with slight delay to let sound play)
            StartCoroutine(DelayedCoinReward(0.1f));
        }
    }

    // ✅ NEW: Dedicated method to play auto-break sound when ball touches
    void PlayAutoBreakSoundEffect()
    {
        if (!playAutoBreakSound)
        {
            Debug.Log("🔇 Auto-break sound disabled for this segment");
            return;
        }

        Debug.Log("🔍 PlayAutoBreakSoundEffect() called!");

        if (AudioManager.instance != null)
        {
            if (playLoudAutoBreak)
            {
                // Use loud version for dramatic effect
                AudioManager.instance.PlayAutoBreakSFXLoud();
                Debug.Log("🔊 Playing LOUD auto-break sound!");
            }
            else
            {
                // Use normal volume
                AudioManager.instance.PlayAutoBreakSFX();
                Debug.Log("🔊 Playing auto-break sound!");
            }
        }
        else
        {
            Debug.LogWarning("❌ AudioManager instance not found!");
        }
    }

    // ✅ NEW: Delayed coin reward processing to let auto-break sound play first
    IEnumerator DelayedCoinReward(float delay)
    {
        yield return new WaitForSeconds(delay);
        ProcessCoinReward();
    }

    // ✅ Generate random coin amount based on settings
    void GenerateRandomCoinAmount()
    {
        if (useRandomRange)
        {
            // Use random range between min and max
            actualCoinsToGive = Random.Range(minCoins, maxCoins + 1);
        }
        else
        {
            // Use predefined possible values
            if (possibleCoinValues != null && possibleCoinValues.Length > 0)
            {
                int randomIndex = Random.Range(0, possibleCoinValues.Length);
                actualCoinsToGive = possibleCoinValues[randomIndex];
            }
            else
            {
                // Fallback to range if array is empty
                actualCoinsToGive = Random.Range(minCoins, maxCoins + 1);
            }
        }

        Debug.Log($"🎲 Random coin amount generated: {actualCoinsToGive}");
    }

    void ProcessCoinReward()
    {
        Debug.Log($"🪙 COIN SEGMENT HIT - Giving {actualCoinsToGive} coins!");

        // ✅ UPDATED: Play coin break sound AFTER auto-break sound
        StartCoroutine(DelayedCoinBreakSound(audioDelay));

        // Show floating text with the actual amount
        ShowCoinFeedback(actualCoinsToGive);

        // Show flying coins first
        StartCoroutine(ShowFlyingCoins());

        // Give coins immediately to UIManager (this will update the level tracking)
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateScore(actualCoinsToGive);
        }
        else
        {
            Debug.LogWarning("UIManager instance not found!");
        }

        // Break segment with slight delay so player sees the coin collection
        StartCoroutine(DelayedBreakSegment(0.5f));
    }

    // ✅ NEW: Delayed coin break sound to layer with auto-break sound
    IEnumerator DelayedCoinBreakSound(float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayCoinSegmentBreakSound();
    }

    // ✅ UPDATED: Use dedicated breaking sound method (now plays AFTER auto-break)
    void PlayCoinSegmentBreakSound()
    {
        Debug.Log("🔍 PlayCoinSegmentBreakSound() called!");

        if (AudioManager.instance != null)
        {
            // Use the dedicated coin break sound method
            AudioManager.instance.PlayCoinBreakSound();
            Debug.Log("✅ Called dedicated coin break sound method!");
        }
        else
        {
            Debug.LogWarning("❌ AudioManager instance not found!");
        }
    }

    IEnumerator DelayedBreakSegment(float delay)
    {
        yield return new WaitForSeconds(delay);
        BreakSegment();
    }

    IEnumerator ShowFlyingCoins()
    {
        if (coinPrefab == null || coinTarget == null)
        {
            Debug.LogWarning("No coin prefab or target assigned to CoinRewardSegment!");
            yield break;
        }

        // ✅ Create coins based on actualCoinsToGive (random amount)
        GameObject[] flyingCoins = new GameObject[actualCoinsToGive];

        for (int i = 0; i < actualCoinsToGive; i++)
        {
            // Create coin at segment position with slight random offset
            Vector3 spawnPos = transform.position + new Vector3(
                Random.Range(-coinSpawnRadius, coinSpawnRadius),
                0.5f, // Start slightly above the segment
                Random.Range(-coinSpawnRadius, coinSpawnRadius)
            );

            flyingCoins[i] = Instantiate(coinPrefab, spawnPos, Quaternion.identity);

            // Disable physics and colliders so they don't interfere
            Rigidbody coinRb = flyingCoins[i].GetComponent<Rigidbody>();
            if (coinRb != null) coinRb.isKinematic = true;

            Collider coinCollider = flyingCoins[i].GetComponent<Collider>();
            if (coinCollider != null) coinCollider.enabled = false;

            // ✅ Start flying animation with delay - coins fly one by one
            StartCoroutine(AnimateCoinToTarget(flyingCoins[i], i * 0.2f)); // 0.2s delay between coins
        }
    }

    // ✅ Animate coin flying to the target transform
    IEnumerator AnimateCoinToTarget(GameObject coin, float delay)
    {
        yield return new WaitForSeconds(delay);

        Vector3 startPos = coin.transform.position;
        Vector3 targetPos = coinTarget.position;

        float duration = coinFlyDuration;
        float elapsed = 0f;

        // Add spinning animation
        float spinSpeed = 720f; // Faster spin

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            // Use easing curve for smooth arc movement
            float easedProgress = coinFlyEasing.Evaluate(progress);

            // Create an arc path to the target
            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, progress);

            // Add arc height using the easing curve
            float arcHeight = coinFlyEasing.Evaluate(progress) * 2f; // 2 units high arc
            currentPos.y += arcHeight;

            coin.transform.position = currentPos;

            // Spin the coin
            coin.transform.Rotate(0, spinSpeed * Time.deltaTime, 0);

            // Scale down near the end for collection effect
            if (progress > 0.8f)
            {
                float scaleProgress = (progress - 0.8f) / 0.2f;
                float scale = Mathf.Lerp(1f, 0.2f, scaleProgress);
                coin.transform.localScale = Vector3.one * scale;
            }

            yield return null;
        }

        // ✅ Optional: Add collection effect at target
        StartCoroutine(CollectionEffect(targetPos));

        // Destroy the flying coin
        Destroy(coin);
    }

    // ✅ Optional collection effect when coin reaches target
    IEnumerator CollectionEffect(Vector3 position)
    {
        // Create a small particle effect or scale pop at the target
        GameObject effect = new GameObject("CoinCollectEffect");
        effect.transform.position = position;

        // Simple scale pop effect
        effect.transform.localScale = Vector3.zero;

        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            // Scale up then down
            float scale = Mathf.Sin(progress * Mathf.PI) * 1.5f;
            effect.transform.localScale = Vector3.one * scale;

            yield return null;
        }

        Destroy(effect);
    }

    void BreakSegment()
    {
        // Make it work like regular tile breaking in Stack Ball
        // Add physics for falling
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();

        // Set physics properties similar to regular tiles
        rb.mass = 0.5f;
        rb.drag = 0.5f;
        rb.angularDrag = 0.5f;

        // Small downward force to start falling
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);

        // Add slight random rotation for realistic fall
        rb.AddTorque(new Vector3(
            Random.Range(-50f, 50f),
            Random.Range(-50f, 50f),
            Random.Range(-50f, 50f)
        ));

        // Optional: Change layer to avoid further collisions
        gameObject.layer = LayerMask.NameToLayer("Default");

        // Destroy after falling out of view
        Destroy(gameObject, 5f);
    }

    void ShowCoinFeedback(int coins)
    {
        // ✅ Show floating text with actual random coin amount
        ShowFloatingCoinTextUI(coins);

        // Also flash the score UI briefly
        if (UIManager.instance != null && UIManager.instance.scoreText != null)
        {
            StartCoroutine(FlashScoreUI(coins));
        }
    }

    // ✅ UI-based floating text that never appears backwards
    void ShowFloatingCoinTextUI(int coins)
    {
        // Find the canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("No Canvas found for floating text!");
            return;
        }

        // Create floating text object as UI element
        GameObject floatingText = new GameObject("FloatingCoinText");
        floatingText.transform.SetParent(canvas.transform, false);

        // Add text component (UI version)
        TextMeshProUGUI textMesh = floatingText.AddComponent<TextMeshProUGUI>();
        textMesh.text = $"+{coins} coins!";
        textMesh.fontSize = 48; // UI font size
        textMesh.color = GetColorBasedOnAmount(coins); // ✅ Color based on coin amount
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.fontStyle = FontStyles.Bold;

        // ✅ Set proper UI properties
        textMesh.raycastTarget = false; // Don't block UI interactions

        // Add outline for better visibility
        Outline outline = floatingText.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2, 2);

        // Get RectTransform and set size
        RectTransform rectTransform = textMesh.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(300, 80);

        // ✅ Convert world position to screen position
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            Vector3 worldPos = transform.position + Vector3.up * 2f;
            Vector3 screenPos = mainCamera.WorldToScreenPoint(worldPos);
            rectTransform.position = screenPos;
        }
        else
        {
            // Fallback position if no main camera
            rectTransform.anchoredPosition = Vector2.zero;
        }

        // Set initial scale
        floatingText.transform.localScale = Vector3.zero;

        // ✅ Better animation sequence - scale based on coin amount
        float targetScale = Mathf.Clamp(1f + (coins * 0.1f), 1f, 2f); // Bigger text for more coins

        // Scale up with bounce
        LeanTween.scale(floatingText, Vector3.one * targetScale, 0.3f)
                 .setEase(LeanTweenType.easeOutBack)
                 .setOnComplete(() => {
                     // Scale back to normal
                     LeanTween.scale(floatingText, Vector3.one, 0.2f)
                              .setEase(LeanTweenType.easeInOutQuad);
                 });

        // Move up smoothly
        Vector2 startPos = rectTransform.anchoredPosition;
        LeanTween.value(floatingText, 0f, 150f, 2f)
                 .setEase(LeanTweenType.easeOutQuart)
                 .setOnUpdate((float yOffset) => {
                     if (rectTransform != null)
                     {
                         rectTransform.anchoredPosition = new Vector2(startPos.x, startPos.y + yOffset);
                     }
                 });

        // Fade out after delay
        LeanTween.delayedCall(1.5f, () => {
            if (textMesh != null)
            {
                LeanTween.alpha(rectTransform, 0f, 0.5f)
                         .setOnComplete(() => {
                             if (floatingText != null)
                                 Destroy(floatingText);
                         });
            }
        });
    }

    // ✅ Get color based on coin amount for visual feedback
    Color GetColorBasedOnAmount(int coins)
    {
        if (coins >= 8)
            return Color.magenta;      // Rare/Epic coins
        else if (coins >= 6)
            return Color.cyan;         // High value coins
        else if (coins >= 4)
            return Color.green;        // Medium value coins
        else if (coins >= 2)
            return Color.yellow;       // Low value coins
        else
            return Color.white;        // Single coins
    }

    IEnumerator FlashScoreUI(int coins)
    {
        // Flash the score UI to show the coin collection
        TextMeshProUGUI scoreText = UIManager.instance.scoreText;
        if (scoreText == null) yield break;

        Color originalColor = scoreText.color;
        Vector3 originalScale = scoreText.transform.localScale;

        // ✅ Flash intensity based on coin amount
        int flashCount = Mathf.Clamp(coins / 2, 1, 5); // More flashes for more coins
        Color flashColor = GetColorBasedOnAmount(coins);

        // Quick flash effect with scale
        for (int i = 0; i < flashCount; i++)
        {
            // Flash with coin-based color and scale up
            scoreText.color = flashColor;
            LeanTween.scale(scoreText.gameObject, originalScale * (1f + coins * 0.02f), 0.1f);
            yield return new WaitForSeconds(0.1f);

            // Back to normal
            scoreText.color = originalColor;
            LeanTween.scale(scoreText.gameObject, originalScale, 0.1f);
            yield return new WaitForSeconds(0.1f);
        }
    }

    // Call this when starting a new level to reset all segments
    public static void ResetAllSegments()
    {
        CoinRewardSegment[] allSegments = FindObjectsOfType<CoinRewardSegment>();
        foreach (CoinRewardSegment segment in allSegments)
        {
            segment.hasTriggered = false;
            segment.actualCoinsToGive = 0; // Reset the random amount
        }

        Debug.Log($"🔄 Reset {allSegments.Length} coin reward segments");
    }

    // ✅ Public method to preview what coins this segment would give (for testing)
    [ContextMenu("Preview Random Coins")]
    public void PreviewRandomCoins()
    {
        GenerateRandomCoinAmount();
        Debug.Log($"🎲 This segment would give: {actualCoinsToGive} coins");
    }

    // ✅ NEW: Test methods for audio (right-click in inspector)
    [ContextMenu("Test Auto-Break Sound")]
    public void TestAutoBreakSound()
    {
        Debug.Log("🧪 Testing auto-break sound...");
        PlayAutoBreakSoundEffect();
    }

    [ContextMenu("Test Coin Break Sound")]
    public void TestCoinBreakSound()
    {
        Debug.Log("🧪 Testing coin break sound...");
        PlayCoinSegmentBreakSound();
    }

    [ContextMenu("Test Both Sounds")]
    public void TestBothSounds()
    {
        Debug.Log("🧪 Testing both sounds in sequence...");
        PlayAutoBreakSoundEffect();
        StartCoroutine(DelayedCoinBreakSound(0.2f));
    }
}