using System.Collections;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class TextVisibilityUtility : MonoBehaviour
{
    [SerializeField] private float fadeInDuration = 1f;
    [SerializeField] private float fadeOutDuration = 1f;
    [SerializeField] private float delay = 0f;
    [SerializeField, Tooltip("If there is a fade currently active, skip the delay")]
    private bool skipDelayWhileFading = true;

    private TMP_Text text;
    private Coroutine coroutine;
    private float targetAlpha = 1f; // Default to fully visible

    private void Awake()
    {
        // Get the TMP_Text component on the same GameObject
        text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        // Restore the saved target alpha when the object is enabled
        SetAlpha(targetAlpha);
    }

    public void SetTextVisible(bool isVisible) => SetTextVisibleWithDelay(isVisible, 0f);

    public void SetTextVisibleWithDelay(bool isVisible) => SetTextVisibleWithDelay(isVisible, delay);

    public void SetTextVisibleWithDelay(bool isVisible, float delay)
    {
        // Stop any currently running coroutine to prevent race conditions
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }

        // Save the target alpha for future state restoration
        targetAlpha = isVisible ? 1f : 0f;

        // Start the appropriate fade coroutine
        coroutine = StartCoroutine(FadeText(isVisible, delay));
    }

    private IEnumerator FadeText(bool fadeIn, float delay = 0f)
    {
        float currentAlpha = text.color.a;
        bool skipFade = skipDelayWhileFading && currentAlpha < 1f && currentAlpha > 0f;

        if (delay > 0f && !skipFade)
            yield return new WaitForSeconds(delay);

        float targetAlpha = fadeIn ? 1f : 0f;

        // Calculate the effective duration based on the difference in alpha
        float duration = fadeIn ? fadeInDuration : fadeOutDuration;
        duration *= Mathf.Abs(targetAlpha - currentAlpha);

        float elapsed = 0;

        // Lerp the alpha value over time
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(currentAlpha, targetAlpha, elapsed / duration);
            SetAlpha(alpha);
            yield return null;
        }

        // Set final alpha to ensure it's exactly the target value
        SetAlpha(targetAlpha);

        // Clear the coroutine reference after finishing
        coroutine = null;
    }

    private void SetAlpha(float alpha)
    {
        // Modify the vertex color's alpha
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}