using PabloMedellin.Core;

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

WorldStateStore store = FirstRouteFactory.CreateStartingWorld();
MissionRunnerCore runner = new MissionRunnerCore(store);

Assert(runner.StartMission(FirstRouteFactory.CreateMission()), "First Route should start.");
Assert(runner.ActiveMission.ActiveObjective?.kind == ObjectiveKind.MeetContact, "First objective should be contact.");
Assert(runner.CompleteObjective(ObjectiveKind.MeetContact, FirstRouteFactory.ContactTarget), "Contact objective should complete.");
Assert(runner.CompleteObjective(ObjectiveKind.EnterVehicle, FirstRouteFactory.VehicleTarget), "Vehicle objective should complete.");
Assert(runner.CompleteObjective(ObjectiveKind.CrossCheckpoint, FirstRouteFactory.CheckpointTarget), "Checkpoint objective should complete.");
Assert(runner.CompleteObjective(ObjectiveKind.DeliverCargo, FirstRouteFactory.DeliveryTarget), "Delivery objective should complete.");

Assert(store.HasFlag("first_route_complete"), "Completion flag should be applied.");
Assert(store.Snapshot.FindRegion("barrio_hills")?.influence == 28, "Barrio influence should increase.");
Assert(store.Snapshot.FindRegion("centro")?.heat == 28, "Centro heat should increase.");
Assert(store.Snapshot.FindRegion("industrial")?.influence == 10, "Industrial influence should increase.");

string saveText = store.ToSaveText();
WorldStateStore loaded = WorldStateStore.FromSaveText(saveText);
Assert(loaded.HasFlag("first_route_complete"), "Loaded save should preserve flags.");
Assert(loaded.Snapshot.FindRegion("industrial")?.heat == 21, "Loaded save should preserve region heat.");

Console.WriteLine("Domain smoke tests passed.");
