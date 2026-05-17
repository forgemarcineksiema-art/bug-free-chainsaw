using System;

namespace PabloMedellin.Core
{
    [Serializable]
    public sealed class MissionObjectiveState
    {
        public string id = string.Empty;
        public string displayText = string.Empty;
        public ObjectiveKind kind;
        public string targetId = string.Empty;
        public ObjectiveStatus status = ObjectiveStatus.Locked;

        public bool IsActive => status == ObjectiveStatus.Active;
        public bool IsCompleted => status == ObjectiveStatus.Completed;
    }
}
