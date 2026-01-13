using UnityEngine;
using TMPro;

public class TutorialHandBreakGesture : MonoBehaviour
{
    [Header("References")]
    public RectTransform handImage;
    public GameObject tutorialPanel;
    public GameObject tileCrackImage;
    public GameObject pressToBreakImage;



    [Header("Animation Settings")]
    public float pressDistance = 60f;
    public float pressDuration = 0.15f;
    public float glowScale = 1.15f;
    public float glowDuration = 0.1f;
    public float releaseDuration = 0.15f;
    public float delayBetweenGestures = 0.5f;

    private Vector2 originalPosition;
    private bool tutorialActive = true;

    void Start()
    {
        if (handImage == null)
        {
            Debug.LogError("HandImage not assigned!");
            return;
        }

        originalPosition = handImage.anchoredPosition;
        PlayGesture();
    }

    void Update()
    {
        if (tutorialActive && Input.GetMouseButtonDown(0))
        {
            EndTutorial();
        }
    }

    void PlayGesture()
    {
        // 1. Move hand down
        LeanTween.moveY(handImage, originalPosition.y - pressDistance, pressDuration)
            .setEase(LeanTweenType.easeOutQuad)
            .setOnComplete(() =>
            {
                // 2. Show tile crack
                if (tileCrackImage != null) tileCrackImage.SetActive(true);

                // 3. Screen shake
                ScreenShake();

                // 4. Glow scale punch
                LeanTween.scale(handImage, Vector3.one * glowScale, glowDuration)
                    .setEasePunch();

              
                ShowPressToBreakImage();


                // 6. Release
                LeanTween.scale(handImage, Vector3.one, 0.1f);
                LeanTween.moveY(handImage, originalPosition.y, releaseDuration)
                    .setDelay(0.05f)
                    .setEase(LeanTweenType.easeInOutQuad)
                    .setOnComplete(() =>
                    {
                        if (tileCrackImage != null) tileCrackImage.SetActive(false);

                        if (tutorialActive)
                            Invoke(nameof(PlayGesture), delayBetweenGestures);
                    });
            });
    }

    void ScreenShake()
    {
        RectTransform canvasRect = handImage.root as RectTransform;
        Vector3 originalPos = canvasRect.anchoredPosition;

        Vector3 shakeOffset = (Vector3)(Random.insideUnitCircle * 10f);
        LeanTween.move(canvasRect, originalPos + shakeOffset, 0.05f)
            .setEasePunch()
            .setOnComplete(() => canvasRect.anchoredPosition = originalPos);
    }


    void ShowPressToBreakImage()
    {
        if (pressToBreakImage == null) return;

        pressToBreakImage.transform.localScale = Vector3.zero;
        pressToBreakImage.SetActive(true);

        LeanTween.scale(pressToBreakImage, Vector3.one, 0.25f)
            .setEaseOutBack();

        LeanTween.scale(pressToBreakImage, Vector3.zero, 0.2f)
            .setDelay(0.4f)
            .setEaseInBack()
            .setOnComplete(() =>
            {
                pressToBreakImage.SetActive(false);
            });
    }


    public void EndTutorial()
    {
        tutorialActive = false;
        LeanTween.cancelAll();

        if (handImage != null)
        {
            handImage.anchoredPosition = originalPosition;
            handImage.localScale = Vector3.one;
        }

        if (tileCrackImage != null)
            tileCrackImage.SetActive(false);

        if (pressToBreakImage != null)
            pressToBreakImage.SetActive(false);


        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }
}
