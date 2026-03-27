using System;
using System.Collections.Generic;

namespace PitchRise.Models
{
    [Serializable]
    public class CareerData
    {
        public string id;
        public PlayerData player;
        public int currentWeek;
        public int currentSeason;
        public List<ClubData> leagueClubs;
        public List<ClubData> topClubs;
        public List<WeekSchedule> calendar;
        public List<MatchData> matchHistory;
        public List<TransferOffer> transferOffers;
        public List<string> completedEventIds;
        public string saveDate;
        public Difficulty difficulty;

        public CareerData()
        {
            id = Guid.NewGuid().ToString();
            currentWeek = 1;
            currentSeason = 1;
            leagueClubs = new List<ClubData>();
            topClubs = new List<ClubData>();
            calendar = new List<WeekSchedule>();
            matchHistory = new List<MatchData>();
            transferOffers = new List<TransferOffer>();
            completedEventIds = new List<string>();
            difficulty = Difficulty.Normal;
        }

        public ClubData GetPlayerClub()
        {
            foreach (var club in leagueClubs)
                if (club.id == player.clubId) return club;
            foreach (var club in topClubs)
                if (club.id == player.clubId) return club;
            return null;
        }

        public ClubData GetClubById(string clubId)
        {
            foreach (var club in leagueClubs)
                if (club.id == clubId) return club;
            foreach (var club in topClubs)
                if (club.id == clubId) return club;
            return null;
        }

        public WeekSchedule GetCurrentWeek()
        {
            if (currentWeek > 0 && currentWeek <= calendar.Count)
                return calendar[currentWeek - 1];
            return null;
        }

        public bool IsTransferWindow()
        {
            // January window: weeks 19-21, End of season: weeks 37-38
            return (currentWeek >= 19 && currentWeek <= 21) ||
                   (currentWeek >= 37 && currentWeek <= 38);
        }
    }

    [Serializable]
    public class WeekSchedule
    {
        public int weekNumber;
        public int trainingDays; // typically 2
        public string matchOpponentId;
        public bool isHome;
        public bool matchPlayed;
        public bool trainingDone;
        public List<DrillSlot> selectedDrills;

        public WeekSchedule()
        {
            trainingDays = 2;
            selectedDrills = new List<DrillSlot>();
        }
    }

    [Serializable]
    public class DrillSlot
    {
        public int day;
        public int slot; // 0 or 1 (2 drills per day)
        public DrillType drillType;
    }

    [Serializable]
    public class TransferOffer
    {
        public string clubId;
        public string clubName;
        public int clubRating;
        public int salaryOffered;
        public string roleOffered;
        public int leaguePrestige;
        public string message;
        public int expiresWeek;
    }

    public enum Difficulty { Easy, Normal, Hard }

    public enum DrillType
    {
        SprintIntervals,
        ShootingPractice,
        PassingCircuits,
        DribblingCones,
        DefensiveDrills,
        GymSession,
        Rest,
        TeamTactics
    }
}
