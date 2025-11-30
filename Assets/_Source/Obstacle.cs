using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float amplitude = 1f;
    public float frequency = 1f;
    public bool moveVertical = true;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (moveVertical)
        {
            float y = Mathf.Sin(Time.time * frequency + startPos.x) * amplitude;
            Vector3 p = transform.position;
            p.y = startPos.y + y;
            transform.position = p;
        }

        if (transform.position.x < -20f)
            Destroy(gameObject);
    }
}