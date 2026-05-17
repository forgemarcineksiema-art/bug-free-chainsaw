using System;

namespace PabloMedellin.Core
{
    [Serializable]
    public sealed class ObjectiveDefinition
    {
        public string id = string.Empty;
        public string displayText = string.Empty;
        public ObjectiveKind kind;
        public string targetId = string.Empty;

        public ObjectiveDefinition()
        {
        }

        public ObjectiveDefinition(string id, string displayText, ObjectiveKind kind, string targetId)
        {
            this.id = id;
            this.displayText = displayText;
            this.kind = kind;
            this.targetId = targetId;
        }
    }
}
