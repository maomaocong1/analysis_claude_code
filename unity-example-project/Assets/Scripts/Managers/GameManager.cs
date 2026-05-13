using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExampleGame.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        [SerializeField] private int startingLives = 3;

        public int Lives { get; private set; }
        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }

        public event System.Action<int> OnScoreChanged;
        public event System.Action<int> OnLivesChanged;
        public event System.Action OnGameOver;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Lives = startingLives;
        }

        public void AddScore(int points)
        {
            Score += points;
            OnScoreChanged?.Invoke(Score);
        }

        public void LoseLife()
        {
            Lives = Mathf.Max(0, Lives - 1);
            OnLivesChanged?.Invoke(Lives);

            if (Lives == 0)
            {
                IsGameOver = true;
                OnGameOver?.Invoke();
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        public void RestartGame()
        {
            Score = 0;
            Lives = startingLives;
            IsGameOver = false;
            SceneManager.LoadScene(0);
        }
    }
}
