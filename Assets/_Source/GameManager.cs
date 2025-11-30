using UnityEngine;
using VContainer;

public class GameManager : MonoBehaviour
{
    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    [Inject] private UIManager uiManager;
    [Inject] private ObstacleSpawner obstacleSpawner;

    public void StartGame()
    {
        Score = 0;
        IsGameOver = false;
        obstacleSpawner.StartSpawning();
        uiManager.UpdateScore(Score);
    }

    public void AddScore(int amount)
    {
        Score += amount;
        uiManager.UpdateScore(Score);
    }    

    public void GameOver()
    {
        IsGameOver = true;
        obstacleSpawner.StopSpawning();
        uiManager.ShowGameOver(Score);
    }

    public void Restart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}