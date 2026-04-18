using UnityEngine;
using System.Collections;

public class RegionFader : MonoBehaviour
{
    [Header("Region Settings")]
    [SerializeField] private float startX = -7.5f;
    [SerializeField] private float endX = 9f;
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float blackScreenDelay = 0.5f;

    private GameObject fadePanel;
    private CanvasGroup canvasGroup;
    private bool isFading = false;

    void Start()
    {
        CreateFadePanel();
    }

    private void CreateFadePanel()
    {
        fadePanel = new GameObject("RegionFadePanel");
        fadePanel.transform.SetParent(transform);

        Canvas canvas = fadePanel.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        canvasGroup = fadePanel.AddComponent<CanvasGroup>();

        UnityEngine.UI.Image image = fadePanel.AddComponent<UnityEngine.UI.Image>();
        image.color = Color.black;

        RectTransform rect = fadePanel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 1);
        rect.sizeDelta = Vector2.zero;

        canvasGroup.alpha = 0f;
    }

    public void FadeOutIn()
    {
        if (!isFading)
        {
            StartCoroutine(FadeOutInCoroutine());
        }
    }

    private IEnumerator FadeOutInCoroutine()
    {
        isFading = true;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(blackScreenDelay);

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }
        canvasGroup.alpha = 0f;

        isFading = false;
    }
}