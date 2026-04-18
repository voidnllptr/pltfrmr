using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;
    public bool grounded;
    public float speed_multiplier, jump_force, max_speed = 5;

    PlayerControls controls;
    Vector2 move_direction;

    private Transform activePlatform;
    private Vector3 platformLastPosition;

    void Awake()
    {
        controls = new PlayerControls();
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void OnDestroy()
    {
        controls.Dispose();
    }

    void Start()
    {
        speed_multiplier = 10;
        jump_force = 125;
    }

    void Update()
    {
        float horizontalInput = controls.Player.Move.ReadValue<Vector2>().x;
        if (spriteRenderer != null)
        {
            if (horizontalInput < 0)
                spriteRenderer.flipX = true;
            else if (horizontalInput > 0)
                spriteRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        move_direction = controls.Player.Move.ReadValue<Vector2>();

        if (controls.Player.Jump.IsPressed() && grounded)
        {
            rigid.AddForceY(jump_force);
            grounded = false;

            if (activePlatform != null)
            {
                transform.SetParent(null);
                activePlatform = null;
            }
        }

        if (rigid.linearVelocity.magnitude <= max_speed)
        {
            rigid.AddForce(move_direction * speed_multiplier);
        }
    }

    private void LateUpdate()
    {
        if (activePlatform != null)
        {
            Vector3 platformDelta = activePlatform.position - platformLastPosition;
            transform.position += platformDelta;
            platformLastPosition = activePlatform.position;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("FloatingTile"))
        {
            grounded = true;

            if (collision.gameObject.CompareTag("FloatingTile"))
            {
                activePlatform = collision.transform;
                platformLastPosition = activePlatform.position;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("FloatingTile"))
        {
            grounded = false;

            if (collision.gameObject.CompareTag("FloatingTile") && activePlatform == collision.transform)
            {
                activePlatform = null;
                transform.SetParent(null);
            }
        }
    }
}