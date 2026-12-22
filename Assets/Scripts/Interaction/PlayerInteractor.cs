using UnityEngine;
using CyberDetective.Gameplay;
using CyberDetective.UI;

namespace CyberDetective.Interaction
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private DetectiveHUD hud;
        [SerializeField] private float interactionRange = 2.8f;
        [SerializeField] private LayerMask interactionLayers = ~0;

        private IInteractable currentTarget;

        public void Configure(Camera cameraReference, DetectiveHUD hudReference)
        {
            viewCamera = cameraReference;
            hud = hudReference;
            int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");
            if (ignoreRaycastLayer >= 0)
                interactionLayers &= ~(1 << ignoreRaycastLayer);
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
            {
                ClearTarget();
                return;
            }

            FindTarget();
            if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
            {
                IInteractable target = currentTarget;
                target.Interact();
                FindTarget();
            }
        }

        private void FindTarget()
        {
            currentTarget = null;
            if (viewCamera == null)
            {
                ClearPrompt();
                return;
            }

            Ray centerRay = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (Physics.Raycast(centerRay, out RaycastHit hit, interactionRange, interactionLayers, QueryTriggerInteraction.Ignore))
            {
                MonoBehaviour[] components = hit.collider.GetComponentsInParent<MonoBehaviour>();
                for (int i = 0; i < components.Length; i++)
                {
                    if (components[i] is IInteractable interactable && !string.IsNullOrEmpty(interactable.InteractionPrompt))
                    {
                        currentTarget = interactable;
                        break;
                    }
                }
            }

            if (currentTarget != null)
            {
                if (hud != null)
                    hud.ShowInteractionPrompt(currentTarget.InteractionPrompt);
            }
            else
            {
                ClearPrompt();
            }
        }

        private void ClearTarget()
        {
            currentTarget = null;
            ClearPrompt();
        }

        private void ClearPrompt()
        {
            if (hud != null)
                hud.HideInteractionPrompt();
        }
    }
}
