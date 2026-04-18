using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class WinSceneUI : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private List<Sprite> images;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float displayDuration = 2f;

    [Header("Image Size")]
    [SerializeField] private float imageWidth = 400;
    [SerializeField] private float imageHeight = 400;
    [SerializeField] private float imageScale = 3f;

    private UIDocument uiDocument;
    private Image slideshowImage;
    private int currentIndex = 0;

    void Start()
    {
        uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("UIDocument component not found!");
            return;
        }

        CreateImage();

        if (images != null && images.Count > 0)
        {
            StartCoroutine(PlaySlideshow());
        }
    }

    private void CreateImage()
    {
        var root = uiDocument.rootVisualElement;

        float scaledWidth = imageWidth / imageScale;
        float scaledHeight = imageHeight / imageScale;

        slideshowImage = new Image();
        slideshowImage.name = "SlideshowImage";
        slideshowImage.style.width = scaledWidth;
        slideshowImage.style.height = scaledHeight;
        slideshowImage.style.position = Position.Absolute;
        slideshowImage.style.bottom = 20;
        slideshowImage.style.right = 20;
        slideshowImage.style.left = (root.resolvedStyle.width / 2) - (scaledWidth / 2);
        slideshowImage.style.top = (root.resolvedStyle.height / 2) - (scaledHeight / 2);
        slideshowImage.style.opacity = 0;

        if (images != null && images.Count > 0)
        {
            slideshowImage.sprite = images[0];
        }

        root.Add(slideshowImage);
    }

    private IEnumerator PlaySlideshow()
    {
        if (images == null || images.Count == 0) yield break;

        while (true)
        {
            slideshowImage.sprite = images[currentIndex];

            float elapsed = 0;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                slideshowImage.style.opacity = elapsed / fadeDuration;
                yield return null;
            }
            slideshowImage.style.opacity = 1;

            yield return new WaitForSeconds(displayDuration);

            elapsed = 0;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                slideshowImage.style.opacity = 1 - (elapsed / fadeDuration);
                yield return null;
            }
            slideshowImage.style.opacity = 0;

            currentIndex++;

            if (currentIndex >= images.Count)
            {
                currentIndex = 0;
            }
        }
    }
}