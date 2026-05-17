using System.Collections.Generic;
using PabloMedellin.Core;
using UnityEngine;

namespace PabloMedellin.Data
{
    [CreateAssetMenu(menuName = "Pablo Medellin/World State Definition")]
    public sealed class WorldStateDefinition : ScriptableObject
    {
        public List<RegionDefinition> regions = new List<RegionDefinition>();

        public WorldStateStore CreateStore()
        {
            WorldStateStore store = new WorldStateStore();
            for (int i = 0; i < regions.Count; i++)
            {
                if (regions[i] != null)
                {
                    store.RegisterRegion(regions[i].ToState());
                }
            }

            return store;
        }
    }
}
