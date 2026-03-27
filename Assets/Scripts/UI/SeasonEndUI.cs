using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class SeasonEndUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject seasonEndPanel;

        [Header("Player Summary")]
        public TextMeshProUGUI seasonTitleText;
        public TextMeshProUGUI playerSummaryText;
        public TextMeshProUGUI statProgressionText;

        [Header("League Table")]
        public TextMeshProUGUI leagueTableText;

        [Header("Awards")]
        public TextMeshProUGUI awardsText;

        [Header("Navigation")]
        public Button continueButton;
        public Button mainMenuButton;

        private void Start()
        {
            continueButton.onClick.AddListener(OnContinueSeason);
            mainMenuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMainMenu());

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
            if (state == GameState.SeasonEnd)
                ShowSummary();
        }

        private void UpdateVisibility()
        {
            seasonEndPanel.SetActive(GameManager.Instance.CurrentState == GameState.SeasonEnd);
        }

        private void ShowSummary()
        {
            var career = GameManager.Instance.CurrentCareer;
            var player = career.player;
            var stats = player.seasonStats;

            seasonTitleText.text = $"Season {career.currentSeason} Complete!";

            playerSummaryText.text =
                $"{player.playerName} - {player.position}\n" +
                $"Club: {career.GetPlayerClub()?.clubName}\n\n" +
                $"Appearances: {stats.appearances}\n" +
                $"Goals: {stats.goals}\n" +
                $"Assists: {stats.assists}\n" +
                $"Avg Rating: {stats.avgRating:F1}\n" +
                $"Man of the Match: {stats.motmCount}x\n\n" +
                $"Overall: {player.Overall}\n" +
                $"Level: {player.level}";

            // League table
            var clubs = career.leagueClubs.OrderByDescending(c => c.Points).ThenByDescending(c => c.GoalDifference).ToList();
            string table = "LEAGUE TABLE\n" +
                           "───────────────────────────\n" +
                           "Pos  Club                 P  W  D  L  GD  Pts\n";
            for (int i = 0; i < clubs.Count; i++)
            {
                var c = clubs[i];
                string marker = c.id == player.clubId ? " <<" : "";
                table += $"{i + 1}.   {c.clubName,-20} {c.Played,2} {c.wins,2} {c.draws,2} {c.losses,2} {c.GoalDifference,3} {c.Points,3}{marker}\n";
            }
            leagueTableText.text = table;

            // Awards
            string awards = "";
            if (stats.avgRating >= 7.5f && player.age <= 21)
                awards += "Young Player of the Year!\n";
            if (stats.goals >= 15)
                awards += "Golden Boot Nominee!\n";
            if (stats.motmCount >= 5)
                awards += "Fans' Player of the Season!\n";
            if (stats.avgRating >= 8.0f)
                awards += "League Best XI!\n";
            if (string.IsNullOrEmpty(awards))
                awards = "Keep pushing — next season will be your breakout!";

            awardsText.text = awards;
        }

        private void OnContinueSeason()
        {
            var career = GameManager.Instance.CurrentCareer;
            career.currentSeason++;
            career.currentWeek = 1;
            career.player.age++;

            // Reset season stats
            career.player.seasonStats = new SeasonStats();
            career.player.recentRatings.Clear();

            // Reset club standings
            foreach (var club in career.leagueClubs)
            {
                club.wins = 0;
                club.draws = 0;
                club.losses = 0;
                club.goalsFor = 0;
                club.goalsAgainst = 0;
            }

            // Generate new calendar
            CalendarGenerator.GenerateSeason(career);

            // Reset some hidden stats
            career.player.fatigue = 0;
            career.matchHistory.Clear();
            career.completedEventIds.Clear();
            career.transferOffers.Clear();

            GameManager.Instance.SaveCareer();
            GameManager.Instance.ChangeState(GameState.CareerDashboard);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
