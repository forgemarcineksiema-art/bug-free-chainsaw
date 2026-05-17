using PabloMedellin.Core;
using UnityEngine;

namespace PabloMedellin.Data
{
    [CreateAssetMenu(menuName = "Pablo Medellin/Region Definition")]
    public sealed class RegionDefinition : ScriptableObject
    {
        public string id = string.Empty;
        public string displayName = string.Empty;
        public RegionDensity density = RegionDensity.DenseUrban;
        public ColorMood colorMood = ColorMood.SunBurntGold;
        [Range(0, 100)] public int influence;
        [Range(0, 100)] public int heat;
        public bool unlocked = true;

        public RegionState ToState()
        {
            return new RegionState(id, displayName, density, colorMood, influence, heat, unlocked);
        }
    }
}
