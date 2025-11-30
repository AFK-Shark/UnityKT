using UnityEngine;
using VContainer;

public class PlayerController : MonoBehaviour
{
    [Inject] private GameManager gm;

    public float flapForce = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (gm.IsGameOver) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * flapForce;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gm.GameOver();
    }
}