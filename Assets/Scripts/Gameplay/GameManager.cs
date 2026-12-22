using UnityEngine;
using CyberDetective.CameraSystem;
using CyberDetective.Player;
using CyberDetective.UI;

namespace CyberDetective.Gameplay
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private DetectiveController playerController;
        [SerializeField] private ThirdPersonCamera cameraRig;
        [SerializeField] private DetectiveHUD hud;

        public bool IsPaused { get; private set; }
        public ThirdPersonCamera CameraRig => cameraRig;
        public DetectiveHUD HUD => hud;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = 1f;
        }

        public void Configure(DetectiveController player, ThirdPersonCamera cameraController, DetectiveHUD gameHud)
        {
            playerController = player;
            cameraRig = cameraController;
            hud = gameHud;
        }

        private void Start()
        {
            if (hud != null)
                hud.ShowGameplay();
            Resume();
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape))
                return;

            if (!IsPaused)
                Pause();
            else if (hud != null && hud.SettingsAreOpen)
                ReturnToPauseMenu();
            else
                Resume();
        }

        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (cameraRig != null)
                cameraRig.SetLookEnabled(false);
            if (hud != null)
                hud.ShowPauseMenu();
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (cameraRig != null)
                cameraRig.SetLookEnabled(true);
            if (hud != null)
                hud.ShowGameplay();
        }

        public void OpenSettings()
        {
            IsPaused = true;
            if (hud != null)
                hud.ShowSettingsMenu();
        }

        public void OpenMainMenu()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (cameraRig != null)
                cameraRig.SetLookEnabled(false);
            if (hud != null)
                hud.ShowMainMenu();
        }

        public void ReturnToPauseMenu()
        {
            IsPaused = true;
            if (hud != null)
                hud.ShowPauseMenu();
        }

        public void ReportInvestigation(string itemName, string description, bool countsAsEvidence)
        {
            if (hud != null)
                hud.ShowEvidence(itemName, description);

            if (countsAsEvidence && hud != null)
                hud.SetObjective("Evidence secured. Review the witness's final transmission.");
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Instance = null;
            }
        }
    }
}
