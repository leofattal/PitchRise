using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Systems;

namespace PitchRise.UI
{
    /// <summary>
    /// Programmatically creates all UI canvases and panels.
    /// Attach this to an empty GameObject in the scene alongside GameManager.
    /// This eliminates the need for manual UI setup in the editor.
    /// </summary>
    public class UISetup : MonoBehaviour
    {
        private Canvas mainCanvas;
        private GameObject uiRoot;

        // Colors
        private static readonly Color PanelBG = new Color(0.1f, 0.1f, 0.15f, 0.95f);
        private static readonly Color ButtonColor = new Color(0.2f, 0.4f, 0.7f);
        private static readonly Color ButtonHoverColor = new Color(0.3f, 0.5f, 0.8f);
        private static readonly Color AccentColor = new Color(0.3f, 0.8f, 0.4f);
        private static readonly Color DangerColor = new Color(0.8f, 0.3f, 0.3f);

        private void Awake()
        {
            CreateCanvas();
            BuildMainMenu();
            BuildPlayerCreation();
            BuildCareerDashboard();
            BuildTrainingScreen();
            BuildMatchScreens();
            BuildPlayerProfile();
            BuildTransferScreen();
            BuildStoryEventScreen();
            BuildSeasonEndScreen();
        }

        // ───── Canvas ─────

        private void CreateCanvas()
        {
            uiRoot = new GameObject("UICanvas");
            mainCanvas = uiRoot.AddComponent<Canvas>();
            mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            mainCanvas.sortingOrder = 100;

            var scaler = uiRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            uiRoot.AddComponent<GraphicRaycaster>();
        }

        // ───── Main Menu ─────

        private void BuildMainMenu()
        {
            var panel = CreatePanel("MainMenuPanel", uiRoot.transform);
            var menu = panel.AddComponent<MainMenuUI>();
            menu.mainMenuPanel = panel;

            // Title
            menu.titleText = CreateText(panel.transform, "PITCH RISE", 72, TextAlignmentOptions.Center,
                new Vector2(0, 200), new Vector2(800, 100));
            menu.titleText.color = AccentColor;

            // Subtitle
            CreateText(panel.transform, "Your Football Career Awaits", 24, TextAlignmentOptions.Center,
                new Vector2(0, 130), new Vector2(600, 40));

            // Buttons
            menu.newCareerButton = CreateButton(panel.transform, "New Career", new Vector2(0, 20), new Vector2(300, 60));
            menu.continueButton = CreateButton(panel.transform, "Continue", new Vector2(0, -60), new Vector2(300, 60));
            menu.quitButton = CreateButton(panel.transform, "Quit", new Vector2(0, -140), new Vector2(300, 60));

            menu.versionText = CreateText(panel.transform, "v0.1 MVP", 16, TextAlignmentOptions.BottomRight,
                new Vector2(-20, 20), new Vector2(200, 30));
        }

        // ───── Player Creation ─────

