using UnityEngine;
using UnityEngine.InputSystem;

namespace PabloMedellin.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 4.5f;
        [SerializeField] private float turnSpeed = 720f;
        [SerializeField] private Transform cameraRoot;

        private CharacterController controller;
        private Vector2 moveInput;
        private float verticalVelocity;

        public bool MovementLocked { get; set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        private void Update()
        {
            if (Keyboard.current != null)
            {
                moveInput = Vector2.zero;
                if (Keyboard.current.wKey.isPressed)
                {
                    moveInput.y += 1f;
                }

                if (Keyboard.current.sKey.isPressed)
                {
                    moveInput.y -= 1f;
                }

                if (Keyboard.current.dKey.isPressed)
                {
                    moveInput.x += 1f;
                }

                if (Keyboard.current.aKey.isPressed)
                {
                    moveInput.x -= 1f;
                }
            }

            if (MovementLocked)
            {
                return;
            }

            Vector3 forward = cameraRoot != null ? cameraRoot.forward : Vector3.forward;
            Vector3 right = cameraRoot != null ? cameraRoot.right : Vector3.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 desired = forward * moveInput.y + right * moveInput.x;
            if (desired.sqrMagnitude > 1f)
            {
                desired.Normalize();
            }

            if (desired.sqrMagnitude > 0.001f)
            {
                Quaternion rotation = Quaternion.LookRotation(desired, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -1f;
            }

            verticalVelocity += Physics.gravity.y * Time.deltaTime;
            Vector3 velocity = desired * walkSpeed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
