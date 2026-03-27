using System;
using System.Collections.Generic;

namespace PitchRise.Models
{
    [Serializable]
    public class ClubData
    {
        public string id;
        public string clubName;
        public int rating;
        public int budget;
        public string leagueId;
        public int leaguePrestige; // 1-5
        public int rosterSize;
        public string formation;

        // Season tracking
        public int wins;
        public int draws;
        public int losses;
        public int goalsFor;
        public int goalsAgainst;

        public int Points => (wins * 3) + draws;
        public int GoalDifference => goalsFor - goalsAgainst;
        public int Played => wins + draws + losses;
    }

    [Serializable]
    public class LeagueData
    {
        public string id;
        public string leagueName;
        public int prestige;
        public List<string> clubIds;

        public LeagueData()
        {
            clubIds = new List<string>();
        }
    }

    public static class ClubDatabase
    {
        public static List<ClubData> CreateDefaultLeague()
        {
            return new List<ClubData>
            {
                new ClubData { id = "club_01", clubName = "FC Riverside", rating = 62, budget = 500000, leaguePrestige = 3, formation = "4-3-3", rosterSize = 22 },
                new ClubData { id = "club_02", clubName = "United City", rating = 68, budget = 800000, leaguePrestige = 3, formation = "4-4-2", rosterSize = 23 },
                new ClubData { id = "club_03", clubName = "Harbor Town FC", rating = 58, budget = 350000, leaguePrestige = 3, formation = "4-3-3", rosterSize = 21 },
                new ClubData { id = "club_04", clubName = "Northgate Athletic", rating = 72, budget = 1000000, leaguePrestige = 3, formation = "3-5-2", rosterSize = 24 },
                new ClubData { id = "club_05", clubName = "Red Star Dynamo", rating = 65, budget = 600000, leaguePrestige = 3, formation = "4-2-3-1", rosterSize = 22 },
                new ClubData { id = "club_06", clubName = "Coastal Rangers", rating = 60, budget = 400000, leaguePrestige = 3, formation = "4-4-2", rosterSize = 21 },
                new ClubData { id = "club_07", clubName = "Phoenix United", rating = 75, budget = 1200000, leaguePrestige = 3, formation = "4-3-3", rosterSize = 25 },
                new ClubData { id = "club_08", clubName = "Ironworks FC", rating = 55, budget = 300000, leaguePrestige = 3, formation = "4-5-1", rosterSize = 20 },
            };
        }

        // Top clubs for transfer offers
        public static List<ClubData> CreateTopClubs()
        {
            return new List<ClubData>
            {
                new ClubData { id = "club_top_01", clubName = "AC Granville", rating = 82, budget = 5000000, leaguePrestige = 5, formation = "4-3-3", rosterSize = 28 },
                new ClubData { id = "club_top_02", clubName = "Royal Madrid CF", rating = 88, budget = 8000000, leaguePrestige = 5, formation = "4-3-3", rosterSize = 28 },
                new ClubData { id = "club_top_03", clubName = "SC Arden", rating = 65, budget = 700000, leaguePrestige = 3, formation = "4-4-2", rosterSize = 22 },
                new ClubData { id = "club_top_04", clubName = "Bayern Mainz", rating = 85, budget = 6000000, leaguePrestige = 5, formation = "4-2-3-1", rosterSize = 27 },
                new ClubData { id = "club_top_05", clubName = "Olympique Nantes", rating = 78, budget = 3500000, leaguePrestige = 4, formation = "4-3-3", rosterSize = 25 },
            };
        }
    }
}
