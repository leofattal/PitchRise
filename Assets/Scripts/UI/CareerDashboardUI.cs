using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class CareerDashboardUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject dashboardPanel;

        [Header("Player Info")]
        public TextMeshProUGUI playerNameText;
        public TextMeshProUGUI clubNameText;
        public TextMeshProUGUI weekText;
        public TextMeshProUGUI overallText;
        public TextMeshProUGUI roleText;
        public TextMeshProUGUI formText;
        public TextMeshProUGUI moraleText;

        [Header("Quick Stats")]
        public TextMeshProUGUI goalsText;
        public TextMeshProUGUI assistsText;
        public TextMeshProUGUI appearancesText;
        public TextMeshProUGUI avgRatingText;

        [Header("Next Match")]
        public TextMeshProUGUI nextMatchText;
        public TextMeshProUGUI nextMatchRoleText;

        [Header("Fatigue")]
        public Slider fatigueBar;
        public TextMeshProUGUI fatigueText;

        [Header("XP")]
        public Slider xpBar;
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI skillPointsText;

        [Header("Navigation Buttons")]
        public Button trainButton;
        public Button playMatchButton;
        public Button profileButton;
        public Button transfersButton;
        public Button saveButton;
        public Button menuButton;

        [Header("Notifications")]
        public GameObject transferNotification;
        public GameObject eventNotification;

        private void Start()
        {
            trainButton.onClick.AddListener(() => GameManager.Instance.StartTraining());
            playMatchButton.onClick.AddListener(() => GameManager.Instance.StartMatch());
            profileButton.onClick.AddListener(() => GameManager.Instance.ChangeState(GameState.PlayerProfile));
            saveButton.onClick.AddListener(() => GameManager.Instance.SaveCareer());
            menuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMainMenu());

            if (transfersButton != null)
                transfersButton.onClick.AddListener(() => GameManager.Instance.ChangeState(GameState.TransferOffer));

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
            if (state == GameState.CareerDashboard)
                Refresh();
        }

        private void UpdateVisibility()
        {
            dashboardPanel.SetActive(GameManager.Instance.CurrentState == GameState.CareerDashboard);
        }

        private void Refresh()
        {
            var career = GameManager.Instance.CurrentCareer;
            if (career == null) return;
            var player = career.player;
            var club = career.GetPlayerClub();

            // Player info
            playerNameText.text = player.playerName;
            clubNameText.text = club != null ? club.clubName : "Free Agent";
            weekText.text = $"Week {career.currentWeek} / 38";
            overallText.text = $"OVR {player.Overall}";
            roleText.text = player.CurrentRole.ToString();
            formText.text = $"Form: {player.form:F1}";
            moraleText.text = $"Morale: {player.morale}";

            // Season stats
            goalsText.text = $"{player.seasonStats.goals}";
            assistsText.text = $"{player.seasonStats.assists}";
            appearancesText.text = $"{player.seasonStats.appearances}";
            avgRatingText.text = $"{player.seasonStats.avgRating:F1}";

            // Fatigue
            fatigueBar.value = player.fatigue / 100f;
            fatigueText.text = $"Fatigue: {player.fatigue}%";

            // XP and progression
            xpBar.value = player.xp / 200f;
            levelText.text = $"Level {player.level}";
            skillPointsText.text = player.skillPoints > 0 ? $"{player.skillPoints} Skill Points!" : "";

            // Next match info
            var week = career.GetCurrentWeek();
            if (week != null)
            {
                var opponent = career.GetClubById(week.matchOpponentId);
                string oppName = opponent != null ? opponent.clubName : "Unknown";
                string venue = week.isHome ? "HOME" : "AWAY";
                nextMatchText.text = $"Next: vs {oppName} ({venue})";
                nextMatchRoleText.text = player.ShouldStart ? "STARTING" : "BENCH";

                // Enable/disable buttons based on week state
                trainButton.interactable = !week.trainingDone;
                playMatchButton.interactable = week.trainingDone && !week.matchPlayed;
            }

            // Notifications
            if (transferNotification != null)
                transferNotification.SetActive(career.transferOffers.Count > 0);
            if (eventNotification != null)
                eventNotification.SetActive(false);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
