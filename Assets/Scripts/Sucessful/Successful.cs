using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public  class  Successful : MonoBehaviour
{

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI collectedCoinsText;
    [SerializeField] private TextMeshProUGUI totalScoreText;

    [Header("Final Values")]
    public int finalCollectedCoins = 0;
    public int finalTotalScore = 0;

    [Header("Animation Settings")]
    [SerializeField] private float duration = 1.5f;

    private Coroutine animationCoroutine;


 
    public void AnimateSuccessPanel(int coins, int score)
    {
        finalCollectedCoins = coins;
        finalTotalScore = score;

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(AnimateValues());
    }

    IEnumerator AnimateValues()
    {
        float elapsed = 0f;
        int startCoins = 0;
        int startScore = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            int currentCoins = Mathf.RoundToInt(Mathf.Lerp(startCoins, finalCollectedCoins, t));
            int currentScore = Mathf.RoundToInt(Mathf.Lerp(startScore, finalTotalScore, t));

            collectedCoinsText.text = $"+ {currentCoins}";
            totalScoreText.text = currentScore.ToString();

            yield return null;
        }

        // Ensure final values are accurate at the end
        collectedCoinsText.text = $"+ {finalCollectedCoins}";
        totalScoreText.text = finalTotalScore.ToString();
    }
}
