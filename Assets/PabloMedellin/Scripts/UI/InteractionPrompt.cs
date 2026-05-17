using TMPro;
using UnityEngine;

namespace PabloMedellin.UI
{
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        public void SetPrompt(string text)
        {
            if (label == null)
            {
                return;
            }

            label.text = string.IsNullOrWhiteSpace(text) ? string.Empty : $"E - {text}";
        }
    }
}
