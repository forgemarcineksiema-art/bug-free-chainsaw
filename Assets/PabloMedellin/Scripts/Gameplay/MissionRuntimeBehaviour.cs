using PabloMedellin.Core;
using PabloMedellin.Data;
using PabloMedellin.UI;
using UnityEngine;

namespace PabloMedellin.Gameplay
{
    public sealed class MissionRuntimeBehaviour : MonoBehaviour
    {
        [SerializeField] private MissionDefinition firstMission;
        [SerializeField] private WorldStateDefinition startingWorld;
        [SerializeField] private MissionHud hud;

        private MissionRunnerCore runner;
        private WorldStateStore worldState;

        public WorldStateStore WorldState => worldState;
        public MissionRuntimeState ActiveMission => runner?.ActiveMission;

        public void AttachHud(MissionHud value)
        {
            hud = value;
            RefreshHud();
        }

        private void Awake()
        {
            worldState = startingWorld != null ? startingWorld.CreateStore() : FirstRouteFactory.CreateStartingWorld();
            MissionRuntimeState mission = firstMission != null ? firstMission.ToRuntimeState() : FirstRouteFactory.CreateMission();
            runner = new MissionRunnerCore(worldState);
            runner.StartMission(mission);
            RefreshHud();
        }

        public bool CompleteObjective(ObjectiveKind kind, string targetId)
        {
            bool completed = runner != null && runner.CompleteObjective(kind, targetId);
            if (completed)
            {
                RefreshHud();
            }

            return completed;
        }

        private void RefreshHud()
        {
            if (hud == null || runner == null)
            {
                return;
            }

            hud.SetMission(runner.ActiveMission, worldState.Snapshot);
        }
    }
}
