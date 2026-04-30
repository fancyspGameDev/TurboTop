using UnityEngine;
using UnityEngine.InputSystem;

namespace TurboTop.Entities
{
    /// <summary>
    /// Controls the player car movement on the X-axis.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private float smoothTime = 0.1f;
        [SerializeField] private float xLimit = 2.5f; // Boundary from center

        private Rigidbody2D rb;
        private Vector2 moveInput;
        private float currentXVelocity;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0; // Ensure no gravity for top-down
        }

        /// <summary>
        /// Input System callback for Move action.
        /// </summary>
        public void OnMove(InputValue value)
        {
            moveInput = value.Get<Vector2>();
        }

        private void FixedUpdate()
        {
            HandleMovement();
        }

        private void HandleMovement()
        {
            // Only move on X axis as per requirements
            float targetX = rb.position.x + moveInput.x * moveSpeed * Time.fixedDeltaTime;
            
            // Clamp within screen limits
            targetX = Mathf.Clamp(targetX, -xLimit, xLimit);

            // Smoothly move to target X
            float newX = Mathf.SmoothDamp(rb.position.x, targetX, ref currentXVelocity, smoothTime);
            
            rb.MovePosition(new Vector2(newX, rb.position.y));
        }
    }
}