        private void BuildPlayerCreation()
        {
            var panel = CreatePanel("PlayerCreationPanel", uiRoot.transform);
            var creation = panel.AddComponent<PlayerCreationUI>();
            creation.creationPanel = panel;
            panel.SetActive(false);

            // Title
            CreateText(panel.transform, "CREATE YOUR PLAYER", 48, TextAlignmentOptions.Center,
                new Vector2(0, 480), new Vector2(800, 60));

            // Name input
            CreateText(panel.transform, "Name:", 20, TextAlignmentOptions.Left,
                new Vector2(-350, 400), new Vector2(100, 30));
            creation.nameInput = CreateInputField(panel.transform, "Enter name...", new Vector2(-150, 400), new Vector2(300, 40));

            // Age dropdown
            CreateText(panel.transform, "Age:", 20, TextAlignmentOptions.Left,
                new Vector2(100, 400), new Vector2(80, 30));
            creation.ageDropdown = CreateDropdown(panel.transform, new string[] { "17", "18", "19" },
                new Vector2(250, 400), new Vector2(120, 40));

            // Archetype buttons (left column)
            CreateText(panel.transform, "Choose Archetype:", 24, TextAlignmentOptions.Left,
                new Vector2(-400, 330), new Vector2(300, 35));

            float btnY = 270;
            creation.goalPoacherButton = CreateButton(panel.transform, "Goal Poacher (ST)", new Vector2(-300, btnY), new Vector2(250, 45));
            creation.playmakerButton = CreateButton(panel.transform, "Playmaker (CAM)", new Vector2(-300, btnY - 55), new Vector2(250, 45));
            creation.boxToBoxButton = CreateButton(panel.transform, "Box-to-Box (CM)", new Vector2(-300, btnY - 110), new Vector2(250, 45));
            creation.speedsterButton = CreateButton(panel.transform, "Speedster (Wing)", new Vector2(-300, btnY - 165), new Vector2(250, 45));
            creation.rockButton = CreateButton(panel.transform, "Rock (CB)", new Vector2(-300, btnY - 220), new Vector2(250, 45));
            creation.shotStopperButton = CreateButton(panel.transform, "Shot Stopper (GK)", new Vector2(-300, btnY - 275), new Vector2(250, 45));

            // Stat preview (right column)
            creation.archetypeNameText = CreateText(panel.transform, "Playmaker", 32, TextAlignmentOptions.Center,
                new Vector2(200, 330), new Vector2(400, 40));
            creation.archetypeDescText = CreateText(panel.transform, "", 16, TextAlignmentOptions.Center,
                new Vector2(200, 295), new Vector2(400, 30));

            float statY = 240;
            float statSpacing = 40;
            creation.paceText = CreateText(panel.transform, "PAC  58", 22, TextAlignmentOptions.Left, new Vector2(80, statY), new Vector2(150, 30));
            creation.shootingText = CreateText(panel.transform, "SHO  55", 22, TextAlignmentOptions.Left, new Vector2(80, statY - statSpacing), new Vector2(150, 30));
            creation.passingText = CreateText(panel.transform, "PAS  65", 22, TextAlignmentOptions.Left, new Vector2(80, statY - statSpacing * 2), new Vector2(150, 30));
            creation.dribblingText = CreateText(panel.transform, "DRI  63", 22, TextAlignmentOptions.Left, new Vector2(80, statY - statSpacing * 3), new Vector2(150, 30));
            creation.defendingText = CreateText(panel.transform, "DEF  40", 22, TextAlignmentOptions.Left, new Vector2(80, statY - statSpacing * 4), new Vector2(150, 30));
            creation.physicalText = CreateText(panel.transform, "PHY  48", 22, TextAlignmentOptions.Left, new Vector2(80, statY - statSpacing * 5), new Vector2(150, 30));

            // Bonus point + buttons
            creation.pacePlusButton = CreateButton(panel.transform, "+", new Vector2(260, statY), new Vector2(40, 30));
            creation.shootingPlusButton = CreateButton(panel.transform, "+", new Vector2(260, statY - statSpacing), new Vector2(40, 30));
            creation.passingPlusButton = CreateButton(panel.transform, "+", new Vector2(260, statY - statSpacing * 2), new Vector2(40, 30));
            creation.dribblingPlusButton = CreateButton(panel.transform, "+", new Vector2(260, statY - statSpacing * 3), new Vector2(40, 30));
            creation.defendingPlusButton = CreateButton(panel.transform, "+", new Vector2(260, statY - statSpacing * 4), new Vector2(40, 30));
            creation.physicalPlusButton = CreateButton(panel.transform, "+", new Vector2(260, statY - statSpacing * 5), new Vector2(40, 30));

            creation.bonusPointsText = CreateText(panel.transform, "Bonus Points: 5", 22, TextAlignmentOptions.Center,
                new Vector2(200, statY - statSpacing * 6 - 10), new Vector2(300, 30));
            creation.overallText = CreateText(panel.transform, "OVR  57", 28, TextAlignmentOptions.Center,
                new Vector2(200, statY - statSpacing * 7 - 10), new Vector2(200, 35));
            creation.overallText.color = AccentColor;

            creation.resetBonusButton = CreateButton(panel.transform, "Reset", new Vector2(350, statY - statSpacing * 6 - 10), new Vector2(80, 30));

            // Difficulty
            CreateText(panel.transform, "Difficulty:", 20, TextAlignmentOptions.Left,
                new Vector2(-350, -200), new Vector2(120, 30));
            creation.difficultyDropdown = CreateDropdown(panel.transform, new string[] { "Easy", "Normal", "Hard" },
                new Vector2(-180, -200), new Vector2(150, 40));
            if (creation.difficultyDropdown != null) creation.difficultyDropdown.value = 1;

            // Confirm / Back
            creation.confirmButton = CreateButton(panel.transform, "Start Career", new Vector2(100, -300), new Vector2(250, 60));
            SetButtonColor(creation.confirmButton, AccentColor);
            creation.backButton = CreateButton(panel.transform, "Back", new Vector2(-100, -300), new Vector2(150, 60));
        }

        // ───── Career Dashboard ─────

