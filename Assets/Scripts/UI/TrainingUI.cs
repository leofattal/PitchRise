using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class TrainingUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject trainingPanel;

        [Header("Day Info")]
        public TextMeshProUGUI dayHeaderText;
        public TextMeshProUGUI fatigueText;
        public Slider fatigueBar;

        [Header("Drill Buttons")]
        public Button sprintButton;
        public Button shootingButton;
        public Button passingButton;
        public Button dribblingButton;
        public Button defensiveButton;
        public Button gymButton;
        public Button restButton;
        public Button tacticsButton;

        [Header("Drill Info")]
        public TextMeshProUGUI drillInfoText;

        [Header("Selected Drills")]
        public TextMeshProUGUI slot1Text;
        public TextMeshProUGUI slot2Text;
        public TextMeshProUGUI slot3Text;
        public TextMeshProUGUI slot4Text;

        [Header("Actions")]
        public Button confirmButton;
        public Button backButton;

        private List<DrillType> selectedDrills = new List<DrillType>();
        private const int MaxDrills = 4; // 2 per day, 2 days

        private struct DrillInfo
        {
            public string name;
            public string primaryStat;
            public string secondaryStat;
            public int staminaCost;
        }

        private Dictionary<DrillType, DrillInfo> drillInfos;

        private void Start()
        {
            InitDrillInfo();

            sprintButton.onClick.AddListener(() => SelectDrill(DrillType.SprintIntervals));
            shootingButton.onClick.AddListener(() => SelectDrill(DrillType.ShootingPractice));
            passingButton.onClick.AddListener(() => SelectDrill(DrillType.PassingCircuits));
            dribblingButton.onClick.AddListener(() => SelectDrill(DrillType.DribblingCones));
            defensiveButton.onClick.AddListener(() => SelectDrill(DrillType.DefensiveDrills));
            gymButton.onClick.AddListener(() => SelectDrill(DrillType.GymSession));
            restButton.onClick.AddListener(() => SelectDrill(DrillType.Rest));
            tacticsButton.onClick.AddListener(() => SelectDrill(DrillType.TeamTactics));

            confirmButton.onClick.AddListener(OnConfirm);
            backButton.onClick.AddListener(OnBack);

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void InitDrillInfo()
        {
            drillInfos = new Dictionary<DrillType, DrillInfo>
            {
                { DrillType.SprintIntervals, new DrillInfo { name = "Sprint Intervals", primaryStat = "Pace +3", secondaryStat = "Physical +1", staminaCost = 20 }},
                { DrillType.ShootingPractice, new DrillInfo { name = "Shooting Practice", primaryStat = "Shooting +3", secondaryStat = "-", staminaCost = 15 }},
                { DrillType.PassingCircuits, new DrillInfo { name = "Passing Circuits", primaryStat = "Passing +3", secondaryStat = "Dribbling +1", staminaCost = 15 }},
                { DrillType.DribblingCones, new DrillInfo { name = "Dribbling Cones", primaryStat = "Dribbling +3", secondaryStat = "Pace +1", staminaCost = 15 }},
                { DrillType.DefensiveDrills, new DrillInfo { name = "Defensive Drills", primaryStat = "Defending +3", secondaryStat = "Physical +1", staminaCost = 20 }},
                { DrillType.GymSession, new DrillInfo { name = "Gym Session", primaryStat = "Physical +3", secondaryStat = "-", staminaCost = 25 }},
                { DrillType.Rest, new DrillInfo { name = "Rest", primaryStat = "Recovery", secondaryStat = "-40 Fatigue", staminaCost = -40 }},
                { DrillType.TeamTactics, new DrillInfo { name = "Team Tactics", primaryStat = "Coach Trust +5", secondaryStat = "-", staminaCost = 10 }},
            };
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
            if (state == GameState.Training)
            {
                selectedDrills.Clear();
                Refresh();
            }
        }

        private void UpdateVisibility()
        {
            trainingPanel.SetActive(GameManager.Instance.CurrentState == GameState.Training);
        }

        private void SelectDrill(DrillType drill)
        {
            if (selectedDrills.Count >= MaxDrills) return;
            selectedDrills.Add(drill);

            // Show info
            if (drillInfos.TryGetValue(drill, out var info))
            {
                drillInfoText.text = $"{info.name}\n{info.primaryStat}  |  {info.secondaryStat}\nStamina: {(info.staminaCost >= 0 ? "+" : "")}{info.staminaCost}";
            }

            Refresh();
        }

        private void Refresh()
        {
            var player = GameManager.Instance.CurrentCareer?.player;
            if (player == null) return;

            // Calculate projected fatigue
            int projectedFatigue = player.fatigue;
            foreach (var drill in selectedDrills)
            {
                if (drillInfos.TryGetValue(drill, out var info))
                    projectedFatigue += info.staminaCost;
            }
            projectedFatigue = Mathf.Clamp(projectedFatigue, 0, 100);

            int day = (selectedDrills.Count / 2) + 1;
            dayHeaderText.text = $"Training - Day {Mathf.Min(day, 2)} of 2";
            fatigueText.text = $"Fatigue: {player.fatigue}% → {projectedFatigue}%";
            fatigueBar.value = projectedFatigue / 100f;

            // Update slot texts
            TextMeshProUGUI[] slots = { slot1Text, slot2Text, slot3Text, slot4Text };
            for (int i = 0; i < 4; i++)
            {
                if (slots[i] == null) continue;
                if (i < selectedDrills.Count && drillInfos.TryGetValue(selectedDrills[i], out var info))
                    slots[i].text = info.name;
                else
                    slots[i].text = i < 2 ? $"Day 1 - Slot {i + 1}" : $"Day 2 - Slot {i - 1}";
            }

            // Warning if fatigue is high
            if (projectedFatigue > 80)
            {
                fatigueText.color = Color.red;
            }
            else if (projectedFatigue > 60)
            {
                fatigueText.color = Color.yellow;
            }
            else
            {
                fatigueText.color = Color.white;
            }

            confirmButton.interactable = selectedDrills.Count == MaxDrills;
        }

        private void OnConfirm()
        {
            var player = GameManager.Instance.CurrentCareer?.player;
            if (player == null) return;

            // Apply all selected drills
            foreach (var drill in selectedDrills)
            {
                ProgressionSystem.ApplyTrainingDrill(player, drill);
            }

            GameManager.Instance.CompleteTraining();
        }

        private void OnBack()
        {
            selectedDrills.Clear();
            GameManager.Instance.ReturnToDashboard();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
