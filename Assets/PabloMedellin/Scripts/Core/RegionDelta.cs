using System;

namespace PabloMedellin.Core
{
    [Serializable]
    public sealed class RegionDelta
    {
        public string regionId = string.Empty;
        public int influenceDelta;
        public int heatDelta;

        public RegionDelta()
        {
        }

        public RegionDelta(string regionId, int influenceDelta, int heatDelta)
        {
            this.regionId = regionId;
            this.influenceDelta = influenceDelta;
            this.heatDelta = heatDelta;
        }
    }
}