        private void BuildCareerDashboard()
        {
            var panel = CreatePanel("DashboardPanel", uiRoot.transform);
            var dash = panel.AddComponent<CareerDashboardUI>();
            dash.dashboardPanel = panel;
            panel.SetActive(false);

            // Header
            dash.playerNameText = CreateText(panel.transform, "Player Name", 36, TextAlignmentOptions.Left,
                new Vector2(-400, 480), new Vector2(400, 45));
            dash.clubNameText = CreateText(panel.transform, "Club Name", 20, TextAlignmentOptions.Left,
                new Vector2(-400, 440), new Vector2(300, 30));
            dash.weekText = CreateText(panel.transform, "Week 1 / 38", 20, TextAlignmentOptions.Right,
                new Vector2(300, 480), new Vector2(250, 30));

            // Quick info row
            dash.overallText = CreateText(panel.transform, "OVR 57", 28, TextAlignmentOptions.Center,
                new Vector2(-350, 370), new Vector2(120, 35));
            dash.overallText.color = AccentColor;
            dash.roleText = CreateText(panel.transform, "Youth", 20, TextAlignmentOptions.Center,
                new Vector2(-200, 370), new Vector2(150, 30));
            dash.formText = CreateText(panel.transform, "Form: 6.0", 20, TextAlignmentOptions.Center,
                new Vector2(-30, 370), new Vector2(150, 30));
            dash.moraleText = CreateText(panel.transform, "Morale: 60", 20, TextAlignmentOptions.Center,
                new Vector2(140, 370), new Vector2(150, 30));

            // Season stats
            CreateText(panel.transform, "SEASON STATS", 18, TextAlignmentOptions.Left,
                new Vector2(-400, 310), new Vector2(200, 25));
            dash.goalsText = CreateText(panel.transform, "0", 28, TextAlignmentOptions.Center,
                new Vector2(-350, 270), new Vector2(80, 35));
            CreateText(panel.transform, "Goals", 14, TextAlignmentOptions.Center,
                new Vector2(-350, 242), new Vector2(80, 20));
            dash.assistsText = CreateText(panel.transform, "0", 28, TextAlignmentOptions.Center,
                new Vector2(-250, 270), new Vector2(80, 35));
            CreateText(panel.transform, "Assists", 14, TextAlignmentOptions.Center,
                new Vector2(-250, 242), new Vector2(80, 20));
            dash.appearancesText = CreateText(panel.transform, "0", 28, TextAlignmentOptions.Center,
                new Vector2(-150, 270), new Vector2(80, 35));
            CreateText(panel.transform, "Apps", 14, TextAlignmentOptions.Center,
                new Vector2(-150, 242), new Vector2(80, 20));
            dash.avgRatingText = CreateText(panel.transform, "0.0", 28, TextAlignmentOptions.Center,
                new Vector2(-50, 270), new Vector2(80, 35));
            CreateText(panel.transform, "Avg Rating", 14, TextAlignmentOptions.Center,
                new Vector2(-50, 242), new Vector2(100, 20));

            // Fatigue bar
            CreateText(panel.transform, "FATIGUE", 14, TextAlignmentOptions.Left,
                new Vector2(-400, 200), new Vector2(100, 20));
            dash.fatigueBar = CreateSlider(panel.transform, new Vector2(-200, 200), new Vector2(350, 20), Color.red);
            dash.fatigueText = CreateText(panel.transform, "Fatigue: 0%", 14, TextAlignmentOptions.Right,
                new Vector2(200, 200), new Vector2(150, 20));

            // XP bar
            CreateText(panel.transform, "XP", 14, TextAlignmentOptions.Left,
                new Vector2(-400, 165), new Vector2(100, 20));
            dash.xpBar = CreateSlider(panel.transform, new Vector2(-200, 165), new Vector2(350, 20), AccentColor);
            dash.levelText = CreateText(panel.transform, "Level 1", 14, TextAlignmentOptions.Right,
                new Vector2(200, 165), new Vector2(100, 20));
            dash.skillPointsText = CreateText(panel.transform, "", 16, TextAlignmentOptions.Center,
                new Vector2(350, 165), new Vector2(200, 20));
            dash.skillPointsText.color = Color.yellow;

            // Next match
            CreateText(panel.transform, "NEXT MATCH", 18, TextAlignmentOptions.Left,
                new Vector2(-400, 110), new Vector2(200, 25));
            dash.nextMatchText = CreateText(panel.transform, "vs Unknown", 22, TextAlignmentOptions.Left,
                new Vector2(-400, 75), new Vector2(500, 30));
            dash.nextMatchRoleText = CreateText(panel.transform, "STARTING", 20, TextAlignmentOptions.Left,
                new Vector2(-400, 45), new Vector2(200, 25));

            // Action buttons
            dash.trainButton = CreateButton(panel.transform, "Train", new Vector2(-300, -50), new Vector2(200, 70));
            dash.playMatchButton = CreateButton(panel.transform, "Play Match", new Vector2(-50, -50), new Vector2(200, 70));
            SetButtonColor(dash.playMatchButton, AccentColor);
            dash.profileButton = CreateButton(panel.transform, "Profile", new Vector2(200, -50), new Vector2(200, 70));

            // Bottom row
            dash.transfersButton = CreateButton(panel.transform, "Transfers", new Vector2(-200, -150), new Vector2(180, 50));
            dash.saveButton = CreateButton(panel.transform, "Save Game", new Vector2(0, -150), new Vector2(180, 50));
            dash.menuButton = CreateButton(panel.transform, "Main Menu", new Vector2(200, -150), new Vector2(180, 50));
            SetButtonColor(dash.menuButton, DangerColor);

            // Notifications (hidden by default)
            dash.transferNotification = CreateNotificationDot(dash.transfersButton.transform);
            dash.eventNotification = null; // no event notification needed
        }

        // ───── Training Screen ─────

        private void BuildTrainingScreen()
        {
            var panel = CreatePanel("TrainingPanel", uiRoot.transform);
            var training = panel.AddComponent<TrainingUI>();
            training.trainingPanel = panel;
            panel.SetActive(false);

            training.dayHeaderText = CreateText(panel.transform, "Training - Day 1 of 2", 32, TextAlignmentOptions.Center,
                new Vector2(0, 450), new Vector2(500, 40));

            // Fatigue display
            training.fatigueBar = CreateSlider(panel.transform, new Vector2(0, 400), new Vector2(400, 20), Color.red);
            training.fatigueText = CreateText(panel.transform, "Fatigue: 0%", 18, TextAlignmentOptions.Center,
                new Vector2(0, 375), new Vector2(300, 25));

            // Drill buttons (grid layout)
            float startY = 300;
            float colX1 = -250, colX2 = 50;
            Vector2 drillBtnSize = new Vector2(250, 55);

            training.sprintButton = CreateButton(panel.transform, "Sprint Intervals\nPAC+3 PHY+1 | -20 Stamina", new Vector2(colX1, startY), drillBtnSize);
            training.shootingButton = CreateButton(panel.transform, "Shooting Practice\nSHO+3 | -15 Stamina", new Vector2(colX2, startY), drillBtnSize);
            training.passingButton = CreateButton(panel.transform, "Passing Circuits\nPAS+3 DRI+1 | -15 Stamina", new Vector2(colX1, startY - 70), drillBtnSize);
            training.dribblingButton = CreateButton(panel.transform, "Dribbling Cones\nDRI+3 PAC+1 | -15 Stamina", new Vector2(colX2, startY - 70), drillBtnSize);
            training.defensiveButton = CreateButton(panel.transform, "Defensive Drills\nDEF+3 PHY+1 | -20 Stamina", new Vector2(colX1, startY - 140), drillBtnSize);
            training.gymButton = CreateButton(panel.transform, "Gym Session\nPHY+3 | -25 Stamina", new Vector2(colX2, startY - 140), drillBtnSize);
            training.restButton = CreateButton(panel.transform, "Rest\n-40 Fatigue", new Vector2(colX1, startY - 210), drillBtnSize);
            training.tacticsButton = CreateButton(panel.transform, "Team Tactics\nCoach Trust +5 | -10 Stamina", new Vector2(colX2, startY - 210), drillBtnSize);

            // Drill info
            training.drillInfoText = CreateText(panel.transform, "Select 4 drills (2 per day)", 18, TextAlignmentOptions.Center,
                new Vector2(0, startY - 290), new Vector2(500, 60));

            // Selected drill slots
            CreateText(panel.transform, "SELECTED DRILLS:", 18, TextAlignmentOptions.Left,
                new Vector2(-350, -100), new Vector2(200, 25));
            training.slot1Text = CreateText(panel.transform, "Day 1 - Slot 1", 16, TextAlignmentOptions.Left,
                new Vector2(-350, -130), new Vector2(300, 25));
            training.slot2Text = CreateText(panel.transform, "Day 1 - Slot 2", 16, TextAlignmentOptions.Left,
                new Vector2(-350, -155), new Vector2(300, 25));
            training.slot3Text = CreateText(panel.transform, "Day 2 - Slot 1", 16, TextAlignmentOptions.Left,
                new Vector2(-50, -130), new Vector2(300, 25));
            training.slot4Text = CreateText(panel.transform, "Day 2 - Slot 2", 16, TextAlignmentOptions.Left,
                new Vector2(-50, -155), new Vector2(300, 25));

            // Actions
            training.confirmButton = CreateButton(panel.transform, "Confirm Training", new Vector2(100, -250), new Vector2(250, 60));
            SetButtonColor(training.confirmButton, AccentColor);
            training.confirmButton.interactable = false;
            training.backButton = CreateButton(panel.transform, "Cancel", new Vector2(-100, -250), new Vector2(150, 60));
        }

