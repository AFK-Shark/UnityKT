using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float spawnInterval = 2f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        float minY = -3f;
        float maxY = 3f;

        Vector3 pos = new Vector3(8f, Random.Range(minY, maxY), 0f);

        Instantiate(coinPrefab, pos, Quaternion.identity);
    }
}