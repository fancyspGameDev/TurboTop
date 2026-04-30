using UnityEngine;

namespace TurboTop.Entities
{
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private float baseSpeed = 5f;
        private float currentSpeed;

        public void SetSpeed(float speedMultiplier)
        {
            currentSpeed = baseSpeed * speedMultiplier;
        }

        private void Update()
        {
            transform.Translate(Vector3.down * currentSpeed * Time.deltaTime);

            // Deactivate if off-screen
            if (transform.position.y < -10f)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
