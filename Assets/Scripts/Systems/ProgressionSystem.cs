using System;
using PitchRise.Models;

namespace PitchRise.Systems
{
    public static class ProgressionSystem
    {
        private const int BaseMatchXP = 50;
        private const int XPPerLevel = 200;
        private const int WinBonus = 10;
        private const int MOTMBonus = 20;

        public static void AwardMatchXP(PlayerData player, MatchResult result)
        {
            float multiplier = MatchResult.GetXPMultiplier(result.rating);
            int matchXP = (int)(BaseMatchXP * multiplier);

            if (result.teamWon) matchXP += WinBonus;
            if (result.manOfTheMatch) matchXP += MOTMBonus;

            // Milestone bonuses
            if (player.seasonStats.goals == 1 && result.goalsScored > 0) matchXP += 15; // first goal
            if (player.seasonStats.appearances == 10) matchXP += 15; // 10th appearance

            player.xp += matchXP;
            result.xpEarned = matchXP;

            // Check for level ups
            while (player.xp >= XPPerLevel)
            {
                player.xp -= XPPerLevel;
                player.level++;
                player.skillPoints++;
            }
        }

        public static void ApplyTrainingDrill(PlayerData player, DrillType drill)
        {
            float moraleBoost = 1f + (player.morale / 200f);

            switch (drill)
            {
                case DrillType.SprintIntervals:
                    AddStatXP(player, StatType.Pace, 3f * moraleBoost);
                    AddStatXP(player, StatType.Physical, 1f * moraleBoost);
                    player.AddFatigue(20);
                    break;
                case DrillType.ShootingPractice:
                    AddStatXP(player, StatType.Shooting, 3f * moraleBoost);
                    player.AddFatigue(15);
                    break;
                case DrillType.PassingCircuits:
                    AddStatXP(player, StatType.Passing, 3f * moraleBoost);
                    AddStatXP(player, StatType.Dribbling, 1f * moraleBoost);
                    player.AddFatigue(15);
                    break;
                case DrillType.DribblingCones:
                    AddStatXP(player, StatType.Dribbling, 3f * moraleBoost);
                    AddStatXP(player, StatType.Pace, 1f * moraleBoost);
                    player.AddFatigue(15);
                    break;
                case DrillType.DefensiveDrills:
                    AddStatXP(player, StatType.Defending, 3f * moraleBoost);
                    AddStatXP(player, StatType.Physical, 1f * moraleBoost);
                    player.AddFatigue(20);
                    break;
                case DrillType.GymSession:
                    AddStatXP(player, StatType.Physical, 3f * moraleBoost);
                    player.AddFatigue(25);
                    break;
                case DrillType.Rest:
                    player.AddFatigue(-40);
                    break;
                case DrillType.TeamTactics:
                    player.coachTrust = Math.Min(100, player.coachTrust + 5);
                    player.AddFatigue(10);
                    break;
            }
        }

        private static void AddStatXP(PlayerData player, StatType type, float amount)
        {
            float current = player.statXP.Get(type);
            float required = StatXP.RequiredXP(player.GetStat(type));
            current += amount;

            // Check if we've accumulated enough XP to increase the stat
            while (current >= required && player.GetStat(type) < 99)
            {
                current -= required;
                player.SetStat(type, player.GetStat(type) + 1);
                required = StatXP.RequiredXP(player.GetStat(type));
            }

            player.statXP.Set(type, current);
        }
    }
}
