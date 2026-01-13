using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ButtonAnimatorBinder : MonoBehaviour
{
    public float scaleAmount = 1.1f;
    public float animationDuration = 0.1f;
    public float clickDelay = 0.2f;
    public AudioClip clickSound;

    private AudioSource audioSource;
    private Dictionary<Transform, Coroutine> runningAnimations = new();
    private Dictionary<Transform, Vector3> originalScales = new();


    void Awake()
    {

        // Setup persistent audio source
        GameObject audioGO = new GameObject("UIAudio");
        audioSource = audioGO.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        DontDestroyOnLoad(audioGO);

        // Attach to all buttons
        Button[] buttons = FindObjectsOfType<Button>(true);

        foreach (var btn in buttons)
        {
            originalScales[btn.transform] = btn.transform.localScale;

            var originalEvents = btn.onClick;
            btn.onClick = new Button.ButtonClickedEvent();

            btn.onClick.AddListener(() =>
            {
                if (runningAnimations.TryGetValue(btn.transform, out Coroutine running))
                {
                    StopCoroutine(running);
                }

                Coroutine newAnim = StartCoroutine(PlayAnimationAndInvoke(btn.transform, originalEvents));
                runningAnimations[btn.transform] = newAnim;
            });
        }



    }

    IEnumerator PlayAnimationAndInvoke(Transform btnTransform, UnityEngine.Events.UnityEvent actionToInvoke)
    {
        Vector3 originalScale = originalScales[btnTransform];
        Vector3 targetScale = originalScale * scaleAmount;

        float t = 0f;
        while (t < animationDuration)
        {
            btnTransform.localScale = Vector3.Lerp(originalScale, targetScale, t / animationDuration);
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        t = 0f;
        while (t < animationDuration)
        {
            btnTransform.localScale = Vector3.Lerp(targetScale, originalScale, t / animationDuration);
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        btnTransform.localScale = originalScale;

        if (clickSound && audioSource != null)
        {
            audioSource.PlayOneShot(clickSound);
        }

        yield return new WaitForSecondsRealtime(clickDelay);

        actionToInvoke.Invoke();

        runningAnimations.Remove(btnTransform);
    }

}
