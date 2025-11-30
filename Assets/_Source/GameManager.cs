using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool IsPlaying { get; private set; } = false;
    public Transform playerSpawnPoint;
    public GameObject playerPrefab;
    public int score = 0;

    UIManager ui;

    GameObject playerInstance;

    void Awake()
    {
        ui = FindObjectOfType<UIManager>();
        StartGame();
    }

    public void StartGame()
    {
        var obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (var o in obstacles) Destroy(o);
        var coins = GameObject.FindGameObjectsWithTag("Coin");
        foreach (var c in coins) Destroy(c);

        score = 0;
        ui?.UpdateScore(score);

        if (playerInstance != null) Destroy(playerInstance);
        if (playerPrefab != null && playerSpawnPoint != null)
            playerInstance = Instantiate(playerPrefab, playerSpawnPoint.position, Quaternion.identity);

        IsPlaying = true;
    }

    public void PlayerDied()
    {
        IsPlaying = false;
        ui?.ShowGameOver(score);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AddScore(int val)
    {
        score += val;
        ui?.UpdateScore(score);
    }
}