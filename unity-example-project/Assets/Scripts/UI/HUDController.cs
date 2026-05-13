using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ExampleGame.Managers;

namespace ExampleGame.UI
{
    public class HUDController : MonoBehaviour
    {
        [Header("Score & Lives")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI livesText;

        [Header("Health Bar")]
        [SerializeField] private Slider healthBar;

        [Header("Game Over Panel")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button restartButton;

        private void Start()
        {
            var gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnScoreChanged += UpdateScore;
                gm.OnLivesChanged += UpdateLives;
                gm.OnGameOver += ShowGameOver;

                UpdateScore(gm.Score);
                UpdateLives(gm.Lives);
            }

            restartButton?.onClick.AddListener(() => GameManager.Instance?.RestartGame());

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.OnScoreChanged -= UpdateScore;
            gm.OnLivesChanged -= UpdateLives;
            gm.OnGameOver -= ShowGameOver;
        }

        public void UpdateHealth(int current, int max)
        {
            if (healthBar != null)
                healthBar.value = (float)current / max;
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null)
                scoreText.text = $"Score: {score}";
        }

        private void UpdateLives(int lives)
        {
            if (livesText != null)
                livesText.text = $"Lives: {lives}";
        }

        private void ShowGameOver()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
        }
    }
}
