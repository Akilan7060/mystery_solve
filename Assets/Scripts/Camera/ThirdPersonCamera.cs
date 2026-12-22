using UnityEngine;
using CyberDetective.Gameplay;

namespace CyberDetective.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Follow")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 focusOffset = new Vector3(0f, 1.45f, 0f);
        [SerializeField] private float distance = 4.2f;
        [SerializeField] private float positionSmoothTime = 0.12f;
        [SerializeField] private float lookSmoothness = 12f;

        [Header("Look")]
        [SerializeField] private float sensitivity = 2.2f;
        [SerializeField] private float minimumPitch = -12f;
        [SerializeField] private float maximumPitch = 48f;
        [SerializeField] private float startingPitch = 13f;

        [Header("Collision")]
        [SerializeField] private float collisionRadius = 0.2f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private float yaw;
        private float pitch;
        private Vector3 positionVelocity;
        private bool lookEnabled = true;

        public Transform Target => target;
        public float Sensitivity => sensitivity;

        public void Configure(Transform followTarget)
        {
            target = followTarget;
            if (target != null)
                yaw = target.eulerAngles.y;
            pitch = startingPitch;
        }

        public void SetLookEnabled(bool enabled)
        {
            lookEnabled = enabled;
        }

        public void SetSensitivity(float value)
        {
            sensitivity = Mathf.Clamp(value, 0.2f, 5f);
        }

        private void Start()
        {
            if (target == null)
                return;

            yaw = target.eulerAngles.y;
            pitch = startingPitch;
            collisionMask &= ~(1 << LayerMask.NameToLayer("Ignore Raycast"));
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            if (lookEnabled && (GameManager.Instance == null || !GameManager.Instance.IsPaused))
            {
                yaw += Input.GetAxisRaw("Mouse X") * sensitivity;
                pitch -= Input.GetAxisRaw("Mouse Y") * sensitivity;
                pitch = Mathf.Clamp(pitch, minimumPitch, maximumPitch);
            }

            Vector3 focusPoint = target.position + focusOffset;
            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = focusPoint - orbitRotation * Vector3.forward * distance;
            Vector3 castOrigin = focusPoint;
            Vector3 castDirection = desiredPosition - castOrigin;
            float castDistance = castDirection.magnitude;

            if (castDistance > 0.01f && Physics.SphereCast(
                    castOrigin,
                    collisionRadius,
                    castDirection.normalized,
                    out RaycastHit hit,
                    castDistance,
                    collisionMask,
                    QueryTriggerInteraction.Ignore))
            {
                desiredPosition = castOrigin + castDirection.normalized * Mathf.Max(0.35f, hit.distance - 0.08f);
            }

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref positionVelocity,
                positionSmoothTime);

            Quaternion desiredRotation = Quaternion.LookRotation(focusPoint - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                1f - Mathf.Exp(-lookSmoothness * Time.deltaTime));
        }
    }
}
