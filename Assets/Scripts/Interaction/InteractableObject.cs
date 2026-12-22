using UnityEngine;
using CyberDetective.Gameplay;

namespace CyberDetective.Interaction
{
    [DisallowMultipleComponent]
    public sealed class InteractableObject : MonoBehaviour, IInteractable
    {
        [Header("Investigation")]
        [SerializeField] private string displayName = "Unknown object";
        [SerializeField] private string investigationPrompt = "Investigate";
        [TextArea(2, 5)]
        [SerializeField] private string evidenceDescription = "There may be more here than first appears.";
        [SerializeField] private bool oneShot = true;
        [SerializeField] private bool countsAsEvidence = true;

        private bool hasBeenExamined;

        public string InteractionPrompt => hasBeenExamined && oneShot
            ? string.Empty
            : $"E  ·  {investigationPrompt}";

        public void Configure(string objectName, string prompt, string description, bool evidence = true)
        {
            displayName = objectName;
            investigationPrompt = prompt;
            evidenceDescription = description;
            countsAsEvidence = evidence;
        }

        public void Interact()
        {
            if (hasBeenExamined && oneShot)
                return;

            hasBeenExamined = true;
            if (GameManager.Instance != null)
                GameManager.Instance.ReportInvestigation(displayName, evidenceDescription, countsAsEvidence);
        }
    }
}
