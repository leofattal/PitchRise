using UnityEngine;
using System.Collections.Generic;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.Match
{
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }

        [Header("Match Settings")]
        public float matchDuration = 360f; // 6 minutes real-time (2 x 3 min halves)
        public float halfDuration = 180f;

        [Header("References")]
        public Transform pitchCenter;
        public Transform ballSpawnPoint;

        // Runtime state
        public MatchData CurrentMatch { get; private set; }
        public float MatchTime { get; private set; }
        public int MatchMinute => Mathf.FloorToInt((MatchTime / matchDuration) * 90f);
        public bool IsFirstHalf => MatchTime < halfDuration;
        public bool IsPlaying { get; private set; }
        public bool IsPaused { get; private set; }

        public BallController Ball { get; private set; }
        public PlayerMatchController UserPlayer { get; private set; }

        private List<AIPlayerController> homeTeam = new List<AIPlayerController>();
        private List<AIPlayerController> awayTeam = new List<AIPlayerController>();
        private PlayerData playerData;
        private bool playerStarted;
        private int subMinute = 60; // When bench player gets subbed in

        public event System.Action<int, int> OnScoreChanged; // home, away
        public event System.Action<int> OnMinuteChanged;
        public event System.Action OnHalfTime;
        public event System.Action<MatchResult> OnMatchEnd;

        private int lastMinute = -1;

        private void Awake()
        {
            Instance = this;
        }

        public void InitializeMatch(MatchData match, PlayerData player, bool starts)
        {
            CurrentMatch = match;
            playerData = player;
            playerStarted = starts;
            MatchTime = 0f;
            IsPlaying = false;
            IsPaused = false;
            lastMinute = -1;
        }

        public void StartMatch()
        {
            IsPlaying = true;

            // Spawn ball
            if (Ball == null)
            {
                var ballObj = new GameObject("Ball");
                Ball = ballObj.AddComponent<BallController>();
                var sr = ballObj.AddComponent<SpriteRenderer>();
                sr.color = Color.white;
                sr.sortingOrder = 5;
                // Create circle sprite
                ballObj.transform.localScale = Vector3.one * 0.3f;
                var collider = ballObj.AddComponent<CircleCollider2D>();
                collider.isTrigger = true;
                var rb = ballObj.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0;
                rb.linearDamping = 3f;
            }
            Ball.transform.position = Vector3.zero;

            SpawnPlayers();

            if (!playerStarted)
            {
                // Player starts on bench, will be subbed in
                if (UserPlayer != null)
                    UserPlayer.gameObject.SetActive(false);
            }
        }

        private void SpawnPlayers()
        {
            homeTeam.Clear();
            awayTeam.Clear();

            // 5v5: 1 GK + 2 DEF + 1 MID + 1 FWD per team
            // Pitch bounds: roughly -8 to 8 on X, -5 to 5 on Y

            Vector2[] homePositions = {
                new Vector2(-7f, 0f),    // GK
                new Vector2(-4f, -2f),   // DEF
                new Vector2(-4f, 2f),    // DEF
                new Vector2(-1f, 0f),    // MID
                new Vector2(2f, 0f),     // FWD
            };

            Vector2[] awayPositions = {
                new Vector2(7f, 0f),     // GK
                new Vector2(4f, 2f),     // DEF
                new Vector2(4f, -2f),    // DEF
                new Vector2(1f, 0f),     // MID
                new Vector2(-2f, 0f),    // FWD
            };

            bool playerIsHome = CurrentMatch.homeTeamId == playerData.clubId;
            Vector2[] playerTeamPositions = playerIsHome ? homePositions : awayPositions;
            Vector2[] opponentPositions = playerIsHome ? awayPositions : homePositions;

            // Determine which slot the user controls based on position
            int userSlot = GetSlotForPosition(playerData.position);

            // Spawn player's team
            for (int i = 0; i < 5; i++)
            {
                if (i == userSlot)
                {
                    // Spawn user-controlled player
                    var obj = CreatePlayerObject("Player", playerTeamPositions[i], Color.blue, 10);
                    UserPlayer = obj.AddComponent<PlayerMatchController>();
                    UserPlayer.Initialize(playerData);
                }
                else
                {
                    // Spawn AI teammate
                    int rating = GetTeamRating(playerIsHome);
                    var obj = CreatePlayerObject($"Teammate_{i}", playerTeamPositions[i], new Color(0.3f, 0.5f, 1f), 3);
                    var ai = obj.AddComponent<AIPlayerController>();
                    ai.Initialize(rating, true, playerTeamPositions[i], GetAIRole(i));
                    homeTeam.Add(ai);
                }
            }

            // Spawn opponent team
            int oppRating = GetTeamRating(!playerIsHome);
            for (int i = 0; i < 5; i++)
            {
                var obj = CreatePlayerObject($"Opponent_{i}", opponentPositions[i], Color.red, 3);
                var ai = obj.AddComponent<AIPlayerController>();
                ai.Initialize(oppRating, false, opponentPositions[i], GetAIRole(i));
                awayTeam.Add(ai);
            }
        }

        private GameObject CreatePlayerObject(string name, Vector2 position, Color color, int sortOrder)
        {
            var obj = new GameObject(name);
            obj.transform.position = new Vector3(position.x, position.y, 0);

            var sr = obj.AddComponent<SpriteRenderer>();
            sr.color = color;
            sr.sortingOrder = sortOrder;

            obj.transform.localScale = Vector3.one * 0.5f;

            var collider = obj.AddComponent<CircleCollider2D>();
            collider.radius = 0.5f;

            var rb = obj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.linearDamping = 5f;
            rb.freezeRotation = true;

            return obj;
        }

        private int GetSlotForPosition(Position pos)
        {
            switch (pos)
            {
                case Position.GK: return 0;
                case Position.CB: return 1;
                case Position.CM: return 3;
                case Position.CAM: return 3;
                case Position.ST: return 4;
                default: return 3;
            }
        }

        private AIRole GetAIRole(int slot)
        {
            switch (slot)
            {
                case 0: return AIRole.Goalkeeper;
                case 1:
                case 2: return AIRole.Defender;
                case 3: return AIRole.Midfielder;
                case 4: return AIRole.Forward;
                default: return AIRole.Midfielder;
            }
        }

        private int GetTeamRating(bool isHome)
        {
            var career = GameManager.Instance.CurrentCareer;
            string teamId = isHome ? CurrentMatch.homeTeamId : CurrentMatch.awayTeamId;
            var club = career.GetClubById(teamId);
            return club != null ? club.rating : 60;
        }

        private void Update()
        {
            if (!IsPlaying || IsPaused) return;

            MatchTime += Time.deltaTime;

            int currentMinute = MatchMinute;
            if (currentMinute != lastMinute)
            {
                lastMinute = currentMinute;
                OnMinuteChanged?.Invoke(currentMinute);

                // Sub player in if on bench
                if (!playerStarted && currentMinute >= subMinute && UserPlayer != null && !UserPlayer.gameObject.activeSelf)
                {
                    UserPlayer.gameObject.SetActive(true);
                }
            }

            // Half time
            if (MatchTime >= halfDuration && MatchTime < halfDuration + Time.deltaTime * 2)
            {
                OnHalfTime?.Invoke();
            }

            // Full time
            if (MatchTime >= matchDuration)
            {
                EndMatch();
            }
        }

        public void RecordEvent(MatchEventType type, string actorId, string detail = "")
        {
            CurrentMatch.events.Add(new MatchEvent(type, MatchMinute, actorId, detail));

            if (type == MatchEventType.Goal)
            {
                bool isHomeGoal = IsHomeTeamActor(actorId);
                if (isHomeGoal) CurrentMatch.homeScore++;
                else CurrentMatch.awayScore++;
                OnScoreChanged?.Invoke(CurrentMatch.homeScore, CurrentMatch.awayScore);

                // Reset positions after goal
                ResetPositions();
            }
        }

        private bool IsHomeTeamActor(string actorId)
        {
            if (actorId == "player")
                return CurrentMatch.homeTeamId == playerData.clubId;
            // AI actors on home team have "Teammate" in name if player is home
            return actorId.Contains("Teammate");
        }

        private void ResetPositions()
        {
            Ball.transform.position = Vector3.zero;
            Ball.Stop();
        }

        private void EndMatch()
        {
            IsPlaying = false;

            // Update league standings
            UpdateStandings();

            // Calculate player rating
            var result = RatingSystem.CalculateRating(playerData, CurrentMatch);
            OnMatchEnd?.Invoke(result);
        }

        private void UpdateStandings()
        {
            var career = GameManager.Instance.CurrentCareer;
            var homeClub = career.GetClubById(CurrentMatch.homeTeamId);
            var awayClub = career.GetClubById(CurrentMatch.awayTeamId);

            if (homeClub != null)
            {
                homeClub.goalsFor += CurrentMatch.homeScore;
                homeClub.goalsAgainst += CurrentMatch.awayScore;
                if (CurrentMatch.homeScore > CurrentMatch.awayScore) homeClub.wins++;
                else if (CurrentMatch.homeScore < CurrentMatch.awayScore) homeClub.losses++;
                else homeClub.draws++;
            }

            if (awayClub != null)
            {
                awayClub.goalsFor += CurrentMatch.awayScore;
                awayClub.goalsAgainst += CurrentMatch.homeScore;
                if (CurrentMatch.awayScore > CurrentMatch.homeScore) awayClub.wins++;
                else if (CurrentMatch.awayScore < CurrentMatch.homeScore) awayClub.losses++;
                else awayClub.draws++;
            }
        }

        public void PauseMatch() { IsPaused = true; }
        public void ResumeMatch() { IsPaused = false; }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
