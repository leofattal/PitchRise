using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class PlayerProfileUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject profilePanel;

        [Header("Player Info")]
        public TextMeshProUGUI playerNameText;
        public TextMeshProUGUI ageText;
        public TextMeshProUGUI positionText;
        public TextMeshProUGUI clubText;
        public TextMeshProUGUI salaryText;
        public TextMeshProUGUI overallText;
        public TextMeshProUGUI roleText;

        [Header("Core Stats")]
        public TextMeshProUGUI paceValueText;
        public Slider paceBar;
        public TextMeshProUGUI shootingValueText;
        public Slider shootingBar;
        public TextMeshProUGUI passingValueText;
        public Slider passingBar;
        public TextMeshProUGUI dribblingValueText;
        public Slider dribblingBar;
        public TextMeshProUGUI defendingValueText;
        public Slider defendingBar;
        public TextMeshProUGUI physicalValueText;
        public Slider physicalBar;

        [Header("Upgrade Buttons")]
        public Button upgradePaceButton;
        public Button upgradeShootingButton;
        public Button upgradePassingButton;
        public Button upgradeDribblingButton;
        public Button upgradeDefendingButton;
        public Button upgradePhysicalButton;
        public TextMeshProUGUI skillPointsText;

        [Header("Season Stats")]
        public TextMeshProUGUI appearancesText;
        public TextMeshProUGUI goalsText;
        public TextMeshProUGUI assistsText;
        public TextMeshProUGUI avgRatingText;
        public TextMeshProUGUI motmText;

        [Header("Hidden Stats")]
        public TextMeshProUGUI moraleValueText;
        public Slider moraleBar;
        public TextMeshProUGUI coachTrustValueText;
        public Slider coachTrustBar;
        public TextMeshProUGUI reputationValueText;
        public Slider reputationBar;

        [Header("Navigation")]
        public Button backButton;

        private void Start()
        {
            upgradePaceButton.onClick.AddListener(() => UpgradeStat(StatType.Pace));
            upgradeShootingButton.onClick.AddListener(() => UpgradeStat(StatType.Shooting));
            upgradePassingButton.onClick.AddListener(() => UpgradeStat(StatType.Passing));
            upgradeDribblingButton.onClick.AddListener(() => UpgradeStat(StatType.Dribbling));
            upgradeDefendingButton.onClick.AddListener(() => UpgradeStat(StatType.Defending));
            upgradePhysicalButton.onClick.AddListener(() => UpgradeStat(StatType.Physical));

            backButton.onClick.AddListener(() => GameManager.Instance.ReturnToDashboard());

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
            if (state == GameState.PlayerProfile)
                Refresh();
        }

        private void UpdateVisibility()
        {
            profilePanel.SetActive(GameManager.Instance.CurrentState == GameState.PlayerProfile);
        }

        private void Refresh()
        {
            var career = GameManager.Instance.CurrentCareer;
            if (career == null) return;
            var player = career.player;
            var club = career.GetPlayerClub();

            // Player info
            playerNameText.text = player.playerName;
            ageText.text = $"Age: {player.age}";
            positionText.text = $"Position: {player.position}";
            clubText.text = club != null ? club.clubName : "Free Agent";
            salaryText.text = $"Salary: ${player.salary:N0}/week";
            overallText.text = $"{player.Overall}";
            roleText.text = player.CurrentRole.ToString();

            // Core stats
            UpdateStatDisplay(paceValueText, paceBar, player.pace);
            UpdateStatDisplay(shootingValueText, shootingBar, player.shooting);
            UpdateStatDisplay(passingValueText, passingBar, player.passing);
            UpdateStatDisplay(dribblingValueText, dribblingBar, player.dribbling);
            UpdateStatDisplay(defendingValueText, defendingBar, player.defending);
            UpdateStatDisplay(physicalValueText, physicalBar, player.physical);

            // Skill points
            bool hasPoints = player.skillPoints > 0;
            skillPointsText.text = hasPoints ? $"Skill Points: {player.skillPoints}" : "No Skill Points";
            upgradePaceButton.gameObject.SetActive(hasPoints);
            upgradeShootingButton.gameObject.SetActive(hasPoints);
            upgradePassingButton.gameObject.SetActive(hasPoints);
            upgradeDribblingButton.gameObject.SetActive(hasPoints);
            upgradeDefendingButton.gameObject.SetActive(hasPoints);
            upgradePhysicalButton.gameObject.SetActive(hasPoints);

            // Season stats
            var stats = player.seasonStats;
            appearancesText.text = $"Appearances: {stats.appearances}";
            goalsText.text = $"Goals: {stats.goals}";
            assistsText.text = $"Assists: {stats.assists}";
            avgRatingText.text = $"Avg Rating: {stats.avgRating:F1}";
            motmText.text = $"MOTM: {stats.motmCount}";

            // Hidden stats (shown as bars without exact numbers in a subtle way)
            UpdateStatDisplay(moraleValueText, moraleBar, player.morale);
            UpdateStatDisplay(coachTrustValueText, coachTrustBar, player.coachTrust);
            UpdateStatDisplay(reputationValueText, reputationBar, player.reputation);
        }

        private void UpdateStatDisplay(TextMeshProUGUI text, Slider bar, int value)
        {
            if (text != null) text.text = value.ToString();
            if (bar != null) bar.value = value / 99f;
        }

        private void UpgradeStat(StatType type)
        {
            var player = GameManager.Instance.CurrentCareer?.player;
            if (player == null || player.skillPoints <= 0) return;

            player.UpgradeStat(type);
            Refresh();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
