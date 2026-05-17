using PabloMedellin.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PabloMedellin.Gameplay
{
    public sealed class InteractionController : MonoBehaviour
    {
        [SerializeField] private float radius = 2.4f;
        [SerializeField] private LayerMask interactionMask = ~0;
        [SerializeField] private InteractionPrompt prompt;

        private IInteractable current;

        public GameObject CurrentVehicle { get; set; }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (!context.performed || current == null)
            {
                return;
            }

            current.Interact(this);
        }

        private void Update()
        {
            current = FindNearest();
            if (prompt != null)
            {
                prompt.SetPrompt(current != null ? current.Prompt : string.Empty);
            }

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && current != null)
            {
                current.Interact(this);
            }
        }

        private IInteractable FindNearest()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, radius, interactionMask, QueryTriggerInteraction.Collide);
            IInteractable best = null;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                IInteractable interactable = hits[i].GetComponentInParent<IInteractable>();
                if (interactable == null)
                {
                    continue;
                }

                float distance = Vector3.SqrMagnitude(hits[i].transform.position - transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = interactable;
                }
            }

            return best;
        }
    }
}
