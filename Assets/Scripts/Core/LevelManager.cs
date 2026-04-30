using UnityEngine;
using System.Collections.Generic;
using TurboTop.Environment;

namespace TurboTop.Core
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [SerializeField] private List<LevelData> levels;
        [SerializeField] private ScrollManager scrollManager;
        
        private int currentLevelIndex = 0;
        private int currentScore = 0;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }
        }

        private void Start()
        {
            if (levels != null && levels.Count > 0)
                ApplyLevelData(levels[currentLevelIndex]);
        }

        public void AddScore(int score)
        {
            currentScore += score;
            CheckLevelUp();
        }

        private void CheckLevelUp()
        {
            if (currentLevelIndex < levels.Count - 1)
            {
                if (currentScore >= levels[currentLevelIndex].scoreToNextLevel)
                {
                    currentLevelIndex++;
                    ApplyLevelData(levels[currentLevelIndex]);
                    Debug.Log("Level Up! Current Level: " + (currentLevelIndex + 1));
                }
            }
        }

        private void ApplyLevelData(LevelData data)
        {
            if (scrollManager != null)
                scrollManager.SetSpeed(data.scrollSpeed);
        }

        public LevelData GetCurrentLevelData()
        {
            if (levels != null && levels.Count > currentLevelIndex)
                return levels[currentLevelIndex];
            return null;
        }
    }
}