        // ───── Match Screens ─────

        private void BuildMatchScreens()
        {
            var panel = CreatePanel("MatchPanels", uiRoot.transform);
            var matchUI = panel.AddComponent<MatchUI>();
            panel.SetActive(true); // always active, children toggle

            // Pre-match
            matchUI.preMatchPanel = CreateSubPanel("PreMatchPanel", panel.transform);
            matchUI.preMatchPanel.SetActive(false);

            matchUI.preMatchTitle = CreateText(matchUI.preMatchPanel.transform, "Match Day", 36, TextAlignmentOptions.Center,
                new Vector2(0, 200), new Vector2(500, 45));
            matchUI.opponentInfoText = CreateText(matchUI.preMatchPanel.transform, "", 24, TextAlignmentOptions.Center,
                new Vector2(0, 100), new Vector2(600, 80));
            matchUI.playerStatusText = CreateText(matchUI.preMatchPanel.transform, "", 22, TextAlignmentOptions.Center,
                new Vector2(0, -20), new Vector2(500, 60));
            matchUI.startMatchButton = CreateButton(matchUI.preMatchPanel.transform, "KICK OFF!", new Vector2(0, -120), new Vector2(300, 70));
            SetButtonColor(matchUI.startMatchButton, AccentColor);

            // Match HUD (minimal overlay during gameplay)
            matchUI.matchHUDPanel = CreateSubPanel("MatchHUD", panel.transform, false);
            matchUI.matchHUDPanel.SetActive(false);

            // Top bar
            matchUI.homeTeamText = CreateText(matchUI.matchHUDPanel.transform, "Home", 18, TextAlignmentOptions.Right,
                new Vector2(-120, 500), new Vector2(200, 25));
            matchUI.scoreText = CreateText(matchUI.matchHUDPanel.transform, "0 - 0", 32, TextAlignmentOptions.Center,
                new Vector2(0, 500), new Vector2(150, 40));
            matchUI.awayTeamText = CreateText(matchUI.matchHUDPanel.transform, "Away", 18, TextAlignmentOptions.Left,
                new Vector2(120, 500), new Vector2(200, 25));
            matchUI.minuteText = CreateText(matchUI.matchHUDPanel.transform, "0'", 22, TextAlignmentOptions.Center,
                new Vector2(0, 465), new Vector2(100, 30));
            matchUI.halfText = CreateText(matchUI.matchHUDPanel.transform, "1st Half", 14, TextAlignmentOptions.Center,
                new Vector2(0, 445), new Vector2(100, 20));

            // Stamina bar at bottom
            matchUI.staminaBar = CreateSlider(matchUI.matchHUDPanel.transform, new Vector2(0, -480), new Vector2(200, 15), AccentColor);

            matchUI.pauseButton = CreateButton(matchUI.matchHUDPanel.transform, "||", new Vector2(450, 490), new Vector2(50, 40));

            // Post-match
            matchUI.postMatchPanel = CreateSubPanel("PostMatchPanel", panel.transform);
            matchUI.postMatchPanel.SetActive(false);

            matchUI.resultText = CreateText(matchUI.postMatchPanel.transform, "VICTORY!", 48, TextAlignmentOptions.Center,
                new Vector2(0, 300), new Vector2(500, 60));
            matchUI.finalScoreText = CreateText(matchUI.postMatchPanel.transform, "0 - 0", 36, TextAlignmentOptions.Center,
                new Vector2(0, 230), new Vector2(200, 45));
            matchUI.ratingText = CreateText(matchUI.postMatchPanel.transform, "7.2", 64, TextAlignmentOptions.Center,
                new Vector2(0, 130), new Vector2(200, 80));
            matchUI.ratingText.color = AccentColor;
            matchUI.ratingLabelText = CreateText(matchUI.postMatchPanel.transform, "Good", 24, TextAlignmentOptions.Center,
                new Vector2(0, 80), new Vector2(200, 30));
            matchUI.statsBreakdownText = CreateText(matchUI.postMatchPanel.transform, "", 20, TextAlignmentOptions.Left,
                new Vector2(-100, -10), new Vector2(400, 120));
            matchUI.xpEarnedText = CreateText(matchUI.postMatchPanel.transform, "+50 XP", 28, TextAlignmentOptions.Center,
                new Vector2(0, -100), new Vector2(300, 35));
            matchUI.xpEarnedText.color = Color.yellow;
            matchUI.motmText = CreateText(matchUI.postMatchPanel.transform, "MAN OF THE MATCH!", 32, TextAlignmentOptions.Center,
                new Vector2(0, -150), new Vector2(500, 40));
            matchUI.motmText.color = Color.yellow;

            matchUI.continueButton = CreateButton(matchUI.postMatchPanel.transform, "Continue", new Vector2(0, -250), new Vector2(250, 60));
        }

        // ───── Player Profile ─────

