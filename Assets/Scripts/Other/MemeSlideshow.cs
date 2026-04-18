using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ImageSlideshow : MonoBehaviour
{
    [Header("Images Settings")]
    [SerializeField] private List<Sprite> images;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float delayBetweenImages = 0.5f;

    [Header("UI References")]
    [SerializeField] private Image displayImage;
    [SerializeField] private RectTransform imageArea;

    [Header("Area Settings")]
    [SerializeField] private Vector2 areaPosition = new Vector2(0, 0);
    [SerializeField] private Vector2 areaSize = new Vector2(500, 500);

    private CanvasGroup canvasGroup;
    private int currentIndex = 0;

    void Start()
    {
        SetupImageArea();
        StartCoroutine(PlaySlideshow());
    }

    private void SetupImageArea()
    {
        if (displayImage == null)
        {
            CreateImageDisplay();
        }

        canvasGroup = displayImage.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = displayImage.gameObject.AddComponent<CanvasGroup>();
        }

        canvasGroup.alpha = 0f;

        if (images != null && images.Count > 0 && displayImage != null)
        {
            displayImage.sprite = images[0];
        }
    }

    private void CreateImageDisplay()
    {
        if (imageArea == null)
        {
            GameObject area = new GameObject("MemeArea");
            area.transform.SetParent(transform);
            imageArea = area.AddComponent<RectTransform>();
        }

        GameObject imageGO = new GameObject("SlideshowMeme");
        imageGO.transform.SetParent(imageArea);
        displayImage = imageGO.AddComponent<Image>();

        RectTransform rect = displayImage.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = areaSize;
        rect.anchoredPosition = areaPosition;

        displayImage.preserveAspect = true;
    }

    private IEnumerator PlaySlideshow()
    {
        if (images == null || images.Count == 0)
        {
            yield break;
        }

        while (currentIndex < images.Count)
        {
            if (displayImage != null)
            {
                displayImage.sprite = images[currentIndex];
            }

            yield return StartCoroutine(FadeIn());

            yield return new WaitForSeconds(displayDuration);

            yield return StartCoroutine(FadeOut());

            currentIndex++;

            yield return new WaitForSeconds(delayBetweenImages);
        }
    }

    private IEnumerator FadeIn()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = alpha;
            }

            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
    }

    private IEnumerator FadeOut()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = alpha;
            }

            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }
}