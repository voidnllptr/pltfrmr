using UnityEngine;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    private static ScreenFader instance;
    public static ScreenFader Instance => instance;

    private CanvasGroup canvasGroup;
    private Coroutine currentFade;
    private RectTransform faderRect;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        CreateFaderCanvas();
    }

    private void CreateFaderCanvas()
    {
        GameObject faderGO = new GameObject("ScreenFader");
        faderGO.transform.SetParent(transform);

        Canvas canvas = faderGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        canvasGroup = faderGO.AddComponent<CanvasGroup>();

        UnityEngine.UI.Image image = faderGO.AddComponent<UnityEngine.UI.Image>();
        image.color = Color.black;

        faderRect = faderGO.GetComponent<RectTransform>();
        faderRect.anchorMin = Vector2.zero;
        faderRect.anchorMax = Vector2.one;
        faderRect.sizeDelta = Vector2.zero;

        canvasGroup.alpha = 0f;
    }

    public void FadeOut(float duration, System.Action onComplete = null)
    {
        if (currentFade != null)
            StopCoroutine(currentFade);
        currentFade = StartCoroutine(FadeCoroutine(0f, 1f, duration, onComplete));
    }

    public void FadeIn(float duration, System.Action onComplete = null)
    {
        if (currentFade != null)
            StopCoroutine(currentFade);
        currentFade = StartCoroutine(FadeCoroutine(1f, 0f, duration, onComplete));
    }

    public void FadeOutIn(float fadeOutDuration, float delay, float fadeInDuration, System.Action onMiddle = null)
    {
        if (currentFade != null)
            StopCoroutine(currentFade);
        currentFade = StartCoroutine(FadeOutInCoroutine(fadeOutDuration, delay, fadeInDuration, onMiddle));
    }

    private IEnumerator FadeCoroutine(float from, float to, float duration, System.Action onComplete)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            canvasGroup.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        canvasGroup.alpha = to;
        currentFade = null;
        onComplete?.Invoke();
    }

    private IEnumerator FadeOutInCoroutine(float fadeOutDuration, float delay, float fadeInDuration, System.Action onMiddle)
    {
        yield return StartCoroutine(FadeCoroutine(0f, 1f, fadeOutDuration, null));

        onMiddle?.Invoke();

        yield return new WaitForSeconds(delay);

        yield return StartCoroutine(FadeCoroutine(1f, 0f, fadeInDuration, null));
    }
}