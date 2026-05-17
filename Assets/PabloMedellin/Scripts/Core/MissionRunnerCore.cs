using System;
using System.Collections.Generic;

namespace PabloMedellin.Core
{
    public sealed class MissionRunnerCore
    {
        private readonly WorldStateStore worldState;
        private MissionRuntimeState activeMission;
        private bool completionApplied;

        public MissionRunnerCore(WorldStateStore worldState)
        {
            this.worldState = worldState ?? throw new ArgumentNullException(nameof(worldState));
        }

        public MissionRuntimeState ActiveMission => activeMission;

        public bool StartMission(MissionRuntimeState mission)
        {
            if (mission == null || mission.objectives.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < mission.requiredFlags.Count; i++)
            {
                if (!worldState.HasFlag(mission.requiredFlags[i]))
                {
                    return false;
                }
            }

            activeMission = mission;
            completionApplied = false;
            worldState.Snapshot.activeMissionId = mission.missionId;

            for (int i = 0; i < activeMission.objectives.Count; i++)
            {
                activeMission.objectives[i].status = i == 0 ? ObjectiveStatus.Active : ObjectiveStatus.Locked;
            }

            return true;
        }

        public bool CompleteObjective(ObjectiveKind kind, string targetId)
        {
            if (activeMission == null)
            {
                return false;
            }

            MissionObjectiveState objective = activeMission.ActiveObjective;
            if (objective == null || objective.kind != kind || objective.targetId != targetId)
            {
                return false;
            }

            objective.status = ObjectiveStatus.Completed;
            worldState.MarkObjectiveCompleted(objective.id);
            AdvanceToNextObjective();

            if (activeMission.IsComplete)
            {
                ApplyCompletionConsequences();
            }

            return true;
        }

        public static MissionRuntimeState BuildMission(
            string missionId,
            string title,
            IEnumerable<ObjectiveDefinition> objectiveDefinitions,
            IEnumerable<string> requiredFlags,
            IEnumerable<string> consequenceFlags,
            IEnumerable<RegionDelta> completionRegionDeltas)
        {
            MissionRuntimeState state = new MissionRuntimeState
            {
                missionId = missionId,
                title = title
            };

            foreach (ObjectiveDefinition definition in objectiveDefinitions)
            {
                state.objectives.Add(new MissionObjectiveState
                {
                    id = definition.id,
                    displayText = definition.displayText,
                    kind = definition.kind,
                    targetId = definition.targetId,
                    status = ObjectiveStatus.Locked
                });
            }

            AddRange(requiredFlags, state.requiredFlags);
            AddRange(consequenceFlags, state.consequenceFlags);
            AddRange(completionRegionDeltas, state.completionRegionDeltas);
            return state;
        }

        private void AdvanceToNextObjective()
        {
            for (int i = 0; i < activeMission.objectives.Count; i++)
            {
                if (activeMission.objectives[i].status == ObjectiveStatus.Locked)
                {
                    activeMission.objectives[i].status = ObjectiveStatus.Active;
                    return;
                }
            }
        }

        private void ApplyCompletionConsequences()
        {
            if (completionApplied)
            {
                return;
            }

            completionApplied = true;
            worldState.Snapshot.activeMissionId = string.Empty;

            for (int i = 0; i < activeMission.consequenceFlags.Count; i++)
            {
                worldState.AddFlag(activeMission.consequenceFlags[i]);
            }

            for (int i = 0; i < activeMission.completionRegionDeltas.Count; i++)
            {
                worldState.ApplyRegionDelta(activeMission.completionRegionDeltas[i]);
            }
        }

        private static void AddRange<T>(IEnumerable<T> source, List<T> target)
        {
            if (source == null)
            {
                return;
            }

            foreach (T value in source)
            {
                target.Add(value);
            }
        }
    }
}
