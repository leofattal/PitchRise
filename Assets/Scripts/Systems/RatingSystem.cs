using System;
using System.Collections.Generic;
using PitchRise.Models;

namespace PitchRise.Systems
{
    public static class RatingSystem
    {
        public static MatchResult CalculateRating(PlayerData player, MatchData match)
        {
            float baseRating = 6.0f;
            int goals = 0, assists = 0, keyPasses = 0, tackles = 0;
            int interceptions = 0, fouls = 0, goalsConceded = 0;

            foreach (var evt in match.events)
            {
                if (evt.actorId != "player") continue;

                switch (evt.type)
                {
                    case MatchEventType.Goal: goals++; break;
                    case MatchEventType.Assist: assists++; break;
                    case MatchEventType.KeyPass: keyPasses++; break;
                    case MatchEventType.Tackle: tackles++; break;
                    case MatchEventType.Interception: interceptions++; break;
                    case MatchEventType.Foul: fouls++; break;
                    case MatchEventType.GoalConceded: goalsConceded++; break;
                }
            }

            // Get position weights
            float goalWeight, assistWeight, tackleWeight;
            GetPositionWeights(player.position, out goalWeight, out assistWeight, out tackleWeight);

            float modifiers = 0f;
            modifiers += goals * 0.8f * goalWeight;
            modifiers += assists * 0.5f * assistWeight;
            modifiers += keyPasses * 0.2f;
            modifiers += tackles * 0.3f * tackleWeight;
            modifiers += interceptions * 0.1f;
            modifiers -= fouls * 0.3f;

            // Defender/GK penalty for goals conceded
            if (player.position == Position.CB || player.position == Position.GK)
                modifiers -= goalsConceded * 0.5f;

            // Win/loss bonus
            bool teamWon = match.PlayerTeamWon(player.clubId);
            bool teamLost = match.PlayerTeamLost(player.clubId);
            if (teamWon) modifiers += 0.5f;
            if (teamLost) modifiers -= 0.3f;

            float finalRating = Math.Clamp(baseRating + modifiers, 1.0f, 10.0f);
            bool motm = finalRating >= 9.0f;

            return new MatchResult
            {
                rating = finalRating,
                ratingLabel = MatchResult.GetRatingLabel(finalRating),
                goalsScored = goals,
                assistsMade = assists,
                tacklesMade = tackles,
                keyPassesMade = keyPasses,
                manOfTheMatch = motm,
                teamWon = teamWon
            };
        }

        private static void GetPositionWeights(Position pos, out float goalW, out float assistW, out float tackleW)
        {
            switch (pos)
            {
                case Position.ST:
                    goalW = 1.0f; assistW = 0.8f; tackleW = 0.3f; break;
                case Position.CAM:
                    goalW = 0.8f; assistW = 1.0f; tackleW = 0.5f; break;
                case Position.CM:
                    goalW = 0.6f; assistW = 1.0f; tackleW = 0.7f; break;
                case Position.CB:
                    goalW = 0.3f; assistW = 0.4f; tackleW = 1.0f; break;
                case Position.GK:
                    goalW = 0.1f; assistW = 0.2f; tackleW = 0.5f; break;
                default:
                    goalW = 0.5f; assistW = 0.5f; tackleW = 0.5f; break;
            }
        }
    }
}
