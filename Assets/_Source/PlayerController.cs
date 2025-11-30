using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float upForce = 8f;
    public float maxVerticalSpeed = 6f;
    public float gravityFallSpeed = -9f;
    public Transform spriteRoot;

    Rigidbody2D rb;
    GameManager gm;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gm = FindObjectOfType<GameManager>();
    }

    void Start()
    {
        rb.gravityScale = 0f;
    }

    void FixedUpdate()
    {
        if (gm == null || !gm.IsPlaying) return;

        bool isHeld = Input.GetMouseButton(0);

        if (isHeld)
        {
            Vector2 vel = rb.linearVelocity;
            vel.y = Mathf.MoveTowards(vel.y, upForce, 40f * Time.fixedDeltaTime);
            vel.y = Mathf.Clamp(vel.y, -maxVerticalSpeed, maxVerticalSpeed);
            rb.linearVelocity = vel;
        }
        else
        {
            Vector2 vel = rb.linearVelocity;
            vel.y += gravityFallSpeed * Time.fixedDeltaTime;
            vel.y = Mathf.Clamp(vel.y, -maxVerticalSpeed, maxVerticalSpeed);
            rb.linearVelocity = vel;
        }

        if (spriteRoot)
        {
            float angle = Mathf.Lerp(-30f, 30f, (rb.linearVelocity.y + maxVerticalSpeed) / (2f * maxVerticalSpeed));
            spriteRoot.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Obstacle"))
            gm.PlayerDied();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            Coin coin = other.GetComponent<Coin>();
        }
        else if (other.CompareTag("Death"))
        {
            gm.PlayerDied();
        }
    }
}
