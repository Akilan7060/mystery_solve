using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using CyberDetective.CameraSystem;
using CyberDetective.Gameplay;

namespace CyberDetective.UI
{
    public sealed class DetectiveHUD : MonoBehaviour
    {
        [Header("In-game HUD")]
        public Text objectiveText;
        public Text interactionText;
        public GameObject interactionPromptRoot;
        public GameObject evidenceCardRoot;
        public Text evidenceTitleText;
        public Text evidenceBodyText;

        [Header("Menus")]
        public GameObject pauseMenuRoot;
        public GameObject settingsMenuRoot;
        public GameObject mainMenuRoot;
        public Button resumeButton;
        public Button settingsButton;
        public Button mainMenuButton;
        public Button settingsBackButton;
        public Button continueButton;
        public Slider sensitivitySlider;

        private Coroutine evidenceRoutine;

        public bool SettingsAreOpen => settingsMenuRoot != null && settingsMenuRoot.activeSelf;

        private void Awake()
        {
            if (resumeButton != null)
                resumeButton.onClick.AddListener(ResumeGame);
            if (settingsButton != null)
                settingsButton.onClick.AddListener(OpenSettings);
            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OpenMainMenu);
            if (settingsBackButton != null)
                settingsBackButton.onClick.AddListener(ReturnToPauseMenu);
            if (continueButton != null)
                continueButton.onClick.AddListener(ResumeGame);
            if (sensitivitySlider != null)
                sensitivitySlider.onValueChanged.AddListener(ApplySensitivity);

            HideInteractionPrompt();
            if (evidenceCardRoot != null)
                evidenceCardRoot.SetActive(false);
        }

        public void ShowInteractionPrompt(string message)
        {
            if (interactionText != null)
                interactionText.text = message;
            if (interactionPromptRoot != null && !interactionPromptRoot.activeSelf)
                interactionPromptRoot.SetActive(true);
        }

        public void HideInteractionPrompt()
        {
            if (interactionPromptRoot != null && interactionPromptRoot.activeSelf)
                interactionPromptRoot.SetActive(false);
        }

        public void SetObjective(string objective)
        {
            if (objectiveText != null)
                objectiveText.text = objective;
        }

        public void ShowEvidence(string title, string description)
        {
            if (evidenceTitleText != null)
                evidenceTitleText.text = title;
            if (evidenceBodyText != null)
                evidenceBodyText.text = description;
            if (evidenceCardRoot != null)
            {
                evidenceCardRoot.SetActive(true);
                if (evidenceRoutine != null)
                    StopCoroutine(evidenceRoutine);
                evidenceRoutine = StartCoroutine(HideEvidenceAfterDelay());
            }
        }

        public void ShowPauseMenu()
        {
            HideInteractionPrompt();
            SetActive(pauseMenuRoot, true);
            SetActive(settingsMenuRoot, false);
            SetActive(mainMenuRoot, false);
        }

        public void ShowSettingsMenu()
        {
            SetActive(pauseMenuRoot, false);
            SetActive(settingsMenuRoot, true);
            SetActive(mainMenuRoot, false);
            if (sensitivitySlider != null && GameManager.Instance != null)
            {
                ThirdPersonCamera cameraRig = GameManager.Instance.CameraRig;
                if (cameraRig != null)
                    sensitivitySlider.SetValueWithoutNotify(cameraRig.Sensitivity);
            }
        }

        public void ShowMainMenu()
        {
            HideInteractionPrompt();
            SetActive(pauseMenuRoot, false);
            SetActive(settingsMenuRoot, false);
            SetActive(mainMenuRoot, true);
        }

        public void ShowGameplay()
        {
            SetActive(pauseMenuRoot, false);
            SetActive(settingsMenuRoot, false);
            SetActive(mainMenuRoot, false);
        }

        private IEnumerator HideEvidenceAfterDelay()
        {
            yield return new WaitForSecondsRealtime(5f);
            SetActive(evidenceCardRoot, false);
            evidenceRoutine = null;
        }

        private void ResumeGame()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.Resume();
        }

        private void OpenSettings()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OpenSettings();
        }

        private void OpenMainMenu()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OpenMainMenu();
        }

        private void ReturnToPauseMenu()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ReturnToPauseMenu();
        }

        private void ApplySensitivity(float value)
        {
            if (GameManager.Instance != null && GameManager.Instance.CameraRig != null)
                GameManager.Instance.CameraRig.SetSensitivity(value);
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null && target.activeSelf != active)
                target.SetActive(active);
        }
    }
}
