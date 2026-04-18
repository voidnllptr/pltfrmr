using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private float soundVolume = 0.7f;

    private PolygonCollider2D polyCollider;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        polyCollider = GetComponent<PolygonCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (polyCollider != null)
            polyCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.CollectItem();

        if (collectSound != null && AudioManager.Instance != null)
            AudioManager.Instance.PlayEffect(collectSound, soundVolume);

        if (polyCollider != null)
            polyCollider.enabled = false;
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        Destroy(gameObject, 0.1f);
    }
}