        private void BuildPlayerProfile()
        {
            var panel = CreatePanel("ProfilePanel", uiRoot.transform);
            var profile = panel.AddComponent<PlayerProfileUI>();
            profile.profilePanel = panel;
            panel.SetActive(false);

            // Header
            profile.playerNameText = CreateText(panel.transform, "Player", 36, TextAlignmentOptions.Left,
                new Vector2(-400, 480), new Vector2(400, 45));
            profile.overallText = CreateText(panel.transform, "57", 48, TextAlignmentOptions.Center,
                new Vector2(350, 470), new Vector2(100, 55));
            profile.overallText.color = AccentColor;

            // Info row
            profile.ageText = CreateText(panel.transform, "Age: 18", 18, TextAlignmentOptions.Left,
                new Vector2(-400, 430), new Vector2(150, 25));
            profile.positionText = CreateText(panel.transform, "Position: CAM", 18, TextAlignmentOptions.Left,
                new Vector2(-230, 430), new Vector2(200, 25));
            profile.clubText = CreateText(panel.transform, "FC Riverside", 18, TextAlignmentOptions.Left,
                new Vector2(-10, 430), new Vector2(200, 25));
            profile.salaryText = CreateText(panel.transform, "$2,000/week", 18, TextAlignmentOptions.Left,
                new Vector2(200, 430), new Vector2(200, 25));
            profile.roleText = CreateText(panel.transform, "Youth", 18, TextAlignmentOptions.Right,
                new Vector2(350, 430), new Vector2(150, 25));

            // Core stats with bars and upgrade buttons
            float statY = 360;
            float spacing = 45;
            string[] statNames = { "PAC", "SHO", "PAS", "DRI", "DEF", "PHY" };
            TextMeshProUGUI[] valueTexts = new TextMeshProUGUI[6];
            Slider[] bars = new Slider[6];
            Button[] upgButtons = new Button[6];

            for (int i = 0; i < 6; i++)
            {
                float y = statY - i * spacing;
                CreateText(panel.transform, statNames[i], 18, TextAlignmentOptions.Left,
                    new Vector2(-400, y), new Vector2(60, 25));
                valueTexts[i] = CreateText(panel.transform, "50", 18, TextAlignmentOptions.Right,
                    new Vector2(-320, y), new Vector2(50, 25));
                bars[i] = CreateSlider(panel.transform, new Vector2(-130, y), new Vector2(280, 18), AccentColor);
                upgButtons[i] = CreateButton(panel.transform, "+", new Vector2(50, y), new Vector2(35, 28));
            }

            profile.paceValueText = valueTexts[0]; profile.paceBar = bars[0]; profile.upgradePaceButton = upgButtons[0];
            profile.shootingValueText = valueTexts[1]; profile.shootingBar = bars[1]; profile.upgradeShootingButton = upgButtons[1];
            profile.passingValueText = valueTexts[2]; profile.passingBar = bars[2]; profile.upgradePassingButton = upgButtons[2];
            profile.dribblingValueText = valueTexts[3]; profile.dribblingBar = bars[3]; profile.upgradeDribblingButton = upgButtons[3];
            profile.defendingValueText = valueTexts[4]; profile.defendingBar = bars[4]; profile.upgradeDefendingButton = upgButtons[4];
            profile.physicalValueText = valueTexts[5]; profile.physicalBar = bars[5]; profile.upgradePhysicalButton = upgButtons[5];

            profile.skillPointsText = CreateText(panel.transform, "", 20, TextAlignmentOptions.Center,
                new Vector2(-150, statY - 6 * spacing - 10), new Vector2(300, 30));
            profile.skillPointsText.color = Color.yellow;

            // Season stats (right column)
            CreateText(panel.transform, "SEASON", 20, TextAlignmentOptions.Left,
                new Vector2(150, 360), new Vector2(150, 25));
            profile.appearancesText = CreateText(panel.transform, "Apps: 0", 18, TextAlignmentOptions.Left,
                new Vector2(150, 320), new Vector2(200, 25));
            profile.goalsText = CreateText(panel.transform, "Goals: 0", 18, TextAlignmentOptions.Left,
                new Vector2(150, 290), new Vector2(200, 25));
            profile.assistsText = CreateText(panel.transform, "Assists: 0", 18, TextAlignmentOptions.Left,
                new Vector2(150, 260), new Vector2(200, 25));
            profile.avgRatingText = CreateText(panel.transform, "Avg: 0.0", 18, TextAlignmentOptions.Left,
                new Vector2(150, 230), new Vector2(200, 25));
            profile.motmText = CreateText(panel.transform, "MOTM: 0", 18, TextAlignmentOptions.Left,
                new Vector2(150, 200), new Vector2(200, 25));

            // Hidden stats
            CreateText(panel.transform, "HIDDEN ATTRIBUTES", 18, TextAlignmentOptions.Left,
                new Vector2(150, 140), new Vector2(250, 25));

            float hidY = 100;
            CreateText(panel.transform, "Morale", 16, TextAlignmentOptions.Left, new Vector2(150, hidY), new Vector2(100, 22));
            profile.moraleValueText = CreateText(panel.transform, "60", 16, TextAlignmentOptions.Right, new Vector2(270, hidY), new Vector2(40, 22));
            profile.moraleBar = CreateSlider(panel.transform, new Vector2(350, hidY), new Vector2(130, 15), Color.cyan);

            CreateText(panel.transform, "Trust", 16, TextAlignmentOptions.Left, new Vector2(150, hidY - 30), new Vector2(100, 22));
            profile.coachTrustValueText = CreateText(panel.transform, "50", 16, TextAlignmentOptions.Right, new Vector2(270, hidY - 30), new Vector2(40, 22));
            profile.coachTrustBar = CreateSlider(panel.transform, new Vector2(350, hidY - 30), new Vector2(130, 15), Color.yellow);

            CreateText(panel.transform, "Rep", 16, TextAlignmentOptions.Left, new Vector2(150, hidY - 60), new Vector2(100, 22));
            profile.reputationValueText = CreateText(panel.transform, "20", 16, TextAlignmentOptions.Right, new Vector2(270, hidY - 60), new Vector2(40, 22));
            profile.reputationBar = CreateSlider(panel.transform, new Vector2(350, hidY - 60), new Vector2(130, 15), new Color(1f, 0.6f, 0f));

            // Back button
            profile.backButton = CreateButton(panel.transform, "Back", new Vector2(0, -300), new Vector2(200, 55));
        }

