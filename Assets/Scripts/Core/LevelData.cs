using UnityEngine;

namespace TurboTop.Core
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "TurboTop/LevelData")]
    public class LevelData : ScriptableObject
    {
        public int levelIndex;
        public float scrollSpeed;
        public float enemySpawnInterval;
        public float enemySpeedMultiplier;
        public int scoreToNextLevel;
    }
}
