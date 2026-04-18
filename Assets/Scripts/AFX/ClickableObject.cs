using UnityEngine;
using UnityEngine.InputSystem;

public class ClickableObject : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private float soundVolume = 0.7f;

    private Collider2D objectCollider;
    private Camera mainCamera;

    private void Start()
    {
        objectCollider = GetComponent<Collider2D>();
        if (objectCollider != null)
        {
            objectCollider.isTrigger = true;
        }

        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector2 worldPoint = mainCamera.ScreenToWorldPoint(mousePos);
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                Debug.Log($"Clicked on {gameObject.name}");
                if (clickSound != null)
                {
                    AudioManager.Instance.PlayEffect(clickSound, soundVolume);
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (objectCollider != null && collision.collider != null)
        {
            Physics2D.IgnoreCollision(collision.collider, objectCollider);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && objectCollider != null)
        {
            Physics2D.IgnoreCollision(other, objectCollider);
        }
    }
}