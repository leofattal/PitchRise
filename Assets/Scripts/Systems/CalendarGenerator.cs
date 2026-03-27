using System.Collections.Generic;
using PitchRise.Models;

namespace PitchRise.Systems
{
    public static class CalendarGenerator
    {
        public static void GenerateSeason(CareerData career)
        {
            career.calendar.Clear();
            var clubs = career.leagueClubs;
            string playerClubId = career.player.clubId;

            // Generate a round-robin schedule: each team plays every other team home and away
            // 8 teams = 7 opponents * 2 (home/away) = 14 matchdays, but we need 38 weeks
            // We'll cycle through opponents to fill 38 weeks

            var opponents = new List<string>();
            foreach (var club in clubs)
            {
                if (club.id != playerClubId)
                    opponents.Add(club.id);
            }

            for (int week = 1; week <= 38; week++)
            {
                int opponentIndex = (week - 1) % opponents.Count;
                bool isHome = (week % 2 == 1);

                var schedule = new WeekSchedule
                {
                    weekNumber = week,
                    trainingDays = 2,
                    matchOpponentId = opponents[opponentIndex],
                    isHome = isHome,
                    matchPlayed = false,
                    trainingDone = false
                };

                career.calendar.Add(schedule);
            }
        }
    }
}
