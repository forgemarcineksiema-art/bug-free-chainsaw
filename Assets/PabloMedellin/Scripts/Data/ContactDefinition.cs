using UnityEngine;

namespace PabloMedellin.Data
{
    [CreateAssetMenu(menuName = "Pablo Medellin/Contact Definition")]
    public sealed class ContactDefinition : ScriptableObject
    {
        public string id = string.Empty;
        public string displayName = string.Empty;
        public string role = string.Empty;
        [Range(0, 100)] public int loyalty;
        [Range(0, 100)] public int fear;
        public string regionId = string.Empty;
        [TextArea] public string dialogueEntry = string.Empty;
    }
}
