using PabloMedellin.Core;
using PabloMedellin.Data;
using UnityEngine;

namespace PabloMedellin.Gameplay
{
    public sealed class ContactInteraction : MonoBehaviour, IInteractable
    {
        [SerializeField] private ContactDefinition contact;
        [SerializeField] private MissionRuntimeBehaviour missionRuntime;
        [SerializeField] private string targetId = FirstRouteFactory.ContactTarget;

        public string Prompt => contact != null ? $"Talk to {contact.displayName}" : "Talk";

        public void Interact(InteractionController controller)
        {
            if (missionRuntime != null)
            {
                missionRuntime.CompleteObjective(ObjectiveKind.MeetContact, targetId);
            }
        }
    }
}