        // ───── Transfer Screen ─────

        private void BuildTransferScreen()
        {
            var panel = CreatePanel("TransferPanel", uiRoot.transform);
            var transfer = panel.AddComponent<TransferUI>();
            transfer.transferPanel = panel;
            panel.SetActive(false);

            CreateText(panel.transform, "TRANSFER OFFERS", 36, TextAlignmentOptions.Center,
                new Vector2(0, 450), new Vector2(500, 45));

            // No offers panel
            transfer.noOffersPanel = CreateSubPanel("NoOffers", panel.transform);
            CreateText(transfer.noOffersPanel.transform, "No offers at this time.\nKeep performing well to attract interest.", 22, TextAlignmentOptions.Center,
                new Vector2(0, 0), new Vector2(500, 80));

            // Offer panel
            transfer.offerPanel = CreateSubPanel("OfferDisplay", panel.transform, false);
            transfer.offerPanel.SetActive(false);

            // Offer details (left)
            CreateText(transfer.offerPanel.transform, "OFFER", 22, TextAlignmentOptions.Center,
                new Vector2(-200, 300), new Vector2(300, 30));
            transfer.offerClubNameText = CreateText(transfer.offerPanel.transform, "Club", 28, TextAlignmentOptions.Center,
                new Vector2(-200, 260), new Vector2(300, 35));
            transfer.offerClubNameText.color = AccentColor;
            transfer.offerClubRatingText = CreateText(transfer.offerPanel.transform, "Rating: 0", 20, TextAlignmentOptions.Center,
                new Vector2(-200, 220), new Vector2(250, 25));
            transfer.offerSalaryText = CreateText(transfer.offerPanel.transform, "$0/week", 22, TextAlignmentOptions.Center,
                new Vector2(-200, 185), new Vector2(250, 28));
            transfer.offerRoleText = CreateText(transfer.offerPanel.transform, "Role: Starter", 20, TextAlignmentOptions.Center,
                new Vector2(-200, 155), new Vector2(250, 25));
            transfer.offerPrestigeText = CreateText(transfer.offerPanel.transform, "Prestige: ***", 20, TextAlignmentOptions.Center,
                new Vector2(-200, 125), new Vector2(250, 25));
            transfer.offerMessageText = CreateText(transfer.offerPanel.transform, "\"message\"", 16, TextAlignmentOptions.Center,
                new Vector2(-200, 80), new Vector2(350, 40));

            // Current club (right)
            CreateText(transfer.offerPanel.transform, "CURRENT", 22, TextAlignmentOptions.Center,
                new Vector2(200, 300), new Vector2(300, 30));
            transfer.currentClubNameText = CreateText(transfer.offerPanel.transform, "Club", 28, TextAlignmentOptions.Center,
                new Vector2(200, 260), new Vector2(300, 35));
            transfer.currentClubRatingText = CreateText(transfer.offerPanel.transform, "Rating: 0", 20, TextAlignmentOptions.Center,
                new Vector2(200, 220), new Vector2(250, 25));
            transfer.currentSalaryText = CreateText(transfer.offerPanel.transform, "$0/week", 22, TextAlignmentOptions.Center,
                new Vector2(200, 185), new Vector2(250, 28));
            transfer.currentRoleText = CreateText(transfer.offerPanel.transform, "Role: Youth", 20, TextAlignmentOptions.Center,
                new Vector2(200, 155), new Vector2(250, 25));
            transfer.currentPrestigeText = CreateText(transfer.offerPanel.transform, "Prestige: ***", 20, TextAlignmentOptions.Center,
                new Vector2(200, 125), new Vector2(250, 25));

            // Buttons
            transfer.acceptButton = CreateButton(transfer.offerPanel.transform, "Accept", new Vector2(-150, -50), new Vector2(200, 60));
            SetButtonColor(transfer.acceptButton, AccentColor);
            transfer.rejectButton = CreateButton(transfer.offerPanel.transform, "Reject", new Vector2(150, -50), new Vector2(200, 60));
            SetButtonColor(transfer.rejectButton, DangerColor);
            transfer.nextOfferButton = CreateButton(transfer.offerPanel.transform, "Next Offer >>", new Vector2(0, -130), new Vector2(200, 45));
            transfer.offerCountText = CreateText(transfer.offerPanel.transform, "Offer 1 of 1", 16, TextAlignmentOptions.Center,
                new Vector2(0, -175), new Vector2(200, 22));

            // Back button
            transfer.backButton = CreateButton(panel.transform, "Back", new Vector2(0, -300), new Vector2(200, 55));
        }

        // ───── Story Event Screen ─────

