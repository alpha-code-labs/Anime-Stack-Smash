using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Loading : MonoBehaviour
{
    public Slider slider;
    public TMP_Text loadingText;
    public float delay = 1.5f; // Delay after 100% to show completion
    public float fillSpeed = 2f; // Speed for smooth progress

    private int level;

    void Start()
    {
        level = GameManager.instance.currentLevel;
        if(level >203)
        {
            level = 2;
        }
        Debug.Log("loading ..." + level);
        StartCoroutine(LoadGameplayScene());
        
    }

    IEnumerator LoadGameplayScene()
    {
        yield return new WaitForSeconds(1f); // Small delay before starting

        AsyncOperation operation = SceneManager.LoadSceneAsync(level);
        operation.allowSceneActivation = false; // Prevent auto-switching

        float targetProgress = 0f;

        while (!operation.isDone)
        {
            
            targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Smoothly move the slider towards the target progress
            while (slider.value < targetProgress)
            {
                slider.value = Mathf.MoveTowards(slider.value, targetProgress, fillSpeed * Time.deltaTime);
                loadingText.text = "Loading " + (slider.value * 100f).ToString("F0") + "%";
                yield return null;
            }

            // Once the scene is fully loaded, smoothly reach 100%
            if (operation.progress >= 0.9f)
            {
                while (slider.value < 1f)
                {
                    slider.value = Mathf.MoveTowards(slider.value, 1f, fillSpeed * Time.deltaTime);
                    loadingText.text = "Loading " + (slider.value * 100f).ToString("F0") + "%";
                    yield return null;
                }

                yield return new WaitForSeconds(delay); 
                operation.allowSceneActivation = true; // Now switch to the next scene
            }

            yield return null;
        }
    }

    
}
