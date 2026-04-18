using UnityEngine;
using System.Collections;

public class BouncyTile : MonoBehaviour
{
    [Header("Jump Settings")]
    [SerializeField] private float bounceForce = 10f;
    [SerializeField] private float bounceVelocityThreshold = 1f;

    [Header("Squash Animation Settings")]
    [SerializeField] private float squashDuration = 0.1f;
    [SerializeField] private float squashAmount = 0.6f;

    [Header("SFX Settings")]
    [SerializeField] private AudioClip bounceSound;
    [SerializeField] private float soundVolume = 0.1f;

    private Vector3 originalScale;
    private SpriteRenderer spriteRenderer;
    private Coroutine squashRoutine;

    private void Start()
    {
        originalScale = transform.localScale;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float relativeVelocityY = collision.relativeVelocity.y;

            if (relativeVelocityY < -bounceVelocityThreshold)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);

                PlayBounceSound();

                PlaySquashAnimation();
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null && rb.linearVelocity.y <= 0.1f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
                PlaySquashAnimation();
            }
        }
    }

    private void PlayBounceSound()
    {
        if (AudioManager.Instance != null && bounceSound != null)
        {
            AudioManager.Instance.PlayEffect(bounceSound, soundVolume);
        }
        else if (bounceSound == null)
        {
            Debug.LogWarning("No SFX Available");
        }
    }

    private void PlaySquashAnimation()
    {
        if (squashRoutine != null)
            StopCoroutine(squashRoutine);

        squashRoutine = StartCoroutine(SquashCoroutine());
    }

    private IEnumerator SquashCoroutine()
    {
        float elapsedTime = 0f;
        Vector3 targetScale = new Vector3(originalScale.x, originalScale.y * squashAmount, originalScale.z);

        while (elapsedTime < squashDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / squashDuration;

            float smoothT = Mathf.SmoothStep(0, 1, t);
            transform.localScale = Vector3.Lerp(originalScale, targetScale, smoothT);

            yield return null;
        }

        transform.localScale = targetScale;
        elapsedTime = 0f;

        while (elapsedTime < squashDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / squashDuration;

            float smoothT = Mathf.SmoothStep(0, 1, t);
            transform.localScale = Vector3.Lerp(targetScale, originalScale, smoothT);

            yield return null;
        }

        transform.localScale = originalScale;
        squashRoutine = null;
    }
}