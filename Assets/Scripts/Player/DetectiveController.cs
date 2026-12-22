using UnityEngine;
using CyberDetective.Gameplay;

namespace CyberDetective.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class DetectiveController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 2.5f;
        [SerializeField] private float runSpeed = 4.4f;
        [SerializeField] private float rotationSharpness = 12f;
        [SerializeField] private float gravity = 22f;

        [Header("References")]
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform cameraTransform;

        private float verticalSpeed;
        private bool movementEnabled = true;

        public void Configure(Transform cameraReference)
        {
            cameraTransform = cameraReference;
            characterController = GetComponent<CharacterController>();
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
        }

        private void Awake()
        {
            if (characterController == null)
                characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (!movementEnabled || (GameManager.Instance != null && GameManager.Instance.IsPaused))
                return;

            Vector2 input = ReadMovementInput();
            Vector3 movement = new Vector3(input.x, 0f, input.y);

            if (cameraTransform != null)
            {
                Vector3 cameraForward = cameraTransform.forward;
                Vector3 cameraRight = cameraTransform.right;
                cameraForward.y = 0f;
                cameraRight.y = 0f;
                cameraForward.Normalize();
                cameraRight.Normalize();
                movement = cameraForward * input.y + cameraRight * input.x;
            }

            if (movement.sqrMagnitude > 1f)
                movement.Normalize();

            float speed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
                ? runSpeed
                : walkSpeed;

            if (movement.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(movement, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    1f - Mathf.Exp(-rotationSharpness * Time.deltaTime));
            }

            if (characterController.isGrounded && verticalSpeed < 0f)
                verticalSpeed = -2f;
            else
                verticalSpeed -= gravity * Time.deltaTime;

            Vector3 frameVelocity = movement * speed;
            frameVelocity.y = verticalSpeed;
            characterController.Move(frameVelocity * Time.deltaTime);
        }

        private static Vector2 ReadMovementInput()
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) vertical -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) vertical += 1f;

            return new Vector2(horizontal, vertical).normalized;
        }
    }
}
