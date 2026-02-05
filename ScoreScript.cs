using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public static Score instance;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _currentScoreText;
    [SerializeField] private TextMeshProUGUI _highScoreText;

    private int _score;

    private void Awake()
    {
        // Singleton
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        _score = 0;

        // Load high score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        _currentScoreText.text = _score.ToString();
        _highScoreText.text = highScore.ToString();
    }

    // 🔥 Called when player passes pipes
    public void AddScore()
    {
        Debug.Log("SCORE ADDED");   // 👈 debug

        _score++;
        _currentScoreText.text = _score.ToString();

        UpdateHighScore();
    }

    private void UpdateHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (_score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", _score);
            PlayerPrefs.Save();
            _highScoreText.text = _score.ToString();
        }
    }

    public int GetScore()
    {
        return _score;
    }
}
