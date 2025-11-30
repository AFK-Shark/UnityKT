using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject coinPrefab;
    public float spawnInterval = 1.6f;
    public float spawnX = 10f;
    public float minY = -3f;
    public float maxY = 3f;

    float timer;

    void Update()
    {
        if (FindObjectOfType<GameManager>() is GameManager gm && !gm.IsPlaying) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        float y = Random.Range(minY, maxY);

        Vector3 obstaclePos = new Vector3(spawnX, y, 0);
        Instantiate(obstaclePrefab, obstaclePos, Quaternion.identity);

        if (coinPrefab != null && Random.value < 0.5f)
        {
            Vector3 coinPos = obstaclePos + Vector3.up * Random.Range(-1f, 1f);
            Instantiate(coinPrefab, coinPos, Quaternion.identity);
        }
    }
}