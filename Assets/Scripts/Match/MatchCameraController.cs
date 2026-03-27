using UnityEngine;
using PitchRise.Systems;

namespace PitchRise.Match
{
    /// <summary>
    /// Camera follows the player during matches.
    /// Zooms out for menu/UI screens.
    /// </summary>
    public class MatchCameraController : MonoBehaviour
    {
        public float followSpeed = 5f;
        public float matchZoom = 6f;
        public float menuZoom = 7f;
        public float matchFollowWeight = 0.6f; // How much to follow player vs center

        private Camera cam;
        private Transform target;
        private bool isInMatch;

        private void Start()
        {
            cam = GetComponent<Camera>();
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged += OnStateChanged;
        }

        private void OnStateChanged(GameState state)
        {
            isInMatch = state == GameState.Match;

            if (isInMatch)
            {
                // Find the player
                var player = FindAnyObjectByType<PlayerMatchController>();
                target = player != null ? player.transform : null;
            }
            else
            {
                target = null;
                // Reset camera for UI
                transform.position = new Vector3(0, 0, -10);
            }
        }

        private void LateUpdate()
        {
            if (!isInMatch || target == null)
            {
                // Smoothly zoom to menu size
                if (cam != null)
                    cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, menuZoom, Time.deltaTime * 3f);
                return;
            }

            // During match: follow player with offset toward center
            Vector3 ballPos = Vector3.zero;
            var ball = MatchManager.Instance?.Ball;
            if (ball != null) ballPos = ball.transform.position;

            // Blend between player position and ball position
            Vector3 targetPos = Vector3.Lerp(ballPos, target.position, matchFollowWeight);
            targetPos.z = -10;

            // Clamp camera to pitch bounds
            float hw = 8.5f - cam.orthographicSize * cam.aspect;
            float hh = 5.5f - cam.orthographicSize;
            targetPos.x = Mathf.Clamp(targetPos.x, -Mathf.Max(0, hw), Mathf.Max(0, hw));
            targetPos.y = Mathf.Clamp(targetPos.y, -Mathf.Max(0, hh), Mathf.Max(0, hh));

            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

            // Zoom
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, matchZoom, Time.deltaTime * 3f);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
