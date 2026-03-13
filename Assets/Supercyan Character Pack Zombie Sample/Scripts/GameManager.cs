using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public float gameTime = 60f;

    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text finalScoreText;

    public GameObject gameOverPanel;

    bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1;
        gameOverPanel.SetActive(false);

        scoreText.text = "Score: 0";
        timerText.text = "Time: " + gameTime.ToString();
    }

    void Update()
    {
        if (gameEnded) return;

        gameTime -= Time.deltaTime;

        timerText.text = "Time: " + Mathf.Ceil(gameTime).ToString();

        if (gameTime <= 0)
        {
            EndGame();
        }
    }

    public void AddScore()
    {
        if (gameEnded) return;

        score++;
        scoreText.text = "Score: " + score;
    }

    void EndGame()
    {
        gameEnded = true;

        Time.timeScale = 0;

        gameOverPanel.SetActive(true);

        finalScoreText.text = "Final Score: " + score;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}