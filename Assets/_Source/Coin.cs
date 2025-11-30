using UnityEngine;
using VContainer;

public class Coin : MonoBehaviour
{
    [Inject] private GameManager gm;

    public int value = 1;
    public float moveSpeed = 5f;

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if (transform.position.x < -10f) Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            gm.AddScore(value);
            Destroy(gameObject);
        }
    }
}