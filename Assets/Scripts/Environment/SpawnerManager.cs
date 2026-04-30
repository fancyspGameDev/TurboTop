using UnityEngine;
using TurboTop.Core;
using TurboTop.Entities;

namespace TurboTop.Environment
{
    public class SpawnerManager : MonoBehaviour
    {
        [SerializeField] private string[] enemyPoolTags;
        [SerializeField] private float spawnY = 10f;
        [SerializeField] private float spawnXRange = 2.5f;

        private float spawnTimer;

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
            if (LevelManager.Instance == null) return;

            LevelData currentLevel = LevelManager.Instance.GetCurrentLevelData();
            if (currentLevel == null) return;

            spawnTimer += Time.deltaTime;

            if (spawnTimer >= currentLevel.enemySpawnInterval)
            {
                SpawnEnemy(currentLevel.enemySpeedMultiplier);
                spawnTimer = 0;
            }
        }

        private void SpawnEnemy(float speedMultiplier)
        {
            if (enemyPoolTags == null || enemyPoolTags.Length == 0) return;

            string tag = enemyPoolTags[Random.Range(0, enemyPoolTags.Length)];
            float randomX = Random.Range(-spawnXRange, spawnXRange);
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0);

            if (ObjectPool.Instance != null)
            {
                GameObject enemy = ObjectPool.Instance.SpawnFromPool(tag, spawnPos, Quaternion.identity);
                if (enemy != null)
                {
                    EnemyController controller = enemy.GetComponent<EnemyController>();
                    if (controller != null)
                    {
                        controller.SetSpeed(speedMultiplier);
                    }
                }
            }
        }
    }
}
