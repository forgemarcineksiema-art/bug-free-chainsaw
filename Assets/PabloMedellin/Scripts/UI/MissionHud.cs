using System.Text;
using PabloMedellin.Core;
using TMPro;
using UnityEngine;

namespace PabloMedellin.UI
{
    public sealed class MissionHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text missionLabel;
        [SerializeField] private TMP_Text worldStateLabel;

        public void SetMission(MissionRuntimeState mission, WorldStateSnapshot snapshot)
        {
            if (missionLabel != null)
            {
                missionLabel.text = BuildMissionText(mission);
            }

            if (worldStateLabel != null)
            {
                worldStateLabel.text = BuildWorldText(snapshot);
            }
        }

        private static string BuildMissionText(MissionRuntimeState mission)
        {
            if (mission == null)
            {
                return "No active mission";
            }

            StringBuilder builder = new StringBuilder();
            builder.AppendLine(mission.title);
            for (int i = 0; i < mission.objectives.Count; i++)
            {
                MissionObjectiveState objective = mission.objectives[i];
                string marker = objective.status == ObjectiveStatus.Completed ? "OK" : objective.status == ObjectiveStatus.Active ? ">>" : "--";
                builder.AppendLine($"{marker} {objective.displayText}");
            }

            return builder.ToString();
        }

        private static string BuildWorldText(WorldStateSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < snapshot.regions.Count; i++)
            {
                RegionState region = snapshot.regions[i];
                builder.AppendLine($"{region.displayName}: influence {region.influence}, heat {region.heat}");
            }

            return builder.ToString();
        }
    }
}
