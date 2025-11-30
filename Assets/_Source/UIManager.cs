using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text scoreText;
    public GameObject gameOverPanel;
    public Text gameOverScoreText;

    void Start()
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    public void UpdateScore(int score)
    {
        if (scoreText) scoreText.text = score.ToString();
    }

    public void ShowGameOver(int score)
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        if (gameOverScoreText) gameOverScoreText.text = "Score: " + score.ToString();
    }

    public void OnRestartButton()
    {
        FindObjectOfType<GameManager>()?.Restart();
    }

    public void OnStartButton()
    {
        gameOverPanel?.SetActive(false);
        FindObjectOfType<GameManager>()?.StartGame();
    }
}