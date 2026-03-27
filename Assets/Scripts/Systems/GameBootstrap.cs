using UnityEngine;
using UnityEngine.EventSystems;
using PitchRise.Match;
using PitchRise.UI;

namespace PitchRise.Systems
{
    /// <summary>
    /// Attach this script to an empty GameObject in the scene.
    /// It bootstraps the entire game — creating all managers, UI, and the pitch.
    /// No manual Unity editor setup required beyond adding this single component.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            // Ensure we only have one bootstrap
            if (FindObjectsByType<GameBootstrap>(FindObjectsSortMode.None).Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            SetupCamera();
            SetupEventSystem();
            SetupGameManager();
            SetupUI();
            SetupPitch();
        }

        private void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var camObj = new GameObject("Main Camera");
                cam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
            }

            cam.orthographic = true;
            cam.orthographicSize = 7f;
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.08f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = new Vector3(0, 0, -10);

            // Add camera controller for match
            if (cam.GetComponent<MatchCameraController>() == null)
                cam.gameObject.AddComponent<MatchCameraController>();
        }

        private void SetupEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var esObj = new GameObject("EventSystem");
                esObj.AddComponent<EventSystem>();
                esObj.AddComponent<StandaloneInputModule>();
            }
        }

        private void SetupGameManager()
        {
            if (GameManager.Instance == null)
            {
                var gmObj = new GameObject("GameManager");
                gmObj.AddComponent<GameManager>();
            }
        }

        private void SetupUI()
        {
            var uiObj = new GameObject("UIManager");
            uiObj.AddComponent<UISetup>();
        }

        private void SetupPitch()
        {
            var pitchObj = new GameObject("Pitch");
            var pitchRenderer = pitchObj.AddComponent<PitchRenderer>();

            // Pitch is only visible during matches
            var pitchToggle = pitchObj.AddComponent<PitchVisibilityToggle>();
            pitchObj.SetActive(false); // hidden by default
        }
    }

    /// <summary>
    /// Toggles pitch visibility based on game state.
    /// </summary>
    public class PitchVisibilityToggle : MonoBehaviour
    {
        private void Start()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += OnStateChanged;
        }

        private void OnStateChanged(GameState state)
        {
            gameObject.SetActive(state == GameState.Match);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
