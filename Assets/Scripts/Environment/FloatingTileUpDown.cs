using UnityEngine;
using System.Collections;

public class FloatingTileUpDown : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] public float moveDistance = 3f;
    [SerializeField] public float moveSpeed = 2f;
    [SerializeField] public bool startAtBottom = true;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingUp = true;
    private Vector3 originalScale;
    private Rigidbody2D rbPlayer;

    void Start()
    {
        startPosition = transform.position;
        originalScale = transform.localScale;

        if (startAtBottom)
        {
            startPosition.y -= moveDistance / 2;
            targetPosition = new Vector3(startPosition.x, startPosition.y + moveDistance, startPosition.z);
            transform.position = startPosition;
        }
        else
        {
            startPosition.y += moveDistance / 2;
            targetPosition = new Vector3(startPosition.x, startPosition.y - moveDistance, startPosition.z);
            transform.position = startPosition;
            movingUp = false;
        }
    }

    void FixedUpdate()
    {
        MovePlatform();
    }

    void MovePlatform()
    {
        Vector3 currentTarget = movingUp ? targetPosition : startPosition;

        transform.position = Vector3.MoveTowards(transform.position, currentTarget, moveSpeed * Time.fixedDeltaTime);

        if (Vector3.Distance(transform.position, currentTarget) < 0.01f)
        {
            movingUp = !movingUp;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {

            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Vector3 start = transform.position;
            Vector3 end = new Vector3(start.x, start.y + moveDistance, start.z);
            Gizmos.DrawLine(start, end);
            Gizmos.DrawWireSphere(end, 0.2f);
        }
        else
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(startPosition, targetPosition);
            Gizmos.DrawWireSphere(startPosition, 0.2f);
            Gizmos.DrawWireSphere(targetPosition, 0.2f);
        }
    }
}