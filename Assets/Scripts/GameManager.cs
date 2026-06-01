using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public bool gameIsRunning = false;

    public int score = 0;
    public float timer = 60f;
    public float difficultyBonus = 0f;

    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text titleText;
    public TMP_Text sloganText;

    void Start()
    {
        Time.timeScale = 1f;
        gameIsRunning = false;

        if (startPanel != null) startPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        if (titleText != null) titleText.text = "Best Education";
        if (sloganText != null) sloganText.text = "Wij lanceren je de toekomst in!";

        UpdateUI();
    }

    void Update()
    {
        if (!gameIsRunning) return;

        timer -= Time.deltaTime;
        difficultyBonus += Time.deltaTime * 0.03f;

        if (timer <= 0f)
        {
            WinGame();
        }

        UpdateUI();
    }

    public void StartGame()
    {
        gameIsRunning = true;

        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void GameOver()
    {
        gameIsRunning = false;
        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void WinGame()
    {
        gameIsRunning = false;
        timer = 0f;
        Time.timeScale = 0f;

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        UpdateUI();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timer);
    }
}