using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverHandler : MonoBehaviour
{
    // Singleton instance
    public static GameOverHandler Instance;

    [Header("UI References")]
    [SerializeField] private GameObject gameOverCanvas; // drag GameOverCanvas here

    private bool isDead = false;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // Make sure time is normal at game start
        Time.timeScale = 1f;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);

        isDead = false;
    }

    // Call this from anywhere
    public void GameOver()
    {
        if (isDead) return;

        isDead = true;

        Time.timeScale = 0f;              // freeze game
        gameOverCanvas.SetActive(true);   // show UI
    }

    // === UI BUTTON FUNCTIONS ===

    // This will appear in Button OnClick list
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Extra clear reset function (for inspector visibility)
    public void ResetGame()
    {
        RestartGame();
    }
} 