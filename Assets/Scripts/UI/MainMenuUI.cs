using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject mainMenuPanel;

        [Header("Buttons")]
        public Button newCareerButton;
        public Button continueButton;
        public Button settingsButton;
        public Button quitButton;

        [Header("Text")]
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI versionText;

        private void Start()
        {
            newCareerButton.onClick.AddListener(OnNewCareer);
            continueButton.onClick.AddListener(OnContinue);
            quitButton.onClick.AddListener(OnQuit);

            // Disable continue if no save
            continueButton.interactable = GameManager.Instance.HasSave();

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            mainMenuPanel.SetActive(GameManager.Instance.CurrentState == GameState.MainMenu);
        }

        private void OnNewCareer()
        {
            GameManager.Instance.ChangeState(GameState.PlayerCreation);
        }

        private void OnContinue()
        {
            GameManager.Instance.LoadCareer();
        }

        private void OnQuit()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
