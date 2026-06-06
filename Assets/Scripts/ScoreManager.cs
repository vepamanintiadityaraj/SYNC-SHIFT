using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI liveScoreText;
    public TextMeshProUGUI gameOverText;

    private float timer = 0f;
    private bool isGameOver = false;
    private bool gameStarted = false;

    private int bestScore;

    void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);

        gameOverText.gameObject.SetActive(false);
        liveScoreText.gameObject.SetActive(false); // hidden at start
    }

    void Update()
    {
        if (isGameOver) return;

        // Wait until both keys pressed together
        if (!gameStarted)
        {
            if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.L))
            {
                gameStarted = true;
                timer = 0f;
                liveScoreText.gameObject.SetActive(true); // show score when game starts
            }
            return;
        }

        timer += Time.deltaTime;

        int currentScore = Mathf.FloorToInt(timer);
        liveScoreText.text = "Current Score: " + currentScore;
    }

    public void GameOver()
    {
        isGameOver = true;

        int finalScore = Mathf.FloorToInt(timer);

        if (finalScore > bestScore)
        {
            bestScore = finalScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
        }

        liveScoreText.gameObject.SetActive(false);

        gameOverText.gameObject.SetActive(true);
        gameOverText.text =
            "Score: " + finalScore + "\n" +
            "Best: " + bestScore;
    }
}