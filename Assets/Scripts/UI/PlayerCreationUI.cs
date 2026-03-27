using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class PlayerCreationUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject creationPanel;

        [Header("Input")]
        public TMP_InputField nameInput;
        public TMP_Dropdown ageDropdown;

        [Header("Archetype Buttons")]
        public Button goalPoacherButton;
        public Button playmakerButton;
        public Button boxToBoxButton;
        public Button speedsterButton;
        public Button rockButton;
        public Button shotStopperButton;

        [Header("Stat Preview")]
        public TextMeshProUGUI archetypeNameText;
        public TextMeshProUGUI archetypeDescText;
        public TextMeshProUGUI paceText;
        public TextMeshProUGUI shootingText;
        public TextMeshProUGUI passingText;
        public TextMeshProUGUI dribblingText;
        public TextMeshProUGUI defendingText;
        public TextMeshProUGUI physicalText;
        public TextMeshProUGUI overallText;
        public TextMeshProUGUI bonusPointsText;

        [Header("Bonus Point Buttons")]
        public Button pacePlusButton;
        public Button shootingPlusButton;
        public Button passingPlusButton;
        public Button dribblingPlusButton;
        public Button defendingPlusButton;
        public Button physicalPlusButton;
        public Button resetBonusButton;

        [Header("Confirm")]
        public Button confirmButton;
        public Button backButton;

        [Header("Difficulty")]
        public TMP_Dropdown difficultyDropdown;

        private Archetype selectedArchetype = Archetype.Playmaker;
        private int[] bonusPoints = new int[6]; // pace, shoot, pass, drib, def, phys
        private int remainingBonus = 5;

        private void Start()
        {
            goalPoacherButton.onClick.AddListener(() => SelectArchetype(Archetype.GoalPoacher));
            playmakerButton.onClick.AddListener(() => SelectArchetype(Archetype.Playmaker));
            boxToBoxButton.onClick.AddListener(() => SelectArchetype(Archetype.BoxToBox));
            speedsterButton.onClick.AddListener(() => SelectArchetype(Archetype.Speedster));
            rockButton.onClick.AddListener(() => SelectArchetype(Archetype.Rock));
            shotStopperButton.onClick.AddListener(() => SelectArchetype(Archetype.ShotStopper));

            pacePlusButton.onClick.AddListener(() => AddBonus(0));
            shootingPlusButton.onClick.AddListener(() => AddBonus(1));
            passingPlusButton.onClick.AddListener(() => AddBonus(2));
            dribblingPlusButton.onClick.AddListener(() => AddBonus(3));
            defendingPlusButton.onClick.AddListener(() => AddBonus(4));
            physicalPlusButton.onClick.AddListener(() => AddBonus(5));
            resetBonusButton.onClick.AddListener(ResetBonus);

            confirmButton.onClick.AddListener(OnConfirm);
            backButton.onClick.AddListener(OnBack);

            GameManager.Instance.OnStateChanged += OnStateChanged;

            // Default
            nameInput.text = "Marco";
            SelectArchetype(Archetype.Playmaker);
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            creationPanel.SetActive(GameManager.Instance.CurrentState == GameState.PlayerCreation);
        }

        private void SelectArchetype(Archetype arch)
        {
            selectedArchetype = arch;
            ResetBonus();
            UpdatePreview();
        }

        private void AddBonus(int statIndex)
        {
            if (remainingBonus <= 0) return;
            if (bonusPoints[statIndex] >= 3) return;
            bonusPoints[statIndex]++;
            remainingBonus--;
            UpdatePreview();
        }

        private void ResetBonus()
        {
            bonusPoints = new int[6];
            remainingBonus = 5;
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            var template = PlayerCreation.GetTemplate(selectedArchetype);
            archetypeNameText.text = selectedArchetype.ToString();
            archetypeDescText.text = template.description;

            paceText.text = $"PAC  {template.pace + bonusPoints[0]}";
            shootingText.text = $"SHO  {template.shooting + bonusPoints[1]}";
            passingText.text = $"PAS  {template.passing + bonusPoints[2]}";
            dribblingText.text = $"DRI  {template.dribbling + bonusPoints[3]}";
            defendingText.text = $"DEF  {template.defending + bonusPoints[4]}";
            physicalText.text = $"PHY  {template.physical + bonusPoints[5]}";

            bonusPointsText.text = $"Bonus Points: {remainingBonus}";

            // Estimate overall
            var tmpPlayer = PlayerCreation.CreatePlayer("tmp", 18, selectedArchetype, bonusPoints);
            overallText.text = $"OVR  {tmpPlayer.Overall}";
        }

        private void OnConfirm()
        {
            string playerName = nameInput.text.Trim();
            if (string.IsNullOrEmpty(playerName)) playerName = "Player";

            int age = 17 + (ageDropdown != null ? ageDropdown.value : 1); // 17, 18, 19

            Difficulty diff = Difficulty.Normal;
            if (difficultyDropdown != null)
            {
                diff = (Difficulty)difficultyDropdown.value;
            }

            var player = PlayerCreation.CreatePlayer(playerName, age, selectedArchetype, bonusPoints);
            GameManager.Instance.StartNewCareer(player, diff);
        }

        private void OnBack()
        {
            GameManager.Instance.ChangeState(GameState.MainMenu);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
