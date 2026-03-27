using UnityEngine;
using PitchRise.Models;

namespace PitchRise.Systems
{
    public enum GameState
    {
        MainMenu,
        PlayerCreation,
        CareerDashboard,
        Training,
        PreMatch,
        Match,
        PostMatch,
        StoryEvent,
        TransferOffer,
        PlayerProfile,
        SeasonEnd
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public CareerData CurrentCareer { get; private set; }
        public GameState CurrentState { get; private set; }

        public event System.Action<GameState> OnStateChanged;
        public event System.Action<CareerData> OnCareerLoaded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CurrentState = GameState.MainMenu;
        }

        public void ChangeState(GameState newState)
        {
            CurrentState = newState;
            OnStateChanged?.Invoke(newState);
        }

        // ── New Career ──

        public void StartNewCareer(PlayerData player, Difficulty difficulty)
        {
            CurrentCareer = new CareerData
            {
                player = player,
                difficulty = difficulty
            };

            // Set up league
            CurrentCareer.leagueClubs = ClubDatabase.CreateDefaultLeague();
            CurrentCareer.topClubs = ClubDatabase.CreateTopClubs();

            // Assign player to starting club
            CurrentCareer.player.clubId = "club_01"; // FC Riverside
            CurrentCareer.player.salary = 2000;

            // Generate season calendar
            CalendarGenerator.GenerateSeason(CurrentCareer);

            OnCareerLoaded?.Invoke(CurrentCareer);
            ChangeState(GameState.CareerDashboard);
        }

        public void LoadCareer()
        {
            var loaded = SaveSystem.Load();
            if (loaded != null)
            {
                CurrentCareer = loaded;
                OnCareerLoaded?.Invoke(CurrentCareer);
                ChangeState(GameState.CareerDashboard);
            }
        }

        public bool HasSave() => SaveSystem.HasSave();

        public void SaveCareer()
        {
            if (CurrentCareer != null)
            {
                CurrentCareer.saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                SaveSystem.Save(CurrentCareer);
            }
        }

        // ── Week Flow ──

        public void StartTraining()
        {
            ChangeState(GameState.Training);
        }

        public void CompleteTraining()
        {
            var week = CurrentCareer.GetCurrentWeek();
            if (week != null)
                week.trainingDone = true;

            ChangeState(GameState.PreMatch);
        }

        public void StartMatch()
        {
            ChangeState(GameState.Match);
        }

        public void CompleteMatch(MatchResult result)
        {
            var player = CurrentCareer.player;
            var week = CurrentCareer.GetCurrentWeek();
            if (week != null) week.matchPlayed = true;

            // Update player stats
            player.UpdateForm(result.rating);
            player.seasonStats.RecordMatch(
                result.rating, result.goalsScored, result.assistsMade,
                result.tacklesMade, result.keyPassesMade
            );

            // Award XP
            ProgressionSystem.AwardMatchXP(player, result);

            // Recover fatigue (match takes a lot, but rest days follow)
            player.AddFatigue(30);

            // Auto-save after each match
            SaveCareer();

            ChangeState(GameState.PostMatch);
        }

        public void AdvanceWeek()
        {
            var player = CurrentCareer.player;

            // Natural fatigue recovery (rest days between weeks)
            player.RecoverFatigue(2);

            // Advance week counter
            CurrentCareer.currentWeek++;

            // Check for season end
            if (CurrentCareer.currentWeek > 38)
            {
                ChangeState(GameState.SeasonEnd);
                return;
            }

            // Check for story events
            var storyEvent = StoryEventSystem.GetTriggeredEvent(CurrentCareer);
            if (storyEvent != null)
            {
                ChangeState(GameState.StoryEvent);
                return;
            }

            // Check for transfer offers
            if (CurrentCareer.IsTransferWindow())
            {
                TransferSystem.GenerateOffers(CurrentCareer);
                if (CurrentCareer.transferOffers.Count > 0)
                {
                    ChangeState(GameState.TransferOffer);
                    return;
                }
            }

            ChangeState(GameState.CareerDashboard);
        }

        public void ReturnToDashboard()
        {
            ChangeState(GameState.CareerDashboard);
        }

        public void ReturnToMainMenu()
        {
            CurrentCareer = null;
            ChangeState(GameState.MainMenu);
        }
    }
}
