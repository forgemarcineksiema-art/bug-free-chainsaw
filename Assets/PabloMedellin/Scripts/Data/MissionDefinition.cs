using System.Collections.Generic;
using PabloMedellin.Core;
using UnityEngine;

namespace PabloMedellin.Data
{
    [CreateAssetMenu(menuName = "Pablo Medellin/Mission Definition")]
    public sealed class MissionDefinition : ScriptableObject
    {
        public string id = FirstRouteFactory.MissionId;
        public string title = "First Route";
        public string startRegionId = "barrio_hills";
        public List<ObjectiveDefinition> objectives = new List<ObjectiveDefinition>();
        public List<string> requiredFlags = new List<string>();
        public List<string> consequenceFlags = new List<string>();
        public List<RegionDelta> completionRegionDeltas = new List<RegionDelta>();

        public MissionRuntimeState ToRuntimeState()
        {
            return MissionRunnerCore.BuildMission(id, title, objectives, requiredFlags, consequenceFlags, completionRegionDeltas);
        }
    }
}
