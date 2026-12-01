
using UnityEngine;
using System.Collections;

public class CardAnimation : MonoBehaviour
{
    [Header("Анімація")]
    [SerializeField] private RectTransform cardTransform;
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private float duration = 0.15f;
    [SerializeField] private float minScale = 0.7f;

    private Coroutine animationCoroutine;
    private Vector3 originalScale;

    void Awake()
    {
        if (cardTransform == null)
            cardTransform = GetComponent<RectTransform>();

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        originalScale = cardTransform.localScale;
    }

    public void PlayChangeAnimation(System.Action changeCard)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine =
            StartCoroutine(AnimateChange(changeCard));
    }

    private IEnumerator AnimateChange(System.Action changeCard)
    {
        // Стара картка зникає
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(time / duration);

            cardTransform.localScale =
                Vector3.Lerp(
                    originalScale,
                    originalScale * minScale,
                    t
                );

            canvasGroup.alpha = 1f - t;

            yield return null;
        }

        // Змінюємо зображення картки
        changeCard?.Invoke();

        // Нова картка з'являється
        time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(time / duration);

            cardTransform.localScale =
                Vector3.Lerp(
                    originalScale * minScale,
                    originalScale,
                    t
                );

            canvasGroup.alpha = t;

            yield return null;
        }

        cardTransform.localScale = originalScale;
        canvasGroup.alpha = 1f;

        animationCoroutine = null;
    }
}
