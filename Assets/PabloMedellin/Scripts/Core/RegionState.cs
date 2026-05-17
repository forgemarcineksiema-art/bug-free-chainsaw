using System;

namespace PabloMedellin.Core
{
    [Serializable]
    public sealed class RegionState
    {
        public string id = string.Empty;
        public string displayName = string.Empty;
        public RegionDensity density;
        public ColorMood colorMood;
        public int influence;
        public int heat;
        public bool unlocked;

        public RegionState()
        {
        }

        public RegionState(string id, string displayName, RegionDensity density, ColorMood colorMood, int influence, int heat, bool unlocked)
        {
            this.id = id;
            this.displayName = displayName;
            this.density = density;
            this.colorMood = colorMood;
            this.influence = influence;
            this.heat = heat;
            this.unlocked = unlocked;
        }
    }
}
