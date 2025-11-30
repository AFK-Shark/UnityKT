using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float moveSpeed = 3f;

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if (transform.position.x < -10f) Destroy(gameObject);
    }
}