        private void BuildStoryEventScreen()
        {
            var panel = CreatePanel("StoryEventPanel", uiRoot.transform);
            var story = panel.AddComponent<StoryEventUI>();
            story.eventPanel = panel;
            panel.SetActive(false);

            // Event type label
            story.eventTypeText = CreateText(panel.transform, "Coach's Office", 18, TextAlignmentOptions.Center,
                new Vector2(0, 350), new Vector2(300, 25));
            story.eventTypeText.color = new Color(1f, 1f, 1f, 0.6f);

            // Speaker
            story.speakerNameText = CreateText(panel.transform, "Coach", 28, TextAlignmentOptions.Center,
                new Vector2(0, 300), new Vector2(400, 35));
            story.speakerNameText.color = AccentColor;

            // Dialogue
            story.dialogueText = CreateText(panel.transform, "Dialogue here...", 22, TextAlignmentOptions.Center,
                new Vector2(0, 200), new Vector2(700, 80));

            // Choice buttons with hints
            story.choice1Button = CreateButton(panel.transform, "Choice 1", new Vector2(0, 60), new Vector2(600, 60));
            story.choice1Text = story.choice1Button.GetComponentInChildren<TextMeshProUGUI>();
            story.choice1HintText = CreateText(story.choice1Button.transform, "", 12, TextAlignmentOptions.Right,
                new Vector2(250, 0), new Vector2(200, 20));
            story.choice1HintText.color = new Color(1f, 1f, 1f, 0.5f);

            story.choice2Button = CreateButton(panel.transform, "Choice 2", new Vector2(0, -15), new Vector2(600, 60));
            story.choice2Text = story.choice2Button.GetComponentInChildren<TextMeshProUGUI>();
            story.choice2HintText = CreateText(story.choice2Button.transform, "", 12, TextAlignmentOptions.Right,
                new Vector2(250, 0), new Vector2(200, 20));
            story.choice2HintText.color = new Color(1f, 1f, 1f, 0.5f);

            story.choice3Button = CreateButton(panel.transform, "Choice 3", new Vector2(0, -90), new Vector2(600, 60));
            story.choice3Text = story.choice3Button.GetComponentInChildren<TextMeshProUGUI>();
            story.choice3HintText = CreateText(story.choice3Button.transform, "", 12, TextAlignmentOptions.Right,
                new Vector2(250, 0), new Vector2(200, 20));
            story.choice3HintText.color = new Color(1f, 1f, 1f, 0.5f);

            // Response panel
            story.responsePanel = CreateSubPanel("ResponsePanel", panel.transform);
            story.responsePanel.SetActive(false);
            story.responseText = CreateText(story.responsePanel.transform, "", 22, TextAlignmentOptions.Center,
                new Vector2(0, 50), new Vector2(600, 80));
            story.continueButton = CreateButton(story.responsePanel.transform, "Continue", new Vector2(0, -50), new Vector2(250, 55));
        }

        // ───── Season End Screen ─────

        private void BuildSeasonEndScreen()
        {
            var panel = CreatePanel("SeasonEndPanel", uiRoot.transform);
            var seasonEnd = panel.AddComponent<SeasonEndUI>();
            seasonEnd.seasonEndPanel = panel;
            panel.SetActive(false);

            seasonEnd.seasonTitleText = CreateText(panel.transform, "Season 1 Complete!", 42, TextAlignmentOptions.Center,
                new Vector2(0, 450), new Vector2(600, 50));
            seasonEnd.seasonTitleText.color = AccentColor;

            seasonEnd.playerSummaryText = CreateText(panel.transform, "", 18, TextAlignmentOptions.Left,
                new Vector2(-350, 300), new Vector2(350, 300));

            seasonEnd.leagueTableText = CreateText(panel.transform, "", 14, TextAlignmentOptions.Left,
                new Vector2(100, 300), new Vector2(400, 350));

            seasonEnd.awardsText = CreateText(panel.transform, "", 20, TextAlignmentOptions.Center,
                new Vector2(0, -100), new Vector2(600, 100));
            seasonEnd.awardsText.color = Color.yellow;

            seasonEnd.continueButton = CreateButton(panel.transform, "Next Season", new Vector2(-120, -280), new Vector2(220, 60));
            SetButtonColor(seasonEnd.continueButton, AccentColor);
            seasonEnd.mainMenuButton = CreateButton(panel.transform, "Main Menu", new Vector2(120, -280), new Vector2(220, 60));
        }

        // ───── Helper Methods ─────

        private GameObject CreatePanel(string name, Transform parent, bool fullscreen = true)
        {
            var panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            var rect = panel.GetComponent<RectTransform>();

            if (fullscreen)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.sizeDelta = Vector2.zero;
                rect.anchoredPosition = Vector2.zero;

                var img = panel.AddComponent<Image>();
                img.color = PanelBG;
            }

            return panel;
        }

        private GameObject CreateSubPanel(string name, Transform parent, bool hasBG = false)
        {
            var panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;

            if (hasBG)
            {
                var img = panel.AddComponent<Image>();
                img.color = new Color(0, 0, 0, 0.5f);
            }

            return panel;
        }

