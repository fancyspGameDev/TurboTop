using UnityEngine;
using UnityEngine.Events;

namespace TurboTop.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public enum GameState { Start, Playing, GameOver }
        public GameState CurrentState { get; private set; }

        public UnityEvent OnGameStarted;
        public UnityEvent OnGameOver;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }
            
            CurrentState = GameState.Start;
        }

        public void StartGame()
        {
            CurrentState = GameState.Playing;
            OnGameStarted?.Invoke();
        }

        public void EndGame()
        {
            CurrentState = GameState.GameOver;
            OnGameOver?.Invoke();
            Time.timeScale = 0;
            Debug.Log("Game Over!");
        }

        public void RestartGame()
        {
            Time.timeScale = 1;
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
