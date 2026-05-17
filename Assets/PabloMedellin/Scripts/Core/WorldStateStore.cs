using System.Collections.Generic;
using System.Text;

namespace PabloMedellin.Core
{
    public sealed class WorldStateStore
    {
        public WorldStateSnapshot Snapshot { get; } = new WorldStateSnapshot();

        public bool HasFlag(string flag)
        {
            return Snapshot.storyFlags.Contains(flag);
        }

        public void AddFlag(string flag)
        {
            if (!string.IsNullOrWhiteSpace(flag) && !Snapshot.storyFlags.Contains(flag))
            {
                Snapshot.storyFlags.Add(flag);
            }
        }

        public void MarkObjectiveCompleted(string objectiveId)
        {
            if (!string.IsNullOrWhiteSpace(objectiveId) && !Snapshot.completedObjectiveIds.Contains(objectiveId))
            {
                Snapshot.completedObjectiveIds.Add(objectiveId);
            }
        }

        public void RegisterRegion(RegionState region)
        {
            RegionState existing = Snapshot.FindRegion(region.id);
            if (existing == null)
            {
                Snapshot.regions.Add(region);
                return;
            }

            existing.displayName = region.displayName;
            existing.density = region.density;
            existing.colorMood = region.colorMood;
            existing.influence = region.influence;
            existing.heat = region.heat;
            existing.unlocked = region.unlocked;
        }

        public void ApplyRegionDelta(RegionDelta delta)
        {
            RegionState region = Snapshot.FindRegion(delta.regionId);
            if (region == null)
            {
                return;
            }

            region.influence = Clamp(region.influence + delta.influenceDelta, 0, 100);
            region.heat = Clamp(region.heat + delta.heatDelta, 0, 100);
        }

        public string ToSaveText()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine($"activeMission={Snapshot.activeMissionId}");
            builder.AppendLine($"objectives={string.Join(",", Snapshot.completedObjectiveIds)}");
            builder.AppendLine($"flags={string.Join(",", Snapshot.storyFlags)}");
            for (int i = 0; i < Snapshot.regions.Count; i++)
            {
                RegionState region = Snapshot.regions[i];
                builder.AppendLine($"region={region.id}|{region.displayName}|{region.density}|{region.colorMood}|{region.influence}|{region.heat}|{region.unlocked}");
            }

            return builder.ToString();
        }

        public static WorldStateStore FromSaveText(string saveText)
        {
            WorldStateStore store = new WorldStateStore();
            if (string.IsNullOrWhiteSpace(saveText))
            {
                return store;
            }

            string[] lines = saveText.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.StartsWith("activeMission="))
                {
                    store.Snapshot.activeMissionId = line.Substring("activeMission=".Length);
                }
                else if (line.StartsWith("objectives="))
                {
                    AddCsv(line.Substring("objectives=".Length), store.Snapshot.completedObjectiveIds);
                }
                else if (line.StartsWith("flags="))
                {
                    AddCsv(line.Substring("flags=".Length), store.Snapshot.storyFlags);
                }
                else if (line.StartsWith("region="))
                {
                    string[] parts = line.Substring("region=".Length).Split('|');
                    if (parts.Length == 7)
                    {
                        store.Snapshot.regions.Add(new RegionState(
                            parts[0],
                            parts[1],
                            ParseEnum(parts[2], RegionDensity.DenseUrban),
                            ParseEnum(parts[3], ColorMood.SunBurntGold),
                            ParseInt(parts[4]),
                            ParseInt(parts[5]),
                            parts[6] == "True"));
                    }
                }
            }

            return store;
        }

        private static void AddCsv(string csv, List<string> target)
        {
            if (string.IsNullOrWhiteSpace(csv))
            {
                return;
            }

            string[] values = csv.Split(',');
            for (int i = 0; i < values.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(values[i]))
                {
                    target.Add(values[i]);
                }
            }
        }

        private static T ParseEnum<T>(string value, T fallback) where T : struct
        {
            T result;
            return System.Enum.TryParse(value, out result) ? result : fallback;
        }

        private static int ParseInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
