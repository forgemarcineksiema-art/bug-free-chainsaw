using System.Collections.Generic;

namespace PabloMedellin.Core
{
    public static class FirstRouteFactory
    {
        public const string MissionId = "first_route";
        public const string ContactTarget = "contact_hernan";
        public const string VehicleTarget = "vehicle_sedan_01";
        public const string CheckpointTarget = "checkpoint_centro_01";
        public const string DeliveryTarget = "delivery_warehouse_01";

        public static WorldStateStore CreateStartingWorld()
        {
            WorldStateStore store = new WorldStateStore();
            store.RegisterRegion(new RegionState("barrio_hills", "Barrio / Hills", RegionDensity.HillsideBarrio, ColorMood.ConcreteHeat, 20, 10, true));
            store.RegisterRegion(new RegionState("centro", "Medellin Centro", RegionDensity.DenseUrban, ColorMood.SunBurntGold, 5, 20, true));
            store.RegisterRegion(new RegionState("industrial", "Industrial / Warehouses", RegionDensity.Industrial, ColorMood.PoliceRedBlue, 0, 15, true));
            store.RegisterRegion(new RegionState("periphery_hacienda", "Periphery / Hacienda", RegionDensity.RuralEstate, ColorMood.HaciendaShadow, 10, 5, true));
            store.RegisterRegion(new RegionState("outskirts_routes", "Routes / Outskirts", RegionDensity.OpenRoute, ColorMood.HumidGreen, 0, 5, true));
            store.RegisterRegion(new RegionState("jungle_lab_route", "Lab / Jungle Route", RegionDensity.JungleRoute, ColorMood.HumidGreen, 0, 0, false));
            return store;
        }

        public static MissionRuntimeState CreateMission()
        {
            return MissionRunnerCore.BuildMission(
                MissionId,
                "First Route",
                new[]
                {
                    new ObjectiveDefinition("meet_hernan", "Meet Hernan at the hillside cantina.", ObjectiveKind.MeetContact, ContactTarget),
                    new ObjectiveDefinition("enter_sedan", "Get into the sedan.", ObjectiveKind.EnterVehicle, VehicleTarget),
                    new ObjectiveDefinition("cross_checkpoint", "Pass the Centro checkpoint without losing the cargo.", ObjectiveKind.CrossCheckpoint, CheckpointTarget),
                    new ObjectiveDefinition("deliver_cash", "Deliver the package to the warehouse.", ObjectiveKind.DeliverCargo, DeliveryTarget)
                },
                new string[0],
                new[] { "first_route_complete", "hernan_trust_seeded" },
                new List<RegionDelta>
                {
                    new RegionDelta("barrio_hills", 8, 4),
                    new RegionDelta("centro", 3, 8),
                    new RegionDelta("industrial", 10, 6)
                });
        }
    }
}
