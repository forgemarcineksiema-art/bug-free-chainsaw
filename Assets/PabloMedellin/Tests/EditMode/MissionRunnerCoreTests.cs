using NUnit.Framework;
using PabloMedellin.Core;

namespace PabloMedellin.Tests
{
    public sealed class MissionRunnerCoreTests
    {
        [Test]
        public void FirstRouteCompletesObjectivesAndAppliesRegionConsequences()
        {
            WorldStateStore store = FirstRouteFactory.CreateStartingWorld();
            MissionRunnerCore runner = new MissionRunnerCore(store);

            Assert.IsTrue(runner.StartMission(FirstRouteFactory.CreateMission()));
            Assert.IsTrue(runner.CompleteObjective(ObjectiveKind.MeetContact, FirstRouteFactory.ContactTarget));
            Assert.IsTrue(runner.CompleteObjective(ObjectiveKind.EnterVehicle, FirstRouteFactory.VehicleTarget));
            Assert.IsTrue(runner.CompleteObjective(ObjectiveKind.CrossCheckpoint, FirstRouteFactory.CheckpointTarget));
            Assert.IsTrue(runner.CompleteObjective(ObjectiveKind.DeliverCargo, FirstRouteFactory.DeliveryTarget));

            Assert.IsTrue(store.HasFlag("first_route_complete"));
            Assert.AreEqual(28, store.Snapshot.FindRegion("barrio_hills").influence);
            Assert.AreEqual(28, store.Snapshot.FindRegion("centro").heat);
            Assert.AreEqual(10, store.Snapshot.FindRegion("industrial").influence);
        }

        [Test]
        public void WorldStateRoundTripsThroughSaveText()
        {
            WorldStateStore store = FirstRouteFactory.CreateStartingWorld();
            store.Snapshot.activeMissionId = FirstRouteFactory.MissionId;
            store.MarkObjectiveCompleted("meet_hernan");
            store.AddFlag("hernan_trust_seeded");

            WorldStateStore loaded = WorldStateStore.FromSaveText(store.ToSaveText());

            Assert.AreEqual(FirstRouteFactory.MissionId, loaded.Snapshot.activeMissionId);
            Assert.Contains("meet_hernan", loaded.Snapshot.completedObjectiveIds);
            Assert.IsTrue(loaded.HasFlag("hernan_trust_seeded"));
            Assert.AreEqual("Barrio / Hills", loaded.Snapshot.FindRegion("barrio_hills").displayName);
        }
    }
}
