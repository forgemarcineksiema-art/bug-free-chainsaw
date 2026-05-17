using System;
using System.Collections.Generic;

namespace PabloMedellin.Core
{
    [Serializable]
    public sealed class WorldStateSnapshot
    {
        public string activeMissionId = string.Empty;
        public readonly List<string> completedObjectiveIds = new List<string>();
        public readonly List<string> storyFlags = new List<string>();
        public readonly List<RegionState> regions = new List<RegionState>();

        public RegionState FindRegion(string regionId)
        {
            for (int i = 0; i < regions.Count; i++)
            {
                if (regions[i].id == regionId)
                {
                    return regions[i];
                }
            }

            return null;
        }
    }
}
