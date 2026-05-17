using UnityEngine;
using UnityEngine.InputSystem;

namespace PabloMedellin.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [SerializeField] private float acceleration = 15f;
        [SerializeField] private float steerTorque = 85f;
        [SerializeField] private float maxSpeed = 18f;

        private Rigidbody body;
        private Vector2 driveInput;

        public bool IsDriven { get; set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void OnDrive(InputAction.CallbackContext context)
        {
            driveInput = context.ReadValue<Vector2>();
        }

        private void FixedUpdate()
        {
            if (!IsDriven)
            {
                return;
            }

            if (Keyboard.current != null)
            {
                driveInput = Vector2.zero;
                if (Keyboard.current.wKey.isPressed)
                {
                    driveInput.y += 1f;
                }

                if (Keyboard.current.sKey.isPressed)
                {
                    driveInput.y -= 1f;
                }

                if (Keyboard.current.dKey.isPressed)
                {
                    driveInput.x += 1f;
                }

                if (Keyboard.current.aKey.isPressed)
                {
                    driveInput.x -= 1f;
                }
            }

            Vector3 planarVelocity = body.linearVelocity;
            planarVelocity.y = 0f;

            if (planarVelocity.magnitude < maxSpeed)
            {
                body.AddForce(transform.forward * (driveInput.y * acceleration), ForceMode.Acceleration);
            }

            body.AddTorque(Vector3.up * (driveInput.x * steerTorque), ForceMode.Acceleration);
        }
    }
}
