using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class UIManager : MonoBehaviour
{
    [Inject] private GameManager gm;

    public Text scoreText;
    public GameObject gameOverPanel;
    public Text gameOverScoreText;

    public void UpdateScore(int score)
    {
        scoreText.text = score.ToString();
    }

    public void ShowGameOver(int score)
    {
        gameOverPanel.SetActive(true);
        gameOverScoreText.text = score.ToString();
    }

    public void OnRestartButton()
    {
        gm.Restart();
    }

    public void OnStartButton()
    {
        gm.StartGame();
    }
}
