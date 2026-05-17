using System.Collections.Generic;

namespace PabloMedellin.Core
{
    public sealed class MissionRuntimeState
    {
        public string missionId = string.Empty;
        public string title = string.Empty;
        public readonly List<MissionObjectiveState> objectives = new List<MissionObjectiveState>();
        public readonly List<string> requiredFlags = new List<string>();
        public readonly List<string> consequenceFlags = new List<string>();
        public readonly List<RegionDelta> completionRegionDeltas = new List<RegionDelta>();

        public bool IsComplete
        {
            get
            {
                if (objectives.Count == 0)
                {
                    return false;
                }

                for (int i = 0; i < objectives.Count; i++)
                {
                    if (!objectives[i].IsCompleted)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public MissionObjectiveState ActiveObjective
        {
            get
            {
                for (int i = 0; i < objectives.Count; i++)
                {
                    if (objectives[i].IsActive)
                    {
                        return objectives[i];
                    }
                }

                return null;
            }
        }
    }
}
