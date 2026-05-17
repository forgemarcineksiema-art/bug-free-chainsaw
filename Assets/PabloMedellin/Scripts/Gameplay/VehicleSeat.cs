using PabloMedellin.Core;
using UnityEngine;

namespace PabloMedellin.Gameplay
{
    public sealed class VehicleSeat : MonoBehaviour, IInteractable
    {
        [SerializeField] private string targetId = FirstRouteFactory.VehicleTarget;
        [SerializeField] private Transform driverSeat;
        [SerializeField] private VehicleController vehicle;
        [SerializeField] private MissionRuntimeBehaviour missionRuntime;

        public string Prompt => "Enter vehicle";

        public void Interact(InteractionController controller)
        {
            if (driverSeat != null)
            {
                controller.transform.SetPositionAndRotation(driverSeat.position, driverSeat.rotation);
            }

            if (vehicle != null)
            {
                controller.transform.SetParent(vehicle.transform, true);
                PlayerMotor motor = controller.GetComponent<PlayerMotor>();
                if (motor != null)
                {
                    motor.MovementLocked = true;
                }
            }

            controller.CurrentVehicle = vehicle != null ? vehicle.gameObject : gameObject;
            if (vehicle != null)
            {
                vehicle.IsDriven = true;
            }

            missionRuntime?.CompleteObjective(ObjectiveKind.EnterVehicle, targetId);
        }
    }
}
