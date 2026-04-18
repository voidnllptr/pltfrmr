using UnityEngine;

public class SpikeMover : MonoBehaviour
{
    private float speed;
    private Vector2 direction;
    private bool isMoving = false;
    private Transform player;
    private TriggerZone triggerZone;

    public void Initialize(float moveSpeed, Transform targetPlayer, TriggerZone zone)
    {
        speed = moveSpeed;
        player = targetPlayer;
        triggerZone = zone;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = 5;
            transform.localScale = new Vector3(0.15f, 0.15f, 0.2f);
        }

        CalculateDirection();
        isMoving = true;
    }

    private void CalculateDirection()
    {
        if (player != null)
        {
            Vector2 playerPos = player.position;
            Vector2 spikePos = transform.position;

            direction = (playerPos - spikePos).normalized;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            direction = Vector2.left;
        }
    }

    void Update()
    {
        if (isMoving)
        {
            transform.Translate(direction * speed * Time.deltaTime, Space.World);

            if (Mathf.Abs(transform.position.x) > 10f || Mathf.Abs(transform.position.y) > 10f)
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.GameOver();
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (triggerZone != null)
        {
            triggerZone.OnSpikeDestroyed();
        }
    }
}