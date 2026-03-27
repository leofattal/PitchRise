using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Models;
using PitchRise.Systems;
using PitchRise.Match;

namespace PitchRise.UI
{
    public class MatchUI : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject preMatchPanel;
        public GameObject matchHUDPanel;
        public GameObject postMatchPanel;

        [Header("Pre-Match")]
        public TextMeshProUGUI preMatchTitle;
        public TextMeshProUGUI opponentInfoText;
        public TextMeshProUGUI playerStatusText;
        public Button startMatchButton;

        [Header("Match HUD")]
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI minuteText;
        public TextMeshProUGUI halfText;
        public TextMeshProUGUI homeTeamText;
        public TextMeshProUGUI awayTeamText;
        public Slider staminaBar;
        public Button pauseButton;

        [Header("Post-Match")]
        public TextMeshProUGUI resultText;
        public TextMeshProUGUI finalScoreText;
        public TextMeshProUGUI ratingText;
        public TextMeshProUGUI ratingLabelText;
        public TextMeshProUGUI statsBreakdownText;
        public TextMeshProUGUI xpEarnedText;
        public TextMeshProUGUI motmText;
        public Button continueButton;

        private MatchManager matchManager;
        private MatchResult lastResult;

        private void Start()
        {
            startMatchButton.onClick.AddListener(OnStartMatch);
            continueButton.onClick.AddListener(OnContinue);
            if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();

            if (state == GameState.PreMatch)
                ShowPreMatch();
            else if (state == GameState.PostMatch)
                ShowPostMatch();
        }

        private void UpdateVisibility()
        {
            var state = GameManager.Instance.CurrentState;
            preMatchPanel.SetActive(state == GameState.PreMatch);
            matchHUDPanel.SetActive(state == GameState.Match);
            postMatchPanel.SetActive(state == GameState.PostMatch);
        }

        private void ShowPreMatch()
        {
            var career = GameManager.Instance.CurrentCareer;
            var week = career.GetCurrentWeek();
            var opponent = career.GetClubById(week.matchOpponentId);
            var playerClub = career.GetPlayerClub();

            string venue = week.isHome ? "HOME" : "AWAY";
            preMatchTitle.text = $"Week {career.currentWeek} - Match Day";

            string homeTeam = week.isHome ? playerClub.clubName : opponent.clubName;
            string awayTeam = week.isHome ? opponent.clubName : playerClub.clubName;
            opponentInfoText.text = $"{homeTeam}  vs  {awayTeam}\n{venue}\nOpponent Rating: {opponent.rating}";

            playerStatusText.text = career.player.ShouldStart ? "You are STARTING" : "You are on the BENCH\n(You'll be subbed in at 60')";
        }

        private void OnStartMatch()
        {
            var career = GameManager.Instance.CurrentCareer;
            var week = career.GetCurrentWeek();

            // Create match data
            var playerClub = career.GetPlayerClub();
            var match = new MatchData
            {
                week = career.currentWeek,
                homeTeamId = week.isHome ? playerClub.id : week.matchOpponentId,
                awayTeamId = week.isHome ? week.matchOpponentId : playerClub.id,
                playerStarted = career.player.ShouldStart
            };

            career.matchHistory.Add(match);

            // Initialize match manager
            matchManager = FindAnyObjectByType<MatchManager>();
            if (matchManager == null)
            {
                var mmObj = new GameObject("MatchManager");
                matchManager = mmObj.AddComponent<MatchManager>();
            }

            matchManager.OnScoreChanged += OnScoreChanged;
            matchManager.OnMinuteChanged += OnMinuteChanged;
            matchManager.OnMatchEnd += OnMatchEnd;

            matchManager.InitializeMatch(match, career.player, match.playerStarted);
            matchManager.StartMatch();

            GameManager.Instance.ChangeState(GameState.Match);

            // Set HUD
            var homeClub = career.GetClubById(match.homeTeamId);
            var awayClub = career.GetClubById(match.awayTeamId);
            homeTeamText.text = homeClub?.clubName ?? "Home";
            awayTeamText.text = awayClub?.clubName ?? "Away";
            scoreText.text = "0 - 0";
            minuteText.text = "0'";
        }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Match) return;
            if (matchManager == null) return;

            // Update stamina bar (from player controller)
            if (staminaBar != null)
            {
                var player = GameManager.Instance.CurrentCareer.player;
                staminaBar.value = 1f - (player.fatigue / 100f);
            }
        }

        private void OnScoreChanged(int home, int away)
        {
            scoreText.text = $"{home} - {away}";
        }

        private void OnMinuteChanged(int minute)
        {
            minuteText.text = $"{minute}'";
            halfText.text = minute <= 45 ? "1st Half" : "2nd Half";
        }

        private void OnMatchEnd(MatchResult result)
        {
            lastResult = result;
            GameManager.Instance.CompleteMatch(result);

            // Clean up match objects
            if (matchManager != null)
            {
                matchManager.OnScoreChanged -= OnScoreChanged;
                matchManager.OnMinuteChanged -= OnMinuteChanged;
                matchManager.OnMatchEnd -= OnMatchEnd;
            }

            // Destroy match-scene objects
            CleanupMatchScene();
        }

        private void ShowPostMatch()
        {
            if (lastResult == null) return;

            var career = GameManager.Instance.CurrentCareer;
            var match = career.matchHistory[career.matchHistory.Count - 1];

            bool won = match.PlayerTeamWon(career.player.clubId);
            bool lost = match.PlayerTeamLost(career.player.clubId);
            resultText.text = won ? "VICTORY!" : (lost ? "DEFEAT" : "DRAW");
            resultText.color = won ? Color.green : (lost ? Color.red : Color.yellow);

            finalScoreText.text = $"{match.homeScore} - {match.awayScore}";
            ratingText.text = $"{lastResult.rating:F1}";
            ratingLabelText.text = lastResult.ratingLabel;

            statsBreakdownText.text =
                $"Goals: {lastResult.goalsScored}\n" +
                $"Assists: {lastResult.assistsMade}\n" +
                $"Key Passes: {lastResult.keyPassesMade}\n" +
                $"Tackles: {lastResult.tacklesMade}";

            xpEarnedText.text = $"+{lastResult.xpEarned} XP";

            if (motmText != null)
                motmText.gameObject.SetActive(lastResult.manOfTheMatch);
        }

        private void OnContinue()
        {
            GameManager.Instance.AdvanceWeek();
        }

        private void TogglePause()
        {
            if (matchManager == null) return;
            if (matchManager.IsPaused) matchManager.ResumeMatch();
            else matchManager.PauseMatch();
        }

        private void CleanupMatchScene()
        {
            // Destroy all match objects (players, ball, match manager)
            foreach (var ai in FindObjectsByType<AIPlayerController>(FindObjectsSortMode.None))
                Destroy(ai.gameObject);

            var userPlayer = FindAnyObjectByType<PlayerMatchController>();
            if (userPlayer != null) Destroy(userPlayer.gameObject);

            var ball = FindAnyObjectByType<BallController>();
            if (ball != null) Destroy(ball.gameObject);

            if (matchManager != null) Destroy(matchManager.gameObject);
            matchManager = null;
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
