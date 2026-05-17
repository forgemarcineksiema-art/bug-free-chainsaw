using System.Collections;
using NUnit.Framework;
using PabloMedellin.Core;
using PabloMedellin.Gameplay;
using UnityEngine;
using UnityEngine.TestTools;

namespace PabloMedellin.Tests
{
    public sealed class FirstRouteSmokeTests
    {
        [UnityTest]
        public IEnumerator RuntimeMissionAcceptsFirstRouteSequence()
        {
            GameObject host = new GameObject("Mission Runtime Test Host");
            MissionRuntimeBehaviour runtime = host.AddComponent<MissionRuntimeBehaviour>();

            yield return null;

            Assert.IsNotNull(runtime.ActiveMission);
            Assert.AreEqual(FirstRouteFactory.MissionId, runtime.ActiveMission.missionId);
            Assert.IsTrue(runtime.CompleteObjective(ObjectiveKind.MeetContact, FirstRouteFactory.ContactTarget));
            Assert.IsTrue(runtime.CompleteObjective(ObjectiveKind.EnterVehicle, FirstRouteFactory.VehicleTarget));
            Assert.IsTrue(runtime.CompleteObjective(ObjectiveKind.CrossCheckpoint, FirstRouteFactory.CheckpointTarget));
            Assert.IsTrue(runtime.CompleteObjective(ObjectiveKind.DeliverCargo, FirstRouteFactory.DeliveryTarget));
            Assert.IsTrue(runtime.WorldState.HasFlag("first_route_complete"));
        }
    }
}
