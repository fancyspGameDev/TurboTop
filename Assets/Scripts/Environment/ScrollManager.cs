using UnityEngine;

namespace TurboTop.Environment
{
    public class ScrollManager : MonoBehaviour
    {
        [Header("Scroll Settings")]
        [SerializeField] private float scrollSpeed = 5f;
        [SerializeField] private float resetY = -10f;
        [SerializeField] private float startY = 10f;

        private void Update()
        {
            Scroll();
        }

        private void Scroll()
        {
            transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime);

            if (transform.position.y <= resetY)
            {
                transform.position = new Vector3(transform.position.x, startY, transform.position.z);
            }
        }

        public void SetSpeed(float newSpeed)
        {
            scrollSpeed = newSpeed;
        }
    }
}
