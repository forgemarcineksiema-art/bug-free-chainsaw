using PabloMedellin.Core;
using UnityEngine;

namespace PabloMedellin.Gameplay
{
    public sealed class MissionTrigger : MonoBehaviour
    {
        [SerializeField] private MissionRuntimeBehaviour missionRuntime;
        [SerializeField] private ObjectiveKind objectiveKind;
        [SerializeField] private string targetId = string.Empty;
        [SerializeField] private bool requireVehicle;

        private void OnTriggerEnter(Collider other)
        {
            if (requireVehicle && other.GetComponentInParent<VehicleController>() != null)
            {
                missionRuntime?.CompleteObjective(objectiveKind, targetId);
                return;
            }

            InteractionController controller = other.GetComponentInParent<InteractionController>();
            if (controller == null)
            {
                return;
            }

            if (requireVehicle && controller.CurrentVehicle == null)
            {
                return;
            }

            missionRuntime?.CompleteObjective(objectiveKind, targetId);
        }
    }
}
