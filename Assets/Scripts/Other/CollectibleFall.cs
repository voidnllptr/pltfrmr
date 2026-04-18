using UnityEngine;

public class CollectibleFall : MonoBehaviour
{
    private float fallSpeed;
    private float groundY;
    private bool isFalling = true;

    public void Initialize(float speed, float groundPosition)
    {
        fallSpeed = speed;
        groundY = groundPosition;
    }

    void Update()
    {
        if (isFalling)
        {
            transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

            if (transform.position.y <= groundY)
            {
                transform.position = new Vector3(transform.position.x, groundY, 0);
                isFalling = false;

                BoxCollider2D col = GetComponent<BoxCollider2D>();
                if (col != null)
                {
                    col.isTrigger = false;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isFalling)
        {
            GameManager.Instance?.CollectItem();
            Destroy(gameObject);
        }
    }
}