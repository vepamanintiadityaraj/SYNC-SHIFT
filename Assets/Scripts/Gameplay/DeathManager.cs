using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathManager : MonoBehaviour
{
    [SerializeField] private GameObject deathScreen;

    private ScoreManager scoreManager;

    void Start()
    {
        scoreManager = Object.FindFirstObjectByType<ScoreManager>();
    }

    public void EndGame()
    {
        Time.timeScale = 0f;

        if (scoreManager != null)
        {
            scoreManager.GameOver();
        }

        deathScreen.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}