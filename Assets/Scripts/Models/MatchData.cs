using System;
using System.Collections.Generic;

namespace PitchRise.Models
{
    [Serializable]
    public class MatchData
    {
        public string id;
        public int week;
        public string homeTeamId;
        public string awayTeamId;
        public int homeScore;
        public int awayScore;
        public bool playerStarted;
        public float playerRating;
        public List<MatchEvent> events;

        public MatchData()
        {
            id = Guid.NewGuid().ToString();
            events = new List<MatchEvent>();
        }

        public bool PlayerTeamWon(string playerClubId)
        {
            if (playerClubId == homeTeamId) return homeScore > awayScore;
            return awayScore > homeScore;
        }

        public bool PlayerTeamLost(string playerClubId)
        {
            if (playerClubId == homeTeamId) return homeScore < awayScore;
            return awayScore < homeScore;
        }
    }

    [Serializable]
    public class MatchEvent
    {
        public MatchEventType type;
        public int minute;
        public string actorId; // "player" for user's player, or AI id
        public string detail;

        public MatchEvent() { }

        public MatchEvent(MatchEventType type, int minute, string actorId, string detail = "")
        {
            this.type = type;
            this.minute = minute;
            this.actorId = actorId;
            this.detail = detail;
        }
    }

    public enum MatchEventType
    {
        Goal,
        Assist,
        KeyPass,
        Tackle,
        Interception,
        Foul,
        Save,
        ShotOnTarget,
        GoalConceded
    }

    [Serializable]
    public class MatchResult
    {
        public float rating;
        public string ratingLabel;
        public int xpEarned;
        public int goalsScored;
        public int assistsMade;
        public int tacklesMade;
        public int keyPassesMade;
        public bool manOfTheMatch;
        public bool teamWon;

        public static string GetRatingLabel(float rating)
        {
            if (rating >= 9.0f) return "Man of the Match";
            if (rating >= 7.5f) return "Excellent";
            if (rating >= 6.5f) return "Good";
            if (rating >= 5.0f) return "Average";
            return "Poor";
        }

        public static float GetXPMultiplier(float rating)
        {
            if (rating >= 9.0f) return 2.0f;
            if (rating >= 7.5f) return 1.5f;
            if (rating >= 6.5f) return 1.0f;
            if (rating >= 5.0f) return 0.7f;
            return 0.4f;
        }
    }
}