        private TextMeshProUGUI CreateText(Transform parent, string text, float fontSize, TextAlignmentOptions alignment,
            Vector2 position, Vector2 size)
        {
            var obj = new GameObject("Text", typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var tmp = obj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = Color.white;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Ellipsis;

            return tmp;
        }

        private Button CreateButton(Transform parent, string text, Vector2 position, Vector2 size)
        {
            var obj = new GameObject("Button", typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var img = obj.AddComponent<Image>();
            img.color = ButtonColor;

            var btn = obj.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f);
            btn.colors = colors;

            // Button text
            var textObj = new GameObject("ButtonText", typeof(RectTransform));
            textObj.transform.SetParent(obj.transform, false);
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = new Vector2(-10, -4);

            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 16;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return btn;
        }

        private void SetButtonColor(Button btn, Color color)
        {
            var img = btn.GetComponent<Image>();
            if (img != null) img.color = color;
        }

        private Slider CreateSlider(Transform parent, Vector2 position, Vector2 size, Color fillColor)
        {
            var obj = new GameObject("Slider", typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            // Background
            var bgObj = new GameObject("Background", typeof(RectTransform));
            bgObj.transform.SetParent(obj.transform, false);
            var bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            var bgImg = bgObj.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f);

            // Fill area
            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(obj.transform, false);
            var fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = Vector2.zero;

            // Fill
            var fillObj = new GameObject("Fill", typeof(RectTransform));
            fillObj.transform.SetParent(fillArea.transform, false);
            var fillRect = fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            var fillImg = fillObj.AddComponent<Image>();
            fillImg.color = fillColor;

            var slider = obj.AddComponent<Slider>();
            slider.fillRect = fillRect;
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;

            return slider;
        }

        private TMP_InputField CreateInputField(Transform parent, string placeholder, Vector2 position, Vector2 size)
        {
            var obj = new GameObject("InputField", typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var img = obj.AddComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.2f);

            // Text area
            var textArea = new GameObject("TextArea", typeof(RectTransform));
            textArea.transform.SetParent(obj.transform, false);
            var taRect = textArea.GetComponent<RectTransform>();
            taRect.anchorMin = Vector2.zero;
            taRect.anchorMax = Vector2.one;
            taRect.sizeDelta = new Vector2(-10, 0);
            textArea.AddComponent<RectMask2D>();

            // Input text
            var textObj = new GameObject("Text", typeof(RectTransform));
            textObj.transform.SetParent(textArea.transform, false);
            var txtRect = textObj.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 18;
            tmp.color = Color.white;

            // Placeholder
            var phObj = new GameObject("Placeholder", typeof(RectTransform));
            phObj.transform.SetParent(textArea.transform, false);
            var phRect = phObj.GetComponent<RectTransform>();
            phRect.anchorMin = Vector2.zero;
            phRect.anchorMax = Vector2.one;
            phRect.sizeDelta = Vector2.zero;
            var phTmp = phObj.AddComponent<TextMeshProUGUI>();
            phTmp.text = placeholder;
            phTmp.fontSize = 18;
            phTmp.color = new Color(1, 1, 1, 0.3f);
            phTmp.fontStyle = FontStyles.Italic;

            var input = obj.AddComponent<TMP_InputField>();
            input.textComponent = tmp;
            input.placeholder = phTmp;
            input.textViewport = taRect;

            return input;
        }

        private TMP_Dropdown CreateDropdown(Transform parent, string[] options, Vector2 position, Vector2 size)
        {
            var obj = new GameObject("Dropdown", typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var img = obj.AddComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.2f);

            // Label
            var labelObj = new GameObject("Label", typeof(RectTransform));
            labelObj.transform.SetParent(obj.transform, false);
            var labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.sizeDelta = new Vector2(-20, 0);
            var labelTmp = labelObj.AddComponent<TextMeshProUGUI>();
            labelTmp.fontSize = 16;
            labelTmp.color = Color.white;
            labelTmp.alignment = TextAlignmentOptions.Center;

            // Template (dropdown list)
            var templateObj = new GameObject("Template", typeof(RectTransform));
            templateObj.transform.SetParent(obj.transform, false);
            var templateRect = templateObj.GetComponent<RectTransform>();
            templateRect.anchorMin = new Vector2(0, 0);
            templateRect.anchorMax = new Vector2(1, 0);
            templateRect.pivot = new Vector2(0.5f, 1f);
            templateRect.sizeDelta = new Vector2(0, 150);
            var templateImg = templateObj.AddComponent<Image>();
            templateImg.color = new Color(0.12f, 0.12f, 0.17f);
            templateObj.AddComponent<ScrollRect>();
            templateObj.SetActive(false);

            // Viewport
            var viewportObj = new GameObject("Viewport", typeof(RectTransform));
            viewportObj.transform.SetParent(templateObj.transform, false);
            var vpRect = viewportObj.GetComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.sizeDelta = Vector2.zero;
            viewportObj.AddComponent<Image>().color = Color.clear;
            viewportObj.AddComponent<Mask>();

            // Content
            var contentObj = new GameObject("Content", typeof(RectTransform));
            contentObj.transform.SetParent(viewportObj.transform, false);
            var contentRect = contentObj.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = Vector2.one;
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.sizeDelta = new Vector2(0, 0);

            // Item
            var itemObj = new GameObject("Item", typeof(RectTransform));
            itemObj.transform.SetParent(contentObj.transform, false);
            var itemRect = itemObj.GetComponent<RectTransform>();
            itemRect.anchorMin = new Vector2(0, 0.5f);
            itemRect.anchorMax = new Vector2(1, 0.5f);
            itemRect.sizeDelta = new Vector2(0, 30);

            var itemToggle = itemObj.AddComponent<Toggle>();
            var itemBg = itemObj.AddComponent<Image>();
            itemBg.color = new Color(0.2f, 0.2f, 0.25f);

            var itemLabelObj = new GameObject("ItemLabel", typeof(RectTransform));
            itemLabelObj.transform.SetParent(itemObj.transform, false);
            var ilRect = itemLabelObj.GetComponent<RectTransform>();
            ilRect.anchorMin = Vector2.zero;
            ilRect.anchorMax = Vector2.one;
            ilRect.sizeDelta = Vector2.zero;
            var itemLabel = itemLabelObj.AddComponent<TextMeshProUGUI>();
            itemLabel.fontSize = 14;
            itemLabel.color = Color.white;
            itemLabel.alignment = TextAlignmentOptions.Center;

            var scrollRect = templateObj.GetComponent<ScrollRect>();
            scrollRect.viewport = vpRect;
            scrollRect.content = contentRect;

            var dropdown = obj.AddComponent<TMP_Dropdown>();
            dropdown.template = templateRect;
            dropdown.captionText = labelTmp;
            dropdown.itemText = itemLabel;

            dropdown.ClearOptions();
            var optionList = new System.Collections.Generic.List<TMP_Dropdown.OptionData>();
            foreach (var o in options) optionList.Add(new TMP_Dropdown.OptionData(o));
            dropdown.AddOptions(optionList);

            return dropdown;
        }

        private GameObject CreateNotificationDot(Transform parent)
        {
            var dot = new GameObject("NotificationDot", typeof(RectTransform));
            dot.transform.SetParent(parent, false);
            var rect = dot.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(80, 20);
            rect.sizeDelta = new Vector2(16, 16);

            var img = dot.AddComponent<Image>();
            img.color = DangerColor;

            dot.SetActive(false);
            return dot;
        }
    }
}
